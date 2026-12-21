using UnityEngine;

[CreateAssetMenu(menuName = "Bahçe Match/Taş Dağılımı", fileName = "PieceDistribution")]
public sealed class PieceDistribution : ScriptableObject
{
    [Header("Taş ağırlıkları • 0 olan tür çıkmaz")]
    [Range(0, 100)] public int water = 25;
    [Range(0, 100)] public int light = 25;
    [Range(0, 100)] public int fertilizer = 25;
    [Range(0, 100)] public int seed = 25;
    [Tooltip("Çöp oranı bölüm zorluğunun ana ayarıdır.")]
    [Range(0, 100)] public int trash;

    public BoardResolver CreateResolver(int randomSeed)
    {
        var resolver = new BoardResolver(randomSeed, water, light, fertilizer, seed, trash);
        if (resolver.UsingFallbackWeights)
            Debug.LogWarning("En az iki taş türüne pozitif ağırlık ver. Bu oyun eşit dağılımla başlayacak.", this);
        return resolver;
    }
}
