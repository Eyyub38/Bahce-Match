using System.Collections.Generic;

public enum LevelOutcome
{
    Playing,
    Won,
    Lost
}

// Hamle sayacı, puan ve hedef. Hamle sonunda önce hedef, sonra kalan hamle kontrol edilir.
public sealed class LevelSession
{
    private readonly IReadOnlyList<HarvestGoal> goals;
    private readonly int targetScore;
    private readonly Dictionary<PlantDefinition, int> harvested = new Dictionary<PlantDefinition, int>();

    public int MovesLeft { get; private set; }
    public LevelOutcome Outcome { get; private set; }
    public int Score { get; private set; }

    // targetScore 0: puan hedefi yok.
    public LevelSession(int moves, IReadOnlyList<HarvestGoal> goals, int targetScore = 0)
    {
        MovesLeft = moves;
        this.goals = goals;
        this.targetScore = targetScore;
    }

    public int Harvested(PlantDefinition plant) =>
        harvested.TryGetValue(plant, out int count) ? count : 0;

    public void RecordHarvest(PlantDefinition plant)
    {
        harvested[plant] = Harvested(plant) + 1;
        // Sonuç paneli açıldıktan sonra düşen ödülün kaskadı puanı değiştirmesin.
        if (Outcome == LevelOutcome.Playing) Score += plant.score;
    }

    // Test paneli için.
    public void AddScore(int points)
    {
        if (Outcome == LevelOutcome.Playing) Score += points;
    }

    // Kazanınca 1; kalan hamle eşikleri geçtikçe 2 ve 3. Kazanılmadıysa 0.
    public int Stars(int twoStarMoves, int threeStarMoves)
    {
        if (Outcome != LevelOutcome.Won) return 0;
        int stars = 1;
        if (MovesLeft >= twoStarMoves) stars++;
        if (MovesLeft >= threeStarMoves) stars++;
        return stars;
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

        bool reached = Score >= targetScore;
        foreach (var goal in goals)
            reached &= Harvested(goal.plant) >= goal.count;

        if (reached) Outcome = LevelOutcome.Won;
        else if (MovesLeft <= 0) Outcome = LevelOutcome.Lost;
        return Outcome;
    }
}
