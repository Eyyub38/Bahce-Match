using NUnit.Framework;
using UnityEngine;

public class LevelSessionTests
{
    private PlantDefinition lettuce;
    private HarvestGoal[] goals;

    [SetUp]
    public void CreateGoal()
    {
        lettuce = ScriptableObject.CreateInstance<PlantDefinition>();
        goals = new[] { new HarvestGoal { plant = lettuce, count = 3 } };
    }

    [TearDown]
    public void DestroyPlant() => Object.DestroyImmediate(lettuce);

    private void HarvestThree(LevelSession session)
    {
        for (int i = 0; i < 3; i++) session.RecordHarvest(lettuce);
    }

    [Test]
    public void SpentMoveDecrementsAndUnspentDoesNot()
    {
        var session = new LevelSession(25, goals);
        session.EndMove(true);
        Assert.AreEqual(24, session.MovesLeft);
        session.EndMove(false);
        Assert.AreEqual(24, session.MovesLeft);
    }

    [Test]
    public void ReachingGoalWins()
    {
        var session = new LevelSession(25, goals);
        HarvestThree(session);
        Assert.AreEqual(3, session.Harvested(lettuce));
        Assert.AreEqual(LevelOutcome.Won, session.EndMove(true));
    }

    [Test]
    public void HarvestOnLastMoveWinsInsteadOfLosing()
    {
        var session = new LevelSession(1, goals);
        HarvestThree(session);
        Assert.AreEqual(LevelOutcome.Won, session.EndMove(true));
        Assert.AreEqual(0, session.MovesLeft);
    }

    [Test]
    public void RunningOutOfMovesLoses()
    {
        var session = new LevelSession(2, goals);
        Assert.AreEqual(LevelOutcome.Playing, session.EndMove(true));
        Assert.AreEqual(LevelOutcome.Lost, session.EndMove(true));
        Assert.AreEqual(LevelOutcome.Lost, session.Outcome);
    }

    [Test]
    public void AddMovesChangesBudgetButKeepsAtLeastOne()
    {
        var session = new LevelSession(25, goals);
        session.AddMoves(5);
        Assert.AreEqual(30, session.MovesLeft);
        session.AddMoves(-100);
        Assert.AreEqual(1, session.MovesLeft);
        Assert.AreEqual(LevelOutcome.Lost, session.EndMove(true));
    }

    [Test]
    public void FinishedSessionIgnoresFurtherMoves()
    {
        var session = new LevelSession(1, goals);
        session.EndMove(true);
        Assert.AreEqual(LevelOutcome.Lost, session.EndMove(true));
        Assert.AreEqual(0, session.MovesLeft);
    }
}
