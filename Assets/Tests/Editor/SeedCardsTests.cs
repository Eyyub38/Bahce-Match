using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class SeedCardsTests
{
    private PlantDefinition lettuce, sunflower;

    [SetUp]
    public void Create()
    {
        lettuce = ScriptableObject.CreateInstance<PlantDefinition>();
        sunflower = ScriptableObject.CreateInstance<PlantDefinition>();
    }

    [TearDown]
    public void Destroy()
    {
        Object.DestroyImmediate(lettuce);
        Object.DestroyImmediate(sunflower);
    }

    [Test]
    public void MatchUnlockedSkipsChoiceForOnePlant()
    {
        CollectionAssert.IsEmpty(SeedCards.Offer(new[] { lettuce }, CardMode.MatchUnlocked));
    }

    [Test]
    public void MatchUnlockedOffersEveryUnlockedPlant()
    {
        CollectionAssert.AreEqual(new[] { lettuce, sunflower },
            SeedCards.Offer(new[] { lettuce, sunflower }, CardMode.MatchUnlocked));
    }

    [Test]
    public void AlwaysThreeRepeatsInOrder()
    {
        CollectionAssert.AreEqual(new[] { lettuce, sunflower, lettuce },
            SeedCards.Offer(new[] { lettuce, sunflower }, CardMode.AlwaysThree));
        CollectionAssert.AreEqual(new[] { lettuce, lettuce, lettuce },
            SeedCards.Offer(new[] { lettuce }, CardMode.AlwaysThree));
    }

    [Test]
    public void AlwaysThreeShowsNewestPlantsWhenMoreAreUnlocked()
    {
        var tomato = ScriptableObject.CreateInstance<PlantDefinition>();
        var pumpkin = ScriptableObject.CreateInstance<PlantDefinition>();
        CollectionAssert.AreEqual(new[] { sunflower, tomato, pumpkin },
            SeedCards.Offer(new[] { lettuce, sunflower, tomato, pumpkin }, CardMode.AlwaysThree));
        Object.DestroyImmediate(tomato);
        Object.DestroyImmediate(pumpkin);
    }

    [Test]
    public void AllUnlockedShowsSinglePlant()
    {
        CollectionAssert.AreEqual(new[] { lettuce }, SeedCards.Offer(new[] { lettuce }, CardMode.AllUnlocked));
        CollectionAssert.IsEmpty(SeedCards.Offer(new PlantDefinition[0], CardMode.AllUnlocked));
    }

    private static void AssertStage(PlantStage stage, int water, int light, int fertilizer)
    {
        Assert.AreEqual(water, stage.Need(Piece.Water), stage.name + " su");
        Assert.AreEqual(light, stage.Need(Piece.Light), stage.name + " ışık");
        Assert.AreEqual(fertilizer, stage.Need(Piece.Fertilizer), stage.name + " gübre");
        Assert.AreEqual(0, stage.Need(Piece.Seed), stage.name + " tohum");
    }

    [Test]
    public void PlantAssetsMatchTheGdd()
    {
        var sun = AssetDatabase.LoadAssetAtPath<PlantDefinition>("Assets/Garden/Sunflower.asset");
        Assert.AreEqual("Ayçiçeği", sun.displayName);
        Assert.AreEqual(3, sun.stages.Length);
        AssertStage(sun.stages[0], 0, 2, 0);
        AssertStage(sun.stages[1], 0, 3, 0);
        AssertStage(sun.stages[2], 1, 3, 0);

        var tomato = AssetDatabase.LoadAssetAtPath<PlantDefinition>("Assets/Garden/Tomato.asset");
        Assert.AreEqual("Domates", tomato.displayName);
        Assert.AreEqual(3, tomato.stages.Length);
        AssertStage(tomato.stages[0], 1, 1, 0);
        AssertStage(tomato.stages[1], 1, 1, 1);
        AssertStage(tomato.stages[2], 1, 2, 1);
    }
}
