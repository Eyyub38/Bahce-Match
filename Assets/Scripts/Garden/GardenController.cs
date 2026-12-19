using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Tahtanın olaylarını bahçeye ve bölüm oturumuna aktarır, parselleri metinle gösterir.
[RequireComponent(typeof(Board))]
public sealed class GardenController : MonoBehaviour
{
    [SerializeField] private GameTuning tuning;
    [SerializeField] private LevelDefinition level;
    [SerializeField] private Text[] plots;
    [SerializeField] private Text turn;

    private const int LogLimit = 60;
    internal static readonly string[] Names = { "", "su", "ışık", "gübre", "tohum" };
    private Board board;
    private Garden garden;
    private LevelSession session;
    private GameObject result;
    private readonly List<string> log = new List<string>();

    internal Garden Garden => garden;
    internal LevelSession Session => session;
    internal PlantDefinition AutoPlant => level.plants[0];
    // En yeni satır başta. Test paneli bu dökümü gösterir.
    internal IReadOnlyList<string> Log => log;

    private void Awake()
    {
        board = GetComponent<Board>();
        // Eksik bağlantı, tahtanın coroutine'inde hata verip girdiyi kalıcı kilitlemesin.
        if (!tuning || !level || level.plants == null || level.plants.Length == 0 || level.goals == null)
        {
            Debug.LogError("GardenController: tuning, level ve level.plants atanmalı.", this);
            enabled = false;
            return;
        }
        turn.verticalOverflow = VerticalWrapMode.Overflow;
        turn.lineSpacing = 0.9f;
        garden = new Garden(tuning.seedsToPlant, level.plants[0]);
        session = new LevelSession(tuning.movesPerLevel, level.goals);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        gameObject.AddComponent<GardenTestPanel>();
#endif
    }

    private void OnEnable()
    {
        board.PiecesCleared += Receive;
        board.BoardSettled += Finish;
    }

    private void Start() => Refresh();

    private void OnDisable()
    {
        board.PiecesCleared -= Receive;
        board.BoardSettled -= Finish;
    }

    private void Update()
    {
        // Sonuç panelindeyken dokunmak bölümü yeniden başlatır.
        var pointer = Pointer.current;
        if (result && pointer != null && pointer.press.wasPressedThisFrame)
            Restart();
    }

    internal void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    private void Receive(int moveId, int wave, IReadOnlyList<ClearedPiece> pieces)
    {
        // Hasattan sonra parsel boşalır; döküm ve hedef için önceki durumu oku.
        var before = new (PlantDefinition plant, int stage)[Garden.PlotCount];
        for (int i = 0; i < before.Length; i++)
            before[i] = (garden[i].Plant, garden[i].StageIndex);

        var changes = garden.ApplyWave(pieces);
        for (int i = 0; i < changes.Length; i++)
        {
            if (changes[i] == PlotChange.Harvested) session.RecordHarvest(before[i].plant);
            Report($"H{moveId} D{wave}", i, before[i], changes[i]);
        }
        Refresh();
    }

    private void Finish(int moveId, bool spentMove)
    {
        Conclude(session.EndMove(spentMove));
    }

    private void Conclude(LevelOutcome outcome)
    {
        Refresh();
        if (outcome == LevelOutcome.Playing || result) return;

        if (TryGetComponent(out BoardInput input)) input.enabled = false;
        if (TryGetComponent(out BoardHints hints)) hints.enabled = false;
        ShowResult(outcome == LevelOutcome.Won ? "Bahçe hazır!\nKazandın" : "Hamleler bitti");
    }

    // Test paneli: parseli boşalt (stage < 0) veya bölümün bitkisini istenen aşamaya koy.
    internal void SetPlot(int plot, int stage)
    {
        garden[plot].Set(stage < 0 ? null : level.plants[0], Mathf.Max(0, stage));
        AddLog($"Test  P{plot + 1} → {Describe(garden[plot]).Replace('\n', ' ')}");
        Refresh();
    }

    // Test paneli: parsele tek kaynak gönder. Hedefi hamle harcamadan kontrol eder.
    internal void Give(int plot, Piece kind)
    {
        var before = (garden[plot].Plant, garden[plot].StageIndex);
        var change = garden.Give(plot, kind, 1);
        if (change == PlotChange.Harvested) session.RecordHarvest(before.Plant);
        Report("Test", plot, before, change);
        Conclude(session.EndMove(false));
    }

    internal void AddMoves(int delta)
    {
        session.AddMoves(delta);
        Refresh();
    }

    private void Report(string prefix, int plot, (PlantDefinition plant, int stage) before, PlotChange change)
    {
        var p = garden[plot];
        var parts = new List<string>();
        for (int kind = 1; kind < Names.Length; kind++)
        {
            int got = p.Received((Piece)kind);
            if (got == 0) continue;
            int used = p.Used((Piece)kind);
            string part = $"{Names[kind]} +{got}";
            if (used < got) part += $" ({got - used} boşa: {WasteReason(before, (Piece)kind, used)})";
            parts.Add(part);
        }
        if (parts.Count == 0 && change == PlotChange.None) return;

        string state = before.plant ? $"{before.plant.displayName} · {before.plant.stages[before.stage].name}" : "Boş";
        string outcome = change switch
        {
            PlotChange.Planted => $" → {p.Plant.displayName} ekildi",
            PlotChange.Grew => $" → {p.Plant.stages[p.StageIndex].name} aşamasına geçti",
            PlotChange.Harvested => " → hasat edildi",
            _ => ""
        };
        AddLog($"{prefix}  P{plot + 1} [{state}] {string.Join(", ", parts)}{outcome}");
    }

    private static string WasteReason((PlantDefinition plant, int stage) before, Piece kind, int used)
    {
        if (!before.plant) return kind == Piece.Seed ? "ekim için fazla" : "parsel boş";
        if (before.plant.stages[before.stage].Need(kind) == 0) return "bu aşama istemiyor";
        return used == 0 ? "ihtiyaç zaten dolu" : "ihtiyaçtan fazla";
    }

    private void AddLog(string line)
    {
        log.Insert(0, line);
        if (log.Count > LogLimit) log.RemoveAt(log.Count - 1);
    }

    private void Refresh()
    {
        var goals = new List<string>();
        foreach (var goal in level.goals)
            goals.Add($"{goal.plant.displayName}  {session.Harvested(goal.plant)}/{goal.count}");
        // Rozet dar: hamle büyük, hedef altta küçük satır.
        turn.text = $"<size=30>Hamle  {session.MovesLeft}</size>\n<size=21>{string.Join("  ", goals)}</size>";

        for (int i = 0; i < plots.Length; i++)
            plots[i].text = Describe(garden[i]);
    }

    private string Describe(Plot plot)
    {
        if (plot.Plant == null)
            return $"Boş\ntohum {plot.Seeds}/{tuning.seedsToPlant}";

        var stage = plot.Plant.stages[plot.StageIndex];
        var lines = new List<string> { $"{plot.Plant.displayName} · {stage.name}" };
        foreach (var need in stage.needs)
            lines.Add($"{plot.Filled(need.kind)}/{need.amount} {Names[(int)need.kind]}");
        return string.Join("\n", lines);
    }

    // Tahtanın üstünde, HUD ile aynı dünya uzayı kanvasında basit bir sonuç paneli.
    private void ShowResult(string title)
    {
        var canvas = turn.canvas.transform;
        result = new GameObject("Result", typeof(RectTransform), typeof(Image));
        var panel = (RectTransform)result.transform;
        panel.SetParent(canvas, false);
        panel.sizeDelta = new Vector2(760, 420);
        // Tahtanın merkezi (3.5, 3.5); kanvas taşların önünde durur.
        var center = canvas.InverseTransformPoint(new Vector3(3.5f, 3.5f, canvas.position.z));
        panel.localPosition = new Vector3(center.x, center.y, 0);
        result.GetComponent<Image>().color = new Color(0.11f, 0.37f, 0.27f, 0.94f);

        AddText(panel, title, 64, new Vector2(0, 50), 260);
        AddText(panel, "Tekrar oynamak için dokun", 34, new Vector2(0, -140), 80);
    }

    private void AddText(RectTransform parent, string value, int size, Vector2 position, float height)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(parent.sizeDelta.x - 40, height);
        rect.anchoredPosition = position;
        var text = go.GetComponent<Text>();
        text.font = turn.font;
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = value;
    }
}
