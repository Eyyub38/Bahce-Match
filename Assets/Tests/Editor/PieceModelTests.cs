using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class PieceModelTests
{
    [TestCase("Assets/BoardDemo/Water.prefab", "damla")]
    [TestCase("Assets/BoardDemo/Light.prefab", "gunes")]
    [TestCase("Assets/BoardDemo/Fertilizer.prefab", "gubre cuval")]
    [TestCase("Assets/BoardDemo/Seed.prefab", "tohum")]
    [TestCase("Assets/BoardDemo/Weed.prefab", "yabaniot")]
    public void PiecesUseTheModelsFromTheFbx(string prefab, string model)
    {
        var tile = AssetDatabase.LoadAssetAtPath<GameObject>(prefab);
        var mesh = tile.GetComponent<MeshFilter>().sharedMesh;
        Assert.AreEqual("BahceMatch/Piece", tile.GetComponent<MeshRenderer>().sharedMaterial.shader.name, "taşlar ışıklı taş malzemesiyle çizilir");
        var source = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/BoardDemo/gameup_spirint.fbx").transform.Find(model).GetComponent<MeshFilter>().sharedMesh;
        int expected = 0;
        for (int sub = 0; sub < source.subMeshCount; sub++) expected += new System.Collections.Generic.HashSet<int>(source.GetTriangles(sub)).Count;
        Assert.AreEqual(expected, mesh.vertexCount, "ağ FBX modelinden üretilmeli");
        Assert.AreEqual(mesh.vertexCount, mesh.colors32.Length, "taş çizimi köşe rengi ister");
        Assert.AreEqual(mesh.vertexCount, mesh.normals.Length, "ışık normal ister");
        Assert.AreEqual(mesh.vertexCount, mesh.uv.Length, "doku UV ister");
        Assert.AreEqual(0.8f, Mathf.Max(mesh.bounds.size.x, mesh.bounds.size.y), 0.001f);
        Assert.Less(mesh.bounds.extents.z, 0.34f, "parıltı arka yüzleri z > 0.34 ile ayırır");
    }

    [Test]
    public void SackShowsOnlyTheFabricPartOfItsTexture()
    {
        var material = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/BoardDemo/Fertilizer.prefab").GetComponent<MeshRenderer>().sharedMaterial;
        // Gönderilen dokunun üst %37'si boş (beyaz); çuval yalnız alttaki kumaştan kesilen dokuyu kullanır.
        var texture = (Texture2D)material.GetTexture("_BaseMap");
        Assert.AreEqual("Assets/BoardDemo/GubreCuvalKumas.png", AssetDatabase.GetAssetPath(texture));
        var source = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/BoardDemo/GubreCuval.jpg");
        Assert.LessOrEqual(texture.height, source.height * 0.62f);
    }

    [Test]
    public void RewardPiecesKeepTheFlatMaterial()
    {
        var view = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/BoardDemo/BoardDemo.prefab").GetComponentInChildren<BoardView>(true);
        var material = new SerializedObject(view).FindProperty("rewardMaterial").objectReferenceValue;
        Assert.AreEqual("Assets/BoardDemo/Garden.mat", AssetDatabase.GetAssetPath(material));
    }

    [Test]
    public void TrashIsDrawnAsWeed()
    {
        var view = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/BoardDemo/BoardDemo.prefab").GetComponentInChildren<BoardView>(true);
        var weed = new SerializedObject(view).FindProperty("weed").objectReferenceValue;
        Assert.AreEqual("Assets/BoardDemo/Weed.prefab", AssetDatabase.GetAssetPath(weed));
    }
}
