using System.Collections.Generic;
using UnityEngine;

// Boş parselde tohum dolunca gösterilecek kartlar. Boş dizi: seçim yok, tek bitki doğrudan ekilir.
public static class SeedCards
{
    public static PlantDefinition[] Offer(IReadOnlyList<PlantDefinition> unlocked, CardMode mode)
    {
        int count = unlocked.Count;
        if (count == 0 || (mode == CardMode.MatchUnlocked && count == 1))
            return new PlantDefinition[0];

        var cards = new PlantDefinition[mode == CardMode.AlwaysThree ? 3 : count];
        // Üçten fazla açık bitki varsa en yeni açılan üçü: bölümün yeni bitkisi hep kartlarda olur.
        int first = Mathf.Max(0, count - cards.Length);
        for (int i = 0; i < cards.Length; i++)
            cards[i] = unlocked[first + i % (count - first)];
        return cards;
    }
}
