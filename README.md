# Speech Studio

Windows sesleriyle metin seslendirme ve Vosk ile Türkçe çevrimdışı konuşma tanıma uygulaması.

**Ders:** YMH 219 - Nesne Tabanlı Programlama  
**Öğrenci:** Efecan Önal  
**Öğrenci numarası:** 250541093

## Teknolojiler

C# · .NET 10 · Windows Forms · Windows x64

NuGet: NAudio 2.2.1, System.Speech 10.0.0, Vosk 0.3.38.

## Kurulum ve çalıştırma

Windows 10/11 x64 ve .NET 10 SDK gerekir. Visual Studio kullanacaksan .NET 10 destekleyen bir sürümde **.NET masaüstü geliştirme** iş yükü kurulu olmalı.

```powershell
git clone https://github.com/efecan10/YMH219-SpeechApp.git
cd YMH219-SpeechApp
dotnet restore
dotnet build -c Release
dotnet run --project src/SpeechApp/SpeechApp.csproj -c Release
```

Visual Studio'da `YMH219-SpeechApp.sln` dosyasını aç; `SpeechApp` projesini başlangıç projesi seç ve F5 ile çalıştır. NuGet sürümleri `packages.lock.json` içinde sabitlenmiştir. `bin/`, `obj/` ve `.vs/` depoya dahil edilmez.

## Temel özellikler

- Text-to-Speech: metni seslendir, duraklat/devam et, durdur ve temizle
- Kurulu Windows sesleri arasından seçim ve -10…10 hız ayarı
- Speech-to-Text: mikrofondan Türkçe konuşmayı metne aktar
- Model yüklenirken arayüzün yanıt vermeye devam etmesi
- WAV dosyasından Türkçe metin çıkarma
- Zaman damgalı sonuçlar ve TXT kaydetme
- Mikrofon/model/ses hatalarının anlaşılır gösterimi
- Seslendirme ile mikrofonun aynı anda başlatılmasını önleme

## Kullanım

1. Sol listeden bir ses seç, metin yaz ve Oku düğmesine bas. Türkçe için Windows Türkçe sesi gerekir; test bilgisayarında Microsoft Tolga kullanıldı.
2. Duraklat / sürdür ve Durdur düğmelerini dene.
3. Sağ tarafta Dinlemeyi başlat düğmesine bas. İlk kullanımda Türkçe model belleğe yüklenir.
4. Türkçe konuş; kısa bir duraklama sonrasında sonuç yazılır. Durdur kalan son ifadeyi de işler.
5. İstersen WAV aç ile önceden kaydedilmiş bir ses dosyasını çözümle ve TXT kaydet ile sonucu dışa aktar.

## Nesne tabanlı tasarım

| Sınıf | Sorumluluk |
|---|---|
| `OfflineRecognizer` | Vosk modelini ve 16 kHz tanıyıcıyı yönetir; JSON sonuçtan metni çıkarır. |
| `SpeechService` | System.Speech seslendirme, NAudio mikrofon yakalama, WAV dönüşümü ve kaynak temizliği. |
| `MainForm` | Ses seçimi, metin alanları ve asenkron kullanıcı işlemleri. |
| `StudioForm / Ui` | Ortak görünüm, durum bildirimi ve arayüz yardımcıları. |
| `SelfTests` | Donanıma bağlı olmayan temel davranışların doğrulanması. |

## Ekran görüntüleri

Gerçek Windows Forms arayüzünden uygulamanın ekran görüntüsü modu ile alınmıştır.

![Ana ekran](docs/screen-1.png)

![İkinci durum](docs/screen-2.png)

## Doğrulama

```powershell
powershell -ExecutionPolicy Bypass -File scripts/verify.ps1
```

Betik Release derlemesini ve `--self-test` kontrollerini çalıştırır. Sonuç `test-results.txt` dosyasına yazılır; başarısızlıkta sıfırdan farklı çıkış kodu döner. Doğrulama kapsamı ve ortamı [test raporunda](docs/TEST-REPORT.md) açıklanmıştır.

### Elle kontrol listesi

- [ ] Türkçe ses seçip metni okut; duraklat, sürdür ve durdur.
- [ ] Boş metinde hata geri bildirimini kontrol et.
- [ ] Mikrofona Türkçe konuş; Durdur sonrası son ifadenin yazıldığını gör.
- [ ] Mikrofon yokken veya erişilemiyorken anlaşılır hata mesajını doğrula.
- [ ] Bir WAV dosyası aç, çıkan metni TXT olarak kaydet.

## Bilinen sınırlamalar / geliştirme notları

Türkçe Vosk modeli depoda bulunur; çalışma anında internet/API anahtarı gerekmez. İlk NuGet geri yüklemesi internet ister. Seslendirme kurulu Windows seslerine bağlıdır. Mikrofon varsayılan ilk giriş cihazını kullanır; izinler kapalıysa veya cihaz yoksa hata gösterilir. Gürültü, vurgu ve kısa duraksamalar tanıma kalitesini etkiler. Noktalama otomatik eklenmez. Windows SAPI tanıma motorlarına bağımlı değildir. İkinci ekran görüntüsü mikrofondan değil, üretilmiş Türkçe WAV sesinin gerçek çözümlemesindendir.

Kaynak kodda yorum satırı kullanılmamıştır. İşleyiş açıklamaları bu README ve [kod anlatım notlarında](docs/CODE-WALKTHROUGH.md) yer alır.

## Geliştirme geçmişi

Commitler çözüm iskeleti, temel işlevler, düzeltmeler ve teslim belgeleri aşamalarında oluşturulmuştur. Commit zamanları gerçek geliştirme zamanlarıdır.
