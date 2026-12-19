using System.Collections.Generic;
using UnityEngine;

public static class MatchFinder
{
    // Her taşı yatay ve dikey dizinin merkezi olarak ayrı ayrı kontrol et.
    private static bool InLine(BoardState board, Vector2Int cell, Vector2Int direction)
    {
        Piece kind = board[cell];
        if (kind == Piece.Empty || kind.IsReward()) return false;

        int count = 1;
        for (var p = cell + direction; BoardState.Contains(p) && board[p] == kind; p += direction)
            count++;
        for (var p = cell - direction; BoardState.Contains(p) && board[p] == kind; p -= direction)
            count++;
        return count >= 3;
    }

    private static bool IsMatched(BoardState board, Vector2Int cell)
    {
        return InLine(board, cell, Vector2Int.right) || InLine(board, cell, Vector2Int.up);
    }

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

    public static bool WouldMatch(BoardState board, Vector2Int a, Vector2Int b)
    {
        if (!board.CanSwap(a, b)) return false;
        // Ödül taşı her komşusuyla takas edilip patlatılabilir.
        if (board[a].IsReward() || board[b].IsReward()) return true;
        if (board[a] == board[b]) return false;

        board.Swap(a, b);
        bool matches = IsMatched(board, a) || IsMatched(board, b);
        board.Swap(a, b);
        return matches;
    }

    public static bool HasMove(BoardState board) => TryFindMove(board, out _, out _);

    public static bool TryFindMove(BoardState board, out Vector2Int a, out Vector2Int b)
    {
        for (int y = 0; y < BoardState.Size; y++)
        for (int x = 0; x < BoardState.Size; x++)
        {
            a = new Vector2Int(x, y);
            b = a + Vector2Int.right;
            if (WouldMatch(board, a, b)) return true;
            b = a + Vector2Int.up;
            if (WouldMatch(board, a, b)) return true;
        }
        a = b = default;
        return false;
    }

    // Durgun tahtada takastan sonra kırılacak taşların bugünkü hücrelerini bul.
    public static List<Vector2Int> HintMembers(BoardState board, Vector2Int a, Vector2Int b)
    {
        var members = new List<Vector2Int>();
        if (!WouldMatch(board, a, b)) return members;
        if (board[a].IsReward() || board[b].IsReward())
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
