# Hasat taşları · uygulama planı

> **Ajanlar için:** GEREKLİ ALT BECERİ: superpowers:executing-plans. Adımlar `- [ ]` ile takip edilir.

**Amaç:** Ayçiçeği ve domates hasadı tahtaya satır taşı ve bomba düşürsün; oyuncu takasla patlatsın.

**Mimari:** Ödül taşları `Piece` değerleri olarak (`RowBlast`, `Bomb`) tahtada durur. Saf `Blast` sınıfı patlama alanını ve zinciri hesaplar. `BoardResolver.CollapseAndFill` bekleyen ödülleri sütunun en üstüne koyar. `GardenController` hasatta sütunu seçip `Board.DropReward` çağırır.

**Teknoloji:** Unity 6000.7.1f1, C#, NUnit EditMode.

**Kaynak:** [Tasarım notu](../specs/2026-12-19-hasat-taslari-design.md)

## Genel kısıtlar

- `Piece` sırası korunur: Empty 0, Water 1, Light 2, Fertilizer 3, Seed 4, RowBlast 5, Bomb 6. Kaynak dizileri 5 elemanlı kalır; ödül türleri bahçede yok sayılır.
- Ayçiçeği `harvestReward: RowBlast`, domates `Bomb`, marul `Empty`.
- Testler ayna projede batchmode ile çalışır.

## Gözden geçirme odağı

1. Ödül taşı köşede veya kenarda patlarken alan tahtadan taşmaz (Görev 1 testi).
2. Satır taşı aynı satırdaki diğer satır taşını patlatınca sonsuz döngü olmaz (Görev 1 zincir testi).
3. Hasat dalgasında iki parsel aynı anda hasat olursa iki ödül ayrı sütunlara düşer (Görev 2 sütun testi + duman testi).
4. Tahtada ödül taşı varken karıştırma ödülü yerinde bırakır (Görev 1 testi).
5. Ödül taşı takasında takas edilen renkli taş da eşleşirse aynı dalgada kırılır (duman testi).

---

### Görev 1: Tahta çekirdeği

**Dosyalar:** `Piece.cs`, `MatchFinder.cs`, `BoardResolver.cs`, yeni `Board/Core/Blast.cs`, `Garden/Core/Garden.cs` · Test `Assets/Tests/Editor/RewardTests.cs`

**Üretir:** `Piece.RowBlast`, `Piece.Bomb`; `static bool PieceKinds.IsReward(this Piece)`; `static List<ClearedPiece> Blast.Resolve(BoardState board, IEnumerable<Vector2Int> triggers)` (sıralı, tekrarsız, ödül hücreleri dahil); `CollapseAndFill(BoardState board, List<(int column, Piece reward)> pending = null)` tüketilen ödülleri listeden çıkarır.

- [ ] Testler: `RewardPiecesNeverMatch`, `SwapWithRewardIsAlwaysValid` (aynı tür iki ödül dahil), `RowBlastClearsWholeRow`, `BombClearsClippedSquare` (köşe 4 hücre, orta 9), `BlastChainsIntoRewards` (satır taşı → bomba; iki satır taşı aynı satırda), `RewardDropsOnTopOfRefill`, `RewardWaitsWhenColumnIsFull`, `ShuffleKeepsRewardsInPlace`, `GardenIgnoresRewardPieces`.
- [ ] RED → uygula → GREEN. Commit: "Ödül taşları: patlama, zincir ve düşme".

### Görev 2: Hasattan ödül

**Dosyalar:** `PlantDefinition.cs` (`public Piece harvestReward;`), Sunflower/Tomato varlıkları, `Garden.cs` (`static int[] Garden.RewardColumns(int plot, IReadOnlyList<ClearedPiece> wave)`), `Board.cs` (`DropReward(int column, Piece reward)`; ilk dalga = eşleşmeler ∪ patlama), `GardenController.cs`

- [ ] Testler: `RewardColumnsAreThePlotsClearedColumns` (iki sütun, biri, hiçbiri → ikisi), `PlantRewardsMatchTheGdd`.
- [ ] RED → uygula → GREEN. Commit: "Hasat edilen bitki tahtaya ödül taşı düşürür".

### Görev 3: Görünüm, döküm, test paneli

**Dosyalar:** `BoardView.cs` (kodla çizilen geçici ödül taşı), `GardenController.cs` (döküm), `GardenTestPanel.cs`, `ScenarioBoards.cs` (ödül taşlı senaryo), `Docs/GelistirmeYolu.md`

- [ ] Uygula; testler geçer. Duman testi: ayçiçeği hasadı satır taşı düşürür; takasla patlar, satırdaki 8 taş kaynak gönderir; bomba köşede 4 taş kırar; ekran görüntüsünde taşlar ayırt edilir.
- [ ] Commit: "Ödül taşı görünümü, döküm ve test paneli".
