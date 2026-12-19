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
    [Tooltip("Bu bölümde tohum kartlarında çıkabilecek bitkiler.")]
    public PlantDefinition[] plants;
    public HarvestGoal[] goals;
    [Tooltip("Rastgele açılışta ve düşen taşlarda kullanılacak taş dağılımı.")]
    public PieceDistribution distribution;
    [Tooltip("Sabit öğretici dizilimle başlar.")]
    public bool tutorialOpening;
    [Tooltip("Bölümde kullanılabilen aletler (en çok 2).")]
    public ToolKind[] tools;
    [Tooltip("Beslenmeyen bitkinin yanında yabani ot büyür ve sınırda bitkiyi kurutur.")]
    public bool weeds;
}
