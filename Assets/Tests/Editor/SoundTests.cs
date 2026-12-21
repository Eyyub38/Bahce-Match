using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SoundTests
{
    private static ClearedPiece P(Piece kind, bool blasted = false) => new ClearedPiece(Vector2Int.zero, kind, blasted);

    [Test]
    public void WaveMomentsNameWhatHappened()
    {
        CollectionAssert.AreEquivalent(new[] { GameMoment.Match }, SoundMoments.FromWave(new[] { P(Piece.Water), P(Piece.Water), P(Piece.Water) }));
        CollectionAssert.AreEquivalent(new[] { GameMoment.Match, GameMoment.TrashMatch },
            SoundMoments.FromWave(new[] { P(Piece.Seed), P(Piece.Trash) }));
        // Patlamayla kırılan taşlar eşleşme sesi çalmaz; patlayan ödül/özel taş patlama sesi çalar.
        CollectionAssert.AreEquivalent(new[] { GameMoment.Blast },
            SoundMoments.FromWave(new[] { P(Piece.Bomb, true), P(Piece.Light, true), P(Piece.Trash, true) }));
        CollectionAssert.AreEquivalent(new[] { GameMoment.Match, GameMoment.Blast },
            SoundMoments.FromWave(new[] { P(Piece.Seed), P(Piece.RowSeed, true) }));
    }

    [Test]
    public void PlotChangesMapToMoments()
    {
        Assert.AreEqual(GameMoment.Plant, SoundMoments.FromChange(PlotChange.Planted));
        Assert.AreEqual(GameMoment.Grow, SoundMoments.FromChange(PlotChange.Grew));
        Assert.AreEqual(GameMoment.Harvest, SoundMoments.FromChange(PlotChange.Harvested));
        Assert.IsNull(SoundMoments.FromChange(PlotChange.None));
    }

    [Test]
    public void GateBlocksRepeatsWithinGap()
    {
        var gate = new SoundGate(0.1f);
        Assert.IsTrue(gate.Allow(GameMoment.Match, 1f));
        Assert.IsFalse(gate.Allow(GameMoment.Match, 1.05f));
        Assert.IsTrue(gate.Allow(GameMoment.Harvest, 1.05f));
        Assert.IsTrue(gate.Allow(GameMoment.Match, 1.11f));
    }

    [Test]
    public void MusicLayersFollowPlantsInTheGarden()
    {
        var lettuce = ScriptableObject.CreateInstance<PlantDefinition>();
        var tomato = ScriptableObject.CreateInstance<PlantDefinition>();
        var present = new HashSet<PlantDefinition> { tomato };
        Assert.AreEqual(1f, MusicMix.Target(tomato, present));
        Assert.AreEqual(0f, MusicMix.Target(lettuce, present));
        // Geçiş: fade saniyede 0'dan 1'e.
        Assert.AreEqual(0.5f, MusicMix.Step(0f, 1f, 0.25f, 0.5f), 1e-5f);
        Assert.AreEqual(1f, MusicMix.Step(0.9f, 1f, 0.25f, 0.5f), 1e-5f);
        Assert.AreEqual(0f, MusicMix.Step(0.2f, 0f, 1f, 0.5f), 1e-5f);
        Object.DestroyImmediate(lettuce);
        Object.DestroyImmediate(tomato);
    }
}
