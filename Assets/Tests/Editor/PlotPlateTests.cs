using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class PlotPlateTests
{
    [TestCase(Piece.Water, "IconSu")]
    [TestCase(Piece.Light, "IconIsik")]
    [TestCase(Piece.Fertilizer, "IconGubre")]
    [TestCase(Piece.Seed, "IconTohum")]
    public void ResourcesHaveIconsFromThePieceModels(Piece kind, string art)
    {
        var visuals = AssetDatabase.LoadAssetAtPath<GardenVisuals>("Assets/Garden/Visuals.asset");
        Assert.AreEqual(art, visuals.Resource(kind) ? visuals.Resource(kind).name : null);
    }

    [Test]
    public void PlateShowsNameStageAndNeeds()
    {
        var carrot = AssetDatabase.LoadAssetAtPath<PlantDefinition>("Assets/Garden/Carrot.asset");
        var plot = new Plot(3);
        plot.Set(carrot, 0);
        var plate = PlotPlate.Of(plot, 3);
        StringAssert.StartsWith("Havuç", plate.title);
        StringAssert.Contains("Filiz", plate.title);
        Assert.AreEqual(1, plate.needs.Count);
        Assert.AreEqual(Piece.Water, plate.needs[0].kind);
        Assert.AreEqual("0/2", plate.needs[0].text);
        Assert.IsFalse(plate.needs[0].done);
        Assert.IsFalse(plate.pick);
    }

    [Test]
    public void EmptyPlotCountsSeeds()
    {
        var plate = PlotPlate.Of(new Plot(3), 3);
        Assert.AreEqual("Boş parsel", plate.title);
        Assert.AreEqual(Piece.Seed, plate.needs[0].kind);
        Assert.AreEqual("0/3", plate.needs[0].text);
    }

    [TestCase(30, false)]
    [TestCase(6, false)]
    [TestCase(5, true)]
    [TestCase(1, true)]
    public void FewMovesTurnRed(int moves, bool red) => Assert.AreEqual(red, PlotPlate.FewMoves(moves));
}
