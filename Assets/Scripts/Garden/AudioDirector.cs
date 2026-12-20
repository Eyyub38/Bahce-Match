using System.Collections.Generic;
using UnityEngine;

// GardenController'ın anlarını dinler: efektleri küçük bir kaynak havuzundan çalar, müziği
// temel döngü + bitki katmanları olarak yönetir. Kütüphanede klip yoksa hiçbir şey çalmaz.
public sealed class AudioDirector : MonoBehaviour
{
    private const int PoolSize = 8;

    private GardenController game;
    private AudioLibrary library;
    private SoundGate gate;
    private AudioSource[] pool;
    private int next;
    private AudioSource baseMusic;
    private readonly List<(PlantDefinition plant, AudioSource source, float level)> layers = new List<(PlantDefinition, AudioSource, float)>();
    private readonly HashSet<PlantDefinition> present = new HashSet<PlantDefinition>();

    internal void Init(GardenController game, AudioLibrary library, IEnumerable<PlantDefinition> plants)
    {
        this.game = game;
        this.library = library;
        gate = new SoundGate(library.repeatGap);
        EnsureListener();
        pool = new AudioSource[PoolSize];
        for (int i = 0; i < PoolSize; i++) pool[i] = NewSource(false);

        // Bütün döngüler aynı anda başlar ki katmanlar birbirine oturur.
        double start = AudioSettings.dspTime + 0.1;
        if (library.musicBase)
        {
            baseMusic = NewSource(true);
            baseMusic.clip = library.musicBase;
            baseMusic.volume = library.master * library.music;
            baseMusic.PlayScheduled(start);
        }
        var seen = new HashSet<PlantDefinition>();
        foreach (var plant in plants)
        {
            if (!plant || !plant.musicLayer || !seen.Add(plant)) continue;
            var source = NewSource(true);
            source.clip = plant.musicLayer;
            source.volume = 0;
            source.PlayScheduled(start);
            layers.Add((plant, source, 0f));
        }
        game.Moment += Play;
    }

    private void OnDestroy()
    {
        if (game) game.Moment -= Play;
    }

    private void Update()
    {
        if (!game || layers.Count == 0) return;
        present.Clear();
        var garden = game.Garden;
        for (int i = 0; i < Garden.PlotCount; i++)
            if (garden[i].Plant) present.Add(garden[i].Plant);
        for (int i = 0; i < layers.Count; i++)
        {
            var (plant, source, level) = layers[i];
            level = MusicMix.Step(level, MusicMix.Target(plant, present), Time.unscaledDeltaTime, library.layerFade);
            source.volume = level * library.master * library.music;
            layers[i] = (plant, source, level);
        }
    }

    private void Play(GameMoment moment)
    {
        var clip = library.Pick(moment);
        if (!clip || !gate.Allow(moment, Time.unscaledTime)) return;
        pool[next].PlayOneShot(clip, library.master * library.effects);
        next = (next + 1) % pool.Length;
    }

    // Sahne değiştiren dokunuşlar (menü, sonraki bölüm) için: kaynak sahneler arası yaşar,
    // klip bitince kendini siler; sahne aynı karede kapansa da ses kesilmez.
    internal static void PlayDetached(AudioLibrary library, GameMoment moment)
    {
        if (!library) return;
        var clip = library.Pick(moment);
        if (!clip) return;
        EnsureListener();
        var go = new GameObject("Sound " + moment, typeof(AudioSource));
        DontDestroyOnLoad(go);
        var source = go.GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.PlayOneShot(clip, library.master * library.effects);
        Destroy(go, clip.length + 0.1f);
    }

    // Kamerada dinleyici yoksa ekle; yoksa hiçbir ses duyulmaz.
    internal static void EnsureListener()
    {
        if (FindAnyObjectByType<AudioListener>()) return;
        var cam = Camera.main;
        if (cam) cam.gameObject.AddComponent<AudioListener>();
    }

    private AudioSource NewSource(bool loop)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0;
        return source;
    }
}
