using NUnit.Framework;
using UnityEngine;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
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

    private static readonly HarvestGoal[] NoGoals = new HarvestGoal[0];

    [Test]
    public void HarvestAddsPlantScore()
    {
        lettuce.score = 40;
        var session = new LevelSession(25, goals);
        session.RecordHarvest(lettuce);
        session.RecordHarvest(lettuce);
        Assert.AreEqual(80, session.Score);
    }

    [Test]
    public void ScoreTargetWinsWhenReached()
    {
        lettuce.score = 250;
        var session = new LevelSession(2, NoGoals, 600);
        session.RecordHarvest(lettuce);
        session.RecordHarvest(lettuce);
        Assert.AreEqual(LevelOutcome.Playing, session.EndMove(true));
        session.RecordHarvest(lettuce);
        Assert.AreEqual(LevelOutcome.Won, session.EndMove(true));
        Assert.AreEqual(0, session.MovesLeft);
    }

    [Test]
    public void ScoreAndHarvestGoalsBothNeeded()
    {
        lettuce.score = 100;
        var session = new LevelSession(25, goals, 500);
        HarvestThree(session);
        Assert.AreEqual(LevelOutcome.Playing, session.EndMove(true));
        session.AddScore(200);
        Assert.AreEqual(LevelOutcome.Won, session.EndMove(false));
    }

    [Test]
    public void StarsFollowMovesLeft()
    {
        var session = new LevelSession(10, goals);
        Assert.AreEqual(0, session.Stars(5, 10));
        HarvestThree(session);
        session.EndMove(false);
        Assert.AreEqual(3, session.Stars(5, 10));
        Assert.AreEqual(2, session.Stars(5, 11));
        Assert.AreEqual(1, session.Stars(11, 12));
    }

    [Test]
    public void LostLevelHasNoStars()
    {
        var session = new LevelSession(1, goals);
        session.EndMove(true);
        Assert.AreEqual(LevelOutcome.Lost, session.Outcome);
        Assert.AreEqual(0, session.Stars(0, 0));
    }

    [Test]
    public void ScoreFreezesAfterLevelEnds()
    {
        lettuce.score = 40;
        var session = new LevelSession(25, goals);
        HarvestThree(session);
        Assert.AreEqual(LevelOutcome.Won, session.EndMove(true));
        session.RecordHarvest(lettuce);
        session.AddScore(100);
        Assert.AreEqual(120, session.Score);
    }

    [Test]
    public void AddScoreCanWinWithoutMove()
    {
        var session = new LevelSession(30, NoGoals, 600);
        session.AddScore(600);
        Assert.AreEqual(LevelOutcome.Won, session.EndMove(false));
        Assert.AreEqual(30, session.MovesLeft);
    }
}
