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
            yield break;
        }

        state.Swap(from, to);
        moveId++;
        int wave = 0;
        var matches = MatchFinder.Find(state);
        while (matches.Count > 0 && wave < MaxWavesPerMove)
        {
            foreach (var piece in matches)
                state[piece.Cell] = Piece.Empty;

            PiecesCleared?.Invoke(moveId, wave, matches.AsReadOnly());
            yield return view.Clear(matches);
            var falls = resolver.CollapseAndFill(state);
            yield return view.Fall(state, falls);
            matches = MatchFinder.Find(state);
            wave++;
        }

        if (matches.Count > 0 || !MatchFinder.HasMove(state))
        {
            if (!resolver.TryShuffle(state)) state = resolver.CreateOpening();
            view.Show(state);
        }

        BoardSettled?.Invoke(moveId, true);
        IsBusy = false;
    }
}
