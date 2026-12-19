using UnityEngine;

public enum Piece
{
    Empty,
    Water,
    Light,
    Fertilizer,
    Seed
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
