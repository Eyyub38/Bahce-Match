using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class BoardResolver
{
    private const int Size = BoardState.Size;
    private readonly System.Random random;
    private readonly int[] weights;
    public bool UsingFallbackWeights { get; }

    public BoardResolver(int seed, int water = 1, int light = 1, int fertilizer = 1, int seeds = 1)
    {
        random = new System.Random(seed);
        // Dizinin indeksleri Piece ile aynı sırada. Boş hücre çekilemez.
        weights = new[] { 0, water, light, fertilizer, seeds };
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
            if (TryFillOpening(board) && MatchFinder.HasMove(board))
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
    public List<(Vector2Int from, Vector2Int to)> CollapseAndFill(BoardState board)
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
            while (target < Size)
            {
                var to = new Vector2Int(x, target++);
                board[to] = Draw();
                falls.Add((new Vector2Int(x, spawn++), to));
            }
        }
        return falls;
    }

    public bool TryShuffle(BoardState board)
    {
        // Deneme sınırı, çözümü olmayan bir dizilimde sonsuz döngüyü önler.
        var pieces = new Piece[Size * Size];
        for (int i = 0; i < pieces.Length; i++)
            pieces[i] = board[new Vector2Int(i % Size, i / Size)];

        var candidate = new BoardState();
        for (int attempt = 0; attempt < 256; attempt++)
        {
            for (int i = pieces.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (pieces[i], pieces[j]) = (pieces[j], pieces[i]);
            }

            for (int i = 0; i < pieces.Length; i++)
                candidate[new Vector2Int(i % Size, i / Size)] = pieces[i];

            if (MatchFinder.Find(candidate).Count != 0 || !MatchFinder.HasMove(candidate)) continue;
            for (int i = 0; i < pieces.Length; i++)
                board[new Vector2Int(i % Size, i / Size)] = pieces[i];
            return true;
        }
        return false;
    }
}
