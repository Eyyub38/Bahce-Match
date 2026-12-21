using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoardView))]
public sealed class Board : MonoBehaviour
{
    [Tooltip("Sabit su takası ve iki dalgalı öğretici düzeniyle başlatır.")]
    [SerializeField] private bool useTutorialOpening;
    [Tooltip("Rastgele açılışta ve düşen taşlarda kullanılacak bölüm ayarı.")]
    [SerializeField] private PieceDistribution pieceDistribution;

    // Çok dengesiz dağılımlarda hamlenin sürekli yeni eşleşme üretmesini önler.
    private const int MaxWavesPerMove = 16;

    // İşlem numarası, dalga numarası (0 = ilk eşleşme), kırılan taşlar.
    public event Action<int, int, IReadOnlyList<ClearedPiece>> PiecesCleared;
    // İşlem numarası ve hamle harcanıp harcanmadığı.
    public event Action<int, bool> BoardSettled;

    public bool IsBusy { get; private set; }
    public bool IsTutorial { get; private set; }
    public int RandomSeed { get; private set; }
    private BoardState state;
    private BoardView view;
    private BoardResolver resolver;
    private int moveId;
    // Hamle sürerken hasattan gelen ödül taşları; bir sonraki dolumda sütunun en üstüne iner.
    private readonly List<(int column, Piece reward)> pendingRewards = new List<(int, Piece)>();

    private void Awake()
    {
        view = GetComponent<BoardView>();
    }

    // Bölüm yöneticisi Start'tan önce (Awake içinde) çağırır; prefabdaki ayarları ezer.
    public void Configure(PieceDistribution distribution, bool tutorial)
    {
        pieceDistribution = distribution;
        useTutorialOpening = tutorial;
    }

    private void Start()
    {
        IsTutorial = useTutorialOpening;
        RandomSeed = IsTutorial ? OpeningBoard.Seed : Guid.NewGuid().GetHashCode();
        resolver = !IsTutorial && pieceDistribution
            ? pieceDistribution.CreateResolver(RandomSeed)
            : new BoardResolver(RandomSeed);
        state = IsTutorial ? OpeningBoard.Create() : resolver.CreateOpening();
        view.Show(state);
    }

    public void RequestSwap(Vector2Int from, Vector2Int to)
    {
        if (IsBusy || !state.CanSwap(from, to)) return;
        if (TryGetComponent(out BoardHints hints)) hints.Cancel();
        StartCoroutine(ResolveSwap(from, to));
    }

    // Test paneli: tahtayı hazır bir dizilimle değiştir. Tahta meşgulse reddeder.
    public bool LoadLayout(BoardState layout, bool tutorial)
    {
        if (IsBusy) return false;
        if (TryGetComponent(out BoardHints hints)) hints.Cancel();
        state = layout;
        IsTutorial = tutorial;
        view.Highlight(null);
        view.Show(state);
        return true;
    }

    // Test paneli: aynı taşları oynanabilir bir düzende karıştır.
    public bool Shuffle()
    {
        if (IsBusy || !resolver.TryShuffle(state)) return false;
        if (TryGetComponent(out BoardHints hints)) hints.Cancel();
        view.Highlight(null);
        view.Show(state);
        return true;
    }

    // Hasat ödülünü sütuna düşür. Hamle sürüyorsa sıradaki dolumda, değilse hemen en üste konur.
    // Döner: tahtaya giden taş (renksiz çizgi taşı renk almış olur).
    public Piece DropReward(int column, Piece reward)
    {
        if (!reward.IsReward()) return reward;
        // Renksiz satır/sütun taşı düştüğü anda tahtadaki en bol kaynak rengini alır.
        reward = BoardResolver.Colorize(state, reward);
        pendingRewards.Add((column, reward));
        if (!IsBusy) PlaceWaitingRewards();
        return reward;
    }

    // Dolumda yer bulamayan ödülleri sütunun en üstteki renkli taşının yerine koy.
    private void PlaceWaitingRewards()
    {
        if (pendingRewards.Count == 0) return;
        foreach (var (column, reward) in pendingRewards)
            BoardResolver.PlaceReward(state, column, reward);
        pendingRewards.Clear();
        if (TryGetComponent(out BoardHints hints)) hints.Cancel();
        view.Highlight(null);
        view.Show(state);
    }

    // Kürek: tek taşı kır, ardından düşüş ve kaskadı hamle harcamadan işle. Ödül taşı seçilemez.
    public bool CanDig(Vector2Int cell) =>
        !IsBusy && BoardState.Contains(cell) && state[cell] != Piece.Empty && !state[cell].IsReward();

    internal Piece PieceAt(Vector2Int cell) => state[cell];

    public bool Dig(Vector2Int cell)
    {
        if (!CanDig(cell)) return false;
        var kind = state[cell];
        if (TryGetComponent(out BoardHints hints)) hints.Cancel();
        StartCoroutine(ResolveDig(cell, kind));
        return true;
    }

    private IEnumerator ResolveDig(Vector2Int cell, Piece kind)
    {
        IsBusy = true;
        moveId++;
        // Kürekle kırılan çöp yok olur; parsele gitmesin diye patlama bayrağı taşır.
        var first = new List<ClearedPiece> { new ClearedPiece(cell, kind, kind == Piece.Trash) };
        yield return ResolveWaves(first, false);
    }

    internal List<Vector2Int> GetHint(out Vector2Int a, out Vector2Int b)
    {
        if (IsTutorial && moveId == 0)
        {
            a = new Vector2Int(2, 0);
            b = a + Vector2Int.up;
        }
        else if (!MatchFinder.TryFindMove(state, out a, out b))
        {
            return null;
        }

        return MatchFinder.HintMembers(state, a, b);
    }

    private IEnumerator ResolveSwap(Vector2Int from, Vector2Int to)
    {
        IsBusy = true;
        bool valid = MatchFinder.WouldMatch(state, from, to);
        yield return view.Swap(from, to);
        if (!valid)
        {
            yield return view.Swap(to, from);
            IsBusy = false;
            // Geri dönen takas sırasında test panelinden verilen ödül beklemede kalmasın.
            PlaceWaitingRewards();
            yield break;
        }

        state.Swap(from, to);
        moveId++;
        var matches = MatchFinder.Find(state);
        // Takas edilen bomba ve renk taşı gittikleri hücrede patlar; eşleşmeye giren çizgi taşları da patlar.
        // Hepsi aynı anda oluşan eşleşmelerle birlikte kırılır. Renk taşının hedefi takas edildiği komşunun türü.
        var triggers = new List<(Vector2Int, Piece)>();
        if (state[from].FiresOnSwap()) triggers.Add((from, state[to]));
        if (state[to].FiresOnSwap()) triggers.Add((to, state[from]));
        foreach (var piece in matches)
            if (piece.Kind.IsLine()) triggers.Add((piece.Cell, Piece.Empty));
        matches = Blast.Merge(matches, Blast.Resolve(state, triggers));
        yield return ResolveWaves(matches, true, new[] { from, to });
    }

    // İlk dalgadan başlayıp kaskad bitene kadar kır, düşür, doldur; sonunda hamleyi bildir.
    // preferred: takasın oynattığı hücreler; ilk dalgadaki özel taş oraya konur.
    private IEnumerator ResolveWaves(List<ClearedPiece> matches, bool spentMove, Vector2Int[] preferred = null)
    {
        int wave = 0;
        while (matches.Count > 0 && wave < MaxWavesPerMove)
        {
            // 4'lü ve 5'li diziler temizlenmeden okunur; özel taş temizlikten sonra yerine konur.
            var specials = MatchFinder.FindSpecials(state, wave == 0 ? preferred : null);
            foreach (var piece in matches)
                state[piece.Cell] = Piece.Empty;

            PiecesCleared?.Invoke(moveId, wave, matches.AsReadOnly());
            yield return view.Clear(matches);
            foreach (var (cell, kind) in specials)
            {
                state[cell] = kind;
                view.Place(cell, kind);
            }
            var falls = resolver.CollapseAndFill(state, pendingRewards);
            yield return view.Fall(state, falls);
            matches = Blast.Expand(state, MatchFinder.Find(state));
            wave++;
        }

        PlaceWaitingRewards();
        // Yalnız çöp hamlesi kalan tahta da karışır: oyuncu çöp eşleştirmeye zorlanmasın.
        if (matches.Count > 0 || !MatchFinder.HasResourceMove(state))
        {
            if (!resolver.TryShuffle(state)) state = resolver.Rebuild(state);
            view.Show(state);
        }

        BoardSettled?.Invoke(moveId, spentMove);
        IsBusy = false;
    }
}
