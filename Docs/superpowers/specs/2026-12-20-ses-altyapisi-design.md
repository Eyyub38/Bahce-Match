# Olaylar ve ses altyapısı · tasarım notu

**Amaç:** Müzisyen ses dosyalarını tek bir varlığa sürükleyip bıraktığında oyun anlarında efektler çalsın ve müzik bahçedeki bitki türleriyle katman katman zenginleşsin (GDD: "bitki türleriyle katman katman zenginleşen müzik, eşleşme ve hasat sesleri").

**Kapsam dışı:** Ses dosyaları (müzisyenden), ses ayarı ekranı, görsel efektler (sonraki parça).

## Kararlar

| Konu | Karar |
| --- | --- |
| Anlar | Eşleşme, çöp eşleşmesi, patlama (ödül/özel taş), ekim, aşama atlama, hasat, kuruma, yabani ot uyarısı (3. kademe), alet doldu, alet kullanıldı, kazanma, kaybetme, düğme dokunuşu. GardenController bunları `Moment` olayıyla duyurur. |
| Ses Kütüphanesi | `Assets/Garden/Audio.asset`: her an için klip listesi (birden çok varyant varsa rastgele biri), ana / müzik / efekt ses seviyesi, aynı anın en kısa tekrar aralığı, müzik temel döngüsü, katman geçiş süresi. Boş alan sessizce atlanır. |
| Efektler | 8 kaynaklı havuz; aynı an aralıktan önce tekrar ederse çalmaz (kaskadda gürültü olmasın). |
| Müzik | Temel döngü + her bitkinin **Music Layer** klibi; hepsi aynı anda başlar, döngüde kalır. Bir parselde o bitki varken katman açılır, kalmayınca kapanır (yumuşak geçiş). |
| Menü | Düğme dokunuşu menüde de çalar; dinleyici yoksa kameraya eklenir. |

## Yaklaşımlar

1. **Seçilen:** Kurallar test edilebilir küçük çekirdek sınıflarda (`SoundMoments`, `SoundGate`, `MusicMix`); `AudioDirector` bileşeni GardenController'ın olayını dinler ve AudioSource'ları yönetir. Oyun kuralları sese hiç bakmaz.
2. Her yerden doğrudan `AudioSource.PlayOneShot`: kurallar ile ses iç içe geçer, müzik katmanı ve tekrar sınırı dağınık kalır; reddedildi.
