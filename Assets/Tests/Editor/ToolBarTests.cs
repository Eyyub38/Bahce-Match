using NUnit.Framework;
using UnityEngine;

public class ToolBarTests
{
    private static ClearedPiece P(Piece kind, bool blasted = false) => new ClearedPiece(Vector2Int.zero, kind, blasted);

    [Test]
    public void ShovelFillsWithFertilizerOnly()
    {
        var bar = new ToolBar(ToolKind.Shovel, 9);
        bar.Add(new[] { P(Piece.Fertilizer), P(Piece.Fertilizer), P(Piece.Water), P(Piece.Seed) });
        Assert.AreEqual(2, bar.Fill);
        Assert.IsFalse(bar.Ready);
    }

    [Test]
    public void HoseFillsWithWater()
    {
        var bar = new ToolBar(ToolKind.Hose, 12);
        bar.Add(new[] { P(Piece.Water), P(Piece.Light), P(Piece.Water), P(Piece.Water) });
        Assert.AreEqual(3, bar.Fill);
    }

    [Test]
    public void BlastedAndCascadePiecesCount()
    {
        var bar = new ToolBar(ToolKind.Hose, 12);
        bar.Add(new[] { P(Piece.Water, true), P(Piece.Bomb, true) });
        bar.Add(new[] { P(Piece.Water) });
        Assert.AreEqual(2, bar.Fill);
    }

    [Test]
    public void TrashNeverFills()
    {
        var bar = new ToolBar(ToolKind.Shovel, 9);
        bar.Add(new[] { P(Piece.Trash), P(Piece.Trash), P(Piece.RowBlast) });
        Assert.AreEqual(0, bar.Fill);
    }

    [Test]
    public void BarCapsAndResets()
    {
        var bar = new ToolBar(ToolKind.Shovel, 3);
        bar.Add(new[] { P(Piece.Fertilizer), P(Piece.Fertilizer), P(Piece.Fertilizer), P(Piece.Fertilizer) });
        Assert.AreEqual(3, bar.Fill);
        Assert.IsTrue(bar.Ready);
        bar.Reset();
        Assert.AreEqual(0, bar.Fill);
        bar.FillUp();
        Assert.IsTrue(bar.Ready);
    }
}
