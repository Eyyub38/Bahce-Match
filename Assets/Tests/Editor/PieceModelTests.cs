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
        var mesh = AssetDatabase.LoadAssetAtPath<GameObject>(prefab).GetComponent<MeshFilter>().sharedMesh;
        var source = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/BoardDemo/gameup_spirint.fbx").transform.Find(model).GetComponent<MeshFilter>().sharedMesh;
        int expected = 0;
        for (int sub = 0; sub < source.subMeshCount; sub++) expected += new System.Collections.Generic.HashSet<int>(source.GetTriangles(sub)).Count;
        Assert.AreEqual(expected, mesh.vertexCount, "ağ FBX modelinden üretilmeli");
        Assert.AreEqual(mesh.vertexCount, mesh.colors32.Length, "taş çizimi köşe rengi ister");
        Assert.AreEqual(0.8f, Mathf.Max(mesh.bounds.size.x, mesh.bounds.size.y), 0.001f);
        Assert.Less(mesh.bounds.extents.z, 0.34f, "parıltı arka yüzleri z > 0.34 ile ayırır");
    }

    [Test]
    public void TrashIsDrawnAsWeed()
    {
        var view = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/BoardDemo/BoardDemo.prefab").GetComponentInChildren<BoardView>(true);
        var weed = new SerializedObject(view).FindProperty("weed").objectReferenceValue;
        Assert.AreEqual("Assets/BoardDemo/Weed.prefab", AssetDatabase.GetAssetPath(weed));
    }
}
