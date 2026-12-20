using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TrashTests
{
    private PlantDefinition plant;

    [SetUp]
    public void CreatePlant()
    {
        plant = ScriptableObject.CreateInstance<PlantDefinition>();
        plant.displayName = "Deneme";
        plant.stages = new[]
        {
            new PlantStage
            {
                name = "Filiz",
                needs = new[]
                {
                    new ResourceNeed { kind = Piece.Water, amount = 2 },
                    new ResourceNeed { kind = Piece.Light, amount = 2 }
                }
            },
            new PlantStage { name = "Fide", needs = new[] { new ResourceNeed { kind = Piece.Water, amount = 1 } } }
        };
    }

    [TearDown]
    public void DestroyPlant() => Object.DestroyImmediate(plant);

    private static Vector2Int C(int x, int y) => new Vector2Int(x, y);

    private static int[] Amounts(int water = 0, int light = 0, int seed = 0) => new[] { 0, water, light, 0, seed };

    private Plot Planted()
    {
        var plot = new Plot(3);
        plot.Set(plant, 0);
        return plot;
    }

    [Test]
    public void TrashRemovesLastFilledIcons()
    {
        var plot = Planted();
        plot.Receive(Amounts(water: 1), null);
        plot.Receive(Amounts(light: 1), null);
        plot.Receive(Amounts(water: 1), null);
        plot.Receive(Amounts(), null, 2);
        Assert.AreEqual(1, plot.Filled(Piece.Water));
        Assert.AreEqual(0, plot.Filled(Piece.Light));
        CollectionAssert.AreEqual(new[] { Piece.Water, Piece.Light }, plot.Removed);
        Assert.AreEqual(2, plot.Trashed);
    }

    [Test]
    public void TrashNeverRevertsStage()
    {
        var plot = Planted();
        plot.Set(plant, 1);
        plot.Receive(Amounts(), null, 3);
        Assert.AreEqual(1, plot.StageIndex);
        Assert.AreEqual(0, plot.Filled(Piece.Water));
        Assert.IsEmpty(plot.Removed);
    }

    [Test]
    public void TrashIgnoresEmptyAndAwaitingPlots()
    {
        var plot = new Plot(3);
        plot.Receive(Amounts(seed: 2), null);
        plot.Receive(Amounts(), null, 2);
        Assert.AreEqual(2, plot.Seeds);
        Assert.IsEmpty(plot.Removed);

        plot.Receive(Amounts(seed: 1), null);
        Assert.IsTrue(plot.AwaitingChoice);
        plot.Receive(Amounts(), null, 1);
        Assert.IsTrue(plot.AwaitingChoice);
        Assert.IsEmpty(plot.Removed);
    }

    [Test]
    public void ResourcesApplyBeforeTrash()
    {
        var plot = Planted();
        plot.Receive(Amounts(water: 2, light: 1), null);
        Assert.AreEqual(PlotChange.Grew, plot.Receive(Amounts(light: 1), null, 1));
        Assert.AreEqual(1, plot.StageIndex);
        Assert.IsEmpty(plot.Removed);
    }

    [Test]
    public void GardenCountsMatchedTrashButNotBlasted()
    {
        var garden = new Garden(3, plant);
        garden.Give(1, Piece.Seed, 3);
        garden.Give(1, Piece.Water, 2);
        garden.ApplyWave(new[]
        {
            new ClearedPiece(C(2, 0), Piece.Trash),
            new ClearedPiece(C(3, 0), Piece.Trash, true)
        });
        Assert.AreEqual(1, garden[1].Filled(Piece.Water));
        garden.Give(1, Piece.Trash, 1);
        Assert.AreEqual(0, garden[1].Filled(Piece.Water));
    }

    [Test]
    public void BlastWinsOverMatchForSameCell()
    {
        var matches = new System.Collections.Generic.List<ClearedPiece>
        {
            new ClearedPiece(C(3, 1), Piece.Trash), new ClearedPiece(C(3, 2), Piece.Trash), new ClearedPiece(C(3, 3), Piece.Trash)
        };
        var blast = new System.Collections.Generic.List<ClearedPiece>
        {
            new ClearedPiece(C(3, 2), Piece.Trash, true), new ClearedPiece(C(3, 3), Piece.Trash, true), new ClearedPiece(C(4, 3), Piece.Bomb, true)
        };
        var merged = Blast.Merge(matches, blast);
        Assert.AreEqual(4, merged.Count);
        Assert.IsFalse(merged.Single(p => p.Cell == C(3, 1)).Blasted);
        Assert.IsTrue(merged.Single(p => p.Cell == C(3, 2)).Blasted);
        Assert.IsTrue(merged.Single(p => p.Cell == C(3, 3)).Blasted);
    }

    [Test]
    public void ResolverDrawsTrashOnlyWithWeight()
    {
        bool Has(BoardState board) => Enumerable.Range(0, 64).Any(i => board[C(i % 8, i / 8)] == Piece.Trash);
        Assert.IsTrue(Enumerable.Range(0, 8).Any(s => Has(new BoardResolver(s, 25, 25, 25, 25, 20).CreateOpening())));
        Assert.IsFalse(Enumerable.Range(0, 16).Any(s => Has(new BoardResolver(s, 25, 25, 25, 25).CreateOpening())));
        Assert.IsFalse(Piece.Trash.IsReward());
    }

    // (x + y) % 3 deseni hamlesiz ve eşleşmesizdir.
    private static BoardState Filler()
    {
        var board = new BoardState();
        var kinds = new[] { Piece.Light, Piece.Fertilizer, Piece.Seed };
        for (int y = 0; y < 8; y++)
        for (int x = 0; x < 8; x++)
            board[C(x, y)] = kinds[(x + y) % 3];
        return board;
    }

    private static BoardState WithTrashMove()
    {
        var board = Filler();
        board[C(0, 0)] = board[C(0, 1)] = board[C(1, 2)] = Piece.Trash;
        return board;
    }

    [Test]
    public void HintPrefersResourceMoves()
    {
        var board = WithTrashMove();
        board[C(5, 5)] = board[C(5, 6)] = board[C(6, 7)] = Piece.Water;
        Assert.IsTrue(MatchFinder.TryFindMove(board, out var a, out var b));
        board.Swap(a, b);
        var hits = MatchFinder.Find(board);
        Assert.IsNotEmpty(hits);
        Assert.IsTrue(hits.All(hit => hit.Kind == Piece.Water));
    }

    [Test]
    public void TrashOnlyBoardIsShuffledToAResourceMove()
    {
        // Dört renkli çapraz desen hamlesiz; üç çöp tek bir çöp hamlesi kurar.
        var board = new BoardState();
        for (int y = 0; y < 8; y++)
        for (int x = 0; x < 8; x++)
            board[C(x, y)] = (Piece)(1 + (x + y) % 4);
        board[C(0, 0)] = board[C(0, 1)] = board[C(1, 2)] = Piece.Trash;
        Assert.IsTrue(MatchFinder.HasMove(board));
        Assert.IsFalse(MatchFinder.HasResourceMove(board));
        Assert.IsTrue(new BoardResolver(42).TryShuffle(board));
        Assert.IsTrue(MatchFinder.HasResourceMove(board));
        Assert.IsEmpty(MatchFinder.Find(board));
    }

    [Test]
    public void TrashOnlyMoveStillCountsAsMove()
    {
        var board = WithTrashMove();
        Assert.IsTrue(MatchFinder.TryFindMove(board, out var a, out var b));
        board.Swap(a, b);
        Assert.IsTrue(MatchFinder.Find(board).All(hit => hit.Kind == Piece.Trash));
    }
}
