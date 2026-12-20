# Ana menü ve bölüm seçimi · tasarım notu

**Amaç:** Oyun bir ana menüyle açılsın: oyunun adı ve logosu, **Oyna** (bölüm seçimi) ve **Kapat**.

**Kapsam dışı:** Asıl logo görseli (2D ekip), ayarlar ekranı, ses ayarı.

## Onaylanan kararlar

| Konu | Karar |
| --- | --- |
| Sahne | Yeni **MainMenu** sahnesi açılış sahnesi (build sırası 0); bahçe sahnesi ikinci. Arka plan oyundaki bahçe; logo ve düğmeler tahta çerçevesinin içindeki koyu panelde. |
| Logo | "Bahçe Match" yazısı ve kodla çizilmiş filiz; asıl logo gelince tek görselle değişir. |
| Ana menü | **Oyna**, **Kapat** (editörde Play'i durdurur), köşede sürüm. |
| Bölüm seçimi | "Bölüm seç"; 5 kart (numara, kısa hedef, en iyi yıldız ★★☆); **Geri**. |
| Kilit | 1. bölüm açık; bir bölüm öncekini kazanınca açılır. Kilitli kart gri, "Kilitli". En iyi yıldızlar ve açılanlar cihazda saklanır (PlayerPrefs). |
| Oyun içi | Sağ üst köşede **Menü** düğmesi bölüm seçimine döner. Son bölümü kazanınca dokunmak bölüm seçimine götürür. Test paneli kilitten bağımsız her bölümü açar. |

## Yaklaşımlar

1. **Seçilen:** Kayıt kuralı küçük bir çekirdek sınıfta (`Progress`, anahtar-değer deposu arayüzüyle test edilir). Menü arayüzü `MainMenu` bileşeninde koddan kurulur (oyundaki paneller gibi); bölüm listesi bahçe prefabındaki GardenController'dan okunur, ikinci bir liste tutulmaz.
2. Menüyü bahçe sahnesinin üstüne bindirmek: tek sahne kalır ama oyun durumu menü açıkken de kurulur ve "ayrı açılış sahnesi" kararıyla çelişir; reddedildi.
