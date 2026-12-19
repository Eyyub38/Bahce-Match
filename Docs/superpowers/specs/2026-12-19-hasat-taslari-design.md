# Hasat taşları · tasarım notu

**Amaç:** GDD'deki hasat ödül taşlarını oyuna eklemek. Ayçiçeği ve domates hasadı tahtaya oyuncunun istediği zaman patlatacağı bir taş düşürür. Böylece 2. ve 3. bölüm GDD'deki haline yaklaşır.

**Kapsam dışı:** 4'lü ve 5'li eşleşmeden çıkan özel taşlar (game designer ile netleşecek), kabak ve onun renk silen taşı, 3D modeller.

## GDD'den gelen kurallar

- Ayçiçeği hasadı **satır temizleyen taş**, domates hasadı **3×3 bomba** bırakır. Marulun ödülü yok.
- Ödül taşı hasat edilen parselin iki sütunundan birinin en üstünden tahtaya düşer.
- Kendiliğinden patlamaz. Oyuncu komşu bir taşla takas edince patlar; bu bir hamle sayılır.
- Başka bir patlama ödül taşına değerse o da patlar.
- Patlamada kırılan her taş normal kuralla kendi sütununun parseline kaynak gönderir.

## Onaylanan kararlar (GDD'nin boş bıraktığı yerler)

| Konu | Karar |
| --- | --- |
| Sütun | Parselin iki sütunundan hasadın olduğu dalgada taş kırılan sütun. İkisinde de kırıldıysa rastgele. Ödül taşı o dolumda yeni taşların en üstünden iner. Test panelinden verilen ödül, sütunun en üst taşının yerine konur. |
| Renk | Ödül taşının rengi yok. Üçlü eşleşmeye girmez, kendisi kaynak göndermez, karıştırmada yerinde kalır. |
| Patlama yeri | Takas yapılır; ödül taşı gittiği hücrede patlar. Satır taşı bulunduğu satırın 8 hücresini, bomba merkezli 3×3 alanı (kenarda kırpılır) kırar. Takasla aynı anda oluşan normal eşleşmeler de aynı dalgada kırılır. İki ödül taşı takas edilirse ikisi de patlar. |
| Zincirleme | Patlama alanındaki her ödül taşı da patlar. Normal eşleşme ödül taşını patlatmaz. |
| İpucu ve ölü tahta | Ödül taşının yanındaki her takas geçerli hamle sayılır. |
| Bölüm sonu | Tahtada kalan ödül taşı sonucu etkilemez. |
| Görünüm | 3D model gelene kadar kodla çizilen geçici taş: satır taşında yatay çift ok, bombada yıldız. |
| Test paneli | Her parsele "Satır taşı" ve "Bomba" düğmesi; ödül taşlı hazır tahta; dökümde düşme ve patlama satırları. |
