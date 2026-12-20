using System.Collections.Generic;

// Varlıklar sayıyla saklar: yeni aletler sona eklenir.
public enum ToolKind
{
    Shovel,
    Hose,
    Seeds,
    Solar,
    Recycler,
    Shears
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

    // GDD: kürek gübre, hortum su, ata tohumu tohum, güneş ışık, makas su veya tohum,
    // geri dönüşüm çöp dışında her renkle dolar. Çöp ve ödül taşları hiçbir barı doldurmaz.
    public static bool Fills(ToolKind tool, Piece piece) => tool switch
    {
        ToolKind.Shovel => piece == Piece.Fertilizer,
        ToolKind.Hose => piece == Piece.Water,
        ToolKind.Seeds => piece == Piece.Seed,
        ToolKind.Solar => piece == Piece.Light,
        ToolKind.Shears => piece == Piece.Water || piece == Piece.Seed,
        ToolKind.Recycler => piece >= Piece.Water && piece <= Piece.Seed,
        _ => false
    };

    public void Add(IReadOnlyList<ClearedPiece> pieces)
    {
        foreach (var piece in pieces)
            if (Fills(Kind, piece.Kind.MatchColor()) && Fill < Capacity) Fill++;
    }

    public void Reset() => Fill = 0;

    // Test paneli.
    public void FillUp() => Fill = Capacity;
}
