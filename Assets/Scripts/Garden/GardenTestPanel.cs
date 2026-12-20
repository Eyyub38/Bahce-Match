using System.Collections.Generic;
using UnityEngine;

// Geliştirme paneli: hazır tahtalar, parsel durumu, hamle kısayolları ve dalga dökümü.
// GardenController yalnızca editörde ve development build'de ekler.
// Panel açıkken tahta girdisi kapalıdır; kapalıyken ekranın altında son döküm satırları görünür.
[RequireComponent(typeof(Board), typeof(GardenController))]
public sealed class GardenTestPanel : MonoBehaviour
{
    private const float ReferenceHeight = 1280f;
    private static readonly Piece[] Kinds = { Piece.Water, Piece.Light, Piece.Fertilizer, Piece.Seed };

    private Board board;
    private GardenController garden;
    private bool open;
    private int plantIndex;
    private List<ToolKind> toolPick;
    private string status = "";
    private Vector2 scroll;
    private GUIStyle button, label, small, recent, header;

    private void Awake()
    {
        board = GetComponent<Board>();
        garden = GetComponent<GardenController>();
    }

    private void Toggle()
    {
        open = !open;
        garden.SetPanelOpen(open);
    }

    private void Styles()
    {
        if (button != null) return;
        button = new GUIStyle(GUI.skin.button) { fontSize = 22 };
        label = new GUIStyle(GUI.skin.label) { fontSize = 22, wordWrap = true };
        small = new GUIStyle(GUI.skin.label) { fontSize = 18, wordWrap = true };
        header = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold };
        recent = new GUIStyle(small) { wordWrap = false, clipping = TextClipping.Clip };
        label.normal.textColor = small.normal.textColor = recent.normal.textColor = header.normal.textColor = Color.white;
    }

    private void OnGUI()
    {
        if (!garden.enabled || garden.Session == null) return;
        Styles();
        float scale = Screen.height / ReferenceHeight;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        float width = Screen.width / scale;

        if (GUI.Button(new Rect(12, 12, 120, 56), open ? "Kapat" : "Test", button)) Toggle();

        if (!open)
        {
            DrawRecentLog(width);
            return;
        }

        GUILayout.BeginArea(new Rect(12, 76, Mathf.Min(width - 24, 620), ReferenceHeight - 88), GUI.skin.box);
        scroll = GUILayout.BeginScrollView(scroll);
        DrawLevels();
        DrawScenarios();
        DrawPlots();
        DrawLevel();
        DrawLog();
        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    private bool Button(string text) => GUILayout.Button(text, button, GUILayout.Height(48));

    private void DrawLevels()
    {
        GUILayout.Label($"Bölüm {garden.LevelIndex + 1} oynanıyor", header);
        GUILayout.BeginHorizontal();
        for (int i = 0; i < garden.LevelCount; i++)
            if (Button($"Bölüm {i + 1}")) garden.LoadLevel(i);
        GUILayout.EndHorizontal();
        GUILayout.Space(10);
    }

    private void DrawScenarios()
    {
        GUILayout.Label("Hazır tahtalar", header);
        for (int i = 0; i < ScenarioBoards.Names.Length; i++)
        {
            if (!Button(ScenarioBoards.Names[i])) continue;
            var (from, to) = ScenarioBoards.Move(i);
            status = board.LoadLayout(ScenarioBoards.Create(i), i == 0)
                ? $"{ScenarioBoards.Names[i]} yüklendi. Hamle: ({from.x}, {from.y}) → ({to.x}, {to.y})"
                : "Tahta meşgul, düşüş bitince tekrar dene.";
        }
        if (status.Length > 0) GUILayout.Label(status, small);
    }

    private void DrawPlots()
    {
        GUILayout.Space(10);
        GUILayout.Label("Parseller", header);
        var plants = garden.Plants;
        plantIndex = Mathf.Clamp(plantIndex, 0, plants.Count - 1);
        var names = new string[plants.Count];
        for (int i = 0; i < names.Length; i++) names[i] = plants[i].displayName;
        GUILayout.Label("Aşama düğmeleri bu bitkiyi koyar:", small);
        plantIndex = GUILayout.Toolbar(plantIndex, names, button, GUILayout.Height(48));
        var chosen = plants[plantIndex];

        for (int p = 0; p < Garden.PlotCount; p++)
        {
            var plot = garden.Garden[p];
            string state = plot.AwaitingChoice ? "Seçim bekliyor"
                : plot.Plant ? $"{plot.Plant.displayName} · {plot.Plant.stages[plot.StageIndex].name}"
                : $"Boş · tohum {plot.Seeds}";
            GUILayout.Label($"P{p + 1}: {state}", label);

            GUILayout.BeginHorizontal();
            if (Button("Boş")) garden.SetPlot(p, null, 0);
            for (int s = 0; s < chosen.stages.Length; s++)
                if (Button(chosen.stages[s].name)) garden.SetPlot(p, chosen, s);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            foreach (var kind in Kinds)
                if (Button("+" + GardenController.Names[(int)kind])) garden.Give(p, kind);
            if (Button("+çöp")) garden.Give(p, Piece.Trash);
            if (garden.Weeds && Button("+ot")) garden.AddWeed(p);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (Button("Satır taşı")) garden.GiveReward(p, Piece.RowBlast);
            if (Button("Bomba")) garden.GiveReward(p, Piece.Bomb);
            if (Button("Renk taşı")) garden.GiveReward(p, Piece.ColorBlast);
            GUILayout.EndHorizontal();
        }
    }

    private void DrawLevel()
    {
        GUILayout.Space(10);
        string outcome = garden.Session.Outcome switch
        {
            LevelOutcome.Won => "kazanıldı",
            LevelOutcome.Lost => "kaybedildi",
            _ => "oynanıyor"
        };
        GUILayout.Label($"Bölüm · {outcome}", header);
        GUILayout.BeginHorizontal();
        if (Button("−5 hamle")) garden.AddMoves(-5);
        if (Button("+5 hamle")) garden.AddMoves(5);
        if (Button("+100 puan")) garden.AddScore(100);
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        if (Button("Karıştır") && !board.Shuffle()) status = "Karıştırılamadı (tahta meşgul olabilir).";
        if (Button("Yeniden başlat")) garden.Restart();
        GUILayout.EndHorizontal();
        if (Button("Aletleri doldur")) garden.FillTools();
        DrawToolPicker();
    }

    // Altı aletten ikisini seçip bölümü onlarla yeniden başlat. Üçüncü seçim en eskisinin yerini alır.
    private void DrawToolPicker()
    {
        // Panel alet seçimi sürerken açıldıysa seçici boş kalmasın: aletler kurulunca onları göster.
        if (toolPick == null || (toolPick.Count == 0 && garden.ToolKinds.Count > 0))
            toolPick = new List<ToolKind>(garden.ToolKinds);
        GUILayout.Label("Alet seçimi (2 alet seç, sonra Uygula)", small);
        var all = (ToolKind[])System.Enum.GetValues(typeof(ToolKind));
        for (int row = 0; row < all.Length; row += 3)
        {
            GUILayout.BeginHorizontal();
            for (int i = row; i < row + 3 && i < all.Length; i++)
            {
                var kind = all[i];
                bool selected = toolPick.Contains(kind);
                if (!Button((selected ? "✓ " : "") + GardenController.ToolName(kind))) continue;
                if (selected) toolPick.Remove(kind);
                else
                {
                    toolPick.Add(kind);
                    if (toolPick.Count > 2) toolPick.RemoveAt(0);
                }
            }
            GUILayout.EndHorizontal();
        }
        GUI.enabled = toolPick.Count == 2;
        if (Button(toolPick.Count == 2 ? "Uygula" : "Uygula (2 alet seç)")) garden.SetTestTools(toolPick[0], toolPick[1]);
        GUI.enabled = true;
    }

    private void DrawLog()
    {
        GUILayout.Space(10);
        GUILayout.Label("Dalga dökümü (en yeni üstte)", header);
        if (garden.Log.Count == 0) GUILayout.Label("Henüz kaynak gelmedi.", small);
        foreach (var line in garden.Log)
            GUILayout.Label(line, small);
    }

    private void DrawRecentLog(float width)
    {
        int count = Mathf.Min(3, garden.Log.Count);
        if (count == 0) return;
        var area = new Rect(12, ReferenceHeight - 12 - count * 30 - 12, width - 24, count * 30 + 12);
        GUI.Box(area, GUIContent.none);
        for (int i = 0; i < count; i++)
            GUI.Label(new Rect(area.x + 8, area.y + 6 + i * 30, area.width - 16, 30), garden.Log[i], recent);
    }
}
