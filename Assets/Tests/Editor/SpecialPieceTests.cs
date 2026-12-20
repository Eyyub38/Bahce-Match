using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SpecialPieceTests
{
    private static Vector2Int C(int x, int y) => new Vector2Int(x, y);

    // (x + y) % 3 deseni, tohumsuz: diziler tohumla kurulur ve desene karışmaz.
    private static BoardState Filler()
    {
        var board = new BoardState();
        var kinds = new[] { Piece.Water, Piece.Light, Piece.Fertilizer };
        for (int y = 0; y < BoardState.Size; y++)
        for (int x = 0; x < BoardState.Size; x++)
            board[C(x, y)] = kinds[(x + y) % 3];
        return board;
    }

    private static BoardState With(Piece kind, params Vector2Int[] cells)
    {
        var board = Filler();
        foreach (var cell in cells) board[cell] = kind;
        return board;
    }

    [Test]
    public void HorizontalFourMakesRowBlastAtMovedCell()
    {
        var board = With(Piece.Seed, C(1, 2), C(2, 2), C(3, 2), C(4, 2));
        CollectionAssert.AreEqual(new[] { (C(3, 2), Piece.RowBlast) }, MatchFinder.FindSpecials(board, new[] { C(3, 2), C(3, 3) }));
    }

    [Test]
    public void VerticalFourMakesColumnBlastAtBottom()
    {
        var board = With(Piece.Seed, C(5, 3), C(5, 4), C(5, 5), C(5, 6));
        CollectionAssert.AreEqual(new[] { (C(5, 3), Piece.ColumnBlast) }, MatchFinder.FindSpecials(board, null));
        Assert.IsTrue(Piece.ColumnBlast.IsReward());
    }

    [Test]
    public void FiveMakesColorBlast()
    {
        var board = With(Piece.Seed, C(0, 0), C(1, 0), C(2, 0), C(3, 0), C(4, 0));
        CollectionAssert.AreEqual(new[] { (C(0, 0), Piece.ColorBlast) }, MatchFinder.FindSpecials(board, null));
    }

    [Test]
    public void TShapeMakesNothing()
    {
        var board = With(Piece.Seed, C(2, 4), C(3, 4), C(4, 4), C(3, 3), C(3, 2));
        Assert.AreEqual(5, MatchFinder.Find(board).Count(p => p.Kind == Piece.Seed));
        CollectionAssert.IsEmpty(MatchFinder.FindSpecials(board, null));
    }

    [Test]
    public void TrashFourMakesNothing()
    {
        var board = With(Piece.Trash, C(1, 6), C(2, 6), C(3, 6), C(4, 6));
        CollectionAssert.IsEmpty(MatchFinder.FindSpecials(board, null));
    }

    [Test]
    public void CrossingFoursTakeDifferentCells()
    {
        // Yatay 4 ve dikey 5 (1, 1)'de kesişir: renk taşı önce seçer.
        var board = With(Piece.Seed, C(0, 1), C(1, 1), C(2, 1), C(3, 1), C(1, 0), C(1, 2), C(1, 3), C(1, 4));
        var specials = MatchFinder.FindSpecials(board, new[] { C(1, 1) });
        CollectionAssert.AreEquivalent(new[] { (C(1, 1), Piece.ColorBlast), (C(0, 1), Piece.RowBlast) }, specials);
    }

    [Test]
    public void ColumnBlastClearsColumn()
    {
        var board = Filler();
        board[C(6, 2)] = Piece.ColumnBlast;
        var cleared = Blast.Resolve(board, new[] { C(6, 2) });
        CollectionAssert.AreEquivalent(Enumerable.Range(0, 8).Select(y => C(6, y)), cleared.Select(p => p.Cell));
    }
}
