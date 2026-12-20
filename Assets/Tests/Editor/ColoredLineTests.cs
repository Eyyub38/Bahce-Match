using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ColoredLineTests
{
    private static Vector2Int C(int x, int y) => new Vector2Int(x, y);

    // (x + y) % 3 deseni su, ışık, gübre; tohum yok: tohum dizileri desene karışmaz.
    private static BoardState Filler()
    {
        var board = new BoardState();
        var kinds = new[] { Piece.Water, Piece.Light, Piece.Fertilizer };
        for (int y = 0; y < BoardState.Size; y++)
        for (int x = 0; x < BoardState.Size; x++)
            board[C(x, y)] = kinds[(x + y) % 3];
        return board;
    }

    [Test]
    public void LinePiecesCarryAColor()
    {
        Assert.AreEqual(Piece.RowLight, PieceKinds.Line(true, Piece.Light));
        Assert.AreEqual(Piece.ColumnSeed, PieceKinds.Line(false, Piece.Seed));
        Assert.AreEqual(Piece.Water, Piece.RowWater.MatchColor());
        Assert.AreEqual(Piece.Fertilizer, Piece.ColumnFertilizer.MatchColor());
        Assert.AreEqual(Piece.Trash, Piece.Trash.MatchColor());
        Assert.AreEqual(Piece.Empty, Piece.Bomb.MatchColor());
        Assert.IsTrue(Piece.RowWater.IsReward());
        Assert.IsFalse(Piece.RowWater.FiresOnSwap());
        Assert.IsTrue(Piece.Bomb.FiresOnSwap());
    }

    [Test]
    public void LineMatchesItsColor()
    {
        var board = Filler();
        board[C(1, 4)] = board[C(2, 4)] = Piece.Seed;
        board[C(3, 4)] = Piece.RowSeed;
        CollectionAssert.AreEquivalent(new[] { C(1, 4), C(2, 4), C(3, 4) }, MatchFinder.Find(board).Select(p => p.Cell));
    }

    [Test]
    public void MovingALineAloneIsNotAMove()
    {
        var board = Filler();
        board[C(3, 4)] = Piece.RowSeed;
        Assert.IsFalse(MatchFinder.WouldMatch(board, C(3, 4), C(3, 3)));
        Assert.IsFalse(MatchFinder.WouldMatch(board, C(3, 4), C(4, 4)));
    }

    [Test]
    public void MovingALineIntoItsColorIsAMove()
    {
        var board = Filler();
        board[C(1, 4)] = board[C(2, 4)] = Piece.Seed;
        board[C(3, 5)] = Piece.RowSeed;
        Assert.IsTrue(MatchFinder.WouldMatch(board, C(3, 5), C(3, 4)));
        Assert.IsTrue(MatchFinder.HasResourceMove(board));
        Assert.IsTrue(MatchFinder.TryFindMove(board, out var a, out var b));
        CollectionAssert.AreEquivalent(new[] { C(3, 4), C(3, 5) }, new[] { a, b });
        CollectionAssert.AreEquivalent(new[] { C(1, 4), C(2, 4), C(3, 5) }, MatchFinder.HintMembers(board, a, b));
    }

    [Test]
    public void MatchedRowLineClearsItsRow()
    {
        var board = Filler();
        board[C(1, 4)] = board[C(2, 4)] = Piece.Seed;
        board[C(3, 4)] = Piece.RowSeed;
        var cleared = Blast.Expand(board, MatchFinder.Find(board));
        CollectionAssert.AreEquivalent(Enumerable.Range(0, 8).Select(x => C(x, 4)), cleared.Select(p => p.Cell));
    }

    [Test]
    public void MatchedColumnLineClearsItsColumn()
    {
        var board = Filler();
        board[C(5, 1)] = board[C(5, 2)] = Piece.Seed;
        board[C(5, 3)] = Piece.ColumnSeed;
        var cleared = Blast.Expand(board, MatchFinder.Find(board));
        CollectionAssert.AreEquivalent(Enumerable.Range(0, 8).Select(y => C(5, y)), cleared.Select(p => p.Cell));
    }

    [Test]
    public void FourLeavesALineOfItsColor()
    {
        var board = Filler();
        foreach (var x in new[] { 1, 2, 3, 4 }) board[C(x, 2)] = Piece.Seed;
        foreach (var y in new[] { 3, 4, 5, 6 }) board[C(6, y)] = Piece.Seed;
        CollectionAssert.AreEquivalent(new[] { (C(1, 2), Piece.RowSeed), (C(6, 3), Piece.ColumnSeed) }, MatchFinder.FindSpecials(board, null));
    }

    [Test]
    public void ColorBlastSwappedWithLineTargetsItsColor()
    {
        var board = Filler();
        board[C(3, 3)] = Piece.ColorBlast;
        board[C(4, 3)] = Piece.RowLight;
        var cleared = Blast.Resolve(board, new[] { (C(3, 3), Piece.RowLight) });
        // Bütün ışıklar ve ışık satır taşı; satır taşı zincirle 3. satırı da kırar.
        Assert.IsTrue(cleared.Where(p => p.Cell.y != 3).All(p => p.Kind == Piece.Light));
        Assert.AreEqual(8, cleared.Count(p => p.Cell.y == 3));
    }

    [Test]
    public void HarvestLineTakesMostCommonColor()
    {
        var board = Filler();
        // Desende ışık 22, su 21, gübre 21.
        Assert.AreEqual(Piece.RowLight, BoardResolver.Colorize(board, Piece.RowBlast));
        Assert.AreEqual(Piece.ColumnLight, BoardResolver.Colorize(board, Piece.ColumnBlast));
        Assert.AreEqual(Piece.Bomb, BoardResolver.Colorize(board, Piece.Bomb));
    }

    [Test]
    public void PlacedLineNeverCompletesAMatch()
    {
        // Üst sırada iki su: 2. sütuna düşen su satır taşı (2, 7)'ye konarsa hazır üçlü olur.
        var board = Filler();
        board[C(0, 7)] = board[C(1, 7)] = Piece.Water;
        board[C(2, 7)] = Piece.Seed;
        Assert.IsEmpty(MatchFinder.Find(board));
        Assert.IsTrue(BoardResolver.PlaceReward(board, 2, Piece.RowWater));
        Assert.AreNotEqual(Piece.RowWater, board[C(2, 7)]);
        Assert.IsEmpty(MatchFinder.Find(board));
        Assert.AreEqual(1, Enumerable.Range(0, 64).Count(i => board[C(i % 8, i / 8)] == Piece.RowWater));
    }

    [Test]
    public void RebuildNeverLeavesAReadyMatchWithLines()
    {
        for (int seed = 0; seed < 20; seed++)
        {
            var old = new BoardState();
            foreach (var x in new[] { 0, 2, 4, 6 }) old[C(x, 0)] = Piece.RowWater;
            var board = new BoardResolver(seed).Rebuild(old);
            Assert.IsEmpty(MatchFinder.Find(board), $"seed {seed}");
            Assert.IsTrue(MatchFinder.HasResourceMove(board), $"seed {seed}");
            foreach (var x in new[] { 0, 2, 4, 6 }) Assert.AreEqual(Piece.RowWater, board[C(x, 0)]);
        }
    }

    [Test]
    public void LineColorFeedsPlotAndTools()
    {
        var garden = new Garden(3, null);
        garden.ApplyWave(new[] { new ClearedPiece(C(0, 0), Piece.RowSeed, true) });
        Assert.AreEqual(1, garden[0].Seeds);
        Assert.IsTrue(ToolBar.Fills(ToolKind.Hose, Piece.ColumnWater.MatchColor()));
        var bar = new ToolBar(ToolKind.Hose, 12);
        bar.Add(new[] { new ClearedPiece(C(0, 0), Piece.ColumnWater) });
        Assert.AreEqual(1, bar.Fill);
    }
}
