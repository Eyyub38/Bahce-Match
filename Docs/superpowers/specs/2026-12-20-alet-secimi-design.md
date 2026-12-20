# Alet seçim ekranı · tasarım notu

**Amaç:** GDD'deki "bölüm başlamadan oyuncu 6 aletten 2'sini seçer" kuralını oyuncuya açmak.

**Kapsam dışı:** Alet ikonları, kilitli/açılan aletler, kayıtlı tercih (oyun kapanınca unutulur).

## Onaylanan kararlar

| Konu | Karar |
| --- | --- |
| Ne zaman | Bölüm varlığındaki **Choose Tools** açıksa (3., 4., 5. bölüm). Tahta görünür, kilitli kalır. |
| Panel | "2 alet seç"; 6 kart 2 sıra; kartta ad, neyle dolduğu, ne yaptığı. Dokunmak seçer/bırakır; üçüncü seçim en eskisinin yerini alır. İki seçiliyken **Başla**. |
| Ön seçim | İlk açılışta bölümün **Tools** listesi; tekrar denemede ve sonraki bölümde son seçim. |
| Test paneli | Panelden alet uygulanınca seçim ekranı atlanır. |

## Yaklaşımlar

1. **Seçilen:** Seçim kuralı küçük bir çekirdek sınıfta (`ToolPicks`), panel GardenController'ın mevcut kart paneli düzeniyle. Aletler Başla'da oluşturulur.
2. Ayrı sahne: sahne geçişi ve durum taşıma gerekir; tek sahnelik yapıya uymaz, reddedildi.
