using System;
using UnityEngine;

[Serializable]
public struct ResourceNeed
{
    public Piece kind;
    [Min(1)] public int amount;
}

[Serializable]
public sealed class PlantStage
{
    public string name;
    public ResourceNeed[] needs;

    public int Need(Piece kind)
    {
        int total = 0;
        if (needs == null) return total;
        foreach (var need in needs)
            if (need.kind == kind) total += need.amount;
        return total;
    }
}

// Son aşamanın ihtiyacı dolunca bitki hasat edilir. İhtiyacı olmayan "olgun" aşama eklenmez.
[CreateAssetMenu(menuName = "Bahçe Match/Bitki", fileName = "Plant")]
public sealed class PlantDefinition : ScriptableObject
{
    public string displayName;
    public PlantStage[] stages;
    [Tooltip("Hasatta tahtaya düşen ödül taşı. Empty: ödül yok.")]
    public Piece harvestReward;
    [Tooltip("Hasatta kazanılan puan.")]
    [Min(0)] public int score;
    [Tooltip("Bu bitki bahçedeyken müziğe eklenen döngü katmanı; temel döngüyle aynı uzunlukta olmalı. Boş: katman yok.")]
    public AudioClip musicLayer;
}
