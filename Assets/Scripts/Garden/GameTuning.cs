using UnityEngine;

// GDD: ayar değerleri tek bir dosyada tutulur ve testlerle ayarlanır.
[CreateAssetMenu(menuName = "Bahçe Match/Oyun Ayarları", fileName = "GameTuning")]
public sealed class GameTuning : ScriptableObject
{
    [Tooltip("Boş parselde bitki ekilmesi için gereken tohum.")]
    [Min(1)] public int seedsToPlant = 3;
    [Tooltip("Bir bölümde oynanabilecek hamle.")]
    [Min(1)] public int movesPerLevel = 25;
}
