using UnityEngine;

public enum PlotChange
{
    None,
    Planted,
    Grew,
    Harvested
}

// Bir parselin bitkisi, aşaması ve dolan ihtiyaçları. Her dalgada bir kez beslenir.
public sealed class Plot
{
    private readonly int seedsToPlant;
    private readonly int[] filled = new int[5];
    // Son dalgada gelen ve işe yarayan kaynaklar. Fark boşa gitmiştir.
    private readonly int[] received = new int[5];
    private readonly int[] used = new int[5];

    public PlantDefinition Plant { get; private set; }
    public int StageIndex { get; private set; }
    public int Seeds { get; private set; }

    public Plot(int seedsToPlant)
    {
        this.seedsToPlant = seedsToPlant;
    }

    public int Filled(Piece kind) => filled[(int)kind];
    public int Received(Piece kind) => received[(int)kind];
    public int Used(Piece kind) => used[(int)kind];

    // Test paneli için: parseli boşalt (plant null) veya istenen aşamaya koy.
    public void Set(PlantDefinition plant, int stageIndex)
    {
        Plant = plant;
        StageIndex = plant ? stageIndex : 0;
        Seeds = 0;
        System.Array.Clear(filled, 0, filled.Length);
    }

    // amounts dizisi Piece sırasıyla indekslenir. İhtiyaçtan fazlası boşa gider.
    public PlotChange Receive(int[] amounts, PlantDefinition autoPlant)
    {
        System.Array.Copy(amounts, received, received.Length);
        System.Array.Clear(used, 0, used.Length);
        if (Plant == null)
        {
            int seeds = amounts[(int)Piece.Seed];
            used[(int)Piece.Seed] = Mathf.Min(seeds, seedsToPlant - Seeds);
            Seeds += seeds;
            if (Seeds < seedsToPlant) return PlotChange.None;

            Plant = autoPlant;
            StageIndex = 0;
            Seeds = 0;
            System.Array.Clear(filled, 0, filled.Length);
            return PlotChange.Planted;
        }

        var stage = Plant.stages[StageIndex];
        bool complete = true;
        for (int kind = 1; kind < filled.Length; kind++)
        {
            int need = stage.Need((Piece)kind);
            int before = filled[kind];
            filled[kind] = Mathf.Min(need, before + amounts[kind]);
            used[kind] = filled[kind] - before;
            complete &= filled[kind] >= need;
        }
        if (!complete) return PlotChange.None;

        // Aynı dalgadaki fazlalık yeni aşamaya taşınmaz.
        StageIndex++;
        System.Array.Clear(filled, 0, filled.Length);
        if (StageIndex < Plant.stages.Length) return PlotChange.Grew;

        Plant = null;
        StageIndex = 0;
        Seeds = 0;
        return PlotChange.Harvested;
    }
}
