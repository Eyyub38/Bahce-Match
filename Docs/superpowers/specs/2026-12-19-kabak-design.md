# Kabak, renk taşı ve 4. bölüm · tasarım notu

**Amaç:** GDD'deki kabağı, hasat ödülü olan renk taşını ve kabağı tanıtan 4. bölümü eklemek.

**Kapsam dışı:** 5. bölüm (puan sistemi gerekiyor), özel birleşimler ve renk taşının çizimi.

## GDD'den gelen kurallar

- Kabak: filiz 2 gübre 1 su · fide 2 su 2 gübre · olgun 1 su 2 ışık 2 gübre. Hasat ödülü: bir rengin tamamını silen taş.
- 4. bölüm: kabak açılır, hedef 1 kabak, çöp oranı %20.
- Ödül taşı takasla patlar ve hamle sayılır. Patlamada kırılan taş kendi sütununun parseline gider; kırılan çöp etkisizdir.

## Onaylanan kararlar

| Konu | Karar |
| --- | --- |
| Renk taşı takası | Takas edilen komşunun rengindeki bütün taşlar kırılır (renk taşı da). |
| Çöple takas | Bütün çöpler yok olur, etkisizdir. |
| Zincir veya ödülle takas | Tahtada en çok bulunan kaynak rengi silinir; eşitlikte sıralamada önce gelen (su, ışık, gübre, tohum). Öbür ödül de kendi etkisiyle patlar; özel birleşim yok. |
| Görünüm | Geçici: mor taban, beyaz halka. |
| 4. bölüm | Marul, ayçiçeği, domates, kabak açık; hedef 1 kabak; dağılım su 20, ışık 20, gübre 22, tohum 18, çöp 20; kürek, hortum, yabani ot açık; 25 hamle. |
| Test | Bitki seçicide kabak, parsel başına "Renk taşı" düğmesi, renk taşı senaryosu. |

## Yaklaşımlar

1. **Seçilen:** `Blast.Resolve` tetikleyici başına hedef rengi alır; renk taşının alanı o rengin hücreleri. Mevcut zincir ve birleştirme kodu aynen çalışır.
2. Renk taşını ayrı bir çözümleyicide işlemek: zinciri ikinci kez yazmak gerekir, reddedildi.
