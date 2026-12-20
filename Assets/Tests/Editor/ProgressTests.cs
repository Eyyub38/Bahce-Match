using System.Collections.Generic;
using NUnit.Framework;

public class ProgressTests
{
    private sealed class MemoryStore : IKeyStore
    {
        public readonly Dictionary<string, int> Values = new Dictionary<string, int>();
        public int Get(string key, int fallback) => Values.TryGetValue(key, out var value) ? value : fallback;
        public void Set(string key, int value) => Values[key] = value;
    }

    [Test]
    public void OnlyFirstLevelIsOpenAtStart()
    {
        var progress = new Progress(new MemoryStore());
        Assert.IsTrue(progress.Unlocked(0));
        Assert.IsFalse(progress.Unlocked(1));
        Assert.AreEqual(0, progress.BestStars(0));
    }

    [Test]
    public void WinningOpensNextLevelAndKeepsBestStars()
    {
        var store = new MemoryStore();
        var progress = new Progress(store);
        progress.RecordWin(0, 2);
        Assert.IsTrue(progress.Unlocked(1));
        Assert.IsFalse(progress.Unlocked(2));
        progress.RecordWin(0, 1);
        Assert.AreEqual(2, progress.BestStars(0));
        progress.RecordWin(0, 3);
        // Kayıt depoda kalır: yeni bir Progress aynı sonucu okur.
        Assert.AreEqual(3, new Progress(store).BestStars(0));
    }

    [Test]
    public void WinWithZeroStarsStillOpensNextLevel()
    {
        var progress = new Progress(new MemoryStore());
        progress.RecordWin(1, 0);
        Assert.IsTrue(progress.Unlocked(2));
        Assert.AreEqual(0, progress.BestStars(1));
    }
}
