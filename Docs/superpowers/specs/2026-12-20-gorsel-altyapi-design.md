# Görsel altyapı · tasarım notu

**Amaç:** Kaynakların parsele gittiği görünsün ve sanatçının çizimleri geldiğinde kod değişmeden yerine otursun.

**Kapsam dışı:** Gerçek çizimler, taşların kırılma animasyonu (zaten var).

## Kararlar

| Konu | Karar |
| --- | --- |
| Uçuş | Bir dalgada parselin kullandığı her taşın hücresinden (işe yaramayan taş uçmaz, yerinde yok olur), o sütunun parseline kaynak renginde küçük bir damla uçar (~0.4 sn, kavisli, hafif sıralı). Renkli çizgi kendi renginde; parsele giden (patlamayla kırılmamış, yutulmamış) çöp gri uçar. |
| Kural hemen | Bahçe kuralı kaynağı hemen ekler: hasat, puan, hedef, hamle sonu gecikmez. |
| Parsel yazısı | Parsele uçuş varken yazısı eski hâlinde bekler; son damla varınca güncellenir ve kart küçük bir pop yapar. Hortum, ata tohumu, test paneli uçmaz, hemen yazar. Bölüm bitince bekleyen yazılar hemen güncellenir. |
| Dinleme | Uçuş bileşeni GardenController'ın dalga olayını dinler; kurallar görselden habersiz. |
| Bitki yuvaları | `PlantStage.sprite` (aşama görseli), `PlantDefinition.witheredSprite` (kuruyunca parselde kısa süre). |
| Diğer yuvalar | `Assets/Garden/Visuals.asset`: 3 ot kademesi görseli, 6 alet simgesi (ToolKind sırası). |
| Boş yuva | Görsel atanmadıkça bugünkü yazılı görünüm aynen kalır; atanınca parsel kartının üstünde bitki, ot rozetinin yanında ot, alet düğmesinde simge görünür. |

## Yaklaşımlar

1. **Seçilen:** Hangi taşın hangi parsele uçacağı ve parsel yazısının bekletilmesi test edilen küçük çekirdek sınıflarda (`Flights.Route`, `PlotLag`); görüntü bir bileşende.
2. Bahçe kuralını uçuş bitene kadar geciktirmek: hasat ödülü, hamle sonu ve kazanma zamanlaması bozulur; reddedildi.
