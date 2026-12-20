using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class BoardResolver
{
    private const int Size = BoardState.Size;
    private readonly System.Random random;
    private readonly int[] weights;
    public bool UsingFallbackWeights { get; }

    public BoardResolver(int seed, int water = 1, int light = 1, int fertilizer = 1, int seeds = 1, int trash = 0)
    {
        random = new System.Random(seed);
        // Dizinin indeksleri Piece ile aynı sırada. Boş hücre ve ödül taşları çekilemez.
        weights = new[] { 0, water, light, fertilizer, seeds, 0, 0, trash };
        if (Array.FindAll(weights, w => w > 0).Length < 2 || Array.Exists(weights, w => w < 0 || w > 100))
        {
            weights = new[] { 0, 1, 1, 1, 1 };
            UsingFallbackWeights = true;
        }
    }

    private Piece Draw(Piece excludedRow = Piece.Empty, Piece excludedColumn = Piece.Empty)
    {
        int total = 0;
        for (int i = 1; i < weights.Length; i++)
            if (i != (int)excludedRow && i != (int)excludedColumn)
                total += weights[i];

        if (total == 0) return Piece.Empty;
        int ticket = random.Next(total);
        for (int i = 1; i < weights.Length; i++)
        {
            if (i == (int)excludedRow || i == (int)excludedColumn) continue;
            ticket -= weights[i];
            if (ticket < 0) return (Piece)i;
        }
        throw new InvalidOperationException("Taş ağırlıkları geçersiz.");
    }

    public BoardState CreateOpening()
    {
        var board = new BoardState();
        for (int attempt = 0; attempt < 32; attempt++)
        {
            if (TryFillOpening(board) && MatchFinder.HasResourceMove(board))
                return board;
        }

        // İki renkli dama düzeninde orta taşı dikey kaydırmak yatay üçlü kurar.
        // Sadece bu bölümde açık olan renkleri kullan.
        Piece first = Draw();
        Piece second = Draw(first);
        for (int y = 0; y < Size; y++)
        for (int x = 0; x < Size; x++)
            board[new Vector2Int(x, y)] = (x + y) % 2 == 0 ? first : second;
        return board;
    }

    // Karıştırma çözüm bulamazsa yeni tahta kur; ödül taşları yerinde kalır.
    // Renkli çizgi taşı eşleşebildiği için hazır eşleşme kurmayan bir açılış aranır.
    public BoardState Rebuild(BoardState old)
    {
        BoardState board = null;
        for (int attempt = 0; attempt < 32; attempt++)
        {
            board = CreateOpening();
            for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                var cell = new Vector2Int(x, y);
                if (old[cell].IsReward()) board[cell] = old[cell];
            }
            if (MatchFinder.Find(board).Count == 0 && MatchFinder.HasResourceMove(board)) break;
        }
        return board;
    }

    // Hasat ödülü olarak gelen renksiz satır/sütun taşı tahtadaki en bol kaynak rengini alır.
    public static Piece Colorize(BoardState board, Piece reward)
    {
        if (reward != Piece.RowBlast && reward != Piece.ColumnBlast) return reward;
        var color = Blast.MostCommonResource(board);
        return PieceKinds.Line(reward == Piece.RowBlast, color == Piece.Empty ? Piece.Water : color);
    }

    // Ödülü sütunun en üstteki renkli taşının yerine koy. Sütun ödülle doluysa önce aynı parselin
    // öbür sütunu, sonra en yakın sütun (eşitlikte sol). Renkli çizgi taşı hazır eşleşme kuracaksa
    // o hücre atlanır; hiç uygun hücre yoksa ilk boş yer kullanılır. Tahtada hiç yer yoksa false.
    public static bool PlaceReward(BoardState board, int column, Piece reward)
    {
        var order = new List<int> { column, column ^ 1 };
        for (int d = 1; d < Size; d++)
            foreach (var x in new[] { column - d, column + d })
                if (x >= 0 && x < Size && !order.Contains(x)) order.Add(x);

        Vector2Int? fallback = null;
        foreach (var x in order)
        for (int y = Size - 1; y >= 0; y--)
        {
            var cell = new Vector2Int(x, y);
            if (board[cell].IsReward()) continue;
            fallback ??= cell;
            var previous = board[cell];
            board[cell] = reward;
            if (!MatchFinder.MatchesAt(board, cell)) return true;
            board[cell] = previous;
        }
        if (fallback == null) return false;
        board[fallback.Value] = reward;
        return true;
    }

    private bool TryFillOpening(BoardState board)
    {
        // Sol ve alt komşular bu denemede zaten dolduruldu.
        for (int y = 0; y < Size; y++)
        for (int x = 0; x < Size; x++)
        {
            var cell = new Vector2Int(x, y);
            Piece row = x >= 2 ? PairBehind(board, cell, Vector2Int.left) : Piece.Empty;
            Piece column = y >= 2 ? PairBehind(board, cell, Vector2Int.down) : Piece.Empty;
            Piece piece = Draw(row, column);
            if (piece == Piece.Empty) return false;
            board[cell] = piece;
        }
        return true;
    }

    private static Piece PairBehind(BoardState board, Vector2Int cell, Vector2Int direction)
    {
        Piece nearest = board[cell + direction];
        return nearest == board[cell + direction * 2] ? nearest : Piece.Empty;
    }

    // Görsel katman her taşı hangi yükseklikten düşüreceğini bu listeden okur.
    // pending: hasattan gelen ödül taşları. Sütunda yeni taş iniyorsa ödül en üste konur ve listeden çıkar.
    public List<(Vector2Int from, Vector2Int to)> CollapseAndFill(BoardState board,
        List<(int column, Piece reward)> pending = null)
    {
        var falls = new List<(Vector2Int, Vector2Int)>();
        for (int x = 0; x < Size; x++)
        {
            int target = 0;
            for (int y = 0; y < Size; y++)
            {
                var from = new Vector2Int(x, y);
                if (board[from] == Piece.Empty) continue;
                var to = new Vector2Int(x, target++);
                if (from == to) continue;
                board[to] = board[from];
                board[from] = Piece.Empty;
                falls.Add((from, to));
            }

            // Yeni taşlar tahtanın üstünden, var olan taşların arkasından gelir.
            int spawn = Size;
            int firstNew = target;
            while (target < Size)
            {
                var to = new Vector2Int(x, target++);
                board[to] = Draw();
                falls.Add((new Vector2Int(x, spawn++), to));
            }

            // Ödüller yeni taşların en üstüne, yukarıdan aşağı yerleşir.
            for (int top = Size - 1; pending != null && top >= firstNew; top--)
            {
                int index = pending.FindIndex(p => p.column == x);
                if (index < 0) break;
                board[new Vector2Int(x, top)] = pending[index].reward;
                pending.RemoveAt(index);
            }
        }
        return falls;
    }

    public bool TryShuffle(BoardState board)
    {
        // Deneme sınırı, çözümü olmayan bir dizilimde sonsuz döngüyü önler.
        // Ödül taşları yerinde kalır; yalnız renkli taşlar karışır.
        var cells = new List<Vector2Int>();
        var candidate = new BoardState();
        for (int i = 0; i < Size * Size; i++)
        {
            var cell = new Vector2Int(i % Size, i / Size);
            candidate[cell] = board[cell];
            if (!board[cell].IsReward()) cells.Add(cell);
        }
        var pieces = cells.ConvertAll(cell => board[cell]);

        for (int attempt = 0; attempt < 256; attempt++)
        {
            for (int i = pieces.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (pieces[i], pieces[j]) = (pieces[j], pieces[i]);
            }

            for (int i = 0; i < cells.Count; i++)
                candidate[cells[i]] = pieces[i];

            if (MatchFinder.Find(candidate).Count != 0 || !MatchFinder.HasResourceMove(candidate)) continue;
            for (int i = 0; i < cells.Count; i++)
                board[cells[i]] = pieces[i];
            return true;
        }
        return false;
    }
}
