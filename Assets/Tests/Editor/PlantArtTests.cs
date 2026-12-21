using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class PlantArtTests
{
    private static PlantDefinition Plant(string name) => AssetDatabase.LoadAssetAtPath<PlantDefinition>($"Assets/Garden/{name}.asset");

    private static string Art(Object sprite) => sprite ? System.IO.Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(sprite)) : null;

    [TestCase("Lettuce", new[] { "FilizYuvarlak", "MarulFide" })]
    [TestCase("Pumpkin", new[] { "FilizSivri", "KabakFide", "KabakOlgun" })]
    [TestCase("Sunflower", new[] { "FilizSivri", "AycicegiFide", "AycicegiOlgun" })]
    [TestCase("Tomato", new[] { "FilizYuvarlak", "DomatesFide", "DomatesOlgun" })]
    [TestCase("Carrot", new[] { "HavucFiliz", "HavucFide", "HavucOlgun" })]
    public void StagesUseTheDeliveredArt(string plant, string[] art)
    {
        var definition = Plant(plant);
        CollectionAssert.AreEqual(art, definition.stages.Select(s => Art(s.sprite)));
        Assert.AreEqual("Kurumus", Art(definition.witheredSprite));
    }

    [Test]
    public void CarrotIsAWaterAndFertilizerPlant()
    {
        var carrot = Plant("Carrot");
        Assert.AreEqual("Havuç", carrot.displayName);
        var stages = carrot.stages.Select(s => (s.name, s.needs.Select(n => (n.kind, n.amount)).ToArray())).ToArray();
        CollectionAssert.AreEqual(new[] { "Filiz", "Fide", "Olgun" }, stages.Select(s => s.name));
        CollectionAssert.AreEquivalent(new[] { (Piece.Water, 2) }, stages[0].Item2);
        CollectionAssert.AreEquivalent(new[] { (Piece.Water, 2), (Piece.Fertilizer, 1) }, stages[1].Item2);
        CollectionAssert.AreEquivalent(new[] { (Piece.Water, 1), (Piece.Fertilizer, 2), (Piece.Light, 1) }, stages[2].Item2);
        Assert.AreEqual(250, carrot.score);
        Assert.AreEqual(Piece.Bomb, carrot.harvestReward);
    }

    [Test]
    public void WeedTiersGrowFromSparseToThorny()
    {
        var visuals = AssetDatabase.LoadAssetAtPath<GardenVisuals>("Assets/Garden/Visuals.asset");
        CollectionAssert.AreEqual(new[] { "OtSeyrek", "OtOrta", "OtSik" }, visuals.weedTiers.Select(Art));
        // Izgaranın tek (orta) hücresi: bitki çizimini saran kareye yakın çerçeve.
        foreach (var tier in visuals.weedTiers)
            Assert.AreEqual(1f, tier.rect.width / tier.rect.height, 0.1f, tier.name);
    }

    [Test]
    public void BackdropHasNoPlotCards()
    {
        // Parsel artık kart değil, bitki çizimi; bölüm rozeti de arayüz paneli: arka planda kart/saksı/rozet katmanı (z 3.3–4.2) boş.
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/BoardDemo/GardenBackdrop.asset");
        var vertices = mesh.vertices;
        var colors = mesh.colors32;
        var triangles = mesh.triangles;
        for (int i = 0; i < triangles.Length; i += 3)
        {
            var center = (vertices[triangles[i]] + vertices[triangles[i + 1]] + vertices[triangles[i + 2]]) / 3f;
            if (center.z < 3.3f || center.z > 4.2f || center.y < 7.9f || center.y > 11.8f) continue;
            Assert.Fail($"kart üçgeni {center} {ColorUtility.ToHtmlStringRGB(colors[triangles[i]])}");
        }
    }
}
