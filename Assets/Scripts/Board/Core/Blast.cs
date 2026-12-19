using System.Collections.Generic;
using UnityEngine;

// Hasat ödül taşlarının patlama alanı. Alandaki her ödül taşı da patlar.
public static class Blast
{
    public static List<ClearedPiece> Resolve(BoardState board, IEnumerable<Vector2Int> triggers)
    {
        var hit = new HashSet<Vector2Int>();
        var fired = new HashSet<Vector2Int>();
        var queue = new Queue<Vector2Int>(triggers);
        while (queue.Count > 0)
        {
            var center = queue.Dequeue();
            if (!board[center].IsReward() || !fired.Add(center)) continue;
            hit.Add(center);
            foreach (var cell in Area(board[center], center))
            {
                hit.Add(cell);
                if (board[cell].IsReward() && !fired.Contains(cell)) queue.Enqueue(cell);
            }
        }

        var result = new List<ClearedPiece>();
        for (int y = 0; y < BoardState.Size; y++)
        for (int x = 0; x < BoardState.Size; x++)
        {
            var cell = new Vector2Int(x, y);
            if (hit.Contains(cell) && board[cell] != Piece.Empty)
                result.Add(new ClearedPiece(cell, board[cell], true));
        }
        return result;
    }

    // Aynı dalgadaki eşleşmeleri ve patlamayı birleştir. Bir hücre ikisinde de varsa patlama kazanır:
    // bombanın kırdığı çöp, eşleşmiş olsa da parsele gitmez.
    public static List<ClearedPiece> Merge(List<ClearedPiece> matches, List<ClearedPiece> blast)
    {
        var result = new List<ClearedPiece>(blast);
        foreach (var piece in matches)
            if (!blast.Exists(b => b.Cell == piece.Cell)) result.Add(piece);
        return result;
    }

    private static IEnumerable<Vector2Int> Area(Piece kind, Vector2Int center)
    {
        if (kind == Piece.RowBlast)
        {
            for (int x = 0; x < BoardState.Size; x++)
                yield return new Vector2Int(x, center.y);
            yield break;
        }

        // Bomba: merkezli 3×3, tahtanın dışı kırpılır.
        for (int dy = -1; dy <= 1; dy++)
        for (int dx = -1; dx <= 1; dx++)
        {
            var cell = center + new Vector2Int(dx, dy);
            if (BoardState.Contains(cell)) yield return cell;
        }
    }
}
