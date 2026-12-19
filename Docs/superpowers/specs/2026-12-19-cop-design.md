# Çöp · tasarım notu

**Amaç:** GDD'deki çöp taşını eklemek. Çöp tahtada birikerek baskı kurar, eşleşirse parseldeki ilerlemeyi siler. Çöp oranı bölüm zorluğunun ana ayarıdır.

**Kapsam dışı:** Geri dönüşüm kutusu ve kürek (aletler adımı), 3D model.

## GDD'den gelen kurallar

- Çöp beşinci taş türüdür, diğer taşlar gibi eşleşir.
- Eşleşen her çöp, sütununun parselindeki bitkinin o aşamada en son dolan ihtiyaç ikonunu boşaltır. Dikey 3 çöp aynı parselden 3, yatay 3 çöp her parselden 1'er kaynak siler.
- Bitki önceki aşamaya dönmez; yalnızca o anki aşamanın dolu ikonları boşalır.
- Bombayla kırılan çöp parsele gitmez, yok olur. Çöpten özel taş çıkmaz.
- Çöp oranı: 1. bölüm %0, 2. bölüm %10, 3. bölüm %15.

## Onaylanan kararlar

| Konu | Karar |
| --- | --- |
| Boş parsel | Bitkisi olmayan veya seçim bekleyen parselde çöp etkisizdir; tohum sayacı düşmez. |
| Sıra | Aynı dalgada önce kaynaklar, sonra çöp işlenir. Aşama tamamlanırsa çöp yeni (boş) aşamaya düşer. |
| Oranlar | 2. bölüm su 23, ışık 31, gübre 13, tohum 23, çöp 10. 3. bölüm su 21, ışık 26, gübre 17, tohum 21, çöp 15. |
| İpucu | Başka hamle varken ipucu çöp eşleşmesi göstermez. |
| Görünüm | Kodla çizilen gri taş, üstünde koyu çarpı. |
| Test | Parsellere "+çöp", "Dikey 3 çöp" hazır tahtası, dökümde silinen kaynaklar ve etkisizlik nedeni. |
