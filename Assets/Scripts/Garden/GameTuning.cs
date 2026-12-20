using UnityEngine;

// GDD: ayar değerleri tek bir dosyada tutulur ve testlerle ayarlanır.
[CreateAssetMenu(menuName = "Bahçe Match/Oyun Ayarları", fileName = "GameTuning")]
public sealed class GameTuning : ScriptableObject
{
    [Tooltip("Boş parselde bitki ekilmesi için gereken tohum.")]
    [Min(1)] public int seedsToPlant = 3;
    [Tooltip("Bir bölümde oynanabilecek hamle.")]
    [Min(1)] public int movesPerLevel = 25;
    [Tooltip("Boş parselde tohum dolunca kartların nasıl sunulacağı. Game designer ile karar verilecek.")]
    public CardMode cardMode = CardMode.MatchUnlocked;
    [Header("Alet barları • kırılan taş sayısı")]
    [Min(1)] public int shovelCapacity = 9;
    [Min(1)] public int hoseCapacity = 12;
    [Min(1)] public int seedsCapacity = 9;
    [Min(1)] public int solarCapacity = 12;
    [Min(1)] public int recyclerCapacity = 15;
    [Min(1)] public int shearsCapacity = 12;
    [Tooltip("Yabani ot bu kademeye ulaşınca bitki kurur.")]
    [Min(2)] public int weedLimit = 5;
    [Header("Yıldızlar • kazanınca kalan hamle")]
    [Min(0)] public int twoStarMoves = 5;
    [Min(0)] public int threeStarMoves = 10;
}

public enum CardMode
{
    [InspectorName("A · Açık bitki sayısı kadar (tek bitki doğrudan ekilir)")]
    MatchUnlocked,
    [InspectorName("B · Her zaman 3 kart (bitkiler tekrar eder)")]
    AlwaysThree,
    [InspectorName("C · Bütün açık bitkiler (tek bitkide de kart)")]
    AllUnlocked
}
