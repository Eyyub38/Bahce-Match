using System.Linq;
using NUnit.Framework;
using UnityEditor;

public class LevelAssetTests
{
    private static T Load<T>(string path) where T : UnityEngine.Object => AssetDatabase.LoadAssetAtPath<T>(path);

    private static void AssertLevel(string path, string[] plants, (string plant, int count)[] goals,
        int[] weights, bool tutorial, ToolKind[] tools = null, bool weeds = false)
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
    }

    [Test]
    public void LevelsMatchTheDesign()
    {
        AssertLevel("Assets/Garden/Level01.asset", new[] { "Marul" },
            new[] { ("Marul", 3) }, new[] { 25, 25, 25, 25, 0 }, true);
        AssertLevel("Assets/Garden/Level02.asset", new[] { "Marul", "Ayçiçeği" },
            new[] { ("Ayçiçeği", 2) }, new[] { 23, 31, 13, 23, 10 }, false);
        AssertLevel("Assets/Garden/Level03.asset", new[] { "Marul", "Ayçiçeği", "Domates" },
            new[] { ("Domates", 2), ("Ayçiçeği", 1) }, new[] { 21, 26, 17, 21, 15 }, false, new[] { ToolKind.Shovel, ToolKind.Hose }, true);
    }
}
