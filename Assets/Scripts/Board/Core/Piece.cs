using UnityEngine;

public enum Piece
{
    Empty,
    Water,
    Light,
    Fertilizer,
    Seed,
    // Hasat ödül taşları: renkleri yok, eşleşmez, takasla patlar.
    RowBlast,
    Bomb
}

public static class PieceKinds
{
    public static bool IsReward(this Piece kind) => kind == Piece.RowBlast || kind == Piece.Bomb;
}

// Düşüş başlamadan önce kırılan taşın konumunu sakla.
public readonly struct ClearedPiece
{
    public readonly Vector2Int Cell;
    public readonly Piece Kind;

    public ClearedPiece(Vector2Int cell, Piece kind)
    {
        Cell = cell;
        Kind = kind;
    }
}
