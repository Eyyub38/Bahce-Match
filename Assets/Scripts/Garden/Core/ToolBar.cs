using System.Collections.Generic;

public enum ToolKind
{
    Shovel,
    Hose
}

// Bir aletin barı. Tahtada kırılan taş sayısıyla dolar; dolu barın fazlası boşa gider.
public sealed class ToolBar
{
    public ToolKind Kind { get; }
    public int Capacity { get; }
    public int Fill { get; private set; }
    public bool Ready => Fill >= Capacity;

    public ToolBar(ToolKind kind, int capacity)
    {
        Kind = kind;
        Capacity = capacity;
    }

    // Kürek gübreyle, hortum suyla dolar. Çöp ve ödül taşları hiçbir barı doldurmaz.
    public static Piece FilledBy(ToolKind kind) => kind == ToolKind.Shovel ? Piece.Fertilizer : Piece.Water;

    public void Add(IReadOnlyList<ClearedPiece> pieces)
    {
        var kind = FilledBy(Kind);
        foreach (var piece in pieces)
            if (piece.Kind == kind && Fill < Capacity) Fill++;
    }

    public void Reset() => Fill = 0;

    // Test paneli.
    public void FillUp() => Fill = Capacity;
}
