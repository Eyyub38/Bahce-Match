# 4'lü ve 5'li özel taşlar · uygulama planı

> **Ajanlar için:** GEREKLİ ALT BECERİ: superpowers:executing-plans.

**Amaç:** Düz 4'lü ve 5'li eşleşmeler özel taş bıraksın.

**Mimari:** `Piece.ColumnBlast = 9` (ödül). `Blast` sütunu kırar. `MatchFinder.FindSpecials(board, preferred)` → `List<(Vector2Int cell, Piece kind)>`. `Board.ResolveWaves(matches, spentMove, preferred)`: temizlemeden önce özel taşları bul, `view.Clear` sonrası `state` ve `view.Place` ile koy, sonra düşür. Takasın ilk dalgasında tercih edilen hücreler from/to.

**Kaynak:** [Tasarım notu](../specs/2026-12-20-ozel-taslar-design.md)

## Gözden geçirme odağı

1. Özel taşın hücresi aynı dalgada patlamaya girerse yine de konur (test: yok; duman).
2. Ödül taşı + 4'lü aynı takasta: tercih hücresi ödül taşıysa dizide değildir; en alt/sol seçilir.
3. Karıştırma ve ipucu yeni türü ödül sayar.
4. Senaryo testleri ilk dalga hücrelerini bozmaz.
5. Sütun taşı görünümü (ekran görüntüsü).

### Görev 1: Çekirdek

- [ ] Testler: `HorizontalFourMakesRowBlastAtMovedCell`, `VerticalFourMakesColumnBlastAtBottom`, `FiveMakesColorBlast`, `TShapeMakesNothing`, `TrashFourMakesNothing`, `CrossingFoursTakeDifferentCells`, `ColumnBlastClearsColumn`.
- [ ] RED → GREEN. Commit: "Özel taş bulucu ve sütun taşı".

### Görev 2: Tahta ve görünüm

- [ ] Senaryo testi güncellemesi; duman testi: 4'lü takas özel taş bırakır, hamle 1 düşer, kaynak 4 gider.
- [ ] Commit: "4'lü ve 5'li eşleşmeler özel taş bırakır".
