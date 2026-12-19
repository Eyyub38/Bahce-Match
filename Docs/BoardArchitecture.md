# Bahçe Match | Coder 1 için tahta mimarisi

İlk hedef, oyuncunun yaptığı tek bir takası son düşüşe kadar çözmek ve her kırılan taşı doğru sütun bilgisiyle Coder 2’ye bildirmek. Bu taslakta adlar ve koordinat düzeni ekip için öneridir.

## Sorumluluklar

Mevcut `Assets/Scripts/Board/Board.cs` dosyasındaki bileşeni sahnede tek bir Board nesnesine bağla. Diğer parçaları ihtiyaç çıktıkça aynı klasörün altında ekleyebilirsin. Core klasöründeki parçalar sahneye, kameraya ve animasyona ihtiyaç duymadan çalışabilsin.

| Parça | Görevi | Ne zaman gerekli |
|---|---|---|
| **Board** | Girdiyi kabul eder, işlemleri sıraya koyar, görsel geçişleri bekler ve sonuçları bildirir. | İlk adım |
| **Core / BoardState** | Taşları iki boyutlu dizide tutar. Sınır kontrolü, okuma, yerleştirme, takas ve temizleme burada yapılır. | İlk adım |
| **Core / Piece** | Taşın türünü taşır. Özel taş özelliğini ileride ayrıca ekleyebilirsin. | İlk adım |
| **Presentation / BoardView** | Hücre koordinatını sahnedeki konuma çevirir. Taş görsellerini oluşturur, hareket ettirir ve kaldırır. | İlk görünür tahta |
| **Input / BoardInput** | Dokunma veya fare hareketini iki komşu hücre arasında takas isteğine çevirir. | İlk etkileşim |
| **Core / MatchFinder** | Yatay ve dikey grupları bulur. Tahtayı değiştirmeden sonucu döndürür. | İlk eşleşme |
| **Core / BoardResolver** | Başlangıç dağılımını, düşüşleri ve yeni taşları hesaplar. Tahtayı BoardState üzerinden günceller. | Rastgele dağıtım ve kaskad |

### Taş nerede duruyor?

Hücreyi dizideki yer, taşı o yerin içeriği olarak düşün. Sol alt köşe **(0, 0)**, sağ üst köşe **(7, 7)**. İlk sayı sütun, ikinci sayı satır. Taşlar düşerken satır azalır. GDD’deki 3. sütun içeride **x = 2** olur.

Taşın konumunu yalnızca diziden oku. Taş silinince hücre boş kalır. İlk sürümde her hücreye ayrı bir GameObject veya Cell sınıfı gerekmiyor. Taş görseli hareket ederken iki hücre arasında kalabilir. Eşleşme hesabında her zaman BoardState kullanılır.

## Bir hamlenin akışı

1. **Hazır olduğunda** Board bir takas isteği alır. Sınır dışı veya komşu olmayan hücreleri reddeder. Geçerli bir çift için yeni girdiyi kilitler.
2. **Takası dene.** BoardState iki taşı değiştirir. BoardView hareketi gösterir. MatchFinder takasa katılan hücrelerden en az birinin eşleşmeye girdiğini kontrol eder.
3. **Eşleşme yoksa** veriyi ve görselleri geri al. Hamle tüketmeden, kaynak göndermeden girişe dön.
4. **Eşleşme varsa** aynı taramada bulunan bütün grupları tek dalga olarak işle. T veya L kesişimindeki ortak hücreyi bir kez say. Taşları silmeden önce türlerini ve o andaki koordinatlarını kaydet.
5. **Temizle ve bildir.** Coder 2 bu dalganın kaynaklarını işler. Taşları düşür, boşlukları doldur ve görsel hareketin bitmesini bekle. Tekrar eşleşme varsa 4. adıma dön.
6. **Tahta durulduğunda** oynanabilir takas kaldığını doğrula. Gerekirse hazır eşleşme üretmeden karıştır. İşlem sonunu bir kez bildir. Bölüm devam ediyorsa ve kart seçimi gibi bir bekleme yoksa girdiyi aç.

İlk üretimde de hazır eşleşme bulunmamalı ve en az bir geçerli takas olmalı. Olası hamleleri ararken her hücreyi yalnızca sağ ve üst komşusuyla geçici olarak takas et, sonucu kontrol et ve her denemeyi geri al. Böylece her komşu çifti bir kez incelenir. İlk üretim, olası takas taraması ve karıştırma bahçeye kaynak göndermez.

Bu akış normal taşlar içindir. Hasat ödülleri eklendiğinde komşuyla takas edilen ödül taşı üçlü beklemeden patlar. Ölü tahta kontrolü de bu hareketi geçerli saymalı.

## Coder 2’ye önerilen bildirimler

| Bildirim | Ne zaman gider | Taşıdığı bilgi |
|---|---|---|
| **PiecesCleared** | Her temizleme dalgasında bir kez | İşlem kimliği, işlemi başlatan eylem, dalga sırası, her taşın türü, kırıldığı koordinat, kırılma sebebi ve varsa eşleşme grubu |
| **BoardSettled** | Kabul edilen işlem tamamen bitince bir kez | Aynı işlem kimliği ve hamle harcanıp harcanmadığı |

İlk dalga 0, kaskadlar 1 ve üstüdür. Eşleşme, patlama ve kürek gibi **kırılma sebepleri** ayrıca taşınır. Böylece Coder 2 güneş panelini kaskada uygulamaz ve kürekle temizlenen çöp için kaynağı azaltmaz.

Sütunları iki taraf da sıfırdan sayarsa parsel eşlemesi **0–1 → P1, 2–3 → P2, 4–5 → P3, 6–7 → P4** olur. Parseli bulmak, fazla kaynağı elemek ve aletleri doldurmak Coder 2’ye aittir. Kürekle taş silme ve hasat taşı ekleme istekleri Board üzerinden geçer. Hamle sayacı ve yabani ot kontrolü, hamle harcayan işlemin sonunda bir kez çalışır.

## Bir takasla iki dalgayı sınama

Bu düzen tahtanın alt kısmından üç sütunluk bir kesit. Komşu ve yeni gelen taşların ek eşleşme oluşturmadığını varsay.

| Satır | 2. sütun · P1 | 3. sütun · P2 | 4. sütun · P2 |
|---|---|---|---|
| 3 | Işık | Gübre | Su |
| 2 | Işık | Tohum | Gübre |
| 1 | Su | **Gübre ↓** | Su |
| 0 | Işık | **Su ↑** | Tohum |

**Takas.** 3. sütunun en altındaki suyu yukarı kaydır. Dizide (2, 0) ile (2, 1) yer değiştirir.

| Adım | Tahtada beklenen | Coder 2’nin alacağı sonuç |
|---|---|---|
| Dalga 0 | Satır 1’de üç su yan yana gelir. | P1’e 1, P2’ye 2 su gider. |
| Dalga 1 | 2. sütundaki üst iki ışık düşer ve dipteki ışıkla birleşir. | P1’e 3 ışık gider. |
| Bitiş | Yeni eşleşme kalmaz. | İki temizleme bildirimi, bir işlem sonu ve bir hamle tüketimi. |

## İlk çalışma oturumu

Sadece Board, BoardState ve Piece ile başla. Sabit bir düzende iki taşı değiştirip geri al. Başlangıç diziliminin eksiksiz geri geldiğini, köşe hücresinin iki komşusu olduğunu ve bir taşı kaldırınca diğer 63 hücrenin değişmediğini doğrula. Ardından BoardView ile aynı dizilimi sahneye yansıt.
