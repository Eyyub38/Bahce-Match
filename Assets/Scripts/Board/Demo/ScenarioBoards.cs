using UnityEngine;

// Test paneli için hazır tahtalar. Dolgu yalnızca ışık, gübre ve tohumdan oluşur ve
// (x + y) % 3 düzeniyle hiçbir yerde üçlü kurmaz. Su taşları yalnızca senaryonun hamlesinde eşleşir.
public static class ScenarioBoards
{
    public static readonly string[] Names =
    {
        "Öğretici açılış (2 dalga)",
        "Dikey 3 su (P2)",
        "Yatay 3 su (P1 + P2)",
        "T kesişimi 5 su (P2 + P3)",
        "Dikey 4 su (P4)",
        "Su satır taşı eşleşmesi + bomba zinciri",
        "Dikey 3 çöp (P2)",
        "Renk taşı (ışık)",
        "Yatay 4 su → satır taşı",
        "Yatay 5 su → renk taşı"
    };

    private static readonly Vector2Int[][] Water =
    {
        null,
        new[] { C(2, 0), C(2, 1), C(3, 2) },
        new[] { C(1, 1), C(3, 1), C(2, 2) },
        new[] { C(2, 3), C(4, 3), C(3, 2), C(3, 4), C(3, 5) },
        new[] { C(6, 0), C(6, 1), C(6, 3), C(7, 2) },
        new[] { C(1, 3), C(2, 3) },
        new[] { C(2, 0), C(2, 1), C(3, 2) },
        new Vector2Int[0],
        new[] { C(1, 1), C(2, 1), C(4, 1), C(3, 2) },
        new[] { C(1, 5), C(2, 5), C(4, 5), C(5, 5), C(3, 6) }
    };

    // Senaryodaki hasat ödül taşları.
    private static readonly (Vector2Int cell, Piece kind)[][] Rewards =
    {
        null, null, null, null, null,
        new[] { (C(3, 4), Piece.RowWater), (C(6, 3), Piece.Bomb) },
        null,
        new[] { (C(3, 4), Piece.ColorBlast) },
        null,
        null
    };

    private static readonly (Vector2Int from, Vector2Int to)[] Moves =
    {
        (C(2, 0), C(2, 1)),
        (C(3, 2), C(2, 2)),
        (C(2, 2), C(2, 1)),
        (C(3, 2), C(3, 3)),
        (C(7, 2), C(6, 2)),
        (C(3, 4), C(3, 3)),
        (C(3, 2), C(2, 2)),
        (C(3, 4), C(3, 3)),
        (C(3, 2), C(3, 1)),
        (C(3, 6), C(3, 5))
    };

    // Senaryonun hamlesinde eşleşen taş türü.
    public static Piece MatchKind(int index) => index == 6 ? Piece.Trash : Piece.Water;

    private static readonly Piece[] Filler = { Piece.Light, Piece.Fertilizer, Piece.Seed };

    private static Vector2Int C(int x, int y) => new Vector2Int(x, y);

    public static (Vector2Int from, Vector2Int to) Move(int index) => Moves[index];

    public static BoardState Create(int index)
    {
        if (Water[index] == null) return OpeningBoard.Create();

        var board = new BoardState();
        for (int y = 0; y < BoardState.Size; y++)
        for (int x = 0; x < BoardState.Size; x++)
            board[C(x, y)] = Filler[(x + y) % Filler.Length];
        foreach (var cell in Water[index])
            board[cell] = MatchKind(index);
        if (Rewards[index] != null)
            foreach (var (cell, kind) in Rewards[index])
                board[cell] = kind;
        return board;
    }
}
