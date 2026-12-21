using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Açılış sahnesi: logo, Oyna (bölüm seçimi) ve Kapat. Arayüz oyundaki paneller gibi koddan kurulur.
// Bölüm listesi bahçe prefabındaki GardenController'dan okunur.
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public sealed partial class MainMenu : MonoBehaviour
{
    public const string SceneName = "MainMenu";

    [SerializeField] private GardenController game;
    [SerializeField] private Sprite background, playButton, quitButton;

    // Oyundan dönülünce doğrudan bölüm seçimi açılır.
    private static bool openLevels;

    // Opak: arkadaki boş tahta karoları görünmesin.
    private static readonly Color PanelColor = new Color(0.09f, 0.22f, 0.15f, 1f);
    // Referans düzen 1080×1920 birim = kameranın 8.1 yarı yüksekliğindeki görüntü (16.2 dünya birimi).
    private const float UnitsToWorld = 16.2f / 1920f;
    private static readonly Color ButtonColor = new Color(0.93f, 0.55f, 0.16f);
    private static readonly Color CardColor = new Color(1f, 0.96f, 0.86f);
    private static readonly Color LockedColor = new Color(0.55f, 0.55f, 0.52f);
    private static readonly Color CardText = new Color(0.25f, 0.18f, 0.1f);
    private static readonly Color Gold = new Color(1f, 0.82f, 0.25f);

    private Font font;
    private Sprite circle;
    private Canvas canvas;
    private RectTransform screen;
    private readonly List<(RectTransform rect, System.Action action)> buttons = new List<(RectTransform, System.Action)>();

    internal static void OpenLevels()
    {
        openLevels = true;
        SceneManager.LoadScene(SceneName);
    }

    private void Start()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        circle = CreateCircle();
        // Kanvas dünyaya sabit: panel her pencere oranında arka plandaki tahta çerçevesine oturur.
        var go = new GameObject("Menu", typeof(Canvas));
        canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        var root = (RectTransform)go.transform;
        root.sizeDelta = new Vector2(1080, 1920);
        root.localScale = Vector3.one * UnitsToWorld;
        root.position = new Vector3(3.5f, 5.49f, 0);
        // Manzara ekranın yüksekliğini doldurur; geniş pencerede yanlara taşar.
        var back = Box(root, "Background", new Vector2(1920 * 1408f / 768f, 1920), Vector2.zero, Color.white);
        back.GetComponent<Image>().sprite = background;
        FitCamera();
        if (openLevels) ShowLevels();
        else ShowMain();
        openLevels = false;
    }

    // Koddan üretilen daire dokusu sahneyle gitmez; elle bırak.
    private void OnDestroy()
    {
        if (!circle) return;
        Destroy(circle.texture);
        Destroy(circle);
    }

    private void LateUpdate() => FitCamera();

    // Oyun ekranıyla aynı kadraj (BoardView): dikey ve yatay pencerede bütün tahta görünür.
    private static void FitCamera()
    {
        var cam = Camera.main;
        if (cam) cam.orthographicSize = Mathf.Max(6.85f, 4.55f / cam.aspect);
    }

    private void Update()
    {
        var pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame) return;
        Vector2 position = pointer.position.ReadValue();
        foreach (var (rect, action) in buttons)
        {
            if (!RectTransformUtility.RectangleContainsScreenPoint(rect, position, canvas.worldCamera)) continue;
            AudioDirector.PlayDetached(game ? game.Audio : null, GameMoment.Tap);
            action();
            return;
        }
    }

    // Panel, arka plandaki tahta çerçevesinin içine oturur; üstte parseller görünür kalır.
    private RectTransform NewScreen(Color color)
    {
        if (screen) Destroy(screen.gameObject);
        buttons.Clear();
        screen = Box(canvas.transform, "Screen", new Vector2(960, 980), new Vector2(0, -238), color);
        return screen;
    }

    private void ShowMain()
    {
        // Açılışta panel saydam: arka plandaki manzara görünür.
        var panel = NewScreen(Color.clear);
        DrawSprout(panel, new Vector2(0, 330));
        var title = Label(panel, "Bahçe Match", 110, new Vector2(0, 130), new Vector2(940, 150), Color.white);
        title.gameObject.AddComponent<Outline>().effectColor = new Color(0.05f, 0.12f, 0.08f);
        Outlined(Label(panel, "Eşleştir, bahçeni büyüt", 36, new Vector2(0, 40), new Vector2(900, 60), Gold));
        // Ayçiçekli çerçeve: yazı gökyüzünün üstünde. Çiftçi simgesi: yazı altında.
        var play = ImageButton(panel, playButton, new Vector2(660, 221), new Vector2(0, -130), ShowLevels);
        Outlined(Label(play, "Oyna", 72, new Vector2(0, 22), new Vector2(600, 120), Color.white));
        var quit = ImageButton(panel, quitButton, new Vector2(200, 198), new Vector2(0, -330), Quit);
        Outlined(Label(quit, "Kapat", 40, new Vector2(0, -130), new Vector2(300, 60), Color.white));
        Outlined(Label(panel, $"Sürüm {Application.version}", 30, new Vector2(360, -455), new Vector2(240, 50), Color.white));
    }

    private void ShowLevels()
    {
        var panel = NewScreen(PanelColor);
        Label(panel, "Bölüm seç", 64, new Vector2(0, 400), new Vector2(900, 100), Color.white);
        var progress = GardenController.SavedProgress;
        var levels = game.Levels;
        const float width = 280, height = 300, gap = 30;
        for (int i = 0; i < levels.Count; i++)
        {
            int row = i / 3, column = i % 3, inRow = Mathf.Min(3, levels.Count - row * 3);
            float x = (column - (inRow - 1) / 2f) * (width + gap);
            float y = 170 - row * (height + gap);
            bool open = progress.Unlocked(i);
            var card = Box(panel, "Level", new Vector2(width, height), new Vector2(x, y), open ? CardColor : LockedColor);
            Label(card, $"Bölüm {i + 1}", 44, new Vector2(0, 90), new Vector2(width - 20, 70), CardText);
            var goal = Label(card, GoalText(levels[i]), 28, new Vector2(0, 0), new Vector2(width - 24, 100), CardText);
            goal.fontStyle = FontStyle.Normal;
            int stars = progress.BestStars(i);
            Label(card, open ? new string('★', stars) + new string('☆', 3 - stars) : "Kilitli", open ? 48 : 36,
                new Vector2(0, -95), new Vector2(width - 20, 70), open ? new Color(0.85f, 0.55f, 0.05f) : Color.white);
            int index = i;
            if (open) buttons.Add((card, () => GardenController.StartLevel(index)));
        }
        Button(panel, "Geri", new Vector2(0, -400), ShowMain);
    }

    internal static string GoalText(LevelDefinition level)
    {
        var parts = new List<string>();
        if (level.goals != null)
            foreach (var goal in level.goals)
                if (goal.plant) parts.Add($"{goal.plant.displayName} ×{goal.count}");
        if (level.targetScore > 0) parts.Add($"{level.targetScore} puan");
        return string.Join("\n", parts);
    }

    private static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void Button(RectTransform parent, string text, Vector2 position, System.Action action)
    {
        var back = Box(parent, text, new Vector2(460, 120), position, ButtonColor);
        Label(back, text, 56, Vector2.zero, back.sizeDelta, Color.white);
        buttons.Add((back, action));
    }

    private RectTransform ImageButton(RectTransform parent, Sprite sprite, Vector2 size, Vector2 position, System.Action action)
    {
        var rect = Box(parent, sprite ? sprite.name : "Button", size, position, Color.white);
        var image = rect.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        buttons.Add((rect, action));
        return rect;
    }

    private static void Outlined(Text text) =>
        text.gameObject.AddComponent<Outline>().effectColor = new Color(0.05f, 0.12f, 0.08f);

    // Asıl logo gelene kadar: toprak tümseği, sap ve iki yaprak.
    private void DrawSprout(RectTransform parent, Vector2 position)
    {
        var root = Box(parent, "Sprout", Vector2.zero, position, Color.clear);
        Ellipse(root, new Vector2(260, 80), new Vector2(0, -70), 0, new Color(0.45f, 0.28f, 0.15f));
        Box(root, "Stem", new Vector2(16, 120), new Vector2(0, -10), new Color(0.25f, 0.55f, 0.2f));
        Ellipse(root, new Vector2(140, 64), new Vector2(-62, 52), 25, new Color(0.42f, 0.75f, 0.3f));
        Ellipse(root, new Vector2(140, 64), new Vector2(62, 52), -25, new Color(0.42f, 0.75f, 0.3f));
    }

    private void Ellipse(RectTransform parent, Vector2 size, Vector2 position, float angle, Color color)
    {
        var rect = Box(parent, "Ellipse", size, position, color);
        rect.GetComponent<Image>().sprite = circle;
        rect.localRotation = Quaternion.Euler(0, 0, angle);
    }

    private static RectTransform Box(Transform parent, string name, Vector2 size, Vector2 position, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        go.GetComponent<Image>().color = color;
        return rect;
    }

    private Text Label(RectTransform parent, string value, int size, Vector2 position, Vector2 box, Color color)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.sizeDelta = box;
        rect.anchoredPosition = position;
        var text = go.GetComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        text.text = value;
        return text;
    }

    private static Sprite CreateCircle()
    {
        const int size = 128;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(size / 2f, size / 2f));
            texture.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(size / 2f - d)));
        }
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}
