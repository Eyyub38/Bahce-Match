using NUnit.Framework;
using UnityEngine;

public class FlightTests
{
    private static ClearedPiece P(int x, Piece kind, bool blasted = false) => new ClearedPiece(new Vector2Int(x, 2), kind, blasted);

    [Test]
    public void RouteSendsEachFeedingPieceToItsColumnsPlot()
    {
        var route = Flights.Route(new[] { P(0, Piece.Water), P(3, Piece.Light, true), P(7, Piece.RowSeed), P(5, Piece.Bomb) }, false);
        Assert.AreEqual(3, route.Count);
        Assert.AreEqual((new Vector2Int(0, 2), 0, Piece.Water), route[0]);
        // Patlamayla kırılan kaynak da parsele gider; renkli çizgi kendi rengini götürür; bomba gitmez.
        Assert.AreEqual((new Vector2Int(3, 2), 1, Piece.Light), route[1]);
        Assert.AreEqual((new Vector2Int(7, 2), 3, Piece.Seed), route[2]);
    }

    [Test]
    public void TrashFliesOnlyWhenItReachesThePlot()
    {
        Assert.AreEqual(1, Flights.Route(new[] { P(2, Piece.Trash) }, false).Count);
        Assert.AreEqual(Piece.Trash, Flights.Route(new[] { P(2, Piece.Trash) }, false)[0].color);
        Assert.AreEqual(0, Flights.Route(new[] { P(2, Piece.Trash, true) }, false).Count);
        Assert.AreEqual(0, Flights.Route(new[] { P(2, Piece.Trash) }, true).Count);
    }

    // [parsel, tür]: tür 0 çöp (sildiği ikon sayısı), 1-4 kaynaklar (kullanılan miktar).
    private static int[,] Wanted(int plot, Piece kind, int amount)
    {
        var wanted = new int[Garden.PlotCount, 5];
        wanted[plot, kind == Piece.Trash ? 0 : (int)kind] = amount;
        return wanted;
    }

    [Test]
    public void OnlyWhatThePlotUsesFlies()
    {
        var pieces = new[] { P(0, Piece.Water), P(1, Piece.Water), P(0, Piece.Light) };
        // Parsel 1 iki sudan birini kullandı, ışığı hiç istemedi.
        var route = Flights.Route(pieces, false, Wanted(0, Piece.Water, 1), 1);
        Assert.AreEqual(1, route.Count);
        Assert.AreEqual(Piece.Water, route[0].color);
        // Güneş paneli: her taş iki birim götürür; 3 birim için iki taş uçar.
        Assert.AreEqual(2, Flights.Route(new[] { P(0, Piece.Seed), P(1, Piece.Seed), P(0, Piece.Seed) }, false, Wanted(0, Piece.Seed, 3), 2).Count);
    }

    [Test]
    public void TrashFliesOnlyWhenItRemovedSomething()
    {
        var trash = new[] { P(2, Piece.Trash), P(3, Piece.Trash) };
        Assert.AreEqual(0, Flights.Route(trash, false, Wanted(1, Piece.Trash, 0), 1).Count);
        Assert.AreEqual(1, Flights.Route(trash, false, Wanted(1, Piece.Trash, 1), 1).Count);
    }

    [Test]
    public void PlotWaitsForItsLastFlight()
    {
        var lag = new PlotLag(4);
        Assert.IsFalse(lag.Holding(1));
        lag.Launch(1); lag.Launch(1);
        Assert.IsTrue(lag.Holding(1));
        Assert.IsFalse(lag.Land(1));
        Assert.IsTrue(lag.Holding(1));
        Assert.IsTrue(lag.Land(1));
        Assert.IsFalse(lag.Holding(1));
        // Fazladan iniş (bölüm bitince temizlenmiş) sayacı eksiye düşürmez.
        Assert.IsFalse(lag.Land(1));
        lag.Launch(2); lag.Clear();
        Assert.IsFalse(lag.Holding(2));
    }
}
