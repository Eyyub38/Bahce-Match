# Alet seçim ekranı · uygulama planı

> **Ajanlar için:** GEREKLİ ALT BECERİ: superpowers:executing-plans.

**Amaç:** 3.–5. bölüm başında oyuncu iki alet seçsin.

**Mimari:** `ToolPicks` (çekirdek): `Toggle(kind)`, en çok 2, üçüncüsü en eskiyi atar; `Ready`; `Picked`. `LevelDefinition.chooseTools`. GardenController: `toolPanel`; `Playable` onu da kontrol eder; Başla aletleri `CreateToolButton` ile kurar ve statik `lastTools`'a yazar.

**Kaynak:** [Tasarım notu](../specs/2026-12-20-alet-secimi-design.md)

## Gözden geçirme odağı

1. Panel açıkken tahta, ipucu ve alet şeridi kapalı (duman).
2. Başla'ya basan dokunuş tahtaya geçmez (ertelenmiş kilit açma).
3. Test paneli açıkken panel dokunuşları yok sayılır.
4. Kaybedince tekrar denemede son seçim gelir; 1. bölüme dönünce ekran yok.
5. Kartlardaki metinler sığar (ekran görüntüsü).

### Görev 1: Kural ve ayar

- [ ] Testler: `ToolPicksKeepsTwoNewest`, `ToolPicksToggleOff`, `LevelsMatchTheDesign` (chooseTools 3–5).
- [ ] RED → GREEN. Commit: "Alet seçimi kuralı ve bölüm ayarı".

### Görev 2: Panel

- [ ] Duman testi: 3. bölüm panelle açılır, girdi kilitli; seçim ve Başla; tekrar denemede son seçim; ekran görüntüsü.
- [ ] Commit: "Bölüm başında alet seçim paneli".
