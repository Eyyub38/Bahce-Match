using System.Collections.Generic;

// Parsel plakasının içeriği: başlık (bitki ve aşama) ve simgeli ihtiyaçlar. Çizim GardenController'da.
public sealed class PlotPlate
{
    // Hamle bu sayıya inince rozetteki sayı kırmızıya döner.
    public const int FewMovesLimit = 5;

    public string title;
    public string stage;
    // Tohum doldu, oyuncu bitki seçecek: plaka yanıp söner.
    public bool pick;
    public readonly List<(Piece kind, string text, bool done)> needs = new List<(Piece, string, bool)>();

    public static PlotPlate Of(Plot plot, int seedsToPlant)
    {
        var plate = new PlotPlate();
        if (plot.AwaitingChoice)
        {
            plate.title = "Bitki seç";
            plate.pick = true;
        }
        else if (plot.Plant == null)
        {
            plate.title = "Boş parsel";
            plate.needs.Add((Piece.Seed, $"{plot.Seeds}/{seedsToPlant}", false));
        }
        else
        {
            var stage = plot.Plant.stages[plot.StageIndex];
            plate.stage = stage.name;
            plate.title = $"{plot.Plant.displayName} <size=18><color=#8A5A2B>{stage.name}</color></size>";
            foreach (var need in stage.needs)
            {
                int filled = plot.Filled(need.kind);
                plate.needs.Add((need.kind, $"{filled}/{need.amount}", filled >= need.amount));
            }
        }
        return plate;
    }

    public static bool FewMoves(int moves) => moves <= FewMovesLimit;
}
