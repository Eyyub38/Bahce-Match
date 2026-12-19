using NUnit.Framework;
using UnityEngine;

public class WeedTests
{
    private PlantDefinition lettuce;
    private const int Limit = 5;

    [SetUp]
    public void Create()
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
    public void Destroy() => Object.DestroyImmediate(lettuce);

    private Garden PlantedGarden()
    {
        var garden = new Garden(3, lettuce);
        garden[1].Set(lettuce, 0);
        garden.EndMove(false, Limit);
        return garden;
    }

    [Test]
    public void DryMovesGrowWeedAndKillAtLimit()
    {
        var garden = PlantedGarden();
        for (int i = 1; i < Limit; i++)
        {
            CollectionAssert.IsEmpty(garden.EndMove(true, Limit));
            Assert.AreEqual(i, garden[1].Weed);
        }
        CollectionAssert.AreEqual(new[] { 1 }, garden.EndMove(true, Limit));
        Assert.IsNull(garden[1].Plant);
        Assert.AreEqual(0, garden[1].Weed);
    }

    [Test]
    public void UsefulResourceResetsWeed()
    {
        var garden = PlantedGarden();
        garden.EndMove(true, Limit);
        garden.EndMove(true, Limit);
        garden.Give(1, Piece.Water, 1);
        Assert.AreEqual(0, garden[1].Weed);
        garden.EndMove(true, Limit);
        Assert.AreEqual(0, garden[1].Weed);
        garden.EndMove(true, Limit);
        Assert.AreEqual(1, garden[1].Weed);
    }

    [Test]
    public void UnneededResourceDoesNotReset()
    {
        var garden = PlantedGarden();
        garden.EndMove(true, Limit);
        garden.Give(1, Piece.Light, 2);
        garden.EndMove(true, Limit);
        Assert.AreEqual(2, garden[1].Weed);
    }

    [Test]
    public void TrashDoesNotReset()
    {
        var garden = PlantedGarden();
        garden.Give(1, Piece.Water, 1);
        garden.EndMove(true, Limit);
        garden.Give(1, Piece.Trash, 1);
        garden.EndMove(true, Limit);
        Assert.AreEqual(1, garden[1].Weed);
    }

    [Test]
    public void EmptyAndAwaitingPlotsHaveNoWeed()
    {
        var garden = new Garden(3, null);
        garden.Give(2, Piece.Seed, 3);
        Assert.IsTrue(garden[2].AwaitingChoice);
        for (int i = 0; i < Limit + 1; i++) garden.EndMove(true, Limit);
        Assert.AreEqual(0, garden[0].Weed);
        Assert.AreEqual(0, garden[2].Weed);
        Assert.IsTrue(garden[2].AwaitingChoice);
    }

    [Test]
    public void UnspentSettleDoesNotGrow()
    {
        var garden = PlantedGarden();
        garden.EndMove(false, Limit);
        garden.EndMove(false, Limit);
        Assert.AreEqual(0, garden[1].Weed);
    }

    [Test]
    public void PlantedThisMoveDoesNotGrow()
    {
        var garden = new Garden(3, lettuce);
        garden.Give(0, Piece.Seed, 3);
        Assert.AreSame(lettuce, garden[0].Plant);
        garden.EndMove(true, Limit);
        Assert.AreEqual(0, garden[0].Weed);
        garden.EndMove(true, Limit);
        Assert.AreEqual(1, garden[0].Weed);
        garden[0].Set(lettuce, 1);
        Assert.AreEqual(0, garden[0].Weed);
    }

    [Test]
    public void CardPickedPlantGrowsOnNextDryMove()
    {
        var garden = new Garden(3, null);
        garden.Give(0, Piece.Seed, 3);
        garden.EndMove(true, Limit);
        garden.Plant(0, lettuce);
        garden.EndMove(true, Limit);
        Assert.AreEqual(1, garden[0].Weed);
    }
}
