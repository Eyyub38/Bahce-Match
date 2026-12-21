using UnityEngine;
using UnityEngine.UI;

// Menü ve oyun arayüzünün ortak görünümü: yuvarlak köşeli, koyu kahve kenarlı, gölgeli panel.
// Panel dokusu beyazdır; renk tonu dolguyu boyar, kenar ve gölge koyu kalır.
public static class UiSkin
{
    public static readonly Color Outline = new Color(0.2f, 0.11f, 0.05f);

    // multiplier büyüdükçe köşeler küçülür (küçük rozetler için).
    public static void Apply(Image image, Sprite panel, Color color, float multiplier = 1)
    {
        image.sprite = panel;
        image.type = panel ? Image.Type.Sliced : Image.Type.Simple;
        image.pixelsPerUnitMultiplier = multiplier;
        image.color = color;
    }

    // Açık zemin üstünde okunsun diye koyu, kalın kenarlı yazı.
    public static Text Outlined(Text text, float thickness = 3)
    {
        var outline = text.gameObject.AddComponent<UnityEngine.UI.Outline>();
        outline.effectColor = Outline;
        outline.effectDistance = new Vector2(thickness, -thickness);
        return text;
    }

    // Basılan düğme kısa bir an küçülüp geri büyür.
    public static void Bump(RectTransform rect)
    {
        if (!rect) return;
        var press = rect.GetComponent<Pressable>() ?? rect.gameObject.AddComponent<Pressable>();
        press.Play();
    }
}
