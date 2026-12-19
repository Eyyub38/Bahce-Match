using System;
using UnityEngine;

[Serializable]
public struct HarvestGoal
{
    public PlantDefinition plant;
    [Min(1)] public int count;
}

[CreateAssetMenu(menuName = "Bahçe Match/Bölüm", fileName = "Level")]
public sealed class LevelDefinition : ScriptableObject
{
    [Tooltip("Kart seçimi gelene kadar yeterli tohum toplanınca ekilecek bitki.")]
    public PlantDefinition autoPlant;
    public HarvestGoal[] goals;
}
