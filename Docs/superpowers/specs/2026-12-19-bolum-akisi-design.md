# Bölüm akışı ve tohum kartları (yol haritası 6. adım) · tasarım

## Amaç

Jam'in "mutlaka olmalı" listesindeki 3 bitkiyi ve 3 bölümü oynanabilir bir sıraya bağlamak. Kart sunumu game designer ile konuşulacak, bu yüzden üç seçenek ayardan değiştirilebilir. Bu bir test sürümüdür.

## Kapsam

- Ayçiçeği ve domates bitkileri (GDD tablosu): Ayçiçeği 2 ışık → 3 ışık → 3 ışık + 1 su. Domates 1 su + 1 ışık → 1 su + 1 gübre + 1 ışık → 1 su + 1 gübre + 2 ışık.
- Tohum kartı seçimi: boş parsele 3 tohum gelince açık bitkilerden seçim.
- Üç bölüm, bölümler arası geçiş ve sonuç panelinde ilerleme.
- Test panelinde bölüm seçimi ve her bitkiyle parsel ayarlama.

**Kapsam dışı:** çöp, aletler, yabani ot, hasat ödül taşları, puan ve yıldız, kalıcı kayıt.

## Kararlar

| Konu | Karar |
| --- | --- |
| Kart sunumu | `GameTuning.cardMode`: **A** açık bitki sayısı kadar kart, tek bitki açıksa doğrudan ekilir (varsayılan). **B** her zaman 3 kart, açık bitkiler sırayla tekrar eder. **C** bütün açık bitkiler, tek bitkide de kart açılır. |
| Seçim zamanı | Hamle (bütün dalgalar) bitince. Tohumu dolan parsel o ana kadar "seçim bekliyor" durumundadır; bu sırada gelen kaynaklar boşa gider (*parsel boş*). |
| Birden çok parsel | Parsel sırasıyla tek tek seçilir. Seçimler bitene kadar tahta ve ipucu kapalı. Kart seçimi hamle saymaz. |
| Bölüm bitince | Bölüm kazanıldıysa veya kaybedildiyse kart seçimi atlanır. |
| Bölümler | 1: marul, hedef 3 marul, öğretici açılış, eşit dağılım. 2: marul + ayçiçeği, hedef 2 ayçiçeği, ışık ağırlıklı (su 25, ışık 35, gübre 15, tohum 25). 3: üçü de açık, hedef 2 domates + 1 ayçiçeği (su 25, ışık 30, gübre 20, tohum 25). Hepsi 25 hamle. |
| Sonuç paneli | Kazanınca "Sonraki bölüm için dokun", kaybedince "Tekrar denemek için dokun". 3. bölüm kazanılınca "Bahçe tamam!" ve dokununca 1. bölüm. |
| Bölüm hafızası | Oyun açıkken statik bölüm indeksi; sahne yeniden yüklenince korunur, oyun kapanınca 1. bölüme döner. |
| Kart görünümü | Tahtanın üstünde, HUD kanvasında kod ile kurulan panel: başlık "P2 için bitki seç", her kartta bitki adı ve aşama ihtiyaçları. Dokunma `Pointer` ile algılanır (sahnede EventSystem yok). |

## Yaklaşımlar

1. **Seçilen:** Bahçe kuralları düz C# olarak kalır; `Plot` tohum dolunca "seçim bekliyor" durumuna geçer, `Garden.Plant` seçimi uygular. Kart listesi saf bir fonksiyondan gelir ve test edilir. Arayüz `GardenController` içinde kurulur. Mevcut testli yapıya en az değişiklikle oturur.
2. **Elenen:** Seçimi dalga içinde, tahta düşerken durdurmak. `Board` coroutine'ine bekleme noktası eklemek gerekir, kaskad akışını karmaşıklaştırır ve GDD'nin dalga kuralıyla çakışmaz ama kazancı yok.
3. **Elenen:** Kartları Unity UI düğmeleri ve EventSystem ile kurmak. Sahneye EventSystem ve Input System UI modülü eklemek gerekir; prefab düzenlemesi artar. Görsel tasarım netleşince yapılabilir.

## Kurucuya kalanlar

Kart panelinin ölçüleri ve renkleri, kod adları, test paneli düzeni.
