# Bahçe Match geliştirme sırası

İlk denemede 3. sütunun en altındaki suyu bir hücre yukarı kaydır. Su eşleşmesi iki parsele dağılmalı. Ardından düşen ışıklar ilk parseli beslemeli. Bu ikisini tek hamlede gözlemlemek hem tahta kurallarını hem de bahçeye giden veriyi sınar.

Unity'de [BoardDemo sahnesini](../Assets/Scenes/BoardDemo.unity) açıp Play'e bas. Game penceresinde 9:16 oranı mobil düzeni gösterir. İki komşu taşa sırayla da dokunabilirsin. Aynı ilk hamleyi yeniden denemek için Play'i durdurup başlat. Başlangıç düzeni ve yeni taşların rastgele sayı üreteci bu amaçla sabit tutuluyor.

| [Başlangıç](BoardDemo-Baslangic.png) | [Bir hamleden sonra](BoardDemo-IlkHamle.png) |
| --- | --- |
| <img src="BoardDemo-Baslangic.png" width="255" alt="Üçüncü sütunun altında işaretli su taşı"> | <img src="BoardDemo-IlkHamle.png" width="255" alt="Birinci parselde 1 su ve 3 ışık, ikinci parselde 2 su"> |

Örnek ilk beş adımı kapsıyor. Parsellerde 3 tohum toplanınca marul ekilir, su ile büyür ve hasat edilir. Ekrandaki sayaç kalan hamleyi ve hasat hedefini gösterir; 25 hamlede 3 marul toplanınca bölüm kazanılır. Kart seçimi, diğer bitkiler, çöp, özel taşlar ve aletler eklenmedi.

## Test paneli

Editörde ve development build'de sol üstteki **Test** düğmesi paneli açar. Panel açıkken tahta girdisi kapalıdır; kapatınca oynamaya devam edilir. Normal build'de panel yoktur.

- **Hazır tahtalar:** Öğretici açılış, dikey 3 su (P2), yatay 3 su (P1 + P2), T kesişimi, dikey 4 su, satır taşı + bomba zinciri, dikey 3 çöp (P2) ve renk taşı (ışık). Yüklenince oynanacak hamle panelde yazar.
- **Bölümler:** 1–5. bölümü doğrudan yükleme.
- **Parseller:** Her parseli boşaltma, bölümde açık bitkilerden birini seçip bir aşamaya koyma, tek tıkla +1 kaynak veya +1 çöp verme, yabani otu bir kademe büyütme ve parselin sütununa satır taşı, bomba veya renk taşı koyma.
- **Bölüm:** ±5 hamle, +100 puan, karıştırma, yeniden başlatma, aletleri doldurma ve iki alet seçip bölümü onlarla yeniden başlatma (aynı bölüm yeniden yüklenince korunur).
- **Dalga dökümü:** Her dalgada her parsele ne geldiği ve neyin neden boşa gittiği. Panel kapalıyken son üç satır ekranın altında görünür.

Dökümdeki boşa gitme nedenleri: *parsel boş* (tohumdan başka kaynak ekilmemiş parsele gelir), *seçim bekliyor* (tohumu dolmuş, bitkisi seçilmemiş parsel), *ekim için fazla*, *bu aşama istemiyor*, *ihtiyaç zaten dolu* ve *ihtiyaçtan fazla*. Bir aşama dolunca aynı dalgadaki fazlalık yeni aşamaya taşınmaz; sayaç yeni aşamada 0'dan başlar.

## Bölümler ve tohum kartları

Beş bölüm [Assets/Garden](../Assets/Garden) içindeki `Level01`–`Level05` varlıklarında tanımlı. Her bölüm açık bitkileri, hasat hedeflerini, taş dağılımını ve öğretici açılışı belirler. 1. bölüm yalnız marulla öğretici açılıştan başlar, hedefi 3 marul. 2. bölümde marul ve ayçiçeği açık, hedef 2 ayçiçeği; ışık daha sık düşer. 3. bölümde domates de açılır, hedef 2 domates ve 1 ayçiçeği. 4. bölümde kabak açılır, hedef 1 kabak; çöp %20, gübre daha sık. 5. bölümde hepsi açık, hedef 600 puan, 30 hamle, çöp %25. Kazanınca ekrana dokunmak sonraki bölümü, kaybedince aynı bölümü açar. 5. bölümden sonra oyun 1. bölüme döner.

**Puan ve yıldız:** Puanı yalnız hasat verir; değeri **PlantDefinition → Score** alanında (marul 40, ayçiçeği 100, domates 100, kabak 250). Bölümün **Target Score** alanı puan hedefi koyar (0: yok); **Moves** alanı hamleyi değiştirir (0: GameTuning'deki 25). Puan hedefli bölümde rozette "Puan 340/600" görünür; her bölümde sonuç panelinde ve dökümdeki hasat satırında yazar. Kazanınca 1 yıldız; kalan hamle 5 veya fazlaysa 2, 10 veya fazlaysa 3 yıldız (**GameTuning → Two/Three Star Moves**). Değerler deneme amaçlı; game designer ile netleşecek.

Boş parsele 3 tohum gelince parsel bitki seçimini bekler. Hamle bitince tahtanın ortasında kartlar açılır; seçim hamle saymaz ve bitene kadar tahta kilitlidir. Aynı hamlede birden çok parsel dolarsa kartlar sırayla sorulur. Bölüm bu hamlede biterse kart açılmaz. Seçim beklerken parsele gelen kaynaklar boşa gider.

Kartların nasıl sunulacağı game designer ile denenecek. **Assets/Settings/GameTuning** içindeki **Card Mode** üç seçenek sunar:

- **A** (varsayılan) · Açık bitki sayısı kadar kart. Tek bitki açıkken kart çıkmaz, bitki doğrudan ekilir.
- **B** · Her zaman 3 kart. Açık bitkiler sırayla tekrar eder.
- **C** · Bütün açık bitkiler. Tek bitki açıkken de kart çıkar.

## Yabani ot

3.–5. bölümde (bölüm varlığındaki **Weeds** ayarı) bir hamlede bitkiye işe yarar kaynak gitmezse yanındaki ot bir kademe büyür ve kartın köşesinde "Ot 3/5" görünür; 3. kademeden itibaren kırmızıdır. 5. kademede (**GameTuning → Weed Limit**) bitki hangi aşamada olursa olsun kurur ve parsel boşalır. Bitkinin istemediği ya da ihtiyacı dolmuş kaynak, çöp ve aletler otu büyütmez; kürek veya hortumla gelen işe yarar kaynak otu sıfırlar. Bitki ekildiği hamlede ot büyümez.

## Aletler

3.–5. bölümde bahçe kartları ile tahta arasındaki şeritte **Kürek** ve **Hortum** düğmeleri var. Hangi bölümde hangi aletin olduğu bölüm varlığındaki **Tools** listesinde; barların kapasitesi **GameTuning** içinde (kürek 9, hortum 12). Barlar tahtada kırılan taş sayısıyla dolar: kürek gübreyle, hortum suyla. Kaskad, patlama ve kürekle kırılan taşlar da sayılır; çöp saymaz. Dolu alet turuncuya döner. Aletler hamle harcamaz ve yalnız tahta durgunken kullanılır.

- **Kürek:** Dokununca "taş seç" moduna geçer; tahtada dokunulan taş kırılır ve kendi parseline kaynak gönderir. Çöp seçilirse yok olur, ödül taşı seçilemez. Düğmeye veya tahta dışına dokunmak modu iptal eder.
- **Hortum:** Dokununca dört parsele birer su verir.
- **Ata tohumu** (9 tohum): Dokununca "parsel seç" moduna geçer; seçilen boş parsel hemen bitki seçimine geçer ve açık bitkilerin hepsi (en çok 4) kart olur.
- **Güneş paneli** (12 ışık): Dokununca "2× bekliyor" olur; sıradaki takasın ilk dalgası (ödül patlaması dahil) parsele iki kat gider, çöp de iki kat siler. Kaskad ve kürek kazısı etkilenmez.
- **Geri dönüşüm** (15 taş, çöp hariç her renk): Basılmaz. Doluyken eşleşen çöp olan ilk dalgada o dalganın bütün çöpünü yutar, bar sıfırlanır.
- **Makas** (12 su veya tohum): Dokununca "parsel seç" moduna geçer; seçilen parselin yabani otu sıfırlanır.

Kapasiteler **GameTuning** içinde.

**Alet seçimi:** Bölüm varlığında **Choose Tools** açıksa (3.–5. bölüm) bölüm "2 alet seç" paneliyle başlar; tahta seçim bitene kadar kilitli. Altı kartta aletin adı, neyle dolduğu ve ne yaptığı yazar; dokunmak seçer veya bırakır, üçüncü seçim en eskisinin yerini alır. İki alet seçiliyken **Başla** bölümü açar. İlk açılışta bölümün **Tools** listesi, sonra oyuncunun son seçimi seçili gelir. Test panelinden alet uygulanınca seçim ekranı atlanır.

## Çöp

Çöp beşinci taş türüdür ve diğerleri gibi eşleşir. Eşleşen her çöp, sütununun parselindeki bitkinin o aşamada en son dolan ihtiyaç ikonunu siler; bitki önceki aşamaya dönmez. Aynı dalgada önce kaynaklar, sonra çöp işlenir. Boş veya seçim bekleyen parselde çöp etkisizdir. Bombayla kırılan çöp parsele gitmez. İpucu, başka hamle varken çöp eşleşmesi göstermez. Çöp oranı bölümün taş dağılımındaki **Trash** ağırlığıdır: 1. bölüm %0, 2. bölüm %10, 3. bölüm %15, 4. bölüm %20, 5. bölüm %25. Dökümde "çöp +3 (1 kaynak silindi: ışık; 2 etkisiz)" gibi satırlar görünür.

## Hasat taşları

Ayçiçeği hasadı **satır taşı**, domates hasadı **bomba**, kabak hasadı **renk taşı** bırakır; marulun ödülü yok. Ödül, hasat edilen parselin o dalgada taş kırılan sütununun en üstünden iner (ikisinde de kırıldıysa rastgele biri). Ödül taşının rengi yoktur, eşleşmeye girmez ve karıştırmada yerinde kalır. Herhangi bir komşusuyla takas edilince gittiği hücrede patlar ve bir hamle harcanır. Satır taşı (renkli; bkz. Özel taşlar) eşleşince bulunduğu satırı, bomba çevresindeki 3×3 alanı kırar. Renk taşı takas edildiği komşunun rengindeki bütün taşları kırar; çöple takas edilirse bütün çöpler yok olur. Başka bir patlamayla ya da başka bir ödül taşıyla tetiklenirse tahtada en bol kaynak rengini siler. Patlamaya giren ödül taşları da patlar. Kırılan her renkli taş kendi sütununun parseline kaynak gönderir. 3D modeller gelene kadar ödül taşları kodla çizilir ([RewardMesh](../Assets/Scripts/Board/Presentation/RewardMesh.cs)). Bitkinin ödülü **PlantDefinition → Harvest Reward** alanında.

## Kaynak uçuşu ve görsel yuvaları

Eşleşen taşlar kırılınca parselin gerçekten kullandığı her taştan, kaynağın renginde bir damla o sütunun parseline uçar (bir ikon silen çöp gri). Parselin işine yaramayan taş (ihtiyacı dolmuş kaynak, boş parsele tohum dışı kaynak, seçim bekleyen parsele her şey) uçmaz, kırıldığı yerde yok olur. Bahçe kuralı kaynağı hemen ekler; hasat, puan ve hamle sonu gecikmez. Parsel yazısı son damla inene kadar eski hâlinde bekler, inince güncellenir ve yazı küçük bir zıplama yapar. Hortum, ata tohumu ve test paneli uçmaz. Bölüm bitince bekleyen yazılar hemen güncellenir ([FlightDirector](../Assets/Scripts/Garden/FlightDirector.cs)).

Çizimler geldiğinde kod değişmeden yerine oturur; yuva boşken bugünkü yazılı görünüm kalır:

- Bitki varlığında her aşamanın **Sprite** alanı: parsel kartının üstünde, saksı filizinin yerinde görünür. **Withered Sprite**: bitki yabani ottan kuruyunca parselde 1,2 saniye görünür.
- **Assets/Garden/Visuals.asset**: 3 ot kademesi (1, 2, 3+; ot rozetinin solunda) ve 6 alet simgesi (Kürek, Hortum, Ata tohumu, Güneş paneli, Geri dönüşüm, Makas sırasıyla; alet düğmesinin solunda).

## Ses

Bütün sesler tek varlıkta: **Assets/Garden/Audio.asset** (Ses Kütüphanesi). Her oyun anına bir veya birkaç klip sürüklenir; birden çoksa her seferinde rastgele biri çalar, boş alan sessiz kalır. Anlar: eşleşme, çöp eşleşmesi, patlama (ödül/özel taş), ekim, aşama atlama, hasat, kuruma, ot uyarısı (rozet kırmızıya dönünce), alet doldu, alet kullanıldı, kazanma, kaybetme, dokunuş (düğmeler, kartlar, menü). Aynı an **Repeat Gap** süresinden kısa aralıkla tekrar ederse çalmaz (kaskad gürültüsü). Ana, müzik ve efekt ses seviyeleri de burada.

Müzik: **Music Base** hep çalan döngü; her bitkinin **Music Layer** alanı (bitki varlığında) o bitki bir parseldeyken **Layer Fade** süresinde açılır, kalmayınca kapanır. Katmanlar temel döngüyle birlikte başlar; aynı uzunlukta hazırlanmalı. Anlar GardenController'ın `Moment` olayıyla duyurulur ([AudioDirector](../Assets/Scripts/Garden/AudioDirector.cs)); görsel efektler de aynı olayı dinleyebilir.

## Ana menü

Oyun **MainMenu** sahnesiyle açılır (build sırası 0, bahçe sahnesi 1). Arka plan oyundaki bahçe; logo ("Bahçe Match" ve kodla çizilmiş filiz), **Oyna** ve **Kapat** tahta çerçevesinin içindeki panelde, sürüm yeşil rozette. **Oyna** bölüm seçimini açar: her kartta bölüm numarası, hedef ve en iyi yıldızlar. 1. bölüm açık; bir bölüm öncekini kazanınca açılır, kilitli kart gri. İlerleme cihazda saklanır (PlayerPrefs; editörde sıfırlamak için **Edit → Clear All PlayerPrefs**). Oyun ekranının sağ üst köşesindeki **Menü** düğmesi bölüm seçimine döner; son bölümü kazanınca dokunmak da oraya götürür. Editörde bahçe sahnesi açıkken Play'e basmak doğrudan oyunu başlatır; test paneli her bölümü kilitten bağımsız açar. Bölüm listesi bahçe prefabındaki GardenController'dan okunur ([MainMenu](../Assets/Scripts/Garden/MainMenu.cs)).

## Bölüm sonu sahnesi

Kazanınca sonuç paneli açılmadan önce yaklaşık 1,6 saniyelik bir kutlama oynar: dört parsel soldan sağa sırayla büyüyüp küçülür, bu bölümde hasat yapılan parselin yazısı turuncuya döner ve üstünden "★ ×N hasat" rozeti yükselip söner. Dokunmak sahneyi atlar. Kaybedince sonuç paneli hemen açılır. Asıl 2D görseller gelene kadar kodla çizilir ([GardenController](../Assets/Scripts/Garden/GardenController.cs) → Celebrate).

## Özel taşlar

Düz 4'lü eşleşme bir çizgi taşı bırakır: yatay 4'lü **satır taşı**, dikey 4'lü bulunduğu sütunu kıran **sütun taşı** (dikey ok). Çizgi taşı eşleşmenin rengini taşır (tabanı o renkte). Kendi rengindeki taşlarla eşleşir ve eşleşince satırını ya da sütununu kırar; tek başına takasla patlamaz, eşleşme kurmayan takası geri döner. Başka bir patlamanın içinde kalırsa da patlar. Ayçiçeğinin satır taşı düştüğü anda tahtadaki en bol kaynak rengini alır. Renk taşı bir çizgi taşıyla takas edilirse onun rengini hedefler. İki özel taşın birleşik etkisi (kombo) yok. Düz 5'li ve daha uzun eşleşme **renk taşı** bırakır. T ve L şekilleri ile çöp eşleşmeleri özel taş bırakmaz. Özel taş takasta oyuncunun oynattığı hücreye, kaskadda dizinin en alt ya da en sol hücresine konur; dizinin bütün taşları kaynağını parsele gönderir. Özel taşlar hasat taşlarıyla aynı kurallarla patlar. Test panelinde **Dikey 4 su**, **Yatay 4 su** ve **Yatay 5 su** senaryoları var.

## Hareketli ipucu

[İlk ipucunu izle](BoardHint.mp4). Açılışta üç su taşı birlikte parlar. Kaydırılacak su, okun gösterdiği yöne hafifçe yaklaşır. Ortadaki gübre bu eşleşmeye girmediği için yerinde kalır.

Her hamleden sonra [MatchFinder](../Assets/Scripts/Board/Core/MatchFinder.cs) geçerli bir takası bulur. Eşleşmeyi geçici takasla hesaplayıp taşların hareketten önceki hücrelerine döner. [BoardHints](../Assets/Scripts/Board/Presentation/BoardHints.cs) yalnızca o görselleri hareket ettirir. Dokununca veya bir taşı seçince ipucu durur. Taşlar düşerken ipucu gösterilmez.

Unity'de **Board → Board Hints** bileşeninden süreleri saniye cinsinden değiştirebilirsin. İlk gösterim 5 saniye sonra başlar. Sonraki hamlelerde tahta 8 saniye boşta kalınca ipucu görünür. Efekt 1,65 saniye sürer, 4 saniye ara verip tekrarlanır.

## Hangi sırayla ilerleyelim?

| Sıra | Birlikte kuracağımız parça | Çalıştığını nasıl anlarız? |
| --- | --- | --- |
| 1 | **Kod 1** · Dört kaynak türü ve 8×8 tahta. Önce sabit bir dizilim kullan. | Köşenin iki komşusu var. Bir takası geri alınca 64 hücre de eski halinde. |
| 2 | **Kod 1** · Taşları göster, dokunmayı komşu iki hücreye çevir, yatay ve dikey en az üçlüleri bul. | Çapraz takas yapılamıyor. Eşleşmeyen takas geri dönüyor ve hak eksilmiyor. |
| 3 | **Kod 1** · Eşleşen hücreleri bir kez say, temizle, düşür, doldur ve tekrar tara. Sonuçları dört parselde göster. | Örnek takasta iki dalga, altı taş ve bir hamle var. T kesişimi iki kez sayılmıyor. |
| 4 ✓ | **Kod 2** · Tek bitkiyle başla. Boş parselde 3 tohum biriktir, marul ek, filize 2 su, fideye 2 su ver. | İlk aşamaya aynı dalgada 3 su gönderince fide 0/2 suyla başlıyor. Bir sonraki 2 su hasat sağlıyor. |
| 5 ✓ | **Kod 1 ve 2** · Başlangıç dağılımını çeşitlendir, mevcut hamle kontrolünü yeni dağılımda da kullan. İlk bölümü 25 hamle ve 3 marul hedefiyle tamamla. | Başlangıçta bedava eşleşme yok. Karıştırma kaynak veya hamle üretmiyor. Son hamledeki hasat, yenilgi kontrolünden önce sayılıyor. |
| 6 | **Jam için gerekli içerik** · Ayçiçeği ve domatesi ekle. Açılmış bitkiler arasından kart seçimini, bölüm tanımlarını ve sonuç ekranını bağla. | İkinci bölümde 2 ayçiçeği, üçüncüde 2 domates ve 1 ayçiçeği hasat edilebiliyor. |
| 7 | **Kapsam genişletme** · Dörtlüden çizgi, beşliden renk taşı üret. GDD'nin ek içerik sırasıyla çöpü, aletleri, yabani otu, hasat taşlarını, kabağı ve son iki bölümü ekle. | Çöp özel taş üretmiyor. Aletler hak eksiltmiyor. Hasat taşı üçlü olmadan komşu takasıyla patlıyor. |

GDD'nin bölüm örnekleri ikinci bölümde çöp, üçüncüde alet içeriyor. Jam listesinde ikisi de ek kapsamda. Önerim, önce üç bölümün hedeflerini oynanabilir yapmak ve bu mekanikler hazır olunca ilgili bölümlerde açmak. Dörtlü ve beşli özel taşların teslim sırası da bir planlama önerisi.

## İlk takasın kodunu nasıl okuyalım?

1. [OpeningBoard.Create](../Assets/Scripts/Board/Demo/OpeningBoard.cs) satırları yukarıdan aşağıya yazar. [BoardState](../Assets/Scripts/Board/Core/BoardState.cs) alttan sayar. Örnekte alt iki satırın üçüncü harfleri W ve F. Bunlar (2, 0) ve (2, 1) hücreleri.
2. [BoardInput](../Assets/Scripts/Board/Input/BoardInput.cs) parmağın veya farenin hareketini bu iki koordinata çevirir. [Board.RequestSwap](../Assets/Scripts/Board/Board.cs) tahta meşgulse ya da hücreler komşu değilse isteği reddeder.
3. [MatchFinder.WouldMatch](../Assets/Scripts/Board/Core/MatchFinder.cs) takası veride dener ve geri alır. [BoardView](../Assets/Scripts/Board/Presentation/BoardView.cs) takası gösterir. Geçersizse görsel de geri döner. Geçerliyse Board veriyi değiştirir ve tüm eşleşmeleri bulur.
4. [BoardResolver.CollapseAndFill](../Assets/Scripts/Board/Core/BoardResolver.cs) her sütunu aşağıdan yukarıya okur. Boş olmayan taşları sırayla en alttaki boşluğa indirir ve üstten yeni taş ekler. Board yeni eşleşme kalmayana kadar döngüyü sürdürür.
5. [GardenController.Receive](../Assets/Scripts/Garden/GardenController.cs) her dalgada çalışır ve kaynakları [Garden.ApplyWave](../Assets/Scripts/Garden/Core/Garden.cs) ile parsellere dağıtır. Tahta durulunca [LevelSession.EndMove](../Assets/Scripts/Garden/Core/LevelSession.cs) hamleyi düşer ve bölüm sonucunu kontrol eder.

Tahtada geçerli takas kalmazsa aynı taşlarla 256 defaya kadar karıştırma denenir. Başarısız olursa demo sabit başlangıç dizilimine döner. Yeni bölüm üreticisini eklerken bu geri dönüşü de bölüm kurallarına bağla.

## Tahta ile bahçeyi nasıl bağlayalım?

Kod 2'nin ilk bileşenini Board ile aynı nesneye ekleyebilirsin. [GardenController](../Assets/Scripts/Garden/GardenController.cs) içindeki abonelikleri örnek al. `OnEnable` içinde iki olaya abone ol, `OnDisable` içinde aynı metotları çıkar. `PiecesCleared` içindeki liste her dalga için ayrı gelir. `BoardSettled` aynı işlem numarasıyla yalnızca bir kez gelir. Bahçedeki kaynakları hamle başında sıfırlama.

```csharp
// Garden.ApplyWave içindeki dağıtım
foreach (var piece in pieces)
    amounts[PlotOf(piece.Cell), (int)piece.Kind]++;
```

[Tahta testlerinde](../Assets/Tests/Editor/BoardTests.cs) önce `OpeningSwapGivesSplitWaterThenLightInFirstPlot` örneğini oku. Aynı senaryoyu Play'de çalıştırdığında aşağıdaki üç bildirimi bekle.

| Bildirim | İçerik | Sonuç |
| --- | --- | --- |
| PiecesCleared, işlem 1, dalga 0 | (1, 1), (2, 1), (3, 1) hücrelerinde su | P1 +1 su, P2 +2 su |
| PiecesCleared, işlem 1, dalga 1 | (1, 0), (1, 1), (1, 2) hücrelerinde ışık | P1 +3 ışık |
| BoardSettled, işlem 1 | spentMove = true | Toplam bir hamle |

**Bir hareketi tek yerden başlat.** Girdi yalnızca başlangıç ve hedef hücreyi verir. Tahta sınırı, komşuluğu ve eşleşmeyi denetler. Animasyon ve düşüş sırasında yeni istek kabul etmez. Sol alt (0, 0), sağ üst (7, 7). Taş düşerken y azalır.

**Her dalgada kırılan taşları taşı.** Taşın türünü ve koordinatını temizlemeden önce kaydet. Bahçe her taş için `parsel = x / 2` hesabını tamsayılarla yapar. Ekranda parseli numaralandırırken sonuca 1 eklenir. Böylece 2, 3 ve 4. sütunlardaki sular içeride 1, 2 ve 3 indekslerinden okunur. Sonuç P1 için 1 su, P2 için 2 sudur.

**Bitkiyi dalga içinde güncelle.** Her parsele gelen kaynakları türlerine göre topla. O anda açık olan aşamanın ihtiyacını doldur, fazlasını at ve sonra büyümeyi değerlendir. Bir sonraki kaskad yeni aşamayı besleyebilir. İlk bölümde tek tür açıkken doğrudan marul ekmek bir prototip önerisi. Kartlar devreye girince aynı anda dolan parsellerin seçimlerini sıraya al ve seçimler tamamlanana kadar girdiyi kapalı tut.

**Hamleyi bir kez kapat.** Son kaskad, düşüş ve gerekiyorsa karıştırma tamamlanınca tahta işlem sonunu bildirir. Bölüm yöneticisi sadece hamle harcayan işlemlerde sayacı azaltır. Hedefi kontrol et, hedef tutmadıysa kalan hamlelere bak. Yabani ot eklendiğinde bütün dalgalarda kaynak alan parselleri tek hamle boyunca kaydet. Kaynak alanın otunu sıfırla, diğer ekili parsellerin otunu bir kez büyüt. Çöp bu işareti vermez.

## Sonraki mekanikleri nereye ekleyeceğiz?

- **Çöp** eşleşmeyle kırılırsa sadece mevcut aşamada en son dolan ikonu siler. Bu nedenle ikonların dolma sırasını parsel tutmalı. Patlama ve kürekle kırılan çöp zarar vermez. Taşın kırılma nedenini bu aşamada bildirime ekle.
- **Aletler** bitkinin kabul ettiği miktardan bağımsız olarak kırılan taş sayısıyla dolar. Önce kürek ve hortumu kur. Kürek tahtadan bir hücre temizlemesini ister, hortum dört parsele su yollar. İkisi de hamle harcamaz. Güneş panelini oyuncunun ilk eşleşmesine uygula. Kaskadı ve bar dolumunu çarpma. Geri dönüşüm kutusu doluyken ilk çöp grubunu yutar.
- **Hasat ödülü** için bahçe tahtaya parselin iki sütunundan birini bildirir. Tahta ödülü üstten düşürür. Patlamada her taş kendi konumundan kaynak yollar. Olası takas taramasına ödül taşlarını da kat.
- **Görseller** için aynı hücre koordinatını kullan. Alt bölümde taş modellerini, üstte 2D parselleri değiştirirken kurallar sabit kalır. Kaynak uçuşu her taşın kırıldığı yerden başlar. Alet barları ikisinin arasına gelir.

## GDD'de netleştirilecek kararlar

Metin ve ayar tablosu 8×8, açıklama çizimi 8×6. Uygulamada 8×8 kullanıyoruz. Marul için bitki tablosundaki 2 + 2 suyu esas alıyoruz. Üçten az bitki açıkken kartların nasıl sunulacağı game designer ile denenecek (yukarıdaki Card Mode). Aynı anda oluşan birden fazla eşleşmede güneş panelinin hangi grubu etkileyeceği ve özel taşların hangi hücrede oluşacağı tasarım kararı bekliyor.
