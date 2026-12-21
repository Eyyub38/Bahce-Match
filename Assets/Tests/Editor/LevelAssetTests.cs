using System.Linq;
using NUnit.Framework;
using UnityEditor;

public class LevelAssetTests
{
    private static T Load<T>(string path) where T : UnityEngine.Object => AssetDatabase.LoadAssetAtPath<T>(path);

    private static void AssertLevel(string path, string[] plants, (string plant, int count)[] goals,
        int[] weights, bool tutorial, ToolKind[] tools = null, bool weeds = false, int targetScore = 0, int moves = 0, bool chooseTools = false)
    {
        var level = Load<LevelDefinition>(path);
        Assert.IsNotNull(level, path);
        CollectionAssert.AreEqual(plants, level.plants.Select(p => p.displayName), path);
        CollectionAssert.AreEqual(goals, level.goals.Select(g => (g.plant.displayName, g.count)), path);
        var d = level.distribution;
        CollectionAssert.AreEqual(weights, new[] { d.water, d.light, d.fertilizer, d.seed, d.trash }, path);
        Assert.AreEqual(tutorial, level.tutorialOpening, path);
        CollectionAssert.AreEqual(tools ?? new ToolKind[0], level.tools ?? new ToolKind[0], path);
        Assert.AreEqual(weeds, level.weeds, path);
        Assert.AreEqual(targetScore, level.targetScore, path);
        Assert.AreEqual(moves, level.moves, path);
        Assert.AreEqual(chooseTools, level.chooseTools, path);
    }

    [Test]
    public void LevelsMatchTheDesign()
    {
        AssertLevel("Assets/Garden/Level01.asset", new[] { "Marul" },
            new[] { ("Marul", 3) }, new[] { 25, 25, 25, 25, 0 }, true);
        AssertLevel("Assets/Garden/Level02.asset", new[] { "Marul", "Ayçiçeği" },
            new[] { ("Ayçiçeği", 2) }, new[] { 23, 31, 13, 23, 10 }, false);
        AssertLevel("Assets/Garden/Level03.asset", new[] { "Marul", "Ayçiçeği", "Domates" },
            new[] { ("Domates", 2), ("Ayçiçeği", 1) }, new[] { 21, 26, 17, 21, 15 }, false, new[] { ToolKind.Shovel, ToolKind.Hose }, true, chooseTools: true);
        AssertLevel("Assets/Garden/Level04.asset", new[] { "Marul", "Ayçiçeği", "Domates", "Kabak" },
            new[] { ("Kabak", 1) }, new[] { 20, 20, 22, 18, 20 }, false, new[] { ToolKind.Shovel, ToolKind.Hose }, true, chooseTools: true);
        AssertLevel("Assets/Garden/Level05.asset", new[] { "Havuç", "Ayçiçeği", "Domates", "Kabak" },
            new (string, int)[0], new[] { 19, 19, 19, 18, 25 }, false, new[] { ToolKind.Shovel, ToolKind.Hose }, true, 600, 30, true);
    }

    [Test]
    public void PlantScoresMatchTheDesign()
    {
        int Score(string name) => Load<PlantDefinition>($"Assets/Garden/{name}.asset").score;
        Assert.AreEqual(40, Score("Lettuce"));
        Assert.AreEqual(100, Score("Sunflower"));
        Assert.AreEqual(100, Score("Tomato"));
        Assert.AreEqual(250, Score("Pumpkin"));
        Assert.AreEqual(250, Score("Carrot"));
    }

    [Test]
    public void PumpkinMatchesTheGdd()
    {
        var pumpkin = Load<PlantDefinition>("Assets/Garden/Pumpkin.asset");
        Assert.IsNotNull(pumpkin);
        Assert.AreEqual("Kabak", pumpkin.displayName);
        var stages = pumpkin.stages.Select(s => (s.name, s.needs.Select(n => (n.kind, n.amount)).ToArray())).ToArray();
        CollectionAssert.AreEqual(new[] { "Filiz", "Fide", "Olgun" }, stages.Select(s => s.name));
        CollectionAssert.AreEquivalent(new[] { (Piece.Fertilizer, 2), (Piece.Water, 1) }, stages[0].Item2);
        CollectionAssert.AreEquivalent(new[] { (Piece.Water, 2), (Piece.Fertilizer, 2) }, stages[1].Item2);
        CollectionAssert.AreEquivalent(new[] { (Piece.Water, 1), (Piece.Light, 2), (Piece.Fertilizer, 2) }, stages[2].Item2);
    }

    [Test]
    public void GameRunsEveryLevelInOrder()
    {
        var prefab = Load<UnityEngine.GameObject>("Assets/BoardDemo/BoardDemo.prefab");
        var levels = (LevelDefinition[])typeof(GardenController)
            .GetField("levels", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            .GetValue(prefab.GetComponentInChildren<GardenController>(true));
        CollectionAssert.AreEqual(new[] { "Level01", "Level02", "Level03", "Level04", "Level05" }, levels.Select(l => l.name));
    }
}
