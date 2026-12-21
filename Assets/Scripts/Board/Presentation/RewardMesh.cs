using System.Collections.Generic;
using UnityEngine;

// Model gelene kadar ödül taşlarının ve çöpün geçici görünümü: renkli yuvarlak taban ve üstünde işaret.
// Satır taşı: yatay çift ok. Sütun taşı: dikey çift ok. Renkli çizgi taşının tabanı kaynağın rengi. Bomba: sekiz köşeli yıldız. Çöp: gri taban, koyu çarpı. Renk taşı: mor taban, beyaz halka.
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public static partial class RewardMesh
{
    private static readonly Dictionary<Piece, Mesh> Cache = new Dictionary<Piece, Mesh>();

    public static Mesh Get(Piece kind)
    {
        if (Cache.TryGetValue(kind, out var mesh) && mesh) return mesh;
        mesh = Build(kind);
        Cache[kind] = mesh;
        return mesh;
    }

    private static Mesh Build(Piece kind)
    {
        var vertices = new List<Vector3>();
        var colors = new List<Color32>();
        var triangles = new List<int>();

        bool column = kind == Piece.ColumnBlast || kind.IsColumnLine();
        bool row = kind == Piece.RowBlast || kind.IsRowLine() || column;
        bool trash = kind == Piece.Trash;
        bool color = kind == Piece.ColorBlast;
        Color32 rim = color ? new Color32(0x3e, 0x1a, 0x5c, 255) : trash ? new Color32(0x5e, 0x5e, 0x5e, 255) : row ? new Color32(0x8a, 0x2c, 0x12, 255) : new Color32(0x1e, 0x1e, 0x2a, 255);
        Color32 body = color ? new Color32(0x7b, 0x3f, 0xb5, 255) : trash ? new Color32(0x9c, 0x9a, 0x94, 255) : row ? new Color32(0xe0, 0x5a, 0x2b, 255) : new Color32(0x3d, 0x3d, 0x52, 255);
        Color32 mark = color ? new Color32(0xff, 0xff, 0xff, 255) : trash ? new Color32(0x3a, 0x38, 0x36, 255) : row ? new Color32(0xff, 0xf5, 0xda, 255) : new Color32(0xff, 0xd2, 0x3f, 255);
        if (kind.IsLine())
        {
            // Renkli çizgi taşı: taban kaynağın rengi, kenar onun koyusu, ok beyaz.
            body = kind.MatchColor() switch
            {
                Piece.Water => new Color32(0x2f, 0x86, 0xd6, 255),
                Piece.Light => new Color32(0xf0, 0xb8, 0x1e, 255),
                Piece.Fertilizer => new Color32(0xe0, 0x66, 0x2b, 255),
                _ => new Color32(0x4f, 0xae, 0x3e, 255)
            };
            rim = new Color32((byte)(body.r * 0.5f), (byte)(body.g * 0.5f), (byte)(body.b * 0.5f), 255);
            mark = new Color32(0xff, 0xff, 0xff, 255);
        }

        Fan(vertices, colors, triangles, Circle(0.42f, 0.03f), rim);
        Fan(vertices, colors, triangles, Circle(0.36f, 0f), body);
        if (color)
        {
            // Halka: beyaz daire, üstünde taban renginde küçük daire.
            Fan(vertices, colors, triangles, Circle(0.24f, -0.04f), mark);
            Fan(vertices, colors, triangles, Circle(0.14f, -0.06f), body);
        }
        else if (trash)
        {
            foreach (float angle in new[] { 45f, -45f })
            {
                var turn = Quaternion.Euler(0, 0, angle);
                var bar = new[] { new Vector3(-0.24f, -0.05f), new Vector3(-0.24f, 0.05f), new Vector3(0.24f, 0.05f), new Vector3(0.24f, -0.05f) };
                for (int i = 0; i < bar.Length; i++) bar[i] = turn * bar[i] + Vector3.forward * -0.04f;
                Fan(vertices, colors, triangles, bar, mark);
            }
        }
        else if (row)
        {
            int arrowStart = vertices.Count;
            const float z = -0.04f;
            Fan(vertices, colors, triangles, new[]
            {
                new Vector3(-0.17f, -0.055f, z), new Vector3(-0.17f, 0.055f, z),
                new Vector3(0.17f, 0.055f, z), new Vector3(0.17f, -0.055f, z)
            }, mark);
            foreach (float side in new[] { -1f, 1f })
                Fan(vertices, colors, triangles, new[]
                {
                    new Vector3(side * 0.3f, 0, z), new Vector3(side * 0.15f, 0.14f, z), new Vector3(side * 0.15f, -0.14f, z)
                }, mark);
            // Sütun taşı: aynı ok dikey.
            if (column)
                for (int i = arrowStart; i < vertices.Count; i++)
                    vertices[i] = new Vector3(-vertices[i].y, vertices[i].x, vertices[i].z);
        }
        else
        {
            var star = new Vector3[16];
            for (int i = 0; i < star.Length; i++)
            {
                float angle = i * Mathf.PI * 2 / star.Length + Mathf.PI / 2;
                float radius = i % 2 == 0 ? 0.28f : 0.12f;
                star[i] = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, -0.04f);
            }
            Fan(vertices, colors, triangles, star, mark, Vector3.forward * -0.04f);
        }

        var mesh = new Mesh { name = kind + " (geçici)" };
        mesh.SetVertices(vertices);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Vector3[] Circle(float radius, float z)
    {
        var points = new Vector3[28];
        for (int i = 0; i < points.Length; i++)
        {
            float angle = i * Mathf.PI * 2 / points.Length;
            points[i] = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, z);
        }
        return points;
    }

    // Çokgeni merkezden üçgenlere böl. Yıldız gibi merkeze göre içbükey olmayan şekillerde de çalışır.
    private static void Fan(List<Vector3> vertices, List<Color32> colors, List<int> triangles,
        IReadOnlyList<Vector3> outline, Color32 color, Vector3? center = null)
    {
        int start = vertices.Count;
        var middle = center ?? Average(outline);
        vertices.Add(middle);
        colors.Add(color);
        foreach (var point in outline)
        {
            vertices.Add(point);
            colors.Add(color);
        }
        for (int i = 0; i < outline.Count; i++)
        {
            triangles.Add(start);
            triangles.Add(start + 1 + i);
            triangles.Add(start + 1 + (i + 1) % outline.Count);
        }
    }

    private static Vector3 Average(IReadOnlyList<Vector3> points)
    {
        var sum = Vector3.zero;
        foreach (var point in points) sum += point;
        return sum / points.Count;
    }
}
