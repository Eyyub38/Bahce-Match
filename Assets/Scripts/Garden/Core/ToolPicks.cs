using System.Collections.Generic;

// Bölüm başındaki alet seçimi: en çok iki alet; üçüncü seçim en eskisinin yerini alır.
public sealed class ToolPicks
{
    public const int Count = 2;
    private readonly List<ToolKind> picked = new List<ToolKind>();

    public ToolPicks(IReadOnlyList<ToolKind> initial)
    {
        if (initial == null) return;
        foreach (var kind in initial)
            if (!Contains(kind)) Toggle(kind);
    }

    public IReadOnlyList<ToolKind> Picked => picked;
    public bool Ready => picked.Count == Count;
    public bool Contains(ToolKind kind) => picked.Contains(kind);

    public void Toggle(ToolKind kind)
    {
        if (picked.Remove(kind)) return;
        picked.Add(kind);
        if (picked.Count > Count) picked.RemoveAt(0);
    }
}
