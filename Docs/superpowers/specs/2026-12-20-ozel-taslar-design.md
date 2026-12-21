# 4'lü ve 5'li özel taşlar · tasarım notu

**Amaç:** GDD 19: "4'lü ve 5'li eşleşmeler klasik match-3 özel taşları üretir: 4'lü bir çizgi taşı, 5'li bir renk taşı. Çöpten özel taş çıkmaz."

**Kapsam dışı:** Özel taş birleşimleri (iki özel taşın takası için ayrı etki), T/L şekilleri, 3D modeller.

## Onaylanan kararlar (deneme, designer değiştirebilir)

| Konu | Karar |
| --- | --- |
| 4'lü | Düz yatay 4 → satır taşı; düz dikey 4 → yeni sütun taşı. |
| 5'li | Düz 5 veya daha uzun → renk taşı (kabak ödülüyle aynı). |
| T/L | Özel taş yok. |
| Çöp | Özel taş yok. |
| Yer | Takasta oyuncunun oynattığı hücre; kaskadda dizinin en alt / en sol hücresi. Aynı hücreye iki özel taş düşmez; renk taşı önce yer seçer. |
| Kaynak | Eşleşen her taş, özel taşın yerindeki dahil, kaynak gönderir. |
| Davranış | Ödül taşları gibi: eşleşmez, takasla patlar (hamle), patlamaya değerse patlar. Sütun taşı bulunduğu sütunu kırar. |
| Test | "Dikey 4 su" sütun taşı bırakır; yatay 4 ve yatay 5 senaryoları. |

## Yaklaşımlar

1. **Seçilen:** `MatchFinder.FindSpecials` dalga temizlenmeden önce dizileri okur; Board temizlikten sonra özel taşları hücrelerine koyar, ardından düşüş. Mevcut ödül taşı altyapısı aynen kullanılır.
2. Özel taşı ayrı bir "özel" katmanda tutmak: taş türü ve görünüm iki yerde izlenir, reddedildi.
