# Bahçe temeli: eşleştir → bitki büyür → bölüm biter

> **Ajanlar için:** GEREKLİ ALT BECERİ: Bu planı görev görev uygulamak için superpowers:subagent-driven-development veya superpowers:executing-plans kullan. Adımlar `- [ ]` onay kutusu biçiminde takip edilir.

**Amaç:** Tahtadan gelen kaynakların parsellerde marulu ekip büyüttüğü, hasatların sayıldığı ve 25 hamlede "3 marul hasat et" hedefiyle kazanılıp kaybedilebilen ilk oynanabilir bölüm.

**Mimari:** Bahçe kuralları, tahtanın Core katmanı gibi sahneden bağımsız düz C# sınıflarıdır (`Plot`, `Garden`, `LevelSession`) ve EditMode testleriyle sınanır. Bitki, bölüm ve ayar değerleri ScriptableObject varlıklarında durur. Tek bir `GardenController` bileşeni Board nesnesinde `PiecesCleared` / `BoardSettled` olaylarına abone olup bu sınıfları sürer ve demo HUD'ın yerini alır.

**Teknoloji:** Unity 6000.7.1f1, C#, URP, Input System, uGUI `Text`, NUnit (Unity Test Framework, EditMode).

**Kaynak:** [GDD](../../../Bahçe%20match-%20GDD.docx) · [GelistirmeYolu.md](../../GelistirmeYolu.md) 4. ve 5. adımlar · [BoardArchitecture.md](../../BoardArchitecture.md)

## Kapsam

Bu plan yol haritasının 4–5. adımlarıdır. Kapsam dışı ve sonraki plana kalanlar: tohum kartı seçimi, ayçiçeği/domates varlıkları ve 2–3. bölümler (6. adım), kırılma sebebi (`ClearReason`), çöp, aletler, yabani ot, puan, yıldız, sonuç ekranı.

## Genel kısıtlar

- Parsel indeksi `piece.Cell.x / 2` (tamsayı), parsel sayısı 4. Ekranda parsel numarası indeks + 1.
- Tohum ekmek için gereken tohum: 3. Bölüm başına hamle: 25. İkisi tek ayar dosyasında (`GameTuning`) tutulur (GDD: "Kodda tek bir ayar dosyasında tutulmalı").
- Marul: Filiz 2 su, Fide 2 su, Olgun ihtiyacı yok → fide dolunca hasat edilir.
- Fazla kaynak boşa gider. Bir dalgada bir parsel en fazla bir aşama ilerler; aynı dalgadaki fazlalık sonraki aşamaya taşınmaz.
- Bölüm 1 hedefi: 3 marul hasat. Son hamledeki hasat, yenilgi kontrolünden önce sayılır.
- Kod adları İngilizce, kullanıcıya görünen metinler ve yorumlar Türkçe (mevcut düzen).
- Testler `Assets/Tests/Editor/` altında, asmdef olmadan (mevcut `BoardTests.cs` düzeni).

## Testleri çalıştırma

Unity Editor açıksa: **Window → General → Test Runner → EditMode → Run All** (veya Unity MCP `run_tests`).
Editor kapalıysa:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe" -batchmode -projectPath "D:\Game_Projects\Bahce Match" -runTests -testPlatform EditMode -testResults "D:\Game_Projects\Bahce Match\Logs\editmode.xml"
```

Geçti sayılması için: çıkış kodu 0 ve sonuç XML'inde `failed="0"`.

## Gözden geçirme odağı

1. **Aynı dalgada fazla su:** Filize 3 su gelince bitki fideye geçer ve fide 0/2 ile başlar (Görev 2 testi).
2. **Son hamlede hasat:** Hamle 0'a inerken hedef tamamlanırsa sonuç Kazandı olmalı, Kaybetti değil (Görev 3 testi).
3. **Ekili parsele tohum, boş parsele fazla tohum:** İkisi de boşa gider; boş parsele aynı dalgada 4 tohum gelirse ekilir ve tohum sayacı 0 olur (Görev 2 testi).
4. **Yatay eşleşme iki parsele bölünür:** (1,1), (2,1), (3,1) sular P1'e 1, P2'ye 2 olarak gider (Görev 2 testi).
5. **Bölüm bitince tahta kilitlenir:** Kazandıktan veya kaybettikten sonra takas ve ipucu çalışmaz (Görev 4, Play kontrolü).

---

### Görev 0: Mevcut durumu ilk commit olarak kaydet

**Dosyalar:** depo kökü (`Library/`, `Temp/`, `Logs/`, `UserSettings/`, `*.csproj` yok sayılıyor).

- [ ] **Adım 1:** `git status --short` çıktısında `Packages/manifest.json` ve `Packages/packages-lock.json` göründüğünü, `Library/` görünmediğini doğrula.
- [ ] **Adım 2:** Mevcut EditMode testlerini çalıştır. Beklenen: 12 test geçer.
- [ ] **Adım 3:** Commit.

```bash
git add -A
git commit -m "Tahta prototipi, dokümanlar ve Unity proje ayarları"
```

---

### Görev 1: Ayar, bitki ve bölüm varlıkları

**Dosyalar:**
- Oluştur: `Assets/Scripts/Garden/GameTuning.cs`
- Oluştur: `Assets/Scripts/Garden/PlantDefinition.cs`
- Oluştur: `Assets/Scripts/Garden/LevelDefinition.cs`
- Oluştur (Editor'da menüden): `Assets/Settings/GameTuning.asset`, `Assets/Garden/Lettuce.asset`, `Assets/Garden/Level01.asset`

**Arayüzler:**
- Üretir:
  - `GameTuning : ScriptableObject` — `[Min(1)] public int seedsToPlant = 3; [Min(1)] public int movesPerLevel = 25;` Menü: `Bahçe Match/Oyun Ayarları`.
  - `[Serializable] public struct ResourceNeed { public Piece kind; [Min(1)] public int amount; }`
  - `[Serializable] public sealed class PlantStage { public string name; public ResourceNeed[] needs; public int Need(Piece kind); }` — `Need` aynı türdeki girdilerin toplamını döndürür, yoksa 0.
  - `PlantDefinition : ScriptableObject` — `public string displayName; public PlantStage[] stages;` Menü: `Bahçe Match/Bitki`. Son aşamanın ihtiyacı dolunca hasat edilir; GDD'deki "Olgun –" bu yüzden aşama olarak eklenmez.
  - `[Serializable] public struct HarvestGoal { public PlantDefinition plant; [Min(1)] public int count; }`
  - `LevelDefinition : ScriptableObject` — `public PlantDefinition autoPlant; public HarvestGoal[] goals;` Menü: `Bahçe Match/Bölüm`. `autoPlant`, kart seçimi gelene kadar 3 tohumla ekilecek bitkidir.

Bu görevin davranışı yok, test etmez; derlenip varlıkların oluşması doğrulamadır.

- [ ] **Adım 1:** Üç dosyayı yukarıdaki imzalarla yaz.
- [ ] **Adım 2:** Unity'de derlemenin hatasız bittiğini doğrula (Console'da kırmızı hata yok).
- [ ] **Adım 3:** Varlıkları oluştur:
  - `GameTuning.asset`: seedsToPlant 3, movesPerLevel 25.
  - `Lettuce.asset`: displayName "Marul"; stages = [{name "Filiz", needs [Water×2]}, {name "Fide", needs [Water×2]}].
  - `Level01.asset`: autoPlant Lettuce; goals = [{Lettuce, 3}].
- [ ] **Adım 4:** Commit: `git add Assets/Scripts/Garden Assets/Settings/GameTuning.asset* Assets/Garden` → `"Bahçe ayar, bitki ve bölüm varlıkları"`.

---

### Görev 2: Parsel ve bahçe kuralları

**Dosyalar:**
- Oluştur: `Assets/Scripts/Garden/Core/Plot.cs`
- Oluştur: `Assets/Scripts/Garden/Core/Garden.cs`
- Test: `Assets/Tests/Editor/GardenTests.cs`

**Arayüzler:**
- Tüketir: Görev 1'deki `PlantDefinition`, `PlantStage.Need(Piece)`; mevcut `ClearedPiece`, `Piece`.
- Üretir:
  - `public enum PlotChange { None, Planted, Grew, Harvested }`
  - `Plot` — `public PlantDefinition Plant { get; }` (boşsa null), `public int StageIndex { get; }`, `public int Seeds { get; }`, `public int Filled(Piece kind)`, `public Plot(int seedsToPlant)`, `public PlotChange Receive(int[] amounts, PlantDefinition autoPlant)`. `amounts` uzunluğu 5, `(int)Piece` ile indekslenir.
  - `Garden` — `public const int PlotCount = 4; public Plot this[int index] { get; }`, `public Garden(int seedsToPlant, PlantDefinition autoPlant)`, `public PlotChange[] ApplyWave(IReadOnlyList<ClearedPiece> pieces)` (uzunluk 4), `public static int PlotOf(Vector2Int cell) => cell.x / 2;`

`Plot.Receive` sırası (imzanın belirlemediği kural):

```
Bitki yoksa:
    Seeds = Seeds + amounts[Seed]; diğer türler boşa gider.
    Seeds >= seedsToPlant ise: Plant = autoPlant, StageIndex = 0, dolu sayılar = 0, Seeds = 0 → Planted
    değilse → None
Bitki varsa:
    her tür için Filled = min(Need, Filled + amounts[tür]); fazla boşa gider (tohum dahil).
    Aşamanın bütün ihtiyaçları doluysa:
        StageIndex++, dolu sayılar = 0
        StageIndex == stages.Length ise: Plant = null, StageIndex = 0, Seeds = 0 → Harvested
        değilse → Grew
    değilse → None
```

`Garden.ApplyWave` dalganın taşlarını önce parsel × tür olarak toplar, sonra her parselde `Receive`'i bir kez çağırır.

- [ ] **Adım 1: Başarısız testleri yaz** (`GardenTests.cs`; marul `ScriptableObject.CreateInstance<PlantDefinition>()` ile testte kurulur, Filiz 2 su / Fide 2 su):

```csharp
[Test] public void ThreeSeedsPlantLettuceAndExtraSeedsAreLost()
// boş parsele bir dalgada 4 tohum → Planted; Plant == lettuce, StageIndex 0, Seeds 0

[Test] public void SeedsAccumulateAcrossWaves()
// 2 tohum → None, Seeds 2; sonra 1 tohum → Planted

[Test] public void ThreeWaterOnSproutStartsSeedlingAtZero()
// ekili filize 3 su → Grew; StageIndex 1, Filled(Water) 0

[Test] public void FullSeedlingIsHarvestedAndPlotEmpties()
// fideye 2 su → Harvested; Plant null, Seeds 0, StageIndex 0

[Test] public void ResourcesOnEmptyPlotAndSeedsOnPlantedPlotAreLost()
// boş parsele 3 su → None, Seeds 0; ekili filize 3 tohum → None, Filled(Water) 0

[Test] public void HorizontalWaterSplitsAcrossPlots()
// P1 ve P2 önce 3'er tohumla ekilir. ApplyWave([(1,1) su, (2,1) su, (3,1) su]):
// sonuç[0] None ve P1 Filled(Water) 1; sonuç[1] Grew, P2 StageIndex 1, Filled(Water) 0
```

- [ ] **Adım 2:** Testleri çalıştır. Beklenen: `Plot`/`Garden` tanımlı olmadığı için derleme hatası.
- [ ] **Adım 3:** `Plot` ve `Garden`'ı yukarıdaki imza ve kurallarla yaz.
- [ ] **Adım 4:** Testleri çalıştır. Beklenen: 6 yeni test ve 12 tahta testi geçer.
- [ ] **Adım 5:** Commit: `"Parsel ekim, büyüme ve hasat kuralları"`.

---

### Görev 3: Bölüm oturumu

**Dosyalar:**
- Oluştur: `Assets/Scripts/Garden/Core/LevelSession.cs`
- Test: `Assets/Tests/Editor/LevelSessionTests.cs`

**Arayüzler:**
- Tüketir: `HarvestGoal`, `PlantDefinition`.
- Üretir:
  - `public enum LevelOutcome { Playing, Won, Lost }`
  - `LevelSession` — `public LevelSession(int moves, IReadOnlyList<HarvestGoal> goals)`, `public int MovesLeft { get; }`, `public int Harvested(PlantDefinition plant)`, `public LevelOutcome Outcome { get; }`, `public void RecordHarvest(PlantDefinition plant)`, `public LevelOutcome EndMove(bool spentMove)`.
  - `EndMove`: `Outcome != Playing` ise hiçbir şey değiştirmeden `Outcome` döner. `spentMove` ise `MovesLeft--`. Sonra önce hedef kontrolü (her hedef için `Harvested >= count` → `Won`), ardından `MovesLeft == 0` → `Lost`.

- [ ] **Adım 1: Başarısız testleri yaz:**

```csharp
[Test] public void SpentMoveDecrementsAndUnspentDoesNot()
// new LevelSession(25, [marul×3]); EndMove(true) → MovesLeft 24; EndMove(false) → 24

[Test] public void ReachingGoalWins()
// 3× RecordHarvest(marul); EndMove(true) → Won

[Test] public void HarvestOnLastMoveWinsInsteadOfLosing()
// new LevelSession(1, [marul×3]); 3× RecordHarvest; EndMove(true) → Won, MovesLeft 0

[Test] public void RunningOutOfMovesLoses()
// new LevelSession(2, [marul×3]); EndMove(true); EndMove(true) → Lost

[Test] public void FinishedSessionIgnoresFurtherMoves()
// Lost sonrası EndMove(true) → Lost, MovesLeft 0 (eksiye düşmez)
```

- [ ] **Adım 2:** Testleri çalıştır. Beklenen: `LevelSession` tanımsız, derleme hatası.
- [ ] **Adım 3:** `LevelSession`'ı yaz.
- [ ] **Adım 4:** Testleri çalıştır. Beklenen: hepsi geçer.
- [ ] **Adım 5:** Commit: `"Bölüm hamle sayacı ve hasat hedefi"`.

---

### Görev 4: Tahtayı bahçeye bağla ve demo HUD'ı değiştir

**Dosyalar:**
- Oluştur: `Assets/Scripts/Garden/GardenController.cs`
- Değiştir: `Assets/BoardDemo/BoardDemo.prefab` (BoardDemoHud yerine GardenController)
- Sil: `Assets/Scripts/Board/Demo/BoardDemoHud.cs` (+ `.meta`)
- Değiştir: `Docs/GelistirmeYolu.md` (BoardDemoHud'a verilen bağlantılar ve "Tahta ile bahçeyi nasıl bağlayalım?" kod örneği GardenController'a)

**Arayüzler:**
- Tüketir: `Board.PiecesCleared`, `Board.BoardSettled`, `Garden.ApplyWave`, `LevelSession.RecordHarvest/EndMove`, `GameTuning`, `LevelDefinition`.
- Üretir: `[RequireComponent(typeof(Board))] public sealed class GardenController : MonoBehaviour` — alanlar `[SerializeField] GameTuning tuning; LevelDefinition level; Text[] plots; Text turn; Text message;`.

Davranış:
- `Awake`: `Garden(tuning.seedsToPlant, level.autoPlant)` ve `LevelSession(tuning.movesPerLevel, level.goals)` kur.
- `OnEnable` / `OnDisable`: BoardDemoHud'daki gibi iki olaya abone ol / çık.
- `PiecesCleared`: `ApplyWave`; her `Harvested` için `RecordHarvest(o parselin hasattan önceki bitkisi)` — bitkiyi `ApplyWave`'den önce oku. Parsel metinlerini yenile.
- `BoardSettled`: `EndMove(spentMove)`; `turn` = `"Hamle  {MovesLeft}"`, hedef metni `"Marul  {hasat}/{hedef}"`. Sonuç `Won` → message "Bahçe hazır! Kazandın", `Lost` → "Hamleler bitti". Sonuç `Playing` değilse `BoardInput` ve `BoardHints` bileşenlerini `enabled = false` yap.
- Parsel metni: boşsa `"Boş\ntohum {Seeds}/{seedsToPlant}"`, ekiliyse `"{displayName} · {stage.name}\n"` + her ihtiyaç için `"{Filled}/{amount} {tür adı}"` (tür adları: su, ışık, gübre, tohum).

- [ ] **Adım 1:** `GardenController`'ı yaz.
- [ ] **Adım 2:** Prefab'da BoardDemoHud bileşenini kaldır, GardenController ekle; plots/turn/message alanlarına BoardDemoHud'ın kullandığı aynı Text nesnelerini, tuning'e `GameTuning.asset`, level'e `Level01.asset` bağla. Sonra `BoardDemoHud.cs`'i sil.
- [ ] **Adım 3:** Bütün EditMode testlerini çalıştır. Beklenen: hepsi geçer (`OpeningSwapGivesSplitWaterThenLightInFirstPlot` dahil).
- [ ] **Adım 4: Play kontrolü** (BoardDemo sahnesi, öğretici açılış):
  - İlk takastan sonra parseller "Boş · tohum 0/3" gösterir (su ve ışık boş parsele boşa gider), hamle 24.
  - Tohum eşleşmesiyle bir parselde 3 tohum toplanınca "Marul · Filiz 0/2 su" görünür.
  - 3 marul hasadında "Bahçe hazır! Kazandın" yazar; ardından sürükleme takas yapmaz ve ipucu çıkmaz.
  - Inspector'da `GameTuning.movesPerLevel` geçici olarak 2 yapılıp oynanınca "Hamleler bitti" görünür ve tahta kilitlenir; değeri 25'e geri al.
- [ ] **Adım 5:** GelistirmeYolu.md'de BoardDemoHud referanslarını GardenController'a çevir; 4. ve 5. satırları tamamlandı olarak işaretle.
- [ ] **Adım 6:** Commit: `"Bahçeyi tahtaya bağla, ilk bölüm oynanabilir"`.

---

## Sonraki plan

Yol haritasının 6. adımı: tohum kartı seçimi (girdiyi seçim bitene kadar kapalı tutan bekleme), ayçiçeği ve domates varlıkları, `LevelDefinition`'a parça dağılımı ve 2–3. bölümler, sonuç ekranı. Çöp ve aletlerden önce `ClearedPiece`'e kırılma sebebi eklenir.
