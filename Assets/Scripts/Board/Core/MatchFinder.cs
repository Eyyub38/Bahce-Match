using System.Collections.Generic;
using UnityEngine;

public static class MatchFinder
{
    // Her taşı yatay ve dikey dizinin merkezi olarak ayrı ayrı kontrol et.
    private static bool InLine(BoardState board, Vector2Int cell, Vector2Int direction)
    {
        Piece kind = board[cell].MatchColor();
        if (kind == Piece.Empty) return false;

        int count = 1;
        for (var p = cell + direction; BoardState.Contains(p) && board[p].MatchColor() == kind; p += direction)
            count++;
        for (var p = cell - direction; BoardState.Contains(p) && board[p].MatchColor() == kind; p -= direction)
            count++;
        return count >= 3;
    }

    private static bool IsMatched(BoardState board, Vector2Int cell)
    {
        return InLine(board, cell, Vector2Int.right) || InLine(board, cell, Vector2Int.up);
    }

    public static bool MatchesAt(BoardState board, Vector2Int cell) => IsMatched(board, cell);

    public static List<ClearedPiece> Find(BoardState board)
    {
        var result = new List<ClearedPiece>();
        for (int y = 0; y < BoardState.Size; y++)
        for (int x = 0; x < BoardState.Size; x++)
        {
            var cell = new Vector2Int(x, y);
            // T ve L kesişimlerinde de hücreyi sadece bir kez ekle.
            if (IsMatched(board, cell))
                result.Add(new ClearedPiece(cell, board[cell]));
        }
        return result;
    }

    // GDD 19: düz 4'lü çizgi taşı (yatayda satır, dikeyde sütun), düz 5'li ve uzunu renk taşı bırakır.
    // Çöp ve T/L şekilleri bırakmaz. Yer: tercih edilen hücre (takasta oynatılan) dizideyse o, yoksa
    // dizinin en alt/en sol boş kalmış hücresi. Renk taşı önce seçer; iki özel taş aynı hücreye düşmez.
    public static List<(Vector2Int cell, Piece kind)> FindSpecials(BoardState board, IReadOnlyCollection<Vector2Int> preferred)
    {
        var runs = new List<(List<Vector2Int> cells, Piece special)>();
        foreach (var direction in new[] { Vector2Int.right, Vector2Int.up })
        for (int y = 0; y < BoardState.Size; y++)
        for (int x = 0; x < BoardState.Size; x++)
        {
            var start = new Vector2Int(x, y);
            var kind = board[start].MatchColor();
            if (kind < Piece.Water || kind > Piece.Seed) continue;
            // Yalnız dizinin ilk hücresinden say.
            var before = start - direction;
            if (BoardState.Contains(before) && board[before].MatchColor() == kind) continue;
            var cells = new List<Vector2Int>();
            for (var p = start; BoardState.Contains(p) && board[p].MatchColor() == kind; p += direction) cells.Add(p);
            if (cells.Count < 4) continue;
            var special = cells.Count >= 5 ? Piece.ColorBlast : PieceKinds.Line(direction == Vector2Int.right, kind);
            runs.Add((cells, special));
        }

        // Renk taşı önce yer seçer.
        runs.Sort((a, b) => (b.special == Piece.ColorBlast).CompareTo(a.special == Piece.ColorBlast));
        var result = new List<(Vector2Int, Piece)>();
        var taken = new HashSet<Vector2Int>();
        foreach (var (cells, special) in runs)
        {
            Vector2Int? spot = null;
            if (preferred != null)
                foreach (var cell in preferred)
                    if (cells.Contains(cell) && !taken.Contains(cell)) { spot = cell; break; }
            if (spot == null)
                foreach (var cell in cells)
                    if (!taken.Contains(cell)) { spot = cell; break; }
            if (spot == null) continue;
            taken.Add(spot.Value);
            result.Add((spot.Value, special));
        }
        return result;
    }

    public static bool WouldMatch(BoardState board, Vector2Int a, Vector2Int b)
    {
        if (!board.CanSwap(a, b)) return false;
        // Bomba ve renk taşı her komşusuyla takas edilip patlatılabilir; çizgi taşı yalnız eşleşerek.
        if (board[a].FiresOnSwap() || board[b].FiresOnSwap()) return true;
        if (board[a].MatchColor() == board[b].MatchColor()) return false;

        board.Swap(a, b);
        bool matches = IsMatched(board, a) || IsMatched(board, b);
        board.Swap(a, b);
        return matches;
    }

    public static bool HasMove(BoardState board) => TryFindMove(board, out _, out _);

    // Kaynak getiren (yalnız çöp eşleştirmeyen) bir hamle var mı? Yoksa tahta karıştırılır.
    public static bool HasResourceMove(BoardState board)
    {
        for (int y = 0; y < BoardState.Size; y++)
        for (int x = 0; x < BoardState.Size; x++)
        {
            var a = new Vector2Int(x, y);
            foreach (var step in new[] { Vector2Int.right, Vector2Int.up })
                if (WouldMatch(board, a, a + step) && !OnlyTrash(board, a, a + step)) return true;
        }
        return false;
    }

    // Kaynak getiren hamle varsa onu döndür; yalnız çöp eşleştiren hamle son çaredir.
    public static bool TryFindMove(BoardState board, out Vector2Int a, out Vector2Int b)
    {
        bool fallback = false;
        Vector2Int fallbackA = default, fallbackB = default;
        for (int y = 0; y < BoardState.Size; y++)
        for (int x = 0; x < BoardState.Size; x++)
        {
            a = new Vector2Int(x, y);
            foreach (var step in new[] { Vector2Int.right, Vector2Int.up })
            {
                b = a + step;
                if (!WouldMatch(board, a, b)) continue;
                if (!OnlyTrash(board, a, b)) return true;
                if (fallback) continue;
                fallback = true;
                fallbackA = a;
                fallbackB = b;
            }
        }
        a = fallbackA;
        b = fallbackB;
        return fallback;
    }

    private static bool OnlyTrash(BoardState board, Vector2Int a, Vector2Int b)
    {
        if (board[a].FiresOnSwap() || board[b].FiresOnSwap()) return false;
        board.Swap(a, b);
        bool useful = (IsMatched(board, a) && board[a].MatchColor() != Piece.Trash) ||
                      (IsMatched(board, b) && board[b].MatchColor() != Piece.Trash);
        board.Swap(a, b);
        return !useful;
    }

    // Durgun tahtada takastan sonra kırılacak taşların bugünkü hücrelerini bul.
    public static List<Vector2Int> HintMembers(BoardState board, Vector2Int a, Vector2Int b)
    {
        var members = new List<Vector2Int>();
        if (!WouldMatch(board, a, b)) return members;
        if (board[a].FiresOnSwap() || board[b].FiresOnSwap())
        {
            members.Add(a);
            members.Add(b);
            return members;
        }

        board.Swap(a, b);
        try
        {
            foreach (var hit in Find(board))
            {
                // Hedefte eşleşen taş şu anda takasın karşı ucunda.
                var cell = hit.Cell;
                members.Add(cell == a ? b : cell == b ? a : cell);
            }
        }
        finally
        {
            board.Swap(a, b);
        }
        return members;
    }
}
