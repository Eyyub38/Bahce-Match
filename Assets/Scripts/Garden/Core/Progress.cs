// Bölüm ilerlemesi: en iyi yıldızlar ve hangi bölümlerin kazanıldığı. 1. bölüm hep açık;
// bir bölüm öncekini kazanınca açılır.
public interface IKeyStore
{
    int Get(string key, int fallback);
    void Set(string key, int value);
}

public sealed class Progress
{
    private readonly IKeyStore store;

    public Progress(IKeyStore store) => this.store = store;

    private static string WonKey(int level) => $"level{level}.won";
    private static string StarsKey(int level) => $"level{level}.stars";

    public bool Won(int level) => store.Get(WonKey(level), 0) == 1;
    public bool Unlocked(int level) => level == 0 || Won(level - 1);
    public int BestStars(int level) => store.Get(StarsKey(level), 0);

    public void RecordWin(int level, int stars)
    {
        store.Set(WonKey(level), 1);
        if (stars > BestStars(level)) store.Set(StarsKey(level), stars);
    }
}
