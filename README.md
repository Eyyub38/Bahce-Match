# Bahçe Match

Alttaki tahtada taş eşleştirip üstteki bahçeyi büyüttüğümüz bir mobil match-3 oyunu. Unity sürümü: **6000.7.1f1**. Tasarım ve yol haritası için [Docs](Docs/) klasörüne bak.

# Git rehberi

## Hangi dalda çalışırım?

| Dal | Kim kullanır | Ne girer |
| --- | --- | --- |
| `asset` | 2D, 3D, müzik | Modeller, sprite'lar, sesler, materyaller |
| `update` | Kod 1, Kod 2 | Scriptler, testler, sahne ve prefab bağlantıları |
| `main` | Kimse doğrudan yazmaz | Çalışan son build. Sadece Pull Request ile güncellenir |

## İlk kurulum (bir kez)

Git'i kur: https://git-scm.com/downloads. Sonra bir klasörde terminal aç:

```powershell
git clone https://github.com/Eyyub38/Bahce-Match.git
cd Bahce-Match
git config user.name "Adın Soyadın"
git config user.email "github-epostan@ornek.com"
```

Kendi dalına geç (`asset` ya da `update`):

```powershell
git switch asset
```

Projeyi Unity Hub'dan **Add → project from disk** ile bu klasörü seçerek aç. İlk açılış birkaç dakika sürer.

## Her gün

**1. Başlamadan önce son hali al**

```powershell
git pull
```

**2. Çalış, sonra ne değiştiğine bak**

Unity'de **File → Save** ile sahneyi ve projeyi kaydet.

```powershell
git status
```

**3. Kaydet ve gönder**

```powershell
git add -A
git commit -m "Ne yaptığını kısaca yaz: Marul filiz sprite'ı eklendi"
git push
```

## main'deki yenilikleri kendi dalına almak

Diğer ekibin işi main'e girdikten sonra, haftada birkaç kez:

```powershell
git pull
git merge origin/main
git push
```

## İşi main'e göndermek

1. GitHub'da depoya gir → **Pull requests → New pull request**.
2. **base: `main`**, **compare: `asset`** (veya `update`) seç.
3. Kısa bir açıklama yaz, **Create pull request**'e bas.
4. Bir ekip arkadaşı Unity'de deneyip onaylayınca **Merge** edilir.

## Kurallar

- **`.meta` dosyalarını asla silme ve ayırma.** Her asset'in yanındaki `.meta` onunla birlikte commit edilir. Yoksa sahnedeki bağlantılar kopar.
- **Aynı sahneyi veya prefab'ı iki kişi aynı anda değiştirmesin.** Unity bu dosyaları birleştiremez. Başlamadan önce ekibe yaz.
- **Asset ekibi `Assets/Scripts` klasörüne, kod ekibi sanat dosyalarına dokunmasın.** Gerekirse önce konuşun.
- **Dal değiştirmeden veya `git pull` yapmadan önce Unity'yi kaydet.** Mümkünse kapat.
- **100 MB'den büyük dosya gönderilemez.** Büyük video veya ses varsa önce sıkıştır.
- `Library`, `Temp`, `Logs` gibi klasörler otomatik olarak dışarıda kalır. Bunlarla uğraşma.

## Bir şey ters giderse

| Durum | Ne yap |
| --- | --- |
| `git push` reddedildi ("fetch first") | Önce `git pull`, sonra tekrar `git push`. |
| `git pull` "conflict" dedi | Dosya adını not al ve **dokunmadan** ekibe yaz. |
| Yanlış dala commit ettim | `git status` çıktısıyla birlikte ekibe yaz. Kendin düzeltmeye çalışma. |
| Bir dosyadaki değişikliği geri almak istiyorum | `git restore "Assets/yol/dosya.png"` (henüz commit etmediysen). |
