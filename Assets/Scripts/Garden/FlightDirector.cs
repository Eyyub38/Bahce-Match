using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Kırılan taştan parsele uçan kaynak damlaları ve inişte parsel yazısının küçük pop'u.
// Bahçe kuralı kaynağı zaten eklemiştir; burası yalnız görüntüdür.
public sealed class FlightDirector : MonoBehaviour
{
    private const float Duration = 0.4f;
    private const float Stagger = 0.03f, MaxStagger = 0.25f;
    private const float DropSize = 56f;
    // Taş küçülürken çıksın: kırılma animasyonunun ortası.
    private const float StartDelay = 0.1f;
    private const float PopTime = 0.2f, PopScale = 1.15f;

    private GardenController game;
    private Transform board;
    private Text[] plots;
    private Sprite circle;
    private readonly Coroutine[] pops = new Coroutine[Garden.PlotCount];

    internal void Init(GardenController game, Transform board, Text[] plots)
    {
        this.game = game;
        this.board = board;
        this.plots = plots;
        circle = MakeCircle();
    }

    private void OnDestroy()
    {
        if (!circle) return;
        Destroy(circle.texture);
        Destroy(circle);
    }

    internal void Launch(List<(Vector2Int cell, int plot, Piece color)> route)
    {
        for (int i = 0; i < route.Count; i++)
            StartCoroutine(Fly(route[i].cell, route[i].plot, route[i].color, StartDelay + Mathf.Min(i * Stagger, MaxStagger)));
    }

    private IEnumerator Fly(Vector2Int cell, int plot, Piece color, float delay)
    {
        var target = plots[plot].rectTransform;
        var canvas = (RectTransform)plots[plot].canvas.transform;
        var go = new GameObject("Flight", typeof(RectTransform), typeof(Image));
        var drop = (RectTransform)go.transform;
        drop.SetParent(canvas, false);
        // Seçim ve sonuç panellerinin arkasında kalsın.
        drop.SetAsFirstSibling();
        drop.sizeDelta = new Vector2(DropSize, DropSize);
        var image = go.GetComponent<Image>();
        image.sprite = circle;
        image.color = ColorOf(color);
        image.raycastTarget = false;

        var from = canvas.InverseTransformPoint(board.TransformPoint(new Vector3(cell.x, cell.y, 0)));
        from.z = 0;
        var to = canvas.InverseTransformPoint(target.position);
        to.z = 0;
        // Kavis: yolun ortası biraz yana ve yukarı.
        var control = (from + to) / 2 + new Vector3((from.x - to.x) * 0.3f, 120f, 0);
        drop.localPosition = from;
        drop.localScale = Vector3.zero;

        for (float t = -delay; t < Duration; t += Time.deltaTime)
        {
            float k = Mathf.Clamp01(t / Duration);
            float e = k * k * (3 - 2 * k);
            drop.localPosition = (1 - e) * (1 - e) * from + 2 * (1 - e) * e * control + e * e * to;
            drop.localScale = Vector3.one * Mathf.Lerp(1f, 0.6f, e) * Mathf.Clamp01((t + delay) / 0.08f);
            yield return null;
        }
        Destroy(go);
        game.Landed(plot);
    }

    internal void Pop(int plot)
    {
        if (pops[plot] != null) StopCoroutine(pops[plot]);
        pops[plot] = StartCoroutine(PopRoutine(plots[plot].rectTransform));
    }

    private static IEnumerator PopRoutine(RectTransform rect)
    {
        for (float t = 0; t < PopTime; t += Time.deltaTime)
        {
            rect.localScale = Vector3.one * Mathf.Lerp(PopScale, 1f, t / PopTime);
            yield return null;
        }
        rect.localScale = Vector3.one;
    }

    private static Color ColorOf(Piece color) => color switch
    {
        Piece.Water => new Color32(0x2f, 0x86, 0xd6, 255),
        Piece.Light => new Color32(0xf0, 0xb8, 0x1e, 255),
        Piece.Fertilizer => new Color32(0xe0, 0x66, 0x2b, 255),
        Piece.Seed => new Color32(0x4f, 0xae, 0x3e, 255),
        _ => new Color32(0x8a, 0x8a, 0x8a, 255)
    };

    private static Sprite MakeCircle()
    {
        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color32[size * size];
        float r = size / 2f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                byte a = (byte)(Mathf.Clamp01(r - d) * 255);
                pixels[y * size + x] = new Color32(255, 255, 255, a);
            }
        texture.SetPixels32(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}
