using System.Collections.Generic;

// Boş parselde tohum dolunca gösterilecek kartlar. Boş dizi: seçim yok, tek bitki doğrudan ekilir.
public static class SeedCards
{
    public static PlantDefinition[] Offer(IReadOnlyList<PlantDefinition> unlocked, CardMode mode)
    {
        int count = unlocked.Count;
        if (count == 0 || (mode == CardMode.MatchUnlocked && count == 1))
            return new PlantDefinition[0];

        var cards = new PlantDefinition[mode == CardMode.AlwaysThree ? 3 : count];
        for (int i = 0; i < cards.Length; i++)
            cards[i] = unlocked[i % count];
        return cards;
    }
}
