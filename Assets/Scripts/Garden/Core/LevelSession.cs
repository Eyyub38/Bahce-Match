using System.Collections.Generic;

public enum LevelOutcome
{
    Playing,
    Won,
    Lost
}

// Hamle sayacı ve hasat hedefi. Hamle sonunda önce hedef, sonra kalan hamle kontrol edilir.
public sealed class LevelSession
{
    private readonly IReadOnlyList<HarvestGoal> goals;
    private readonly Dictionary<PlantDefinition, int> harvested = new Dictionary<PlantDefinition, int>();

    public int MovesLeft { get; private set; }
    public LevelOutcome Outcome { get; private set; }

    public LevelSession(int moves, IReadOnlyList<HarvestGoal> goals)
    {
        MovesLeft = moves;
        this.goals = goals;
    }

    public int Harvested(PlantDefinition plant) =>
        harvested.TryGetValue(plant, out int count) ? count : 0;

    public void RecordHarvest(PlantDefinition plant)
    {
        harvested[plant] = Harvested(plant) + 1;
    }

    // Test paneli için. Oynanırken en az bir hamle bırakır.
    public void AddMoves(int delta)
    {
        if (Outcome == LevelOutcome.Playing)
            MovesLeft = System.Math.Max(1, MovesLeft + delta);
    }

    public LevelOutcome EndMove(bool spentMove)
    {
        if (Outcome != LevelOutcome.Playing) return Outcome;
        if (spentMove) MovesLeft--;

        bool reached = true;
        foreach (var goal in goals)
            reached &= Harvested(goal.plant) >= goal.count;

        if (reached) Outcome = LevelOutcome.Won;
        else if (MovesLeft <= 0) Outcome = LevelOutcome.Lost;
        return Outcome;
    }
}
