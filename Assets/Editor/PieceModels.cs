using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// gameup_spirint.fbx'teki modelleri taş çizimine çevirir: malzeme renkleri ve sabit bir ışık köşe rengine işlenir,
// model kameraya döndürülür, ortalanır ve hücreye sığdırılır. Taşlar Garden malzemesiyle (ışıksız, ipucu parıltılı) çizilir.
public static class PieceModels
{
    private const string Folder = "Assets/BoardDemo/";
    private const string Source = Folder + "gameup_spirint.fbx";
    private const float Fit = 0.8f;
    private static readonly Vector3 LightDirection = new Vector3(-0.4f, 0.5f, -0.75f).normalized;

    private static readonly (string model, string piece)[] Pieces =
    {
        ("damla", "Water"), ("gunes", "Light"), ("gubre cuval", "Fertilizer"), ("tohum", "Seed"), ("yabaniot", "Weed")
    };

    [MenuItem("Bahçe Match/Taş modellerini FBX'ten yenile")]
    public static void Rebuild()
    {
        var root = AssetDatabase.LoadAssetAtPath<GameObject>(Source);
        foreach (var (model, piece) in Pieces)
        {
            var mesh = Store(Bake(root.transform.Find(model), piece), Folder + piece + ".asset");
            string prefab = Folder + piece + ".prefab";
            if (!AssetDatabase.LoadAssetAtPath<GameObject>(prefab))
                AssetDatabase.CopyAsset(Folder + "Water.prefab", prefab);
            var contents = PrefabUtility.LoadPrefabContents(prefab);
            contents.name = piece;
            contents.GetComponent<MeshFilter>().sharedMesh = mesh;
            PrefabUtility.SaveAsPrefabAsset(contents, prefab);
            PrefabUtility.UnloadPrefabContents(contents);
        }
        AssetDatabase.SaveAssets();
    }

    private static Mesh Bake(Transform node, string name)
    {
        var source = node.GetComponent<MeshFilter>().sharedMesh;
        var materials = node.GetComponent<MeshRenderer>().sharedMaterials;
        // Modeller FBX'te yana bakıyor; Y ekseninde çeyrek dönüş onları kameraya çevirir.
        var transform = Matrix4x4.Rotate(Quaternion.Euler(0, 90, 0)) * node.localToWorldMatrix;
        var positions = source.vertices;
        var normals = source.normals;
        var vertices = new List<Vector3>();
        var colors = new List<Color32>();
        var triangles = new List<int>();

        // Alt modeller köşe paylaşabilir; her malzeme kendi köşe kopyasını alır.
        for (int sub = 0; sub < source.subMeshCount; sub++)
        {
            var color = materials[Mathf.Min(sub, materials.Length - 1)].GetColor("_BaseColor");
            var copies = new Dictionary<int, int>();
            foreach (int index in source.GetTriangles(sub))
            {
                if (!copies.TryGetValue(index, out int copy))
                {
                    copy = copies[index] = vertices.Count;
                    var normal = transform.MultiplyVector(normals[index]).normalized;
                    var lit = color * (0.6f + 0.4f * Mathf.Max(0, Vector3.Dot(normal, LightDirection)));
                    lit.a = 1;
                    vertices.Add(transform.MultiplyPoint3x4(positions[index]));
                    colors.Add(lit);
                }
                triangles.Add(copy);
            }
        }

        var bounds = new Bounds(vertices[0], Vector3.zero);
        foreach (var vertex in vertices) bounds.Encapsulate(vertex);
        float scale = Fit / Mathf.Max(bounds.size.x, bounds.size.y);
        for (int i = 0; i < vertices.Count; i++) vertices[i] = (vertices[i] - bounds.center) * scale;

        var mesh = new Mesh { name = name };
        mesh.SetVertices(vertices);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    // Var olan ağ varlığının içi değiştirilir; GUID aynı kalır, taş prefab'ları bağlı kalır.
    private static Mesh Store(Mesh baked, string path)
    {
        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (!existing)
        {
            AssetDatabase.CreateAsset(baked, path);
            return baked;
        }
        EditorUtility.CopySerialized(baked, existing);
        // Kopyalama ekran kartındaki eski ağı yenilemez; açık editör eski taşları çizmeye devam eder.
        existing.SetVertices(existing.vertices);
        existing.UploadMeshData(false);
        Object.DestroyImmediate(baked);
        EditorUtility.SetDirty(existing);
        return existing;
    }
}
