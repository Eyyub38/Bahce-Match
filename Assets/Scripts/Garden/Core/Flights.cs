using System.Collections.Generic;
using UnityEngine;

// Bir dalgada parsele giden taşlar: Garden.ApplyWave ile aynı kural (kaynaklar ve renkli çizgiler
// kendi renginde; çöp yalnız patlamayla kırılmadıysa ve yutulmadıysa).
public static class Flights
{
    public static List<(Vector2Int cell, int plot, Piece color)> Route(IReadOnlyList<ClearedPiece> pieces, bool absorbTrash) =>
        Route(pieces, absorbTrash, null, 1);

    // wanted [parsel, tür]: parselin gerçekten kullandığı miktar (tür 0: çöpün sildiği ikon sayısı).
    // Parselin işine yaramayan taş uçmaz, kırıldığı yerde yok olur. Her taş multiplier birim götürür.
    public static List<(Vector2Int cell, int plot, Piece color)> Route(IReadOnlyList<ClearedPiece> pieces, bool absorbTrash, int[,] wanted, int multiplier)
    {
        var left = wanted == null ? null : (int[,])wanted.Clone();
        var route = new List<(Vector2Int, int, Piece)>();
        foreach (var piece in pieces)
        {
            Piece color;
            if (piece.Kind == Piece.Trash)
            {
                if (piece.Blasted || absorbTrash) continue;
                color = Piece.Trash;
            }
            else
            {
                color = piece.Kind.MatchColor();
                if (color < Piece.Water) continue;
            }
            int plot = Garden.PlotOf(piece.Cell);
            if (left != null)
            {
                int kind = color == Piece.Trash ? 0 : (int)color;
                if (left[plot, kind] <= 0) continue;
                left[plot, kind] -= Mathf.Max(1, multiplier);
            }
            route.Add((piece.Cell, plot, color));
        }
        return route;
    }
}

// Parsele uçuş varken yazısı bekler; son damla inince güncellenir.
public sealed class PlotLag
{
    private readonly int[] pending;

    public PlotLag(int plots) => pending = new int[plots];

    public void Launch(int plot) => pending[plot]++;

    public bool Holding(int plot) => pending[plot] > 0;

    // Bu iniş parselin son uçuşuysa true.
    public bool Land(int plot)
    {
        if (pending[plot] == 0) return false;
        return --pending[plot] == 0;
    }

    public void Clear() => System.Array.Clear(pending, 0, pending.Length);
}
