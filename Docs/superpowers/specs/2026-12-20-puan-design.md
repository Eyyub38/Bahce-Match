# Puan, yıldızlar ve 5. bölüm · tasarım notu

**Amaç:** GDD'deki hasat puanını, 1–3 yıldızı ve "600 puana ulaş" hedefli 5. bölümü eklemek.

**Kapsam dışı:** Kapanış sahnesi, kayıtlı en iyi skor, yıldız grafikleri.

## GDD'den gelen kurallar

- Puanı yalnız hasat verir: marul düşük, ayçiçeği ve domates orta, kabak yüksek.
- Hedef "2 domates ve 1 ayçiçeği hasat et" ya da "500 puana ulaş" gibi; sonuca göre 1–3 yıldız.
- 5. bölüm: hepsi açık, hedef 600 puan, çöp %25.

## Onaylanan kararlar (deneme değerleri, designer değiştirebilir)

| Konu | Karar |
| --- | --- |
| Bitki puanı | PlantDefinition → Score: marul 40, ayçiçeği 100, domates 100, kabak 250. |
| Gösterim | Puan hedefli bölümde rozette "Puan 340/600"; her bölümde sonuç panelinde ve dökümdeki hasat satırında. (Rozet görseli iki satırlık; üçüncü satır sığmadı.) |
| Puan hedefi | LevelDefinition → Target Score (0: yok). Hasat hedefleriyle birlikte gerekir. |
| Hamle | LevelDefinition → Moves (0: GameTuning'deki 25). 5. bölüm 30. |
| Yıldız | Kazanınca 1; kalan hamle ≥ 5 ise 2, ≥ 10 ise 3. Eşikler GameTuning'de. Sonuç panelinde görünür. |
| 5. bölüm | Dört bitki, hedef 600 puan, dağılım su 19, ışık 19, gübre 19, tohum 18, çöp 25; kürek, hortum, yabani ot. |
| Test | +100 puan düğmesi; bölüm düğmeleri bölüm sayısına göre. |
