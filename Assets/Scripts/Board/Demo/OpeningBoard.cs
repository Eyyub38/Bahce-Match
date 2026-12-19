using UnityEngine;

public static class OpeningBoard
{
    public const int Seed = 42;

    // Satırlar ekrandaki sırayla. W su, L ışık, F gübre, S tohum.
    public static BoardState Create()
    {
        string[] rows =
        {
            "FWFFLSWL",
            "SFWLWSWS",
            "FWWSWFSL",
            "LFFLFLWF",
            "WLFWSFFS",
            "SLSFWLFW",
            "SWFWSWWF",
            "WLWSLFLS"
        };

        var board = new BoardState();
        for (int y = 0; y < BoardState.Size; y++)
        for (int x = 0; x < BoardState.Size; x++)
        {
            board[new Vector2Int(x, y)] = rows[BoardState.Size - 1 - y][x] switch
            {
                'W' => Piece.Water,
                'L' => Piece.Light,
                'F' => Piece.Fertilizer,
                'S' => Piece.Seed,
                _ => throw new System.FormatException("Bilinmeyen taş türü.")
            };
        }
        return board;
    }
}
