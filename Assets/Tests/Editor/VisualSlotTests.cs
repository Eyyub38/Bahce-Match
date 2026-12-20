using NUnit.Framework;
using UnityEngine;

public class VisualSlotTests
{
    [Test]
    public void WeedTierFollowsBadgeLevels()
    {
        Assert.AreEqual(-1, GardenVisuals.WeedTier(0));
        Assert.AreEqual(0, GardenVisuals.WeedTier(1));
        Assert.AreEqual(1, GardenVisuals.WeedTier(2));
        // 3. kademe ve üstü: rozetin kırmızı olduğu tehlike kademesi.
        Assert.AreEqual(2, GardenVisuals.WeedTier(3));
        Assert.AreEqual(2, GardenVisuals.WeedTier(4));
    }

    [Test]
    public void EmptySlotsGiveNoSprite()
    {
        var visuals = ScriptableObject.CreateInstance<GardenVisuals>();
        Assert.IsNull(visuals.Weed(2));
        Assert.IsNull(visuals.Tool(ToolKind.Shears));
        visuals.toolIcons = new Sprite[2];
        Assert.IsNull(visuals.Tool(ToolKind.Shears));
        Assert.IsNull(GardenVisuals.Stage(null, 0));
        var plant = ScriptableObject.CreateInstance<PlantDefinition>();
        plant.stages = new[] { new PlantStage() };
        Assert.IsNull(GardenVisuals.Stage(plant, 0));
        Assert.IsNull(GardenVisuals.Stage(plant, 3));
        Object.DestroyImmediate(plant);
        Object.DestroyImmediate(visuals);
    }
}
