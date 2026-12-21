using System.Collections.Generic;
using UnityEngine;

public enum PlotChange
{
    None,
    Planted,
    Grew,
    Harvested,
    // Tohum doldu, oyuncunun kartla bitki seçmesi bekleniyor.
    AwaitingChoice
}

// Bir parselin bitkisi, aşaması ve dolan ihtiyaçları. Her dalgada bir kez beslenir.
public sealed class Plot
{
    private readonly int seedsToPlant;
    private readonly int[] filled = new int[5];
    // Son dalgada gelen ve işe yarayan kaynaklar. Fark boşa gitmiştir.
    private readonly int[] received = new int[5];
    private readonly int[] used = new int[5];
    // Bu aşamada dolan ikonların sırası. Çöp en son dolanı siler.
    private readonly List<Piece> order = new List<Piece>();
    private readonly List<Piece> removed = new List<Piece>();

    public PlantDefinition Plant { get; private set; }
    public int StageIndex { get; private set; }
    public int Seeds { get; private set; }
    public bool AwaitingChoice { get; private set; }
    // Son dalgada gelen çöp ve sildiği ikonlar.
    public int Trashed { get; private set; }
    public IReadOnlyList<Piece> Removed => removed;
    // Yabani ot kademesi. Bu hamlede işe yarar kaynak geldiyse fed kurulur ve ot büyümez.
    public int Weed { get; private set; }
    private bool fed;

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
        AwaitingChoice = false;
        System.Array.Clear(filled, 0, filled.Length);
        order.Clear();
        // Yeni bitki otu sıfırdan başlatır; ekildiği hamlede ot büyümez.
        Weed = 0;
        fed = plant;
    }

    // Hamle sonu. Yalnız oyuncunun harcadığı hamle otu büyütür. Bitki kuruduysa true.
    public bool EndMove(bool spent, int limit)
    {
        bool wasFed = fed;
        fed = false;
        if (Plant == null || AwaitingChoice) Weed = 0;
        if (!spent || wasFed || Plant == null || AwaitingChoice) return false;
        return GrowWeed(limit);
    }

    // Otu bir kademe büyüt; sınıra gelince bitki kurur ve parsel boşalır.
    public bool GrowWeed(int limit)
    {
        if (Plant == null || AwaitingChoice) return false;
        Weed++;
        if (Weed < limit) return false;
        Set(null, 0);
        return true;
    }

    // Bahçe makası.
    public void ClearWeed() => Weed = 0;

    // Ata tohumları: yalnız boş parselde tohum hemen dolar.
    public PlotChange Sow(PlantDefinition autoPlant)
    {
        if (Plant != null || AwaitingChoice) return PlotChange.None;
        Seeds = 0;
        if (autoPlant)
        {
            Set(autoPlant, 0);
            fed = false;
            return PlotChange.Planted;
        }
        AwaitingChoice = true;
        return PlotChange.AwaitingChoice;
    }

    // Seçim bekleyen parsele kartla seçilen bitkiyi ilk aşamadan ek.
    public void Choose(PlantDefinition plant)
    {
        if (!AwaitingChoice || !plant) return;
        Set(plant, 0);
        // Kart hamle bittikten sonra seçilir; sıradaki hamle beslenmezse ot büyür.
        fed = false;
    }

    // amounts dizisi Piece sırasıyla indekslenir. İhtiyaçtan fazlası boşa gider.
    // Çöp kaynaklardan sonra işlenir; yalnız bu aşamanın dolu ikonlarını siler.
    public PlotChange Receive(int[] amounts, PlantDefinition autoPlant, int trash = 0)
    {
        Trashed = trash;
        removed.Clear();
        var change = ReceiveResources(amounts, autoPlant);
        bool useful = false;
        for (int kind = 1; kind < used.Length; kind++) useful |= used[kind] > 0;
        if (useful && Plant != null)
        {
            fed = true;
            Weed = 0;
        }
        if (Plant == null || AwaitingChoice) return change;

        for (int i = 0; i < trash && order.Count > 0; i++)
        {
            var last = order[order.Count - 1];
            order.RemoveAt(order.Count - 1);
            filled[(int)last]--;
            removed.Add(last);
        }
        return change;
    }

    private PlotChange ReceiveResources(int[] amounts, PlantDefinition autoPlant)
    {
        System.Array.Copy(amounts, received, received.Length);
        System.Array.Clear(used, 0, used.Length);
        // Seçim beklerken gelen her kaynak boşa gider.
        if (AwaitingChoice) return PlotChange.None;
        if (Plant == null)
        {
            int seeds = amounts[(int)Piece.Seed];
            used[(int)Piece.Seed] = Mathf.Min(seeds, seedsToPlant - Seeds);
            Seeds += seeds;
            if (Seeds < seedsToPlant) return PlotChange.None;

            Seeds = 0;
            if (!autoPlant)
            {
                AwaitingChoice = true;
                return PlotChange.AwaitingChoice;
            }
            Set(autoPlant, 0);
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
            for (int i = 0; i < used[kind]; i++) order.Add((Piece)kind);
            complete &= filled[kind] >= need;
        }
        if (!complete) return PlotChange.None;

        // Aynı dalgadaki fazlalık yeni aşamaya taşınmaz.
        StageIndex++;
        System.Array.Clear(filled, 0, filled.Length);
        order.Clear();
        if (StageIndex < Plant.stages.Length) return PlotChange.Grew;

        Plant = null;
        StageIndex = 0;
        Seeds = 0;
        Weed = 0;
        return PlotChange.Harvested;
    }
}
