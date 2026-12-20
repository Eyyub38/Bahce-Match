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
    // Renksiz satır/sütun taşı yalnız varlık değeridir (hasat ödülü); tahtaya konurken renk alır.
    ColumnBlast,
    // Renkli çizgi taşları: kendi rengiyle eşleşir, eşleşince satırını/sütununu kırar; takasla patlamaz.
    RowWater,
    RowLight,
    RowFertilizer,
    RowSeed,
    ColumnWater,
    ColumnLight,
    ColumnFertilizer,
    ColumnSeed
}

public static class PieceKinds
{
    public static bool IsReward(this Piece kind) =>
        kind == Piece.RowBlast || kind == Piece.Bomb || kind == Piece.ColorBlast || kind == Piece.ColumnBlast || kind.IsLine();

    // Renkli çizgi taşı.
    public static bool IsLine(this Piece kind) => kind >= Piece.RowWater && kind <= Piece.ColumnSeed;
    public static bool IsRowLine(this Piece kind) => kind >= Piece.RowWater && kind <= Piece.RowSeed;
    public static bool IsColumnLine(this Piece kind) => kind >= Piece.ColumnWater && kind <= Piece.ColumnSeed;

    // Takasla patlayan ödül taşları: bomba, renk taşı ve renksiz çizgi taşı.
    public static bool FiresOnSwap(this Piece kind) => kind.IsReward() && !kind.IsLine();

    // Eşleşmede sayılan renk: kaynak ve çöp kendisi, renkli çizgi taşı kendi rengi, öbürleri Empty (eşleşmez).
    public static Piece MatchColor(this Piece kind)
    {
        if (kind >= Piece.Water && kind <= Piece.Seed || kind == Piece.Trash) return kind;
        if (kind.IsRowLine()) return Piece.Water + (kind - Piece.RowWater);
        if (kind.IsColumnLine()) return Piece.Water + (kind - Piece.ColumnWater);
        return Piece.Empty;
    }

    // row: satır taşı, değilse sütun taşı. color: su, ışık, gübre veya tohum.
    public static Piece Line(bool row, Piece color) =>
        (row ? Piece.RowWater : Piece.ColumnWater) + (color - Piece.Water);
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
