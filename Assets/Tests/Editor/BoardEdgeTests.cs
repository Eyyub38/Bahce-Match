using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BoardEdgeTests
{
    private static Vector2Int C(int x, int y) => new Vector2Int(x, y);

    [Test]
    public void RebuildKeepsRewardsInPlace()
    {
        var resolver = new BoardResolver(7);
        var old = resolver.CreateOpening();
        old[C(2, 5)] = Piece.Bomb;
        old[C(6, 0)] = Piece.ColorBlast;
        var board = resolver.Rebuild(old);
        Assert.AreEqual(Piece.Bomb, board[C(2, 5)]);
        Assert.AreEqual(Piece.ColorBlast, board[C(6, 0)]);
        Assert.IsEmpty(MatchFinder.Find(board));
        Assert.IsTrue(MatchFinder.HasResourceMove(board));
    }

    [Test]
    public void RewardInFullColumnGoesToSiblingColumn()
    {
        var board = new BoardResolver(3).CreateOpening();
        for (int y = 0; y < BoardState.Size; y++) board[C(3, y)] = Piece.RowBlast;
        Assert.IsTrue(BoardResolver.PlaceReward(board, 3, Piece.Bomb));
        Assert.AreEqual(Piece.Bomb, board[C(2, 7)]);
    }

    [Test]
    public void RewardFindsAnyColumnWhenPlotIsFull()
    {
        var board = new BoardResolver(3).CreateOpening();
        for (int x = 2; x <= 3; x++)
        for (int y = 0; y < BoardState.Size; y++) board[C(x, y)] = Piece.RowBlast;
        Assert.IsTrue(BoardResolver.PlaceReward(board, 3, Piece.Bomb));
        Assert.AreEqual(Piece.Bomb, board[C(4, 7)]);
    }

    [Test]
    public void ChainedColorBlastIgnoresCellsAlreadyHit()
    {
        // Satır 0'da 6 ışık; satır 1-7'de 29 su, 27 ışık. Tahtanın tamamında ışık bol,
        // satır taşının kırdıkları dışında su bol: renk taşı suyu silmeli.
        var board = new BoardState();
        for (int y = 1; y < BoardState.Size; y++)
        for (int x = 0; x < BoardState.Size; x++)
            board[C(x, y)] = (x + y) % 2 == 0 ? Piece.Water : Piece.Light;
        board[C(0, 1)] = Piece.Water;
        board[C(0, 0)] = Piece.RowBlast;
        board[C(1, 0)] = Piece.ColorBlast;
        for (int x = 2; x < BoardState.Size; x++) board[C(x, 0)] = Piece.Light;

        var cleared = Blast.Resolve(board, new[] { C(0, 0) });
        Assert.AreEqual(8 + 29, cleared.Count);
        Assert.IsTrue(cleared.Where(p => p.Cell.y > 0).All(p => p.Kind == Piece.Water));
    }
}
