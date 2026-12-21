using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Tahtanın olaylarını bahçeye ve bölüm oturumuna aktarır, parselleri metinle gösterir,
// tohum kartlarını sorar ve bölümler arasında geçişi yönetir.
[RequireComponent(typeof(Board))]
// Statikler sahne yüklemeleri arasında bölümü ve alet seçimini taşır; ResetLevel oyun başında sıfırlar.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public sealed class GardenController : MonoBehaviour
{
    [SerializeField] private GameTuning tuning;
    [SerializeField] private AudioLibrary audioLibrary;
    [SerializeField] private GardenVisuals visuals;
    [SerializeField] private LevelDefinition[] levels;
    [SerializeField] private Text[] plots;
    [SerializeField] private Text turn;
    // Ortak yuvarlak panel (UiSkin): paneller, kartlar, düğmeler, alet çubukları.
    [SerializeField] private Sprite panel;

    private const int LogLimit = 60;
    internal static readonly string[] Names = { "", "su", "ışık", "gübre", "tohum" };
    private static readonly Color PanelColor = new Color(0.11f, 0.37f, 0.27f, 0.94f);
    private static readonly Color CardColor = new Color(1f, 0.96f, 0.85f);
    private static readonly Color CardText = new Color(0.36f, 0.2f, 0.1f);

    // Sahne yeniden yüklenince korunur; oyun açılınca 1. bölümden başlar.
    private static int levelIndex;

    private Board board;
    private FlightDirector flights;
    private readonly PlotLag plotLag = new PlotLag(Garden.PlotCount);
    // Görsel yuvaları: parsel kartı üstündeki bitki çizimi, ot rozeti yanındaki ot çizimi, alet simgesi.
    private readonly Image[] plotArt = new Image[Garden.PlotCount];
    // Parsel plakası: yazının altındaki krem zemin, simgeli ihtiyaç yuvaları; seçim bekleyen plaka yanıp söner.
    private readonly RectTransform[] plates = new RectTransform[Garden.PlotCount];
    private readonly (Image icon, Text count)[][] needSlots = new (Image, Text)[Garden.PlotCount][];
    private readonly bool[] picking = new bool[Garden.PlotCount];
    private const int NeedSlots = 3;
    private static readonly Color DoneNeed = new Color(0.2f, 0.55f, 0.18f);
    private readonly Image[] weedArt = new Image[Garden.PlotCount];
    // Bitki çiziminin parsel yazısına göre yeri (yazının üstü).
    private static readonly Vector2 ArtOffset = new Vector2(0, 98);
    private readonly List<Image> toolArt = new List<Image>();
    private readonly float[] witheredUntil = new float[Garden.PlotCount];
    private readonly PlantDefinition[] withered = new PlantDefinition[Garden.PlotCount];
    private LevelDefinition level;
    private Garden garden;
    private LevelSession session;
    private GameObject result;
    private GameObject choicePanel;
    private readonly Queue<int> choices = new Queue<int>();
    private readonly List<(RectTransform rect, PlantDefinition plant)> cards = new List<(RectTransform, PlantDefinition)>();
    private readonly List<string> log = new List<string>();
    private bool panelOpen;
    // Bölümün aletleri ve şeritteki düğmeleri.
    private readonly List<(ToolBar bar, RectTransform button, RectTransform fill, Image back, Text label)> tools =
        new List<(ToolBar, RectTransform, RectTransform, Image, Text)>();
    // Hedef modu: kürekte sıradaki dokunuş bir taş, ata tohumu ve makasta bir parsel seçer.
    private ToolBar targeting;
    // Güneş paneli kullanıldı: sıradaki takasın ilk dalgası parsele iki kat gider.
    private bool solarArmed;
    // Kürek kazısı sürüyor: güneş paneli onu eşleşme saymaz.
    private bool digging;
    // Ata tohumuyla seçime geçen parseller açık bitkilerin hepsini (en çok 4) kart olarak görür.
    private readonly HashSet<int> sownPlots = new HashSet<int>();
    // Test panelinden seçilen aletler; aynı bölüm yeniden yüklenince korunur.
    private static ToolKind[] testTools;
    // Oyuncunun son alet seçimi; tekrar denemede ve sonraki bölümde seçili gelir.
    private static ToolKind[] lastTools;
    // Bölüm başındaki alet seçim paneli.
    private GameObject toolPanel;
    private ToolPicks picks;
    private readonly List<(RectTransform rect, ToolKind kind, Image back)> toolCards = new List<(RectTransform, ToolKind, Image)>();
    private RectTransform startButton;
    private Image startBack;
    private static readonly Color PickedCard = new Color(1f, 0.78f, 0.42f);
    private static readonly Color StartOff = new Color(0.45f, 0.45f, 0.42f, 0.95f);
    // Yabani ot açık bölümde her parsel kartının köşesindeki gösterge.
    private readonly List<(GameObject badge, Image back, Text label)> weedBadges = new List<(GameObject, Image, Text)>();
    private static readonly Color ToolBack = new Color(0.11f, 0.37f, 0.27f, 0.92f);
    private static readonly Color ToolReadyBack = new Color(0.85f, 0.55f, 0.1f, 0.95f);
    private static readonly Color ToolFill = new Color(0.4f, 0.72f, 0.38f, 1f);
    private static readonly Color MenuColor = new Color(0.93f, 0.55f, 0.16f);
    private bool unlockPending;
    private float resultShownAt;
    // Bölüm sonu sahnesi: parsel başına bu bölümdeki hasat sayısı, sürmekte olan sahne ve ardından açılacak panel.
    private readonly int[] harvests = new int[Garden.PlotCount];
    private Coroutine celebration;
    private System.Action afterCelebration;
    private readonly List<GameObject> celebrationLabels = new List<GameObject>();
    private Color[] plotColors;
    private static readonly Color HarvestGlow = new Color(0.86f, 0.5f, 0.04f);
    private const float CelebrationStagger = 0.18f, CelebrationPulse = 0.5f, CelebrationLength = 1.6f;
    // Sonuç paneli bu kadar süre dokunuşu yok sayar; son dalgadaki hızlı dokunuş paneli geçmesin.
    private const float ResultTapDelay = 0.6f;
    // Bu kademeden itibaren ot rozeti kırmızı ve uyarı sesi çalar.
    private const int WeedDanger = 3;

    internal Garden Garden => garden;
    internal AudioLibrary Audio => audioLibrary;
    // Ses (ve ileride görsel efekt) bu anları dinler; oyun kuralları dinleyiciye bakmaz.
    internal event System.Action<GameMoment> Moment;
    private void Emit(GameMoment moment) => Moment?.Invoke(moment);
    internal LevelSession Session => session;
    internal IReadOnlyList<PlantDefinition> Plants => level.plants;
    internal bool Targeting => targeting != null;
    internal bool Weeds => level.weeds;
    internal int LevelIndex => levelIndex;
    internal int LevelCount => levels.Length;
    internal IReadOnlyList<LevelDefinition> Levels => levels;

    public const string SceneName = "BoardDemo";
    internal static Progress SavedProgress => new Progress(new PlayerPrefsStore());
    // Oyun içi Menü düğmesi: bölüm seçimine döner.
    private RectTransform menuButton;

    // Bölüm seçiminden: seçilen bölümü aç.
    internal static void StartLevel(int index)
    {
        levelIndex = Mathf.Max(0, index);
        testTools = null;
        SceneManager.LoadScene(SceneName);
    }
    // En yeni satır başta. Test paneli bu dökümü gösterir.
    internal IReadOnlyList<string> Log => log;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetLevel()
    {
        levelIndex = 0;
        testTools = null;
        lastTools = null;
    }

    private void Awake()
    {
        board = GetComponent<Board>();
        level = levels != null && levels.Length > 0 ? levels[Mathf.Clamp(levelIndex, 0, levels.Length - 1)] : null;
        // Eksik bağlantı, tahtanın coroutine'inde hata verip girdiyi kalıcı kilitlemesin.
        if (!tuning || !level || level.plants == null || level.plants.Length == 0 || level.goals == null
            || (level.goals.Length == 0 && level.targetScore == 0))
        {
            Debug.LogError("GardenController: tuning, levels, her bölümün plants listesi ve bir hedefi (hasat veya puan) atanmalı.", this);
            enabled = false;
            return;
        }

        board.Configure(level.distribution, level.tutorialOpening);
        turn.verticalOverflow = VerticalWrapMode.Overflow;
        turn.lineSpacing = 0.9f;
        // Kart çıkmayacaksa (A modunda tek bitki) tohum dolunca bitki doğrudan ekilir.
        bool choose = SeedCards.Offer(level.plants, tuning.cardMode).Length > 0;
        garden = new Garden(tuning.seedsToPlant, choose ? null : level.plants[0]);
        session = new LevelSession(level.moves > 0 ? level.moves : tuning.movesPerLevel, level.goals, level.targetScore);
        // Seçim açık bölümde aletler Başla'ya basınca kurulur; test panelinin seçimi ekranı atlar.
        if (testTools == null && level.chooseTools) picks = new ToolPicks(lastTools ?? level.tools);
        else CreateTools(testTools ?? level.tools ?? new ToolKind[0]);
        // Parsel kart değil, yazıların üstünde toprak tepeciğindeki bitki çizimi; ot rozeti onun üstünde çizilsin diye önce.
        for (int i = 0; i < plots.Length && i < plotArt.Length; i++)
        {
            CreatePlate(i);
            plotArt[i] = AddArt(plots[i].rectTransform, ArtOffset, 135);
        }
        CreateLevelBadge();
        if (level.weeds)
            foreach (var plot in plots) CreateWeedBadge(plot.rectTransform);
        // Editörde ve development build'de.
        if (Debug.isDebugBuild) gameObject.AddComponent<GardenTestPanel>();
    }

    private void OnEnable()
    {
        board.PiecesCleared += Receive;
        board.BoardSettled += Finish;
    }

    private void Start()
    {
        if (audioLibrary) gameObject.AddComponent<AudioDirector>().Init(this, audioLibrary, level.plants);
        flights = gameObject.AddComponent<FlightDirector>();
        flights.Init(this, board.transform, plots);
        CreateMenuButton();
        Refresh();
        if (picks != null) ShowToolChoice();
    }

    private void CreateTools(IReadOnlyList<ToolKind> kinds)
    {
        for (int i = 0; i < kinds.Count; i++)
            CreateToolButton(new ToolBar(kinds[i], Capacity(kinds[i])), i, kinds.Count);
    }

    private static string ToolFillText(ToolKind kind, GameTuning tuning) => kind switch
    {
        ToolKind.Shovel => $"{tuning.shovelCapacity} gübre",
        ToolKind.Hose => $"{tuning.hoseCapacity} su",
        ToolKind.Seeds => $"{tuning.seedsCapacity} tohum",
        ToolKind.Solar => $"{tuning.solarCapacity} ışık",
        ToolKind.Recycler => $"{tuning.recyclerCapacity} taş (çöp hariç)",
        _ => $"{tuning.shearsCapacity} su veya tohum"
    };

    private static string ToolEffect(ToolKind kind) => kind switch
    {
        ToolKind.Shovel => "Seçilen taşı kırar, kaynağı parsele gider",
        ToolKind.Hose => "Dört parsele 1 su verir",
        ToolKind.Seeds => "Boş parsele anında tohum eker",
        ToolKind.Solar => "Sonraki eşleşme parsele 2 kat gider",
        ToolKind.Recycler => "Doluyken ilk çöp eşleşmesini yutar",
        _ => "Seçilen parselin yabani otunu temizler"
    };

    // 6 kart iki sıra; altta Başla. Tahta panel kapanana kadar kilitli.
    private void ShowToolChoice()
    {
        var panel = CreatePanel("Tools", new Vector2(820, 760));
        toolPanel = panel.gameObject;
        AddText(panel, "2 alet seç", 40, new Vector2(0, 330), 70, Color.white);
        var all = (ToolKind[])System.Enum.GetValues(typeof(ToolKind));
        const float gap = 20, height = 250;
        float width = (panel.sizeDelta.x - gap * 4) / 3;
        for (int i = 0; i < all.Length; i++)
        {
            int column = i % 3, row = i / 3;
            var go = new GameObject("ToolCard", typeof(RectTransform), typeof(Image));
            var card = (RectTransform)go.transform;
            card.SetParent(panel, false);
            card.sizeDelta = new Vector2(width, height);
            card.anchoredPosition = new Vector2(-panel.sizeDelta.x / 2 + gap + width / 2 + column * (width + gap), 150 - row * (height + gap));
            AddText(card, ToolName(all[i]), 30, new Vector2(0, 80), 50, CardText);
            var fill = AddText(card, ToolFillText(all[i], tuning), 22, new Vector2(0, 35), 40, CardText);
            fill.fontStyle = FontStyle.Normal;
            var effect = AddText(card, ToolEffect(all[i]), 22, new Vector2(0, -55), 120, CardText);
            effect.fontStyle = FontStyle.Normal;
            UiSkin.Apply(go.GetComponent<Image>(), this.panel, CardColor);
            toolCards.Add((card, all[i], go.GetComponent<Image>()));
        }

        var startGo = new GameObject("Start", typeof(RectTransform), typeof(Image));
        startButton = (RectTransform)startGo.transform;
        startButton.SetParent(panel, false);
        startButton.sizeDelta = new Vector2(320, 80);
        startButton.anchoredPosition = new Vector2(0, -320);
        startBack = startGo.GetComponent<Image>();
        UiSkin.Apply(startBack, this.panel, StartOff);
        AddText(startButton, "Başla", 36, Vector2.zero, 80, Color.white);
        RefreshToolChoice();
        ApplyInputLock();
    }

    private void RefreshToolChoice()
    {
        foreach (var (_, kind, back) in toolCards) back.color = picks.Contains(kind) ? PickedCard : CardColor;
        startBack.color = picks.Ready ? ToolReadyBack : StartOff;
    }

    private bool ToolChoiceTap(Vector2 screen)
    {
        var cam = turn.canvas.worldCamera;
        foreach (var (rect, kind, _) in toolCards)
        {
            if (!RectTransformUtility.RectangleContainsScreenPoint(rect, screen, cam)) continue;
            Emit(GameMoment.Tap);
            UiSkin.Bump(rect);
            picks.Toggle(kind);
            RefreshToolChoice();
            return true;
        }
        if (!picks.Ready || !RectTransformUtility.RectangleContainsScreenPoint(startButton, screen, cam)) return false;
        Emit(GameMoment.Tap);
        StartWithTools();
        return true;
    }

    private void StartWithTools()
    {
        lastTools = new List<ToolKind>(picks.Picked).ToArray();
        CloseToolChoice();
        CreateTools(lastTools);
        AddLog($"Aletler: {ToolName(lastTools[0])} + {ToolName(lastTools[1])}");
        Refresh();
        QueueChoices();
        ApplyInputLock();
    }

    private void CloseToolChoice()
    {
        if (toolPanel) Destroy(toolPanel);
        toolPanel = null;
        toolCards.Clear();
    }

    private void OnDisable()
    {
        board.PiecesCleared -= Receive;
        board.BoardSettled -= Finish;
    }

    private void Update()
    {
        var pointer = Pointer.current;
        // Test paneli açıkken basışlar panelin düğmelerine aittir.
        if (panelOpen || pointer == null || !pointer.press.wasPressedThisFrame) return;

        if (menuButton && RectTransformUtility.RectangleContainsScreenPoint(menuButton, pointer.position.ReadValue(), turn.canvas.worldCamera))
        {
            AudioDirector.PlayDetached(audioLibrary, GameMoment.Tap);
            MainMenu.OpenLevels();
            return;
        }

        // Dokunmak bölüm sonu sahnesini atlar.
        if (celebration != null)
        {
            FinishCelebration();
            return;
        }

        if (result)
        {
            if (Time.unscaledTime - resultShownAt < ResultTapDelay) return;
            AudioDirector.PlayDetached(audioLibrary, GameMoment.Tap);
            // Kazanınca sonraki bölüm (sonuncudan sonra bölüm seçimi), kaybedince aynı bölüm.
            bool won = session.Outcome == LevelOutcome.Won;
            if (won && levelIndex == levels.Length - 1) MainMenu.OpenLevels();
            else LoadLevel(won ? levelIndex + 1 : levelIndex);
            return;
        }

        Vector2 screen = pointer.position.ReadValue();
        if (toolPanel)
        {
            ToolChoiceTap(screen);
            return;
        }
        if (choicePanel)
        {
            foreach (var (rect, plant) in cards)
            {
                if (!RectTransformUtility.RectangleContainsScreenPoint(rect, screen, turn.canvas.worldCamera)) continue;
                Emit(GameMoment.Tap);
                Choose(plant);
                return;
            }
            return;
        }

        var hit = ToolAt(screen);
        if (targeting != null)
        {
            // Hedef modunda kürek tahtadaki taşı, ata tohumu ve makas parseli seçer; başka her dokunuş modu iptal eder.
            if (hit == null)
            {
                if (targeting.Kind == ToolKind.Shovel ? TryDig(screen) : TryPlotTool(PlotAt(screen))) return;
            }
            EndTargeting();
            return;
        }
        if (hit != null && hit.Ready && !board.IsBusy && session.Outcome == LevelOutcome.Playing) UseTool(hit);
    }

    private ToolBar ToolAt(Vector2 screen)
    {
        foreach (var tool in tools)
            if (RectTransformUtility.RectangleContainsScreenPoint(tool.button, screen, turn.canvas.worldCamera))
                return tool.bar;
        return null;
    }

    private int Capacity(ToolKind kind) => kind switch
    {
        ToolKind.Shovel => tuning.shovelCapacity,
        ToolKind.Hose => tuning.hoseCapacity,
        ToolKind.Seeds => tuning.seedsCapacity,
        ToolKind.Solar => tuning.solarCapacity,
        ToolKind.Recycler => tuning.recyclerCapacity,
        _ => tuning.shearsCapacity
    };

    internal static string ToolName(ToolKind kind) => kind switch
    {
        ToolKind.Shovel => "Kürek",
        ToolKind.Hose => "Hortum",
        ToolKind.Seeds => "Ata tohumu",
        ToolKind.Solar => "Güneş paneli",
        ToolKind.Recycler => "Geri dönüşüm",
        _ => "Makas"
    };

    // Parsel kartının metin alanı; kart görseli yukarı ve aşağı biraz taştığı için dikeyde pay bırakılır.
    private int PlotAt(Vector2 screen)
    {
        for (int i = 0; i < plots.Length; i++)
        {
            var rect = plots[i].rectTransform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screen, turn.canvas.worldCamera, out var local)) continue;
            if (Mathf.Abs(local.x) <= rect.rect.width / 2 && Mathf.Abs(local.y) <= rect.rect.height / 2 + 40) return i;
        }
        return -1;
    }

    private bool CanUseOn(ToolKind kind, int plot) =>
        kind == ToolKind.Seeds ? garden[plot].Plant == null && !garden[plot].AwaitingChoice
            : garden[plot].Plant != null && garden[plot].Weed > 0;

    private void UseTool(ToolBar bar)
    {
        if (bar.Kind == ToolKind.Recycler || (bar.Kind == ToolKind.Solar && solarArmed)) return;
        if (bar.Kind == ToolKind.Solar)
        {
            bar.Reset();
            solarArmed = true;
            Emit(GameMoment.ToolUse);
            AddLog("Güneş paneli: sıradaki eşleşme parsele iki kat gidecek");
            Refresh();
            return;
        }
        if (bar.Kind == ToolKind.Seeds || bar.Kind == ToolKind.Shears)
        {
            bool any = false;
            for (int plot = 0; plot < Garden.PlotCount; plot++) any |= CanUseOn(bar.Kind, plot);
            if (!any)
            {
                AddLog(bar.Kind == ToolKind.Seeds ? "Ata tohumu: boş parsel yok" : "Makas: otu olan parsel yok");
                Refresh();
                return;
            }
        }
        if (bar.Kind != ToolKind.Hose)
        {
            // Önceden seçilmiş taş kazıdan sonra yanlış takasa yol açmasın.
            if (TryGetComponent(out BoardInput input)) input.ClearSelection();
            targeting = bar;
            ApplyInputLock();
            Refresh();
            return;
        }

        // Hortum: dört parsele birer su, hamle harcamadan.
        bar.Reset();
        Emit(GameMoment.ToolUse);
        AddLog("Hortum: dört parsele 1 su");
        for (int plot = 0; plot < Garden.PlotCount; plot++)
        {
            var before = Snapshot()[plot];
            var change = garden.Give(plot, Piece.Water, 1);
            if (change == PlotChange.Harvested) session.RecordHarvest(before.plant);
            Report("Hortum", plot, before, change);
            if (change == PlotChange.Harvested) DropReward("Hortum", plot, before.plant, new ClearedPiece[0]);
        }
        // Hortum hamle değil: otu büyütmez, sıradaki hamlenin beslenme bayraklarını da taşımaz.
        if (level.weeds) garden.EndMove(false, tuning.weedLimit);
        Conclude(session.EndMove(false));
    }

    private bool TryDig(Vector2 screen)
    {
        var view = board.GetComponent<BoardView>();
        var cell = Vector2Int.RoundToInt(view.PointerPosition(screen));
        if (!board.CanDig(cell)) return false;
        var kind = board.PieceAt(cell);
        // Kazının dalgası bu satırdan sonra yazılsın diye önce döküme ekle.
        AddLog(kind == Piece.Trash
            ? $"Kürek: {cell.x + 1}. sütun, {cell.y + 1}. satır · çöp yok edildi"
            : $"Kürek: {cell.x + 1}. sütun, {cell.y + 1}. satır · {Names[(int)kind]} parsele gidiyor");
        // Bar kazıdan önce sıfırlanır; kazılan gübre küreğin barına sayılır.
        targeting.Reset();
        Emit(GameMoment.ToolUse);
        digging = true;
        board.Dig(cell);
        EndTargeting();
        return true;
    }

    // Ata tohumu boş parseli seçime geçirir, makas otu sıfırlar. Uygun değilse mod iptal olur.
    private bool TryPlotTool(int plot)
    {
        if (plot < 0 || !CanUseOn(targeting.Kind, plot)) return false;
        var bar = targeting;
        bar.Reset();
        Emit(GameMoment.ToolUse);
        EndTargeting();
        if (bar.Kind == ToolKind.Shears)
        {
            AddLog($"Makas: P{plot + 1} yabani ot temizlendi");
            garden[plot].ClearWeed();
            Refresh();
            return true;
        }

        var before = Snapshot()[plot];
        var change = garden.Sow(plot);
        if (change == PlotChange.AwaitingChoice) sownPlots.Add(plot);
        AddLog($"Ata tohumu: P{plot + 1} tohumlandı");
        Report("Ata tohumu", plot, before, change);
        Conclude(session.EndMove(false));
        return true;
    }

    private void EndTargeting()
    {
        targeting = null;
        ApplyInputLock();
        Refresh();
    }

    // Test paneli: parselin otunu bir kademe büyüt.
    // Ot tehlike kademesine yeni geldiyse uyar.
    private bool WarnWeed(int before, int after)
    {
        if (before >= WeedDanger || after < WeedDanger) return false;
        Emit(GameMoment.WeedWarning);
        return true;
    }

    internal void AddWeed(int plot)
    {
        var plant = garden[plot].Plant;
        int weed = garden[plot].Weed;
        if (garden[plot].GrowWeed(tuning.weedLimit))
        {
            AddLog($"Test  P{plot + 1} {plant.displayName} kurudu (yabani ot)");
            MarkWithered(plot, plant);
            Emit(GameMoment.Wither);
        }
        else if (plant)
        {
            AddLog($"Test  P{plot + 1} ot {garden[plot].Weed}/{tuning.weedLimit}");
            WarnWeed(weed, garden[plot].Weed);
        }
        Refresh();
    }

    // Test paneli.
    internal void FillTools()
    {
        foreach (var tool in tools) tool.bar.FillUp();
        Refresh();
    }

    internal void LoadLevel(int index)
    {
        index = Mathf.Clamp(index, 0, levels.Length - 1);
        // Test panelinin alet seçimi yalnız aynı bölüm yeniden yüklenirken korunur.
        if (index != levelIndex) testTools = null;
        levelIndex = index;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    internal void Restart() => LoadLevel(levelIndex);

    // Test paneli: bölümü seçilen iki aletle yeniden başlat.
    internal void SetTestTools(ToolKind first, ToolKind second)
    {
        testTools = new[] { first, second };
        Restart();
    }

    internal IReadOnlyList<ToolKind> ToolKinds
    {
        get
        {
            var kinds = new List<ToolKind>();
            foreach (var tool in tools) kinds.Add(tool.bar.Kind);
            return kinds;
        }
    }

    // Test paneli açıkken, kart seçilirken veya bölüm bitince tahta ve ipucu kapalı.
    internal void SetPanelOpen(bool open)
    {
        panelOpen = open;
        ApplyInputLock();
    }

    // Kilit hemen kapanır; açılma LateUpdate'e kalır. Böylece kartı seçen veya paneli kapatan
    // dokunuş aynı karede BoardInput'a ulaşıp takas başlatamaz.
    private void ApplyInputLock()
    {
        if (Playable) unlockPending = true;
        else SetInput(false);
    }

    private bool Playable => session.Outcome == LevelOutcome.Playing && !choicePanel && !toolPanel && !panelOpen && targeting == null;

    private void LateUpdate()
    {
        PlaceMenuButton();
        float pulse = 1 + 0.06f * Mathf.Sin(Time.unscaledTime * 6f);
        for (int i = 0; i < plates.Length; i++)
            if (plates[i]) plates[i].localScale = Vector3.one * (picking[i] ? pulse : 1);
        if (!unlockPending) return;
        unlockPending = false;
        if (Playable) SetInput(true);
    }

    private void SetInput(bool on)
    {
        if (TryGetComponent(out BoardInput input)) input.enabled = on;
        if (TryGetComponent(out BoardHints hints)) hints.enabled = on;
    }

    private void Receive(int moveId, int wave, IReadOnlyList<ClearedPiece> pieces)
    {
        string prefix = $"H{moveId} D{wave}";
        LogBlast(prefix, pieces);
        var before = Snapshot();
        int multiplier = 1;
        if (solarArmed && wave == 0 && !digging)
        {
            solarArmed = false;
            multiplier = 2;
            AddLog($"{prefix}  Güneş paneli: bu dalga parsele iki kat");
        }
        bool absorb = false;
        foreach (var tool in tools)
        {
            if (tool.bar.Kind != ToolKind.Recycler || !tool.bar.Ready || !Garden.HasTrashMatch(pieces)) continue;
            tool.bar.Reset();
            absorb = true;
            Emit(GameMoment.ToolUse);
            AddLog($"{prefix}  Geri dönüşüm: eşleşen çöp yutuldu");
            // İki geri dönüşüm aleti varsa yalnız ilki boşalır.
            break;
        }
        foreach (var moment in SoundMoments.FromWave(pieces)) Emit(moment);
        var changes = garden.ApplyWave(pieces, multiplier, absorb);
        // Kural hemen işledi; parsel yazısı damlalar inene kadar eski hâlinde bekler.
        if (flights)
        {
            // Yalnız parselin kullandığı taşlar uçar; gerisi kırıldığı yerde yok olur.
            var wanted = new int[Garden.PlotCount, 5];
            for (int i = 0; i < Garden.PlotCount; i++)
            {
                wanted[i, 0] = garden[i].Removed.Count;
                for (int kind = 1; kind < 5; kind++) wanted[i, kind] = garden[i].Used((Piece)kind);
            }
            var route = Flights.Route(pieces, absorb, wanted, multiplier);
            foreach (var flight in route) plotLag.Launch(flight.plot);
            flights.Launch(route);
        }
        bool becameReady = false;
        foreach (var tool in tools)
        {
            bool wasReady = tool.bar.Ready;
            tool.bar.Add(pieces);
            becameReady |= !wasReady && tool.bar.Ready;
        }
        if (becameReady) Emit(GameMoment.ToolReady);
        for (int i = 0; i < changes.Length; i++)
        {
            if (changes[i] == PlotChange.Harvested) session.RecordHarvest(before[i].plant);
            Report(prefix, i, before[i], changes[i]);
            if (changes[i] == PlotChange.Harvested) DropReward(prefix, i, before[i].plant, pieces);
        }
        Refresh();
    }

    // Hasattan sonra parsel boşalır; döküm ve hedef için önceki durumu oku.
    private (PlantDefinition plant, int stage, bool awaiting)[] Snapshot()
    {
        var before = new (PlantDefinition, int, bool)[Garden.PlotCount];
        for (int i = 0; i < before.Length; i++)
            before[i] = (garden[i].Plant, garden[i].StageIndex, garden[i].AwaitingChoice);
        return before;
    }

    private void Finish(int moveId, bool spentMove)
    {
        digging = false;
        if (level.weeds)
        {
            var before = Snapshot();
            var weeds = new int[Garden.PlotCount];
            for (int i = 0; i < weeds.Length; i++) weeds[i] = garden[i].Weed;
            var died = garden.EndMove(spentMove, tuning.weedLimit);
            foreach (int plot in died)
            {
                AddLog($"H{moveId}  P{plot + 1} {before[plot].plant.displayName} kurudu (yabani ot)");
                MarkWithered(plot, before[plot].plant);
            }
            if (died.Count > 0) Emit(GameMoment.Wither);
            for (int i = 0; i < weeds.Length; i++)
                if (WarnWeed(weeds[i], garden[i].Weed)) break;
        }
        Conclude(session.EndMove(spentMove));
    }

    // Parsele giden son damla indi: yazıyı güncelle, kartı zıplat.
    internal void Landed(int plot)
    {
        if (!plotLag.Land(plot)) return;
        ShowPlot(plot);
        flights.Pop(plot);
    }

    private void Conclude(LevelOutcome outcome)
    {
        // Bölüm bitince bekleyen parsel yazıları hemen gerçeği göstersin.
        if (outcome != LevelOutcome.Playing) plotLag.Clear();
        Refresh();
        if (outcome == LevelOutcome.Playing)
        {
            QueueChoices();
            return;
        }
        if (result || celebration != null) return;

        CloseToolChoice();
        targeting = null;
        Refresh();
        CloseChoices();
        ApplyInputLock();
        bool last = levelIndex == levels.Length - 1;
        string title = outcome == LevelOutcome.Lost ? "Hamleler bitti"
            : last ? "Bahçe tamam!" : "Kazandın!";
        string hint = outcome == LevelOutcome.Lost ? "Tekrar denemek için dokun"
            : last ? "Bölüm seçimi için dokun" : "Sonraki bölüm için dokun";
        int stars = session.Stars(tuning.twoStarMoves, tuning.threeStarMoves);
        if (outcome == LevelOutcome.Won) SavedProgress.RecordWin(levelIndex, stars);
        Emit(outcome == LevelOutcome.Won ? GameMoment.Win : GameMoment.Lose);
        string starLine = outcome == LevelOutcome.Won ? new string('★', stars) + new string('☆', 3 - stars) : "";
        string header = $"Bölüm {levelIndex + 1} · Puan {session.Score}";
        if (outcome == LevelOutcome.Won)
        {
            afterCelebration = () => ShowResult(header, title, starLine, hint);
            celebration = StartCoroutine(Celebrate());
        }
        else ShowResult(header, title, starLine, hint);
    }

    // Kazanınca parseller sırayla büyüyüp küçülür; hasat yapılan parsel altın renge döner ve
    // üstünden hasat sayısı yükselir. Asıl 2D görseller gelene kadar kodla.
    private IEnumerator Celebrate()
    {
        plotColors = new Color[plots.Length];
        var labels = new RectTransform[plots.Length];
        for (int i = 0; i < plots.Length; i++)
        {
            plotColors[i] = plots[i].color;
            if (harvests[i] == 0) continue;
            var rect = plots[i].rectTransform;
            // Filizin üstünde okunsun diye turuncu rozet.
            var go = new GameObject("Harvest", typeof(RectTransform), typeof(Image));
            labels[i] = (RectTransform)go.transform;
            labels[i].SetParent(rect, false);
            labels[i].sizeDelta = new Vector2(190, 50);
            go.GetComponent<Image>().color = HarvestGlow;
            AddText(labels[i], $"★ ×{harvests[i]} hasat", 28, Vector2.zero, 50, Color.white);
            go.SetActive(false);
            celebrationLabels.Add(go);
        }

        for (float time = 0; time < CelebrationLength; time += Time.deltaTime)
        {
            for (int i = 0; i < plots.Length; i++)
            {
                float local = time - i * CelebrationStagger;
                if (local < 0) continue;
                float pulse = local < CelebrationPulse ? Mathf.Sin(Mathf.PI * local / CelebrationPulse) : 0;
                plots[i].rectTransform.localScale = Vector3.one * (1 + 0.2f * pulse);
                if (!labels[i]) continue;
                plots[i].color = Color.Lerp(plotColors[i], HarvestGlow, Mathf.Clamp01(local / CelebrationPulse));
                labels[i].gameObject.SetActive(true);
                float rise = Mathf.Clamp01(local / 1f);
                var basePosition = new Vector2(0, plots[i].rectTransform.sizeDelta.y / 2 + 20);
                labels[i].anchoredPosition = basePosition + Vector2.up * 50 * rise;
                float fade = 1 - Mathf.Clamp01((local - 0.9f) / 0.5f);
                foreach (var graphic in labels[i].GetComponentsInChildren<Graphic>())
                {
                    var c = graphic.color;
                    graphic.color = new Color(c.r, c.g, c.b, fade);
                }
            }
            yield return null;
        }
        FinishCelebration();
    }

    private void FinishCelebration()
    {
        if (celebration != null) StopCoroutine(celebration);
        celebration = null;
        // Atlanınca da son hâl aynı: hasat yapılan parsel turuncu kalır.
        for (int i = 0; i < plots.Length; i++)
        {
            plots[i].rectTransform.localScale = Vector3.one;
            if (i < harvests.Length && harvests[i] > 0) plots[i].color = HarvestGlow;
        }
        foreach (var label in celebrationLabels) if (label) Destroy(label);
        celebrationLabels.Clear();
        var show = afterCelebration;
        afterCelebration = null;
        show?.Invoke();
    }

    // Hamle bitince tohumu dolan parseller sırayla kart ister.
    private void QueueChoices()
    {
        for (int i = 0; i < Garden.PlotCount; i++)
            if (garden[i].AwaitingChoice && !choices.Contains(i))
                choices.Enqueue(i);
        // Alet seçimi sürerken bitki kartları bekler; Başla'dan sonra açılır.
        if (!choicePanel && !toolPanel) ShowNextChoice();
    }

    private void ShowNextChoice()
    {
        CloseChoices();
        if (choices.Count > 0)
        {
            targeting = null;
            Refresh();
            int plot = choices.Peek();
            var offer = SeedCards.Offer(level.plants, tuning.cardMode);
            if (sownPlots.Contains(plot))
            {
                // GDD: ata tohumu 4 kart gösterir; açık bitki azsa hepsi.
                var all = new List<PlantDefinition>(level.plants);
                offer = all.GetRange(0, Mathf.Min(4, all.Count)).ToArray();
            }
            ShowChoice(plot, offer.Length > 0 ? offer : level.plants);
        }
        ApplyInputLock();
    }

    private void Choose(PlantDefinition plant)
    {
        int plot = choices.Dequeue();
        sownPlots.Remove(plot);
        garden.Plant(plot, plant);
        AddLog($"Seçim  P{plot + 1} → {plant.displayName} ekildi");
        Refresh();
        ShowNextChoice();
    }

    private void CloseChoices()
    {
        if (choicePanel) Destroy(choicePanel);
        choicePanel = null;
        cards.Clear();
    }

    // Test paneli: parseli boşalt (plant null) veya bitkiyi istenen aşamaya koy.
    internal void SetPlot(int plot, PlantDefinition plant, int stage)
    {
        garden[plot].Set(plant, stage);
        sownPlots.Remove(plot);
        if (level.weeds && !board.IsBusy) garden.EndMove(false, tuning.weedLimit);
        AddLog($"Test  P{plot + 1} → {Describe(garden[plot]).Replace('\n', ' ')}");
        Refresh();
        // Elle değiştirilen parsel artık seçim beklemiyorsa sıradan çıkar.
        var waiting = new List<int>(choices);
        choices.Clear();
        foreach (int i in waiting)
            if (garden[i].AwaitingChoice) choices.Enqueue(i);
        if (choicePanel) ShowNextChoice();
    }

    // Test paneli: parsele tek kaynak gönder. Hedefi hamle harcamadan kontrol eder.
    internal void Give(int plot, Piece kind)
    {
        var before = Snapshot()[plot];
        var change = garden.Give(plot, kind, 1);
        if (change == PlotChange.Harvested) session.RecordHarvest(before.plant);
        Report("Test", plot, before, change);
        if (change == PlotChange.Harvested) DropReward("Test", plot, before.plant, new ClearedPiece[0]);
        if (!board.IsBusy)
        {
            // Panel hamle dışı: beslenme bayrağı sıradaki hamleye taşınmasın.
            if (level.weeds) garden.EndMove(false, tuning.weedLimit);
            Conclude(session.EndMove(false));
        }
        else Refresh();
    }

    internal static string RewardName(Piece reward) => reward switch
    {
        _ when reward.IsRowLine() => $"{Names[(int)reward.MatchColor()]} satır taşı",
        _ when reward.IsColumnLine() => $"{Names[(int)reward.MatchColor()]} sütun taşı",
        Piece.RowBlast => "satır taşı",
        Piece.Bomb => "bomba",
        Piece.ColumnBlast => "sütun taşı",
        _ => "renk taşı"
    };

    // Hasat edilen bitkinin ödülünü parselin sütunlarından birine düşür.
    private void DropReward(string prefix, int plot, PlantDefinition plant, IReadOnlyList<ClearedPiece> wave)
    {
        if (!plant || !plant.harvestReward.IsReward()) return;
        var columns = Garden.RewardColumns(plot, wave);
        int column = columns[Random.Range(0, columns.Length)];
        var placed = board.DropReward(column, plant.harvestReward);
        AddLog($"{prefix}  P{plot + 1} ödülü: {column + 1}. sütuna {RewardName(placed)} düştü");
    }

    // Test paneli: parselin sütunlarından birine ödül taşı koy.
    internal void GiveReward(int plot, Piece reward)
    {
        int column = plot * 2 + Random.Range(0, 2);
        var placed = board.DropReward(column, reward);
        AddLog($"Test  {column + 1}. sütuna {RewardName(placed)} kondu");
    }

    private void LogBlast(string prefix, IReadOnlyList<ClearedPiece> pieces)
    {
        var rewards = new List<string>();
        int broken = 0;
        foreach (var piece in pieces)
        {
            if (piece.Kind.IsReward()) rewards.Add($"{RewardName(piece.Kind)} ({piece.Cell.x + 1}. sütun)");
            else broken++;
        }
        if (rewards.Count > 0)
            AddLog($"{prefix}  Patlama: {string.Join(", ", rewards)} · {broken} taş kırıldı");
    }

    internal void AddMoves(int delta)
    {
        session.AddMoves(delta);
        Refresh();
    }

    // Test paneli: hamle harcamadan puan ekle; puan hedefi tamamlanırsa bölüm biter.
    internal void AddScore(int points)
    {
        if (session.Outcome != LevelOutcome.Playing) return;
        session.AddScore(points);
        AddLog($"Test  +{points} puan → {session.Score}");
        if (!board.IsBusy) Conclude(session.EndMove(false));
        else Refresh();
    }

    private void Report(string prefix, int plot, (PlantDefinition plant, int stage, bool awaiting) before, PlotChange change)
    {
        if (SoundMoments.FromChange(change) is GameMoment moment) Emit(moment);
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
        if (p.Trashed > 0) parts.Add(TrashPart(p, before, change));
        if (parts.Count == 0 && change == PlotChange.None) return;

        string state = before.awaiting ? "Seçim bekliyor"
            : before.plant ? $"{before.plant.displayName} · {before.plant.stages[before.stage].name}" : "Boş";
        if (change == PlotChange.Harvested) harvests[plot]++;
        string outcome = change switch
        {
            PlotChange.Planted => $" → {p.Plant.displayName} ekildi",
            PlotChange.Grew => $" → {p.Plant.stages[p.StageIndex].name} aşamasına geçti",
            PlotChange.Harvested => $" → hasat edildi (+{before.plant.score} puan)",
            PlotChange.AwaitingChoice => " → tohum doldu, bitki seçimi bekliyor",
            _ => ""
        };
        AddLog($"{prefix}  P{plot + 1} [{state}] {string.Join(", ", parts)}{outcome}");
    }

    private static string TrashPart(Plot p, (PlantDefinition plant, int stage, bool awaiting) before, PlotChange change)
    {
        string part = $"çöp +{p.Trashed}";
        int idle = p.Trashed - p.Removed.Count;
        if (p.Removed.Count > 0)
        {
            var names = new List<string>();
            foreach (var kind in p.Removed) names.Add(Names[(int)kind]);
            part += $" ({p.Removed.Count} kaynak silindi: {string.Join(", ", names)}";
            return part + (idle > 0 ? $"; {idle} etkisiz)" : ")");
        }
        string reason = before.awaiting || change == PlotChange.AwaitingChoice ? "seçim bekliyor"
            : change == PlotChange.Planted ? "yeni ekildi"
            : !before.plant ? "parsel boş"
            : change == PlotChange.Grew || change == PlotChange.Harvested ? "aşama tamamlandı"
            : "silinecek ikon yok";
        return part + $" (etkisiz: {reason})";
    }

    private static string WasteReason((PlantDefinition plant, int stage, bool awaiting) before, Piece kind, int used)
    {
        if (before.awaiting) return "seçim bekliyor";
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
            goals.Add($"{goal.plant.displayName} {session.Harvested(goal.plant)}/{goal.count}");
        if (level.targetScore > 0) goals.Add($"Puan {session.Score}/{level.targetScore}");
        // Rozet dar (220 birim): bölüm ve hamle üstte, hedefler altta; iki hedefte yazı küçülür.
        // Arka plandaki rozet iki satırlık; puan yalnız puan hedefi varsa burada, yoksa sonuç panelinde ve dökümde.
        int goalSize = goals.Count > 1 ? 15 : 18;
        string moves = PlotPlate.FewMoves(session.MovesLeft) ? $"<color=#FF6A4A>{session.MovesLeft}</color>" : $"{session.MovesLeft}";
        turn.text = $"<size=34>Hamle {moves}</size>\n" +
                    $"<size={goalSize}>Bölüm {levelIndex + 1} · {string.Join("  ", goals)}</size>";

        for (int i = 0; i < plots.Length; i++)
            if (!plotLag.Holding(i)) ShowPlot(i);

        for (int i = 0; i < weedBadges.Count; i++)
        {
            var (badge, back, label) = weedBadges[i];
            int weed = garden[i].Weed;
            badge.SetActive(garden[i].Plant && weed > 0);
            SetArt(weedArt[i], garden[i].Plant && visuals ? visuals.Weed(weed) : null);
            back.color = weed >= WeedDanger ? new Color(0.72f, 0.16f, 0.1f, 0.95f) : new Color(0.27f, 0.42f, 0.16f, 0.95f);
            label.text = $"Ot {weed}/{tuning.weedLimit}";
        }

        for (int i = 0; i < tools.Count && i < toolArt.Count; i++)
            SetArt(toolArt[i], visuals ? visuals.Tool(tools[i].bar.Kind) : null);
        foreach (var (bar, _, fill, back, label) in tools)
        {
            string name = ToolName(bar.Kind);
            fill.anchorMax = new Vector2((float)bar.Fill / bar.Capacity, 1);
            bool armed = bar.Kind == ToolKind.Solar && solarArmed;
            back.color = bar.Ready || armed ? ToolReadyBack : ToolBack;
            label.text = bar == targeting ? (bar.Kind == ToolKind.Shovel ? $"{name} · taş seç" : $"{name} · parsel seç")
                : armed ? "Güneş · 2× bekliyor"
                : bar.Ready ? $"{name} · hazır" : $"{name}  {bar.Fill}/{bar.Capacity}";
        }
    }

    private void ShowPlot(int plot)
    {
        var p = garden[plot];
        var plate = PlotPlate.Of(p, tuning.seedsToPlant);
        plots[plot].text = plate.title;
        picking[plot] = plate.pick;
        var slots = needSlots[plot];
        for (int j = 0; slots != null && j < slots.Length; j++)
        {
            bool shown = j < plate.needs.Count;
            slots[j].icon.transform.parent.gameObject.SetActive(shown);
            if (!shown) continue;
            var (kind, text, done) = plate.needs[j];
            float x = (j - (plate.needs.Count - 1) / 2f) * 60 - 4;
            ((RectTransform)slots[j].icon.transform.parent).anchoredPosition = new Vector2(x, -22);
            slots[j].icon.sprite = visuals ? visuals.Resource(kind) : null;
            slots[j].icon.enabled = slots[j].icon.sprite;
            slots[j].count.text = slots[j].icon.enabled ? text : $"{text} {Names[(int)kind]}";
            slots[j].count.color = done ? DoneNeed : CardText;
        }
        // Kurumuş çizim yalnız parsel hâlâ boşken; yeniden ekilen bitkiyi örtmez.
        var sprite = !p.Plant && !p.AwaitingChoice && Time.time < witheredUntil[plot] && withered[plot] ? withered[plot].witheredSprite
            : p.AwaitingChoice ? null : GardenVisuals.Stage(p.Plant, p.StageIndex);
        SetArt(plotArt[plot], sprite);
    }

    // Yabani ottan kuruyan bitkinin çizimi parselde kısa süre kalır.
    private const float WitheredTime = 1.2f;

    private void MarkWithered(int plot, PlantDefinition plant)
    {
        if (!plant || !plant.witheredSprite) return;
        withered[plot] = plant;
        witheredUntil[plot] = Time.time + WitheredTime;
        StartCoroutine(ClearWithered(plot));
    }

    private IEnumerator ClearWithered(int plot)
    {
        yield return new WaitForSeconds(WitheredTime);
        if (Time.time < witheredUntil[plot] - 0.05f) yield break;  // sonradan başka bir kuruma süreyi uzattı
        witheredUntil[plot] = 0;
        if (!plotLag.Holding(plot)) ShowPlot(plot);
    }

    private static void SetArt(Image image, Sprite sprite)
    {
        if (!image) return;
        image.sprite = sprite;
        image.gameObject.SetActive(sprite);
    }

    private static Image AddArt(RectTransform parent, Vector2 position, float size)
    {
        var go = new GameObject("Art", typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(size, size);
        rect.anchoredPosition = position;
        var image = go.GetComponent<Image>();
        image.preserveAspect = true;
        image.raycastTarget = false;
        go.SetActive(false);
        return image;
    }

    private string Describe(Plot plot)
    {
        if (plot.AwaitingChoice) return "Tohum hazır\nbitki seç";
        if (plot.Plant == null)
            return $"Boş\ntohum {plot.Seeds}/{tuning.seedsToPlant}";

        var stage = plot.Plant.stages[plot.StageIndex];
        var lines = new List<string> { $"{plot.Plant.displayName} · {stage.name}" };
        foreach (var need in stage.needs)
            lines.Add($"{plot.Filled(need.kind)}/{need.amount} {Names[(int)need.kind]}");
        return string.Join("\n", lines);
    }

    private static string Needs(PlantStage stage)
    {
        var parts = new List<string>();
        foreach (var need in stage.needs)
            parts.Add($"{need.amount} {Names[(int)need.kind]}");
        return $"{stage.name}: {string.Join(", ", parts)}";
    }

    // Parsel yazısının altında krem plaka: yazı plakanın üst satırı, ihtiyaçlar alt satırda simge ve sayıyla.
    // Sol üst köşede parsel numarası (bitki seçimindeki P1, P2 ile aynı).
    private void CreatePlate(int i)
    {
        var text = plots[i];
        var go = new GameObject("Plate", typeof(RectTransform), typeof(Image));
        var plate = (RectTransform)go.transform;
        plate.SetParent(text.transform.parent, false);
        plate.sizeDelta = new Vector2(190, 92);
        plate.localPosition = text.rectTransform.localPosition + new Vector3(0, -22, 0);
        plate.SetSiblingIndex(text.transform.GetSiblingIndex());
        UiSkin.Apply(go.GetComponent<Image>(), panel, CardColor, 2);
        go.GetComponent<Image>().raycastTarget = false;
        plates[i] = plate;

        var numberGo = new GameObject("Number", typeof(RectTransform), typeof(Image));
        var number = (RectTransform)numberGo.transform;
        number.SetParent(plate, false);
        number.sizeDelta = new Vector2(34, 34);
        number.anchoredPosition = new Vector2(-88, 40);
        UiSkin.Apply(numberGo.GetComponent<Image>(), panel, new Color(0.27f, 0.42f, 0.16f), 3);
        AddText(number, $"{i + 1}", 22, new Vector2(0, 2), 34, Color.white).horizontalOverflow = HorizontalWrapMode.Overflow;

        // Başlık tek satır; uzun adlarda küçülür.
        text.rectTransform.sizeDelta = new Vector2(176, 36);
        text.fontSize = 24;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 14;
        text.resizeTextMaxSize = 24;
        text.supportRichText = true;
        text.color = CardText;
        if (text.TryGetComponent(out Outline outline)) outline.enabled = false;

        needSlots[i] = new (Image, Text)[NeedSlots];
        for (int j = 0; j < NeedSlots; j++)
        {
            var slotGo = new GameObject("Need", typeof(RectTransform));
            var slot = (RectTransform)slotGo.transform;
            slot.SetParent(plate, false);
            slot.sizeDelta = new Vector2(60, 32);
            var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            var icon = (RectTransform)iconGo.transform;
            icon.SetParent(slot, false);
            icon.sizeDelta = new Vector2(30, 30);
            icon.anchoredPosition = new Vector2(-15, 0);
            var image = iconGo.GetComponent<Image>();
            image.preserveAspect = true;
            image.raycastTarget = false;
            var count = AddText(slot, "", 22, new Vector2(24, 0), 32, CardText);
            count.rectTransform.sizeDelta = new Vector2(44, 32);
            count.alignment = TextAnchor.MiddleLeft;
            count.horizontalOverflow = HorizontalWrapMode.Overflow;
            needSlots[i][j] = (image, count);
            slotGo.SetActive(false);
        }
    }

    // Bölüm rozeti: büyük hamle sayısı, altında bölüm ve hedefler; yeşil yuvarlak panel yazının arkasında.
    private void CreateLevelBadge()
    {
        var go = new GameObject("LevelBadge", typeof(RectTransform), typeof(Image));
        var badge = (RectTransform)go.transform;
        badge.SetParent(turn.transform.parent, false);
        badge.sizeDelta = new Vector2(270, 104);
        badge.localPosition = turn.rectTransform.localPosition + new Vector3(0, -6, 0);
        badge.SetSiblingIndex(turn.transform.GetSiblingIndex());
        UiSkin.Apply(go.GetComponent<Image>(), panel, PanelColor, 2);
        go.GetComponent<Image>().raycastTarget = false;
        turn.rectTransform.sizeDelta = new Vector2(250, 90);
        turn.color = Color.white;
        UiSkin.Outlined(turn, 2);
    }

    // Tahtanın merkezinde, HUD ile aynı dünya uzayı kanvasında bir panel.
    private RectTransform CreatePanel(string name, Vector2 size)
    {
        var canvas = turn.canvas.transform;
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        var panel = (RectTransform)go.transform;
        panel.SetParent(canvas, false);
        panel.sizeDelta = size;
        // Tahtanın merkezi (3.5, 3.5); kanvas taşların önünde durur.
        var center = canvas.InverseTransformPoint(new Vector3(3.5f, 3.5f, canvas.position.z));
        panel.localPosition = new Vector3(center.x, center.y, 0);
        UiSkin.Apply(go.GetComponent<Image>(), this.panel, PanelColor);
        return panel;
    }

    // Bitki çiziminin sağ üstü (parsel yazısının merkezine göre). Ot kademesinin çerçevesi bitki çizimini sarar;
    // çizimden önce kardeş olarak eklenir, çizim ve rozet üstünde kalır.
    private void CreateWeedBadge(RectTransform plot)
    {
        var cover = AddArt((RectTransform)plot.parent, Vector2.zero, 160);
        cover.rectTransform.localPosition = plot.localPosition + (Vector3)ArtOffset;
        cover.rectTransform.SetSiblingIndex(plot.GetSiblingIndex());
        weedArt[weedBadges.Count] = cover;
        var go = new GameObject("Weed", typeof(RectTransform), typeof(Image));
        var badge = (RectTransform)go.transform;
        badge.SetParent(plot, false);
        badge.sizeDelta = new Vector2(84, 30);
        badge.anchoredPosition = new Vector2(58, ArtOffset.y + 62);
        UiSkin.Apply(go.GetComponent<Image>(), panel, Color.white, 4);
        var label = AddText(badge, "", 20, Vector2.zero, 30, Color.white);
        label.horizontalOverflow = HorizontalWrapMode.Overflow;
        go.SetActive(false);
        weedBadges.Add((go, go.GetComponent<Image>(), label));
    }

    // Bahçe kartları ile tahta arasındaki şerit (dünya y ≈ 8,13). Düğme: koyu zemin, dolum barı, yazı.
    // Görünen alanın sağ üst köşesi: sol üstteki test paneli düğmesinden uzak, her ekran oranında görünür.
    private void CreateMenuButton()
    {
        var go = new GameObject("Menu", typeof(RectTransform), typeof(Image));
        menuButton = (RectTransform)go.transform;
        menuButton.SetParent(turn.canvas.transform, false);
        menuButton.sizeDelta = new Vector2(150, 60);
        UiSkin.Apply(go.GetComponent<Image>(), panel, MenuColor, 2);
        AddText(menuButton, "Menü", 30, new Vector2(0, 3), 60, Color.white);
        PlaceMenuButton();
    }

    private void PlaceMenuButton()
    {
        var cam = turn.canvas.worldCamera;
        if (!menuButton || !cam) return;
        var canvas = turn.canvas.transform;
        var corner = cam.ViewportToWorldPoint(new Vector3(1, 1, 0));
        var center = canvas.InverseTransformPoint(new Vector3(corner.x - 0.95f, corner.y - 0.5f, canvas.position.z));
        menuButton.localPosition = new Vector3(center.x, center.y, 0);
    }

    private void CreateToolButton(ToolBar bar, int index, int count)
    {
        var canvas = turn.canvas.transform;
        var go = new GameObject("Tool " + bar.Kind, typeof(RectTransform), typeof(Image));
        var button = (RectTransform)go.transform;
        button.SetParent(canvas, false);
        button.sizeDelta = new Vector2(320, 58);
        float x = 3.5f + (index - (count - 1) / 2f) * 3.5f;
        var center = canvas.InverseTransformPoint(new Vector3(x, 8.13f, canvas.position.z));
        button.localPosition = new Vector3(center.x, center.y, 0);

        var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        var fill = (RectTransform)fillGo.transform;
        fill.SetParent(button, false);
        fill.anchorMin = Vector2.zero;
        fill.anchorMax = new Vector2(0, 1);
        fill.offsetMin = new Vector2(4, 4);
        fill.offsetMax = new Vector2(-4, -4);
        UiSkin.Apply(fillGo.GetComponent<Image>(), panel, ToolFill, 3);
        UiSkin.Apply(go.GetComponent<Image>(), panel, ToolBack, 2);

        var label = AddText(button, "", 26, Vector2.zero, 58, Color.white);
        toolArt.Add(AddArt(button, new Vector2(-134, 0), 48));
        tools.Add((bar, button, fill, go.GetComponent<Image>(), label));
    }

    private void ShowResult(string header, string title, string stars, string hint)
    {
        var panel = CreatePanel("Result", new Vector2(760, 460));
        result = panel.gameObject;
        resultShownAt = Time.unscaledTime;
        AddText(panel, header, 32, new Vector2(0, 170), 60, Color.white);
        AddText(panel, title, 64, new Vector2(0, 60), 120, Color.white);
        AddText(panel, stars, 60, new Vector2(0, -50), 80, new Color(1f, 0.82f, 0.25f));
        AddText(panel, hint, 34, new Vector2(0, -160), 80, Color.white);
    }

    private void ShowChoice(int plot, IReadOnlyList<PlantDefinition> offer)
    {
        var panel = CreatePanel("Choice", new Vector2(820, 560));
        choicePanel = panel.gameObject;
        AddText(panel, $"P{plot + 1} için bitki seç", 40, new Vector2(0, 225), 70, Color.white);

        const float gap = 20, top = 170, height = 440;
        float width = (panel.sizeDelta.x - gap * (offer.Count + 1)) / offer.Count;
        for (int i = 0; i < offer.Count; i++)
        {
            var go = new GameObject("Card", typeof(RectTransform), typeof(Image));
            var card = (RectTransform)go.transform;
            card.SetParent(panel, false);
            card.sizeDelta = new Vector2(width, height);
            card.anchoredPosition = new Vector2(-panel.sizeDelta.x / 2 + gap + width / 2 + i * (width + gap), top - height / 2 - 10);
            UiSkin.Apply(go.GetComponent<Image>(), this.panel, CardColor);

            var plant = offer[i];
            var lines = new List<string>();
            foreach (var stage in plant.stages) lines.Add(Needs(stage));
            AddText(card, plant.displayName, 34, new Vector2(0, 160), 70, CardText);
            var needs = AddText(card, string.Join("\n\n", lines), 22, new Vector2(0, -30), 300, CardText);
            needs.fontStyle = FontStyle.Normal;
            cards.Add((card, plant));
        }
    }

    private Text AddText(RectTransform parent, string value, int size, Vector2 position, float height, Color color)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(parent.sizeDelta.x - 24, height);
        rect.anchoredPosition = position;
        var text = go.GetComponent<Text>();
        text.font = turn.font;
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        text.text = value;
        // Beyaz yazılar koyu panellerde ve sahnede kalın kenarlıyla okunur.
        if (color == Color.white) UiSkin.Outlined(text, 2);
        return text;
    }
}
