using System.Collections.Generic;
using UnityEngine;

// Hasat ödül taşlarının patlama alanı. Alandaki her ödül taşı da patlar.
public static class Blast
{
    // Zincirle patlayan tetikleyicilerin hedefi yok: renk taşı en bol kaynak rengini siler.
    public static List<ClearedPiece> Resolve(BoardState board, IEnumerable<Vector2Int> triggers)
    {
        var withTargets = new List<(Vector2Int, Piece)>();
        foreach (var cell in triggers) withTargets.Add((cell, Piece.Empty));
        return Resolve(board, withTargets);
    }

    // target: takas edilen komşunun türü. Yalnızca renk taşı kullanır.
    public static List<ClearedPiece> Resolve(BoardState board, IEnumerable<(Vector2Int cell, Piece target)> triggers)
    {
        var hit = new HashSet<Vector2Int>();
        var fired = new HashSet<Vector2Int>();
        var none = new HashSet<Vector2Int>();
        var queue = new Queue<(Vector2Int cell, Piece target, bool chained)>();
        foreach (var (cell, target) in triggers) queue.Enqueue((cell, target, false));
        while (queue.Count > 0)
        {
            var (center, target, chained) = queue.Dequeue();
            if (!board[center].IsReward() || !fired.Add(center)) continue;
            hit.Add(center);
            // Zincirle tetiklenen renk taşı, patlamanın zaten kırdığı hücreleri saymaz.
            foreach (var cell in new List<Vector2Int>(Area(board, center, target, chained ? hit : none)))
            {
                hit.Add(cell);
                if (board[cell].IsReward() && !fired.Contains(cell)) queue.Enqueue((cell, Piece.Empty, true));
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

    // skip: en bol rengi sayarken atlanacak hücreler.
    private static IEnumerable<Vector2Int> Area(BoardState board, Vector2Int center, Piece target, HashSet<Vector2Int> skip)
    {
        var kind = board[center];
        if (kind == Piece.ColorBlast)
        {
            // Kaynak rengi veya çöp değilse (ödül, boş) en bol kaynak rengi.
            if (target != Piece.Trash && (target < Piece.Water || target > Piece.Seed)) target = MostCommonResource(board, skip);
            if (target == Piece.Empty) yield break;
            for (int y = 0; y < BoardState.Size; y++)
            for (int x = 0; x < BoardState.Size; x++)
                if (board[new Vector2Int(x, y)] == target) yield return new Vector2Int(x, y);
            yield break;
        }

        if (kind == Piece.ColumnBlast)
        {
            for (int y = 0; y < BoardState.Size; y++)
                yield return new Vector2Int(center.x, y);
            yield break;
        }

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

    // Eşitlikte sırada önce gelen (su, ışık, gübre, tohum). Kaynak yoksa Empty.
    private static Piece MostCommonResource(BoardState board, HashSet<Vector2Int> skip)
    {
        var counts = new int[(int)Piece.Seed + 1];
        for (int y = 0; y < BoardState.Size; y++)
        for (int x = 0; x < BoardState.Size; x++)
        {
            var cell = new Vector2Int(x, y);
            if (skip.Contains(cell)) continue;
            var kind = board[cell];
            if (kind >= Piece.Water && kind <= Piece.Seed) counts[(int)kind]++;
        }
        var best = Piece.Empty;
        for (var kind = Piece.Water; kind <= Piece.Seed; kind++)
            if (counts[(int)kind] > (best == Piece.Empty ? 0 : counts[(int)best])) best = kind;
        return best;
    }
}
