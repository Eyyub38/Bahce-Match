using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class UiSkinTests
{
    private const string PanelPath = "Assets/Art/UI/Panel.png";

    [Test]
    public void PanelSpriteIsNineSliced()
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PanelPath);
        Assert.IsNotNull(sprite);
        Assert.Greater(Mathf.Min(sprite.border.x, sprite.border.y, sprite.border.z, sprite.border.w), 0f);
    }

    [Test]
    public void SkinMakesASlicedTintedImage()
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PanelPath);
        var go = new GameObject("Skin", typeof(RectTransform), typeof(Image));
        try
        {
            var image = go.GetComponent<Image>();
            UiSkin.Apply(image, sprite, Color.red, 2);
            Assert.AreEqual(Image.Type.Sliced, image.type);
            Assert.AreSame(sprite, image.sprite);
            Assert.AreEqual(Color.red, image.color);
            Assert.AreEqual(2f, image.pixelsPerUnitMultiplier);
        }
        finally { Object.DestroyImmediate(go); }
    }

    [TestCase("Assets/BoardDemo/BoardDemo.prefab")]
    [TestCase("Assets/Scenes/MainMenu.unity")]
    public void MenuAndGameUseThePanelSprite(string path)
    {
        string guid = AssetDatabase.AssetPathToGUID(PanelPath);
        Assert.IsNotEmpty(guid);
        StringAssert.Contains($"panel: {{fileID: 21300000, guid: {guid}", File.ReadAllText(path));
    }
}
