# Bölüm sonu bahçe sahnesi · tasarım notu

**Amaç:** GDD: "Bölüm sonunda büyütülen bahçe kısa bir sahneyle gösterilir." Kazanınca sonuç paneli açılmadan önce bahçe kısa bir an kutlanır.

**Kapsam dışı:** Asıl 2D görseller ve ses (ekipten gelecek); kaybedince sahne yok.

## Kararlar

| Konu | Karar |
| --- | --- |
| Ne zaman | Yalnız kazanınca; kaybedince sonuç paneli hemen açılır. |
| Ne olur | Dört parsel soldan sağa sırayla (0,18 sn arayla) büyüyüp küçülür. Bu bölümde hasat yapılmış parselin yazısı altın renge döner ve üstünden "★ ×N hasat" yükselip söner. |
| Süre | Yaklaşık 1,6 sn; sonra sonuç paneli. Dokunmak sahneyi atlar. |
| Girdi | Sahne boyunca tahta ve aletler kilitli (bölüm bitti). Test paneli sahneyi başlatmaz, ikinci kez de başlatmaz. |

## Yaklaşımlar

1. **Seçilen:** GardenController'da bir coroutine; parsel yazılarını ölçekler, üstlerine geçici yazı koyar. Parsel kartlarının resmi sahne arka planında olduğu için kodla oynatılabilen parça yazılar.
2. Ayrı kutlama sahnesi/Timeline: görseller gelmeden boş bir iskelet olur, reddedildi.
