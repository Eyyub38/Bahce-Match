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
        new[] { C(6, 0), C(6, 1), C(6, 2), C(6, 3) }
    };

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
            CollectionAssert.AreEquivalent(FirstWave[i], hits.Select(hit => hit.Cell), ScenarioBoards.Names[i]);
            Assert.IsTrue(hits.All(hit => hit.Kind == Piece.Water), ScenarioBoards.Names[i]);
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
