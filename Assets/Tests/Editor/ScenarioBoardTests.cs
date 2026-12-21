using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ScenarioBoardTests
{
    private static Vector2Int C(int x, int y) => new Vector2Int(x, y);

    // Senaryo sırası ScenarioBoards.Names ile aynı. Beklenen: ilk dalgada kırılacak hücreler.
    private static readonly Vector2Int[][] FirstWave =
    {
        new[] { C(1, 1), C(2, 1), C(3, 1) },
        new[] { C(2, 0), C(2, 1), C(2, 2) },
        new[] { C(1, 1), C(2, 1), C(3, 1) },
        new[] { C(2, 3), C(3, 3), C(4, 3), C(3, 4), C(3, 5) },
        new[] { C(6, 0), C(6, 1), C(6, 2), C(6, 3) },
        // Su satır taşı (3, 3)'te iki suyla eşleşip 3. satırı, zincirlenen bomba (6, 3) çevresini kırar.
        Enumerable.Range(0, 8).Select(x => C(x, 3))
            .Concat(new[] { C(5, 2), C(6, 2), C(7, 2), C(5, 4), C(6, 4), C(7, 4) }).ToArray(),
        new[] { C(2, 0), C(2, 1), C(2, 2) },
        // Renk taşı (3, 3)'e iner; takas ettiği ışık rengindeki bütün taşlar kırılır.
        Enumerable.Range(0, 64).Select(i => C(i % 8, i / 8))
            .Where(c => (c.x + c.y) % 3 == 0 && c != C(3, 3)).Append(C(3, 4)).Append(C(3, 3)).ToArray(),
        new[] { C(1, 1), C(2, 1), C(3, 1), C(4, 1) },
        new[] { C(1, 5), C(2, 5), C(3, 5), C(4, 5), C(5, 5) }
    };

    [Test]
    public void LongMatchScenariosLeaveSpecialsWhereTheMoveLands()
    {
        (int index, Vector2Int cell, Piece kind)[] expected =
        {
            (4, C(6, 2), Piece.ColumnWater),
            (8, C(3, 1), Piece.RowWater),
            (9, C(3, 5), Piece.ColorBlast)
        };
        foreach (var (index, cell, kind) in expected)
        {
            var board = ScenarioBoards.Create(index);
            var (from, to) = ScenarioBoards.Move(index);
            board.Swap(from, to);
            CollectionAssert.AreEqual(new[] { (cell, kind) }, MatchFinder.FindSpecials(board, new[] { from, to }), ScenarioBoards.Names[index]);
        }
    }

    [Test]
    public void EveryScenarioIsStableAndItsMoveClearsTheExpectedWater()
    {
        Assert.AreEqual(FirstWave.Length, ScenarioBoards.Names.Length);
        for (int i = 0; i < ScenarioBoards.Names.Length; i++)
        {
            var board = ScenarioBoards.Create(i);
            var (from, to) = ScenarioBoards.Move(i);
            Assert.IsEmpty(MatchFinder.Find(board), $"Hazır eşleşme: {ScenarioBoards.Names[i]}");
            Assert.IsTrue(MatchFinder.WouldMatch(board, from, to), $"Hamle eşleşmiyor: {ScenarioBoards.Names[i]}");

            board.Swap(from, to);
            var hits = MatchFinder.Find(board);
            // Board gibi: renk taşının hedefi takas ettiği komşu.
            var triggers = new[] { (from, board[to]), (to, board[from]) }.Where(t => board[t.Item1].FiresOnSwap())
                .Concat(hits.Where(hit => hit.Kind.IsLine()).Select(hit => (hit.Cell, Piece.Empty))).ToArray();
            var blast = Blast.Resolve(board, triggers);
            var cells = hits.Select(hit => hit.Cell).Union(blast.Select(hit => hit.Cell));
            CollectionAssert.AreEquivalent(FirstWave[i], cells, ScenarioBoards.Names[i]);
            if (triggers.Length == 0)
                Assert.IsTrue(hits.All(hit => hit.Kind.MatchColor() == ScenarioBoards.MatchKind(i)), ScenarioBoards.Names[i]);
        }
    }

    [Test]
    public void CreateReturnsAFreshBoardEachTime()
    {
        var first = ScenarioBoards.Create(1);
        first[C(0, 0)] = Piece.Empty;
        Assert.AreNotEqual(Piece.Empty, ScenarioBoards.Create(1)[C(0, 0)]);
    }
}
