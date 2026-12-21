# Aletler (kürek ve hortum) · tasarım notu

**Amaç:** GDD'nin alet sisteminin ilk iki aletini eklemek. Eşleşmeler barları doldurur; dolan alet hamle harcamadan kullanılır.

**Kapsam dışı:** Ata tohumları, güneş paneli, geri dönüşüm kutusu, bahçe makası, bölüm öncesi alet seçim ekranı, alet ikonları.

## GDD'den gelen kurallar

- Bar eşleşme sayısıyla değil kırılan taş sayısıyla dolar. Çöp hiçbir barı doldurmaz.
- Aynı eşleşme hem parsele kaynak gönderir hem barı doldurur. Alet kullanmak hamle harcamaz; kullanılınca bar sıfırlanır.
- **Kürek** 9 gübre taşıyla dolar. Seçilen tek taşı kendi sütununun parseline gönderir; çöpse yok eder.
- **Hortum** 12 su taşıyla dolar. Bütün parsellere 1 su verir.
- Alet seçimi 3. bölümde tanıtılır; alet slotu 2.

## Onaylanan kararlar

| Konu | Karar |
| --- | --- |
| Bölümler | Bölüm tanımında alet listesi. 1–2. bölüm alet yok, 3. bölüm kürek + hortum. Seçim ekranı ikiden fazla alet olunca. |
| Dolum | Tahtada kırılan her taş sayılır: kaskad, patlama ve kürekle kırılan dahil. Dolu barın fazlası boşa gider. Kapasiteler GameTuning'de (9, 12). |
| Arayüz | Bahçe kartları ile tahta arasındaki şeritte iki düğme: ad ve "4/9" dolum barı; dolunca parlar. |
| Kürek | Dolu küreğe dokun → hedef seç modu; taşa dokun → taş kırılır. Renkli taş kaynak gönderir, çöp sessizce yok olur, ödül taşı seçilemez. Yerine yeni taş düşer; kaskad normal işlenir, hamle harcanmaz. Küreğe tekrar ya da tahta dışına dokunmak modu iptal eder. |
| Hortum | Dokununca dört parsele 1 su; dökümde görünür; hamle harcanmaz; hedef tamamlanırsa bölüm kazanılır. |
| Kilit | Aletler yalnız tahta durgunken; düşüş, kart seçimi ve sonuç panelinde kilitli. |
| Test | "Aletleri doldur" düğmesi. |
