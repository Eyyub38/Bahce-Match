using NUnit.Framework;
using UnityEngine;

public class ToolEffectTests
{
    private PlantDefinition tomato;

    [SetUp]
    public void Create()
    {
        tomato = ScriptableObject.CreateInstance<PlantDefinition>();
        tomato.stages = new[]
        {
            new PlantStage { name = "Filiz", needs = new[]
            {
                new ResourceNeed { kind = Piece.Water, amount = 4 },
                new ResourceNeed { kind = Piece.Light, amount = 4 }
            } }
        };
    }

    [TearDown]
    public void Destroy() => Object.DestroyImmediate(tomato);

    private static ClearedPiece P(int x, Piece kind, bool blasted = false) => new ClearedPiece(new Vector2Int(x, 0), kind, blasted);

    [Test]
    public void NewToolsFillWithTheirColors()
    {
        var wave = new[] { P(0, Piece.Water), P(0, Piece.Light), P(0, Piece.Fertilizer), P(0, Piece.Seed), P(0, Piece.Trash), P(0, Piece.Bomb) };
        int Fill(ToolKind kind)
        {
            var bar = new ToolBar(kind, 20);
            bar.Add(wave);
            return bar.Fill;
        }
        Assert.AreEqual(1, Fill(ToolKind.Shovel));
        Assert.AreEqual(1, Fill(ToolKind.Hose));
        Assert.AreEqual(1, Fill(ToolKind.Seeds));
        Assert.AreEqual(1, Fill(ToolKind.Solar));
        Assert.AreEqual(4, Fill(ToolKind.Recycler));
        Assert.AreEqual(2, Fill(ToolKind.Shears));
        Assert.AreEqual(0, (int)ToolKind.Shovel);
        Assert.AreEqual(1, (int)ToolKind.Hose);
    }

    [Test]
    public void SolarDoublesResourcesAndTrash()
    {
        var garden = new Garden(3, null);
        garden[0].Set(tomato, 0);
        garden.ApplyWave(new[] { P(0, Piece.Water), P(1, Piece.Light) }, 2);
        Assert.AreEqual(2, garden[0].Filled(Piece.Water));
        Assert.AreEqual(2, garden[0].Filled(Piece.Light));
        garden.ApplyWave(new[] { P(0, Piece.Trash) }, 2);
        Assert.AreEqual(2, garden[0].Trashed);
        Assert.AreEqual(2, garden[0].Removed.Count);
    }

    [Test]
    public void RecyclerAbsorbsMatchedTrash()
    {
        var garden = new Garden(3, null);
        garden[0].Set(tomato, 0);
        garden.ApplyWave(new[] { P(0, Piece.Water), P(1, Piece.Water) });
        garden.ApplyWave(new[] { P(0, Piece.Trash), P(1, Piece.Trash), P(1, Piece.Trash), P(0, Piece.Light) }, 1, true);
        Assert.AreEqual(2, garden[0].Filled(Piece.Water));
        Assert.AreEqual(1, garden[0].Filled(Piece.Light));
        Assert.AreEqual(0, garden[0].Trashed);
    }

    [Test]
    public void HasTrashMatchIgnoresBlastedTrash()
    {
        Assert.IsTrue(Garden.HasTrashMatch(new[] { P(0, Piece.Water), P(0, Piece.Trash) }));
        Assert.IsFalse(Garden.HasTrashMatch(new[] { P(0, Piece.Trash, true), P(0, Piece.Water) }));
    }

    [Test]
    public void SowAwaitsChoiceOnEmptyPlotOnly()
    {
        var garden = new Garden(3, null);
        Assert.AreEqual(PlotChange.AwaitingChoice, garden.Sow(0));
        Assert.IsTrue(garden[0].AwaitingChoice);
        Assert.AreEqual(PlotChange.None, garden.Sow(0));
        garden[1].Set(tomato, 0);
        Assert.AreEqual(PlotChange.None, garden.Sow(1));
        Assert.AreSame(tomato, garden[1].Plant);
    }

    [Test]
    public void SowPlantsDirectlyWithAutoPlant()
    {
        var garden = new Garden(3, tomato);
        garden.Give(2, Piece.Seed, 1);
        Assert.AreEqual(PlotChange.Planted, garden.Sow(2));
        Assert.AreSame(tomato, garden[2].Plant);
        Assert.AreEqual(0, garden[2].Seeds);
    }

    [Test]
    public void ClearWeedResetsWeed()
    {
        var garden = new Garden(3, null);
        garden[0].Set(tomato, 0);
        garden[0].GrowWeed(5);
        garden[0].GrowWeed(5);
        Assert.AreEqual(2, garden[0].Weed);
        garden[0].ClearWeed();
        Assert.AreEqual(0, garden[0].Weed);
    }
}

public class ToolPicksTests
{
    [Test]
    public void ToolPicksKeepsTwoNewest()
    {
        var picks = new ToolPicks(new[] { ToolKind.Shovel, ToolKind.Hose });
        Assert.IsTrue(picks.Ready);
        picks.Toggle(ToolKind.Solar);
        CollectionAssert.AreEqual(new[] { ToolKind.Hose, ToolKind.Solar }, picks.Picked);
        Assert.IsTrue(picks.Ready);
    }

    [Test]
    public void ToolPicksIgnoreDuplicateDefaults()
    {
        var picks = new ToolPicks(new[] { ToolKind.Shovel, ToolKind.Shovel });
        CollectionAssert.AreEqual(new[] { ToolKind.Shovel }, picks.Picked);
    }

    [Test]
    public void ToolPicksToggleOff()
    {
        var picks = new ToolPicks(null);
        Assert.IsFalse(picks.Ready);
        picks.Toggle(ToolKind.Shears);
        picks.Toggle(ToolKind.Seeds);
        picks.Toggle(ToolKind.Shears);
        CollectionAssert.AreEqual(new[] { ToolKind.Seeds }, picks.Picked);
        Assert.IsFalse(picks.Ready);
        Assert.IsTrue(picks.Contains(ToolKind.Seeds));
    }
}
