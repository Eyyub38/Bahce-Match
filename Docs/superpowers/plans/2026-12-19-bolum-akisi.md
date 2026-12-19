# Bölüm akışı ve tohum kartları · uygulama planı

> **Ajanlar için:** GEREKLİ ALT BECERİ: superpowers:executing-plans veya superpowers:subagent-driven-development. Adımlar `- [ ]` ile takip edilir.

**Amaç:** Ayçiçeği ve domatesi ekleyip boş parsele 3 tohum gelince kartla bitki seçtirmek ve üç bölümü sonuç panelinden birbirine bağlamak.

**Mimari:** Bahçe kuralları düz C# kalır: `Plot` tohum dolunca seçim bekler, `Garden.Plant` seçimi uygular, kart listesi saf `SeedCards.Offer` fonksiyonundan gelir. `GardenController` bölüm listesini, kart sırasını ve sonuç akışını yönetir. `Board` başlangıç ayarını bölümden alır.

**Teknoloji:** Unity 6000.7.1f1, C#, uGUI `Text`/`Image` (kodla kurulur), Input System `Pointer`, NUnit EditMode.

**Kaynak:** [Tasarım notu](../specs/2026-12-19-bolum-akisi-design.md) · GDD bitki tablosu.

## Genel kısıtlar

- Ayçiçeği: Filiz 2 ışık · Fide 3 ışık · Olgun 3 ışık + 1 su. Domates: Filiz 1 su + 1 ışık · Fide 1 su + 1 gübre + 1 ışık · Olgun 1 su + 1 gübre + 2 ışık.
- Bölüm 1: plants [Marul], hedef Marul×3, öğretici açılış, `Level01Pieces` (25/25/25/25). Bölüm 2: [Marul, Ayçiçeği], hedef Ayçiçeği×2, dağılım su 25, ışık 35, gübre 15, tohum 25. Bölüm 3: [Marul, Ayçiçeği, Domates], hedef Domates×2 + Ayçiçeği×1, dağılım su 25, ışık 30, gübre 20, tohum 25. Hamle 25.
- Kart modu varsayılanı A (`MatchUnlocked`).
- Kart seçimi hamle saymaz; seçim bitene kadar `BoardInput` ve `BoardHints` kapalı.
- Testler `Assets/Tests/Editor/`, asmdef yok. Testler ayna projede batchmode ile çalışır (editör açık).

## Gözden geçirme odağı

1. Seçim bekleyen parsele gelen kaynak boşa gider ve dökümde "parsel boş" yazar (Görev 2 testi).
2. Aynı hamlede iki parsel dolarsa iki seçim sırayla gelir, tahta ikisi bitene kadar kilitli (Görev 4, Play duman testi).
3. Son hamlede tohum dolup bölüm kaybedilirse kart açılmaz, sonuç paneli çıkar (Görev 4 duman testi).
4. 3. bölüm kazanılınca dokunmak 1. bölüme döner (Görev 4 duman testi).
5. Test panelinden bölüm değiştirmek doğru bitkileri ve dağılımı yükler (Görev 4 duman testi).

---

### Görev 1: Kart modu, kart listesi ve yeni bitkiler

**Dosyalar:** Değiştir `Assets/Scripts/Garden/GameTuning.cs` · Oluştur `Assets/Scripts/Garden/Core/SeedCards.cs`, `Assets/Garden/Sunflower.asset`, `Assets/Garden/Tomato.asset` · Test `Assets/Tests/Editor/SeedCardsTests.cs`

**Üretir:**
- `public enum CardMode { MatchUnlocked, AlwaysThree, AllUnlocked }`; `GameTuning.cardMode = CardMode.MatchUnlocked`.
- `public static PlantDefinition[] SeedCards.Offer(IReadOnlyList<PlantDefinition> unlocked, CardMode mode)`: boş dizi = seçim yok (tek bitki doğrudan ekilir). A: 1 bitki → []; n>1 → hepsi. B: her zaman 3, açık bitkiler sırayla tekrar (`unlocked[i % n]`). C: hepsi (1 bitkide de). Açık bitki yoksa [].

- [ ] Testler: `MatchUnlockedSkipsChoiceForOnePlant` ([m] → boş), `MatchUnlockedOffersEveryUnlockedPlant` ([m,s] → [m,s]), `AlwaysThreeRepeatsInOrder` ([m,s] → [m,s,m]; [m] → [m,m,m]), `AllUnlockedShowsSinglePlant` ([m] → [m]), `PlantAssetsMatchTheGdd` (AssetDatabase ile Sunflower ve Tomato: 3 aşama, ihtiyaçlar Genel kısıtlardaki gibi).
- [ ] RED: derleme hatası (`SeedCards` yok).
- [ ] Uygula; varlıkları YAML ile yaz.
- [ ] GREEN: bütün testler geçer. Commit: "Kart modu, kart listesi, ayçiçeği ve domates".

### Görev 2: Seçim bekleyen parsel

**Dosyalar:** Değiştir `Assets/Scripts/Garden/Core/Plot.cs`, `Garden.cs` · Test `GardenTests.cs`

**Üretir:** `PlotChange.AwaitingChoice` (yeni değer); `Plot.AwaitingChoice { get; }`; `Plot.Choose(PlantDefinition plant)` (yalnız seçim beklerken: Plant = plant, aşama 0); `Garden.Plant(int plot, PlantDefinition plant)`. `Receive(amounts, autoPlant)` tohum eşiğinde `autoPlant == null` ise `AwaitingChoice = true`, `Seeds = 0` ve `PlotChange.AwaitingChoice` döner. Seçim beklerken her kaynak boşa gider (`Used` 0) ve `None` döner. `Set(...)` seçim beklemeyi temizler.

- [ ] Testler: `NullAutoPlantMakesPlotAwaitChoice`, `ResourcesWhileAwaitingChoiceAreLost`, `PlantAppliesChoiceAtFirstStage`, `PlantIsIgnoredWhenNotAwaiting` (ekili parselde `Choose` bitkiyi değiştirmez).
- [ ] RED → uygula → GREEN. Commit: "Tohumu dolan parsel bitki seçimini bekler".

### Görev 3: Bölüm tanımları ve tahtanın bölümden kurulması

**Dosyalar:** Değiştir `LevelDefinition.cs` (`autoPlant` yerine `public PlantDefinition[] plants; public PieceDistribution distribution; public bool tutorialOpening;`), `Assets/Garden/Level01.asset` · Oluştur `Level02.asset`, `Level03.asset`, `Assets/Settings/Level02Pieces.asset`, `Level03Pieces.asset` · Değiştir `Assets/Scripts/Board/Board.cs` · Test `Assets/Tests/Editor/LevelAssetTests.cs`

**Üretir:** `Board.Configure(PieceDistribution distribution, bool tutorial)` — `Start`'tan önce çağrılır ve prefab alanlarını ezer. Tahta kurulumu `Awake`'ten `Start`'a taşınır (`view` Awake'te alınır).

- [ ] Test `LevelsMatchTheDesign`: üç bölüm varlığı; bitkiler, hedefler, dağılım ağırlıkları ve öğretici bayrağı Genel kısıtlardaki gibi.
- [ ] RED → uygula (GardenController derlensin diye `level.autoPlant` kullanımları Görev 4'e kadar `level.plants[0]` olur) → GREEN. Commit: "Üç bölüm tanımı; tahta bölümden kurulur".

### Görev 4: Kart seçimi, bölüm geçişi ve test paneli

**Dosyalar:** Değiştir `GardenController.cs`, `GardenTestPanel.cs`, `Assets/BoardDemo/BoardDemo.prefab` (`level` → `levels: [Level01, Level02, Level03]`), `Docs/GelistirmeYolu.md`

Davranış:
- `static int levelIndex`; `Awake` bölümü seçer, `board.Configure(level.distribution, level.tutorialOpening)` çağırır, `Garden(seedsToPlant, cards boşsa level.plants[0] yoksa null)`.
- Dalga dökümünde `AwaitingChoice` → "seçim bekliyor". `BoardSettled`: önce `EndMove`; bölüm sürüyorsa seçim bekleyen parselleri sıraya al, girdiyi kapat, ilk kart panelini göster.
- Kart paneli: başlık "P{n} için bitki seç", kartlar yan yana; her kartta ad ve aşama ihtiyaçları ("Filiz: 2 ışık"). Dokunulan kart `Garden.Plant`; sıra bitince girdi ve ipucu açılır.
- Sonuç: Won ve son bölüm değil → "Kazandın!\nSonraki bölüm için dokun"; son bölüm → "Bahçe tamam!\nBaştan başlamak için dokun" (index 0); Lost → "Hamleler bitti\nTekrar denemek için dokun". Panelin üst satırında "Bölüm n".
- Rozet: "Bölüm n · Hamle k" ve altta hedefler.
- Test paneli: "Bölüm 1/2/3" düğmeleri; parsellerde açık bitkiler arasından seçilen bitkiyle aşama ayarlama.

- [ ] Uygula. Testler 100% geçer.
- [ ] Ayna projede Play duman testi: 2. bölüm yükle; P2'ye 3 tohum verip hamle sonunda kart panelinin açıldığını, girdinin kapalı olduğunu, kart seçince ayçiçeğinin ekildiğini; iki parselde sıralı seçimi; son hamlede kaybetmede kart açılmadığını; 3. bölüm kazanınca 1. bölüme dönüşü doğrula. Ekran görüntüsüyle kart panelini kontrol et.
- [ ] Commit: "Tohum kartı seçimi, üç bölüm ve bölüm geçişi".
