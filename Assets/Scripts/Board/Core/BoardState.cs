using UnityEngine;

public sealed class BoardState
{
    public const int Size = 8;

    // (0, 0) sol alt köşe. Birinci indeks sütun, ikincisi satır.
    private readonly Piece[,] cells = new Piece[Size, Size];

    public Piece this[Vector2Int cell]
    {
        get => cells[cell.x, cell.y];
        set => cells[cell.x, cell.y] = value;
    }

    public static bool Contains(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < Size && cell.y >= 0 && cell.y < Size;
    }

    public bool CanSwap(Vector2Int a, Vector2Int b)
    {
        return Contains(a) && Contains(b) &&
               Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y) == 1 &&
               this[a] != Piece.Empty && this[b] != Piece.Empty;
    }

    public void Swap(Vector2Int a, Vector2Int b)
    {
        (this[a], this[b]) = (this[b], this[a]);
    }
}
