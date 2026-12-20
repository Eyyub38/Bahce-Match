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
    Bomb,
    // Eşleşince parseldeki son dolan ikonları siler. Kaynak göndermez.
    Trash,
    // Hasat ödülü ve 5'li eşleşme: takas edilen komşunun rengindeki bütün taşları siler.
    ColorBlast,
    // Dikey 4'lü eşleşmenin bıraktığı çizgi taşı: bulunduğu sütunu kırar.
    ColumnBlast
}

public static class PieceKinds
{
    public static bool IsReward(this Piece kind) => kind == Piece.RowBlast || kind == Piece.Bomb || kind == Piece.ColorBlast || kind == Piece.ColumnBlast;
}

// Düşüş başlamadan önce kırılan taşın konumunu sakla.
public readonly struct ClearedPiece
{
    public readonly Vector2Int Cell;
    public readonly Piece Kind;
    // Ödül taşı patlaması veya kürekle kırıldı. Böyle kırılan çöp parsele gitmez.
    public readonly bool Blasted;

    public ClearedPiece(Vector2Int cell, Piece kind, bool blasted = false)
    {
        Cell = cell;
        Kind = kind;
        Blasted = blasted;
    }
}
