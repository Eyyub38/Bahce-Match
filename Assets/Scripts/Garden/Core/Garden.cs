using System.Collections.Generic;
using UnityEngine;

// Dört parsel. Her parsel tam altındaki iki sütundan beslenir.
public sealed class Garden
{
    public const int PlotCount = 4;
    private readonly Plot[] plots = new Plot[PlotCount];
    private readonly PlantDefinition autoPlant;

    public Plot this[int index] => plots[index];

    public Garden(int seedsToPlant, PlantDefinition autoPlant)
    {
        this.autoPlant = autoPlant;
        for (int i = 0; i < PlotCount; i++)
            plots[i] = new Plot(seedsToPlant);
    }

    public static int PlotOf(Vector2Int cell) => cell.x / 2;

    // Test paneli için: tek bir parsele tek türden kaynak gönder.
    public PlotChange Give(int plot, Piece kind, int amount)
    {
        var row = new int[5];
        if (kind == Piece.Trash) return plots[plot].Receive(row, autoPlant, amount);
        row[(int)kind] = amount;
        return plots[plot].Receive(row, autoPlant);
    }

    public void Plant(int plot, PlantDefinition plant) => plots[plot].Choose(plant);

    // Ata tohumları: boş parsel tohum dolmuş gibi seçime geçer (tek bitkili bölümde doğrudan ekilir).
    public PlotChange Sow(int plot) => plots[plot].Sow(autoPlant);

    // Dalgada parsele gidecek eşleşmiş çöp var mı? Patlamada kırılan çöp sayılmaz.
    public static bool HasTrashMatch(IReadOnlyList<ClearedPiece> pieces)
    {
        foreach (var piece in pieces)
            if (piece.Kind == Piece.Trash && !piece.Blasted) return true;
        return false;
    }

    // Hamle sonunda otları işler; kuruyan parsellerin indekslerini döndürür.
    public List<int> EndMove(bool spent, int weedLimit)
    {
        var died = new List<int>();
        for (int plot = 0; plot < PlotCount; plot++)
            if (plots[plot].EndMove(spent, weedLimit)) died.Add(plot);
        return died;
    }

    // Hasat ödülünün düşebileceği sütunlar: parselin bu dalgada taş kırılan sütunları, hiçbiri yoksa ikisi.
    public static int[] RewardColumns(int plot, IReadOnlyList<ClearedPiece> wave)
    {
        int left = plot * 2, right = left + 1;
        bool hasLeft = false, hasRight = false;
        foreach (var piece in wave)
        {
            hasLeft |= piece.Cell.x == left;
            hasRight |= piece.Cell.x == right;
        }
        if (hasLeft == hasRight) return new[] { left, right };
        return new[] { hasLeft ? left : right };
    }

    // multiplier: güneş panelinde 2 (kaynak ve çöp). absorbTrash: geri dönüşüm çöpü yutar.
    public PlotChange[] ApplyWave(IReadOnlyList<ClearedPiece> pieces, int multiplier = 1, bool absorbTrash = false)
    {
        var amounts = new int[PlotCount, 5];
        var trash = new int[PlotCount];
        foreach (var piece in pieces)
        {
            if (piece.Kind == Piece.Trash)
            {
                // Patlamayla kırılan çöp parsele gitmez.
                if (!piece.Blasted && !absorbTrash) trash[PlotOf(piece.Cell)] += multiplier;
            }
            else if (piece.Kind.MatchColor() >= Piece.Water)
                // Renkli çizgi taşı kendi rengini gönderir.
                amounts[PlotOf(piece.Cell), (int)piece.Kind.MatchColor()] += multiplier;
        }

        var changes = new PlotChange[PlotCount];
        var row = new int[5];
        for (int plot = 0; plot < PlotCount; plot++)
        {
            for (int kind = 0; kind < row.Length; kind++)
                row[kind] = amounts[plot, kind];
            changes[plot] = plots[plot].Receive(row, autoPlant, trash[plot]);
        }
        return changes;
    }
}
