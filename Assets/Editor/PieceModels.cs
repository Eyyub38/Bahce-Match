using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// gameup_spirint.fbx'teki modelleri taş çizimine çevirir: malzeme rengi ve parlaklığı köşe rengine işlenir,
// model kameraya döndürülür, ortalanır ve hücreye sığdırılır. Taşlar Piece gölgelendiricisiyle (sabit ışıklı, ipucu parıltılı) çizilir.
// Gübre çuvalı GubreCuval.jpg dokusunun yalnız alttaki kumaş bölgesini kullanır; üstteki boş (beyaz) bölge kesilir,
// çok koyu olan kumaş açık çuval kahvesine aydınlatılır ve GubreCuvalKumas.png olarak yazılır.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class PieceModels
{
    private const string Folder = "Assets/BoardDemo/";
    private const string Source = Folder + "gameup_spirint.fbx";
    private const float Fit = 0.8f;
    private const float FabricHeight = 0.6f;
    private const float FabricBrightness = 5f;

    private static readonly (string model, string piece)[] Pieces =
    {
        ("damla", "Water"), ("gunes", "Light"), ("gubre cuval", "Fertilizer"), ("tohum", "Seed"), ("yabaniot", "Weed")
    };

    [MenuItem("Bahçe Match/Taş modellerini FBX'ten yenile")]
    public static void Rebuild()
    {
        var root = AssetDatabase.LoadAssetAtPath<GameObject>(Source);
        var plain = Material(Folder + "Piece.mat", null);
        var sack = Material(Folder + "PieceSack.mat", Fabric());
        foreach (var (model, piece) in Pieces)
        {
            var mesh = Store(Bake(root.transform.Find(model), piece), Folder + piece + ".asset");
            string prefab = Folder + piece + ".prefab";
            if (!AssetDatabase.LoadAssetAtPath<GameObject>(prefab))
                AssetDatabase.CopyAsset(Folder + "Water.prefab", prefab);
            var contents = PrefabUtility.LoadPrefabContents(prefab);
            contents.name = piece;
            contents.GetComponent<MeshFilter>().sharedMesh = mesh;
            contents.GetComponent<MeshRenderer>().sharedMaterial = piece == "Fertilizer" ? sack : plain;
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
        var normalTransform = transform.inverse.transpose;
        var positions = source.vertices;
        var sourceNormals = source.normals;
        var sourceUvs = source.uv;
        var vertices = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var colors = new List<Color>();
        var triangles = new List<int>();

        // Alt modeller köşe paylaşabilir; her malzeme kendi köşe kopyasını alır.
        for (int sub = 0; sub < source.subMeshCount; sub++)
        {
            var material = materials[Mathf.Min(sub, materials.Length - 1)];
            var color = material.GetColor("_BaseColor");
            color.a = material.GetFloat("_Smoothness");
            var copies = new Dictionary<int, int>();
            foreach (int index in source.GetTriangles(sub))
            {
                if (!copies.TryGetValue(index, out int copy))
                {
                    copy = copies[index] = vertices.Count;
                    vertices.Add(transform.MultiplyPoint3x4(positions[index]));
                    normals.Add(normalTransform.MultiplyVector(sourceNormals[index]).normalized);
                    uvs.Add(sourceUvs[index]);
                    colors.Add(color);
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
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Texture2D Fabric()
    {
        var source = new Texture2D(2, 2);
        source.LoadImage(System.IO.File.ReadAllBytes(Folder + "GubreCuval.jpg"));
        int height = Mathf.RoundToInt(source.height * FabricHeight);
        var fabric = new Texture2D(source.width, height, TextureFormat.RGB24, false);
        for (int y = 0; y < height; y++)
        for (int x = 0; x < source.width; x++)
            fabric.SetPixel(x, y, source.GetPixel(x, y) * FabricBrightness);
        string path = Folder + "GubreCuvalKumas.png";
        System.IO.File.WriteAllBytes(path, fabric.EncodeToPNG());
        Object.DestroyImmediate(source);
        Object.DestroyImmediate(fabric);
        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static Material Material(string path, Texture2D texture)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!material)
        {
            material = new Material(Shader.Find("BahceMatch/Piece"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetTexture("_BaseMap", texture);
        EditorUtility.SetDirty(material);
        return material;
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
