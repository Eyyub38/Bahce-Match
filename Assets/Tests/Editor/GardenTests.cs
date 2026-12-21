using NUnit.Framework;
using UnityEngine;

public class GardenTests
{
    private PlantDefinition lettuce;

    [SetUp]
    public void CreateLettuce()
    {
        lettuce = ScriptableObject.CreateInstance<PlantDefinition>();
        lettuce.displayName = "Marul";
        lettuce.stages = new[]
        {
            new PlantStage { name = "Filiz", needs = new[] { new ResourceNeed { kind = Piece.Water, amount = 2 } } },
            new PlantStage { name = "Fide", needs = new[] { new ResourceNeed { kind = Piece.Water, amount = 2 } } }
        };
    }

    [TearDown]
    public void DestroyLettuce() => Object.DestroyImmediate(lettuce);

    private static int[] Amounts(int water = 0, int light = 0, int fertilizer = 0, int seed = 0)
    {
        return new[] { 0, water, light, fertilizer, seed };
    }

    private Plot PlantedPlot()
    {
        var plot = new Plot(3);
        Assert.AreEqual(PlotChange.Planted, plot.Receive(Amounts(seed: 3), lettuce));
        return plot;
    }

    [Test]
    public void ThreeSeedsPlantLettuceAndExtraSeedsAreLost()
    {
        var plot = new Plot(3);
        Assert.AreEqual(PlotChange.Planted, plot.Receive(Amounts(seed: 4), lettuce));
        Assert.AreSame(lettuce, plot.Plant);
        Assert.AreEqual(0, plot.StageIndex);
        Assert.AreEqual(0, plot.Seeds);
    }

    [Test]
    public void SeedsAccumulateAcrossWaves()
    {
        var plot = new Plot(3);
        Assert.AreEqual(PlotChange.None, plot.Receive(Amounts(seed: 2), lettuce));
        Assert.AreEqual(2, plot.Seeds);
        Assert.AreEqual(PlotChange.Planted, plot.Receive(Amounts(seed: 1), lettuce));
    }

    [Test]
    public void ThreeWaterOnSproutStartsSeedlingAtZero()
    {
        var plot = PlantedPlot();
        Assert.AreEqual(PlotChange.Grew, plot.Receive(Amounts(water: 3), lettuce));
        Assert.AreEqual(1, plot.StageIndex);
        Assert.AreEqual(0, plot.Filled(Piece.Water));
    }

    [Test]
    public void FullSeedlingIsHarvestedAndPlotEmpties()
    {
        var plot = PlantedPlot();
        plot.Receive(Amounts(water: 2), lettuce);
        Assert.AreEqual(PlotChange.Harvested, plot.Receive(Amounts(water: 2), lettuce));
        Assert.IsNull(plot.Plant);
        Assert.AreEqual(0, plot.Seeds);
        Assert.AreEqual(0, plot.StageIndex);
    }

    [Test]
    public void ResourcesOnEmptyPlotAndSeedsOnPlantedPlotAreLost()
    {
        var empty = new Plot(3);
        Assert.AreEqual(PlotChange.None, empty.Receive(Amounts(water: 3), lettuce));
        Assert.AreEqual(0, empty.Seeds);

        var planted = PlantedPlot();
        Assert.AreEqual(PlotChange.None, planted.Receive(Amounts(seed: 3), lettuce));
        Assert.AreEqual(0, planted.Filled(Piece.Water));
        Assert.AreEqual(0, planted.StageIndex);
    }

    [Test]
    public void ReportSplitsArrivedWaterIntoUsedAndWasted()
    {
        var plot = PlantedPlot();
        plot.Receive(Amounts(water: 3), lettuce);
        Assert.AreEqual(3, plot.Received(Piece.Water));
        Assert.AreEqual(2, plot.Used(Piece.Water));
    }

    [Test]
    public void ReportOnEmptyPlotUsesOnlySeedsUpToPlanting()
    {
        var plot = new Plot(3);
        plot.Receive(Amounts(water: 2, seed: 4), lettuce);
        Assert.AreEqual(2, plot.Received(Piece.Water));
        Assert.AreEqual(0, plot.Used(Piece.Water));
        Assert.AreEqual(4, plot.Received(Piece.Seed));
        Assert.AreEqual(3, plot.Used(Piece.Seed));

        plot = new Plot(3);
        plot.Receive(Amounts(seed: 2), lettuce);
        Assert.AreEqual(2, plot.Used(Piece.Seed));
    }

    [Test]
    public void SetPutsPlotIntoChosenStageOrEmpty()
    {
        var plot = new Plot(3);
        plot.Receive(Amounts(seed: 2), lettuce);
        plot.Set(lettuce, 1);
        Assert.AreSame(lettuce, plot.Plant);
        Assert.AreEqual(1, plot.StageIndex);
        Assert.AreEqual(0, plot.Seeds);
        Assert.AreEqual(PlotChange.Harvested, plot.Receive(Amounts(water: 2), lettuce));

        plot.Set(lettuce, 0);
        plot.Receive(Amounts(water: 1), lettuce);
        plot.Set(null, 0);
        Assert.IsNull(plot.Plant);
        Assert.AreEqual(0, plot.Filled(Piece.Water));
    }

    [Test]
    public void GiveDeliversToOnePlotOnly()
    {
        var garden = new Garden(3, lettuce);
        Assert.AreEqual(PlotChange.Planted, garden.Give(2, Piece.Seed, 3));
        Assert.AreSame(lettuce, garden[2].Plant);
        Assert.IsNull(garden[1].Plant);
        Assert.AreEqual(PlotChange.None, garden.Give(2, Piece.Water, 1));
        Assert.AreEqual(1, garden[2].Filled(Piece.Water));
    }

    [Test]
    public void NullAutoPlantMakesPlotAwaitChoice()
    {
        var plot = new Plot(3);
        Assert.AreEqual(PlotChange.AwaitingChoice, plot.Receive(Amounts(seed: 3), null));
        Assert.IsTrue(plot.AwaitingChoice);
        Assert.IsNull(plot.Plant);
        Assert.AreEqual(0, plot.Seeds);
    }

    [Test]
    public void ResourcesWhileAwaitingChoiceAreLost()
    {
        var plot = new Plot(3);
        plot.Receive(Amounts(seed: 3), null);
        Assert.AreEqual(PlotChange.None, plot.Receive(Amounts(water: 2, seed: 3), null));
        Assert.AreEqual(0, plot.Used(Piece.Water));
        Assert.AreEqual(0, plot.Used(Piece.Seed));
        Assert.AreEqual(0, plot.Seeds);
        Assert.IsTrue(plot.AwaitingChoice);
    }

    [Test]
    public void PlantAppliesChoiceAtFirstStage()
    {
        var garden = new Garden(3, null);
        Assert.AreEqual(PlotChange.AwaitingChoice, garden.Give(1, Piece.Seed, 3));
        garden.Plant(1, lettuce);
        Assert.AreSame(lettuce, garden[1].Plant);
        Assert.AreEqual(0, garden[1].StageIndex);
        Assert.IsFalse(garden[1].AwaitingChoice);
        Assert.AreEqual(PlotChange.Grew, garden.Give(1, Piece.Water, 2));
    }

    [Test]
    public void PlantIsIgnoredWhenNotAwaiting()
    {
        var other = ScriptableObject.CreateInstance<PlantDefinition>();
        var plot = PlantedPlot();
        plot.Choose(other);
        Assert.AreSame(lettuce, plot.Plant);
        new Plot(3).Choose(other);

        plot = new Plot(3);
        plot.Receive(Amounts(seed: 3), null);
        plot.Set(null, 0);
        Assert.IsFalse(plot.AwaitingChoice);
        Object.DestroyImmediate(other);
    }

    [Test]
    public void HorizontalWaterSplitsAcrossPlots()
    {
        var garden = new Garden(3, lettuce);
        garden.ApplyWave(new[]
        {
            new ClearedPiece(new Vector2Int(0, 0), Piece.Seed),
            new ClearedPiece(new Vector2Int(0, 1), Piece.Seed),
            new ClearedPiece(new Vector2Int(0, 2), Piece.Seed),
            new ClearedPiece(new Vector2Int(2, 0), Piece.Seed),
            new ClearedPiece(new Vector2Int(2, 1), Piece.Seed),
            new ClearedPiece(new Vector2Int(2, 2), Piece.Seed)
        });

        var changes = garden.ApplyWave(new[]
        {
            new ClearedPiece(new Vector2Int(1, 1), Piece.Water),
            new ClearedPiece(new Vector2Int(2, 1), Piece.Water),
            new ClearedPiece(new Vector2Int(3, 1), Piece.Water)
        });

        Assert.AreEqual(Garden.PlotCount, changes.Length);
        Assert.AreEqual(PlotChange.None, changes[0]);
        Assert.AreEqual(1, garden[0].Filled(Piece.Water));
        Assert.AreEqual(PlotChange.Grew, changes[1]);
        Assert.AreEqual(1, garden[1].StageIndex);
        Assert.AreEqual(0, garden[1].Filled(Piece.Water));
    }
}
