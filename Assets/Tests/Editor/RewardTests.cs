using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RewardTests
{
    private static Vector2Int C(int x, int y) => new Vector2Int(x, y);

    // (x + y) % 3 deseni: hazır eşleşme yok.
    private static BoardState Filler()
    {
        var board = new BoardState();
        var kinds = new[] { Piece.Water, Piece.Light, Piece.Fertilizer };
        for (int y = 0; y < BoardState.Size; y++)
        for (int x = 0; x < BoardState.Size; x++)
            board[C(x, y)] = kinds[(x + y) % 3];
        return board;
    }

    private static Vector2Int[] Cells(List<ClearedPiece> pieces) => pieces.Select(p => p.Cell).ToArray();

    [Test]
    public void RewardPiecesNeverMatch()
    {
        var board = Filler();
        for (int x = 0; x < 3; x++) board[C(x, 4)] = Piece.RowBlast;
        for (int y = 0; y < 3; y++) board[C(6, y)] = Piece.Bomb;
        Assert.IsEmpty(MatchFinder.Find(board));
        Assert.IsTrue(Piece.Bomb.IsReward());
        Assert.IsFalse(Piece.Seed.IsReward());
    }

    [Test]
    public void SwapWithRewardIsAlwaysValid()
    {
        var board = Filler();
        board[C(3, 3)] = Piece.Bomb;
        Assert.IsTrue(MatchFinder.WouldMatch(board, C(3, 3), C(4, 3)));
        Assert.IsTrue(MatchFinder.WouldMatch(board, C(3, 2), C(3, 3)));
        board[C(4, 3)] = Piece.Bomb;
        Assert.IsTrue(MatchFinder.WouldMatch(board, C(3, 3), C(4, 3)));
        Assert.IsFalse(MatchFinder.WouldMatch(board, C(3, 3), C(5, 3)));
    }

    [Test]
    public void RowBlastClearsWholeRow()
    {
        var board = Filler();
        board[C(2, 5)] = Piece.RowBlast;
        var cleared = Blast.Resolve(board, new[] { C(2, 5) });
        CollectionAssert.AreEquivalent(Enumerable.Range(0, 8).Select(x => C(x, 5)), Cells(cleared));
        Assert.AreEqual(Piece.RowBlast, cleared.Single(p => p.Cell == C(2, 5)).Kind);
        Assert.AreEqual(Piece.Fertilizer, cleared.Single(p => p.Cell == C(0, 5)).Kind);
    }

    [Test]
    public void BombClearsClippedSquare()
    {
        var board = Filler();
        board[C(0, 0)] = Piece.Bomb;
        CollectionAssert.AreEquivalent(new[] { C(0, 0), C(1, 0), C(0, 1), C(1, 1) },
            Cells(Blast.Resolve(board, new[] { C(0, 0) })));
        board[C(4, 4)] = Piece.Bomb;
        Assert.AreEqual(9, Blast.Resolve(board, new[] { C(4, 4) }).Count);
    }

    [Test]
    public void BlastChainsIntoRewards()
    {
        var board = Filler();
        board[C(1, 3)] = Piece.RowBlast;
        board[C(6, 3)] = Piece.Bomb;
        var cleared = Cells(Blast.Resolve(board, new[] { C(1, 3) }));
        Assert.AreEqual(8 + 6, cleared.Length);
        CollectionAssert.Contains(cleared, C(7, 4));
        CollectionAssert.Contains(cleared, C(5, 2));
        Assert.AreEqual(cleared.Length, cleared.Distinct().Count());

        board = Filler();
        board[C(0, 6)] = Piece.RowBlast;
        board[C(7, 6)] = Piece.RowBlast;
        Assert.AreEqual(8, Blast.Resolve(board, new[] { C(0, 6) }).Count);
    }

    // Filler sayıları: ışık 22, su 21, gübre 21.
    private static (Vector2Int, Piece)[] Swap(Vector2Int cell, Piece target) => new[] { (cell, target) };

    [Test]
    public void ColorBlastNeverMatches()
    {
        var board = Filler();
        for (int x = 0; x < 3; x++) board[C(x, 4)] = Piece.ColorBlast;
        Assert.IsEmpty(MatchFinder.Find(board));
        Assert.IsTrue(Piece.ColorBlast.IsReward());
    }

    [Test]
    public void ColorBlastClearsSwappedColor()
    {
        var board = Filler();
        board[C(3, 3)] = Piece.ColorBlast;
        var cleared = Blast.Resolve(board, Swap(C(3, 3), Piece.Light));
        Assert.AreEqual(22 + 1, cleared.Count);
        Assert.IsTrue(cleared.All(p => p.Blasted));
        Assert.IsTrue(cleared.All(p => p.Kind == Piece.Light || p.Cell == C(3, 3)));
    }

    [Test]
    public void ColorBlastWithTrashClearsAllTrash()
    {
        var board = Filler();
        board[C(0, 0)] = Piece.Trash;
        board[C(5, 5)] = Piece.Trash;
        board[C(2, 2)] = Piece.ColorBlast;
        CollectionAssert.AreEquivalent(new[] { C(0, 0), C(2, 2), C(5, 5) },
            Cells(Blast.Resolve(board, Swap(C(2, 2), Piece.Trash))));
    }

    [Test]
    public void ChainedColorBlastClearsMostCommonColor()
    {
        var board = Filler();
        board[C(0, 1)] = Piece.RowBlast;
        board[C(4, 1)] = Piece.ColorBlast;
        var cleared = Blast.Resolve(board, new[] { C(0, 1) });
        // Işık 21, su 21, gübre 20: eşitlikte su. Satır 1 (8) + satır dışındaki 19 su.
        Assert.AreEqual(27, cleared.Count);
        Assert.IsTrue(cleared.All(p => p.Cell.y == 1 || p.Kind == Piece.Water));
    }

    [Test]
    public void TwoColorBlastsSwap()
    {
        var board = Filler();
        board[C(3, 3)] = Piece.ColorBlast;
        board[C(4, 3)] = Piece.ColorBlast;
        // Su 20, ışık 21, gübre 21: eşitlikte ışık.
        var cleared = Blast.Resolve(board, new[] { (C(3, 3), Piece.ColorBlast), (C(4, 3), Piece.ColorBlast) });
        Assert.AreEqual(21 + 2, cleared.Count);
        Assert.IsTrue(cleared.All(p => p.Kind == Piece.Light || p.Kind == Piece.ColorBlast));
    }

    [Test]
    public void ColorBlastWithRowBlastFiresBoth()
    {
        var board = Filler();
        board[C(3, 3)] = Piece.ColorBlast;
        board[C(4, 3)] = Piece.RowBlast;
        var cleared = Blast.Resolve(board, new[] { (C(3, 3), Piece.RowBlast), (C(4, 3), Piece.ColorBlast) });
        // Su 20, ışık 21, gübre 21 → ışık. Satır 3 (8) + satır dışındaki 19 ışık.
        Assert.AreEqual(8 + 19, cleared.Count);
        Assert.IsTrue(cleared.All(p => p.Cell.y == 3 || p.Kind == Piece.Light));
    }

    [Test]
    public void ColorBlastWithoutResourcesClearsOnlyItself()
    {
        var board = new BoardState();
        for (int y = 0; y < BoardState.Size; y++)
        for (int x = 0; x < BoardState.Size; x++)
            board[C(x, y)] = Piece.Trash;
        board[C(0, 0)] = Piece.ColorBlast;
        CollectionAssert.AreEqual(new[] { C(0, 0) }, Cells(Blast.Resolve(board, new[] { C(0, 0) })));
    }

    [Test]
    public void RewardDropsOnTopOfRefill()
    {
        var board = Filler();
        board[C(3, 2)] = Piece.Empty;
        board[C(3, 5)] = Piece.Empty;
        var pending = new List<(int column, Piece reward)> { (3, Piece.RowBlast) };
        var falls = new BoardResolver(7).CollapseAndFill(board, pending);
        Assert.AreEqual(Piece.RowBlast, board[C(3, 7)]);
        Assert.IsFalse(board[C(3, 6)].IsReward());
        Assert.IsEmpty(pending);
        // Ödül taşı en üstten, diğer yeni taşın arkasından gelir.
        Assert.AreEqual(C(3, 9), falls.Single(f => f.to == C(3, 7)).from);
    }

    [Test]
    public void RewardWaitsWhenColumnIsFull()
    {
        var board = Filler();
        board[C(5, 0)] = Piece.Empty;
        var pending = new List<(int column, Piece reward)> { (2, Piece.Bomb) };
        new BoardResolver(7).CollapseAndFill(board, pending);
        Assert.AreEqual(1, pending.Count);
        Assert.IsFalse(Enumerable.Range(0, 8).Any(y => board[C(2, y)].IsReward()));
    }

    [Test]
    public void ShuffleKeepsRewardsInPlace()
    {
        var board = new BoardResolver(3).CreateOpening();
        board[C(2, 2)] = Piece.Bomb;
        board[C(6, 7)] = Piece.RowBlast;
        Assert.IsTrue(new BoardResolver(11).TryShuffle(board));
        Assert.AreEqual(Piece.Bomb, board[C(2, 2)]);
        Assert.AreEqual(Piece.RowBlast, board[C(6, 7)]);
        Assert.IsEmpty(MatchFinder.Find(board));
    }

    [Test]
    public void RewardColumnsAreThePlotsClearedColumns()
    {
        var wave = new[] { new ClearedPiece(C(3, 0), Piece.Water), new ClearedPiece(C(3, 1), Piece.Water), new ClearedPiece(C(4, 1), Piece.Light) };
        CollectionAssert.AreEqual(new[] { 3 }, Garden.RewardColumns(1, wave));
        CollectionAssert.AreEqual(new[] { 4 }, Garden.RewardColumns(2, wave));
        wave = new[] { new ClearedPiece(C(2, 0), Piece.Water), new ClearedPiece(C(3, 0), Piece.Water) };
        CollectionAssert.AreEqual(new[] { 2, 3 }, Garden.RewardColumns(1, wave));
        // Test panelinden verilen hasatta dalga yok: iki sütun da aday.
        CollectionAssert.AreEqual(new[] { 6, 7 }, Garden.RewardColumns(3, new ClearedPiece[0]));
    }

    [Test]
    public void PlantRewardsMatchTheGdd()
    {
        PlantDefinition Load(string name) => UnityEditor.AssetDatabase.LoadAssetAtPath<PlantDefinition>($"Assets/Garden/{name}.asset");
        Assert.AreEqual(Piece.Empty, Load("Lettuce").harvestReward);
        Assert.AreEqual(Piece.RowBlast, Load("Sunflower").harvestReward);
        Assert.AreEqual(Piece.Bomb, Load("Tomato").harvestReward);
        Assert.AreEqual(Piece.ColorBlast, Load("Pumpkin").harvestReward);
    }

    [Test]
    public void GardenIgnoresRewardPieces()
    {
        var garden = new Garden(3, null);
        var changes = garden.ApplyWave(new[]
        {
            new ClearedPiece(C(0, 0), Piece.RowBlast),
            new ClearedPiece(C(1, 0), Piece.Seed)
        });
        Assert.AreEqual(PlotChange.None, changes[0]);
        Assert.AreEqual(1, garden[0].Seeds);
    }
}
