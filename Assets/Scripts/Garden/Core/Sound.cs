using System.Collections.Generic;
using UnityEngine;

// Sesin bağlandığı oyun anları. GardenController bunları duyurur; oyun kuralları sese bakmaz.
public enum GameMoment
{
    Match,
    TrashMatch,
    Blast,
    Plant,
    Grow,
    Harvest,
    Wither,
    WeedWarning,
    ToolReady,
    ToolUse,
    Win,
    Lose,
    Tap
}

public static class SoundMoments
{
    // Bir dalgada ne oldu: eşleşen kaynak, eşleşen çöp, patlayan ödül/özel taş. Patlamayla kırılan taş eşleşme sayılmaz.
    public static List<GameMoment> FromWave(IReadOnlyList<ClearedPiece> pieces)
    {
        bool match = false, trash = false, blast = false;
        foreach (var piece in pieces)
        {
            if (piece.Kind.IsReward()) blast = true;
            else if (piece.Blasted) continue;
            else if (piece.Kind == Piece.Trash) trash = true;
            else if (piece.Kind.MatchColor() >= Piece.Water) match = true;
        }
        var moments = new List<GameMoment>();
        if (match) moments.Add(GameMoment.Match);
        if (trash) moments.Add(GameMoment.TrashMatch);
        if (blast) moments.Add(GameMoment.Blast);
        return moments;
    }

    public static GameMoment? FromChange(PlotChange change) => change switch
    {
        PlotChange.Planted or PlotChange.AwaitingChoice => GameMoment.Plant,
        PlotChange.Grew => GameMoment.Grow,
        PlotChange.Harvested => GameMoment.Harvest,
        _ => null
    };
}

// Aynı an kısa aralıkla tekrar ederse (kaskad) yalnız ilki çalar.
public sealed class SoundGate
{
    private readonly float gap;
    private readonly Dictionary<GameMoment, float> last = new Dictionary<GameMoment, float>();

    public SoundGate(float gap) => this.gap = gap;

    public bool Allow(GameMoment moment, float time)
    {
        if (last.TryGetValue(moment, out var previous) && time - previous < gap) return false;
        last[moment] = time;
        return true;
    }
}

// Müzik katmanları: bahçede o bitki varken açık, yokken kapalı; geçiş yumuşak.
public static class MusicMix
{
    public static float Target(PlantDefinition plant, ICollection<PlantDefinition> present) => present.Contains(plant) ? 1f : 0f;

    // fade: 0'dan 1'e geçiş süresi (saniye).
    public static float Step(float current, float target, float deltaTime, float fade) =>
        Mathf.MoveTowards(current, target, fade <= 0 ? 1f : deltaTime / fade);
}
