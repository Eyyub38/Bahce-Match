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

    public PlantDefinition Plant { get; private set; }
    public int StageIndex { get; private set; }
    public int Seeds { get; private set; }

    public Plot(int seedsToPlant)
    {
        this.seedsToPlant = seedsToPlant;
    }

    public int Filled(Piece kind) => filled[(int)kind];

    // amounts dizisi Piece sırasıyla indekslenir. İhtiyaçtan fazlası boşa gider.
    public PlotChange Receive(int[] amounts, PlantDefinition autoPlant)
    {
        if (Plant == null)
        {
            Seeds += amounts[(int)Piece.Seed];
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
            filled[kind] = Mathf.Min(need, filled[kind] + amounts[kind]);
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
