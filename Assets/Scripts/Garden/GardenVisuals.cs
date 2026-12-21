using UnityEngine;

// Sanatçının çizimlerini sürükleyip bıraktığı yer (bitki aşama görselleri PlantDefinition'da).
// Boş yuva bugünkü yazılı görünümü değiştirmez.
[CreateAssetMenu(menuName = "Bahçe Match/Görseller", fileName = "Visuals")]
public sealed class GardenVisuals : ScriptableObject
{
    [Tooltip("Yabani ot kademeleri: 1, 2, 3+ (3. kademe rozetin kırmızı olduğu tehlike kademesi).")]
    public Sprite[] weedTiers = new Sprite[3];
    [Tooltip("Alet simgeleri, sırayla: Kürek, Hortum, Ata tohumu, Güneş paneli, Geri dönüşüm, Makas.")]
    public Sprite[] toolIcons = new Sprite[6];
    [Tooltip("Kaynak simgeleri, Piece sırasıyla: (boş), Su, Işık, Gübre, Tohum. Taş modellerinden çıkarıldı.")]
    public Sprite[] resourceIcons = new Sprite[5];

    // Otu olmayan parsel için -1.
    public static int WeedTier(int weed) => weed <= 0 ? -1 : Mathf.Min(weed, 3) - 1;

    public Sprite Weed(int weed) => At(weedTiers, WeedTier(weed));

    public Sprite Tool(ToolKind kind) => At(toolIcons, (int)kind);

    public Sprite Resource(Piece kind) => At(resourceIcons, (int)kind);

    public static Sprite Stage(PlantDefinition plant, int stage) =>
        plant && plant.stages != null && stage >= 0 && stage < plant.stages.Length ? plant.stages[stage].sprite : null;

    private static Sprite At(Sprite[] sprites, int index) =>
        sprites != null && index >= 0 && index < sprites.Length ? sprites[index] : null;
}
