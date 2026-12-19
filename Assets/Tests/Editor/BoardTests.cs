using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BoardTests
{
    private static Piece[] Snapshot(BoardState board)
    {
        return Enumerable.Range(0, BoardState.Size * BoardState.Size)
            .Select(i => board[new Vector2Int(i % BoardState.Size, i / BoardState.Size)]).ToArray();
    }

    [Test]
    public void GeneratedOpeningsAreFullStableAndPlayable()
    {
        for (int seed = 0; seed < 128; seed++)
        {
            var board = new BoardResolver(seed).CreateOpening();
            CollectionAssert.DoesNotContain(Snapshot(board), Piece.Empty);
            Assert.IsEmpty(MatchFinder.Find(board), $"Hazır eşleşme, seed {seed}");
            Assert.IsTrue(MatchFinder.TryFindMove(board, out var a, out var b), $"Hamle yok, seed {seed}");
            var before = Snapshot(board);
            var hint = MatchFinder.HintMembers(board, a, b);
            CollectionAssert.AreEqual(before, Snapshot(board));
            board.Swap(a, b);
            var hits = MatchFinder.Find(board);
            Assert.GreaterOrEqual(hits.Count, 3);
            CollectionAssert.AreEquivalent(hits.Select(hit => hit.Cell == a ? b : hit.Cell == b ? a : hit.Cell), hint);
        }
    }

    [Test]
    public void SameSeedReplaysOpeningAndRefill()
    {
        var first = new BoardResolver(314);
        var repeat = new BoardResolver(314);
        var a = first.CreateOpening();
        var b = repeat.CreateOpening();
        CollectionAssert.AreEqual(Snapshot(a), Snapshot(b));
        CollectionAssert.AreNotEqual(Snapshot(a), Snapshot(new BoardResolver(315).CreateOpening()));
        a[Vector2Int.zero] = b[Vector2Int.zero] = Piece.Empty;
        first.CollapseAndFill(a);
        repeat.CollapseAndFill(b);
        CollectionAssert.AreEqual(Snapshot(a), Snapshot(b));
    }

    [Test]
    public void DisabledKindsNeverAppearInOpeningOrRefill()
    {
        var resolver = new BoardResolver(917, water: 0, light: 1, fertilizer: 0, seeds: 100);
        Assert.IsFalse(resolver.UsingFallbackWeights);
        for (int test = 0; test < 64; test++)
        {
            var board = resolver.CreateOpening();
            Assert.IsEmpty(MatchFinder.Find(board));
            Assert.IsTrue(MatchFinder.HasMove(board));
            Assert.IsTrue(Snapshot(board).All(p => p == Piece.Light || p == Piece.Seed));
            board[Vector2Int.zero] = Piece.Empty;
            resolver.CollapseAndFill(board);
            Assert.IsTrue(Snapshot(board).All(p => p == Piece.Light || p == Piece.Seed));
        }
    }

    [Test]
    public void RefillUsesRelativeWeightsAndAllowsCascades()
    {
        var resolver = new BoardResolver(937, water: 5, light: 3, fertilizer: 1, seeds: 1);
        var counts = new int[5];
        int matches = 0;
        for (int test = 0; test < 200; test++)
        {
            var board = new BoardState();
            resolver.CollapseAndFill(board);
            if (MatchFinder.Find(board).Count > 0) matches++;
            foreach (var piece in Snapshot(board)) counts[(int)piece]++;
        }
        const double total = 200 * BoardState.Size * BoardState.Size;
        Assert.AreEqual(0, counts[(int)Piece.Empty]);
        Assert.AreEqual(0.5, counts[(int)Piece.Water] / total, 0.02);
        Assert.AreEqual(0.3, counts[(int)Piece.Light] / total, 0.02);
        Assert.AreEqual(0.1, counts[(int)Piece.Fertilizer] / total, 0.02);
        Assert.AreEqual(0.1, counts[(int)Piece.Seed] / total, 0.02);
        Assert.Greater(matches, 0);
    }

    [Test]
    public void ImpossibleDistributionFallsBackToEqualWeights()
    {
        foreach (int water in new[] { 0, 1 })
        {
            var resolver = new BoardResolver(42, water, 0, 0, 0);
            Assert.IsTrue(resolver.UsingFallbackWeights);
            CollectionAssert.AreEqual(Snapshot(new BoardResolver(42).CreateOpening()),
                Snapshot(resolver.CreateOpening()));
        }
    }

    [Test]
    public void CornerHasOnlyTwoNeighbours()
    {
        var board = OpeningBoard.Create();
        var corner = Vector2Int.zero;
        Assert.IsTrue(board.CanSwap(corner, Vector2Int.up));
        Assert.IsTrue(board.CanSwap(corner, Vector2Int.right));
        Assert.IsFalse(board.CanSwap(corner, Vector2Int.left));
        Assert.IsFalse(board.CanSwap(corner, Vector2Int.down));
        Assert.IsFalse(board.CanSwap(corner, Vector2Int.one));
        Assert.IsFalse(board.CanSwap(corner, Vector2Int.right * 2));
        Assert.IsFalse(board.CanSwap(corner, corner));
    }

    [Test]
    public void ProbesAndUndoPreserveTheBoard()
    {
        var board = OpeningBoard.Create();
        var before = Snapshot(board);
        Assert.IsEmpty(MatchFinder.Find(board));
        Assert.IsTrue(MatchFinder.HasMove(board));
        Assert.IsFalse(MatchFinder.WouldMatch(board, Vector2Int.zero, Vector2Int.up));
        board.Swap(Vector2Int.right, Vector2Int.zero);
        board.Swap(Vector2Int.zero, Vector2Int.right);
        CollectionAssert.AreEqual(before, Snapshot(board));
        board[Vector2Int.zero] = Piece.Empty;
        CollectionAssert.AreEqual(before.Skip(1), Snapshot(board).Skip(1));
    }

    [Test]
    public void CrossingLinesCountTheCentreOnceAndIgnoreEmptyCells()
    {
        var board = new BoardState();
        for (int i = 0; i < 3; i++)
        {
            board[new Vector2Int(1, i)] = Piece.Seed;
            board[new Vector2Int(i, 2)] = Piece.Seed;
        }
        var hits = MatchFinder.Find(board);
        Assert.AreEqual(5, hits.Count);
        Assert.AreEqual(5, hits.Select(p => p.Cell).Distinct().Count());
    }

    [Test]
    public void OpeningSwapGivesSplitWaterThenLightInFirstPlot()
    {
        var board = OpeningBoard.Create();
        var resolver = new BoardResolver(OpeningBoard.Seed);
        var from = new Vector2Int(2, 0);
        Assert.IsTrue(MatchFinder.WouldMatch(board, from, from + Vector2Int.up));
        board.Swap(from, from + Vector2Int.up);

        for (int wave = 0; wave < 2; wave++)
        {
            var hits = MatchFinder.Find(board);
            Assert.AreEqual(3, hits.Count);
            Assert.IsTrue(hits.All(p => p.Kind == (wave == 0 ? Piece.Water : Piece.Light)));
            CollectionAssert.AreEqual(wave == 0 ? new[] { 0, 1, 1 } : new[] { 0, 0, 0 },
                hits.Select(p => p.Cell.x / 2));
            foreach (var hit in hits) board[hit.Cell] = Piece.Empty;
            resolver.CollapseAndFill(board);
        }

        Assert.IsEmpty(MatchFinder.Find(board));
        Assert.IsTrue(MatchFinder.HasMove(board));
        CollectionAssert.DoesNotContain(Snapshot(board), Piece.Empty);
    }

    [Test]
    public void HintHighlightsOriginalWaterCellsAndLeavesOpeningUnchanged()
    {
        var board = OpeningBoard.Create();
        var before = Snapshot(board);
        var cells = MatchFinder.HintMembers(board, new Vector2Int(2, 0), new Vector2Int(2, 1));
        CollectionAssert.AreEquivalent(new[] {
            new Vector2Int(1, 1), new Vector2Int(2, 0), new Vector2Int(3, 1)
        }, cells);
        Assert.IsTrue(cells.All(p => board[p] == Piece.Water));
        Assert.IsEmpty(MatchFinder.HintMembers(board, Vector2Int.zero, Vector2Int.one));
        CollectionAssert.AreEqual(before, Snapshot(board));
    }

    [Test]
    public void HintIncludesBothSidesOfDoubleMatch()
    {
        var board = new BoardState();
        var a = new Vector2Int(1, 0);
        var b = new Vector2Int(1, 1);
        for (int x = 0; x < 3; x++)
        {
            board[new Vector2Int(x, 0)] = x == 1 ? Piece.Seed : Piece.Water;
            board[new Vector2Int(x, 1)] = x == 1 ? Piece.Water : Piece.Seed;
        }
        var before = Snapshot(board);
        var members = MatchFinder.HintMembers(board, a, b);
        Assert.AreEqual(6, members.Distinct().Count());
        CollectionAssert.Contains(members, a);
        CollectionAssert.Contains(members, b);
        CollectionAssert.AreEqual(before, Snapshot(board));
    }

    [Test]
    public void ShufflePreservesCountsAndFindsPlayableLayout()
    {
        var board = new BoardState();
        for (int x = 0; x < BoardState.Size; x++)
        for (int y = 0; y < BoardState.Size; y++)
            board[new Vector2Int(x, y)] = (Piece)(1 + (x + y) % 4);

        var before = Snapshot(board);
        Assert.IsFalse(MatchFinder.HasMove(board));
        Assert.IsFalse(MatchFinder.TryFindMove(board, out _, out _));
        Assert.IsTrue(new BoardResolver(42).TryShuffle(board));
        Assert.IsEmpty(MatchFinder.Find(board));
        Assert.IsTrue(MatchFinder.HasMove(board));
        Assert.IsTrue(MatchFinder.TryFindMove(board, out var a, out var b));
        Assert.GreaterOrEqual(MatchFinder.HintMembers(board, a, b).Count, 3);
        CollectionAssert.AreEquivalent(before, Snapshot(board));
    }
}
