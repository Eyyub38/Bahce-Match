# Renkli çizgi taşları · tasarım notu

**Amaç:** Satır ve sütun taşı tek başına takasla patlamasın; oyuncu onu kendi rengindeki taşlarla eşleştirerek patlatsın. Oyunu fazla kolaylaştırmadan çizgi taşına hamle değeri katmak.

**Kapsam dışı:** Kombolar (iki özel taşın birleşik etkisi) — kullanıcı kararıyla yok; iki ödül taşı takas edilince bugünkü gibi takasla patlayan taş tek başına patlar. Bomba ve renk taşı değişmez.

## Onaylanan kararlar

| Konu | Karar |
| --- | --- |
| Renk | Satır ve sütun taşı bir kaynak rengi taşır (su, ışık, gübre, tohum). 4'lü eşleşmenin bıraktığı çizgi taşı o rengi alır. |
| Hasat ödülü | Ayçiçeğinin satır taşı (ve test panelinin satır/sütun düğmeleri) düştüğü anda tahtadaki en bol kaynak rengini alır. Varlıklardaki renksiz değerler değişmez. |
| Patlama | Çizgi taşı kendi rengindeki taşlarla eşleşir; eşleşmeye girince satırını/sütununu kırar. Başka bir patlamanın içinde kalırsa da patlar. Kendi rengi parsele kaynak ve aletlere dolum olarak sayılır. |
| Takas | Çizgi taşını taşımak tek başına hamle değildir: eşleşme kurmayan takas geri döner. Bomba veya renk taşıyla takas edilirse o taş patlar (bugünkü gibi). |
| Renk taşı | Takas edildiği çizgi taşının rengini hedefler; o renkteki çizgi taşları da kırılır ve zincirle patlar. |
| İpucu, karıştırma | Çizgi taşı kendi başına hamle sayılmaz; renkli taş gibi eşleşme hamlelerine katılır. Karıştırmada yerinde kalır. |
| Kürek | Çizgi taşını kazamaz (ödül taşı gibi). |
| Görünüm | Taban kaynağın rengi, üstünde ok (satır yatay, sütun dikey). |

## Yaklaşımlar

1. **Seçilen:** Renk taş türünün içinde: `Piece`'e sekiz değer eklenir (`RowWater`…`ColumnSeed`, eski değerlerin sonuna; varlıklardaki sayılar kaymaz). Taşı taşıyan her yol (düşüş, takas, karıştırma) rengi kendiliğinden taşır. Eşleşme türe değil `MatchColor`'a bakar.
2. Tahtaya ayrı bir renk katmanı: takas, düşüş, karıştırma, görünüm ve testler iki diziyi birlikte taşımalı; reddedildi.
