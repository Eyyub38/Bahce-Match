using UnityEngine;

// Müzisyenin dosyaları sürükleyip bıraktığı tek yer. Boş alanlar sessizce atlanır;
// bir anın birden çok klibi varsa her seferinde rastgele biri çalar.
[CreateAssetMenu(menuName = "Bahçe Match/Ses Kütüphanesi", fileName = "Audio")]
public sealed class AudioLibrary : ScriptableObject
{
    [Header("Ses seviyeleri")]
    [Range(0, 1)] public float master = 1f;
    [Range(0, 1)] public float music = 0.7f;
    [Range(0, 1)] public float effects = 1f;
    [Tooltip("Aynı efekt bu süreden (sn) kısa aralıkla tekrar ederse çalmaz (kaskad gürültüsü).")]
    [Min(0)] public float repeatGap = 0.08f;

    [Header("Müzik")]
    [Tooltip("Hep çalan temel döngü. Bitki katmanları PlantDefinition → Music Layer alanında.")]
    public AudioClip musicBase;
    [Tooltip("Bitki katmanının açılıp kapanma süresi (sn).")]
    [Min(0)] public float layerFade = 1.5f;

    [Header("Tahta")]
    public AudioClip[] match;
    public AudioClip[] trashMatch;
    public AudioClip[] blast;

    [Header("Bahçe")]
    public AudioClip[] plant;
    public AudioClip[] grow;
    public AudioClip[] harvest;
    public AudioClip[] wither;
    [Tooltip("Yabani ot 3. kademeye ulaşınca.")]
    public AudioClip[] weedWarning;

    [Header("Aletler")]
    public AudioClip[] toolReady;
    public AudioClip[] toolUse;

    [Header("Bölüm ve arayüz")]
    public AudioClip[] win;
    public AudioClip[] lose;
    public AudioClip[] tap;

    public AudioClip[] Clips(GameMoment moment) => moment switch
    {
        GameMoment.Match => match,
        GameMoment.TrashMatch => trashMatch,
        GameMoment.Blast => blast,
        GameMoment.Plant => plant,
        GameMoment.Grow => grow,
        GameMoment.Harvest => harvest,
        GameMoment.Wither => wither,
        GameMoment.WeedWarning => weedWarning,
        GameMoment.ToolReady => toolReady,
        GameMoment.ToolUse => toolUse,
        GameMoment.Win => win,
        GameMoment.Lose => lose,
        _ => tap
    };

    public AudioClip Pick(GameMoment moment)
    {
        var clips = Clips(moment);
        if (clips == null || clips.Length == 0) return null;
        return clips[Random.Range(0, clips.Length)];
    }
}
