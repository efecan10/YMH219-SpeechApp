# Kod anlatım notları

## Başlangıç akışı

`Program.Main` Windows Forms altyapısını başlatır. Normal kullanımda `MainForm` gösterilir. `--self-test` işlev kontrollerini; `--screenshots docs` arayüzün iki durumunu üretir. Ekran görüntüsü modu üretim uygulamasının kendi kontrollerini çizer.

## Sorumluluklar

| Sınıf | Görev |
|---|---|
| `OfflineRecognizer` | Vosk modelini ve 16 kHz tanıyıcıyı yönetir; JSON sonuçtan metni çıkarır. |
| `SpeechService` | System.Speech seslendirme, NAudio mikrofon yakalama, WAV dönüşümü ve kaynak temizliği. |
| `MainForm` | Ses seçimi, metin alanları ve asenkron kullanıcı işlemleri. |

## Açıklayabilmen gereken noktalar

- Formdaki olayların iş mantığına nasıl aktarıldığını göster.
- Durum alanlarını ve bu alanların hangi metotlarda değiştiğini açıkla.
- Hata yakalama ile kullanıcıya durum mesajı verme arasındaki ilişkiyi göster.
- `IDisposable` kaynakların neden kapatıldığını açıkla.
- `SelfTests.Run` içindeki bir kontrolü çalıştır ve hangi bozulmayı yakaladığını anlat.
- Küçük bir özellik değişikliği yapıp derlemeyi ve ilgili testi yeniden çalıştır.

## Gereksinim eşleştirmesi

- Text-to-Speech: metni seslendir, duraklat/devam et, durdur ve temizle
- Kurulu Windows sesleri arasından seçim ve -10…10 hız ayarı
- Speech-to-Text: mikrofondan Türkçe konuşmayı metne aktar
- Model yüklenirken arayüzün yanıt vermeye devam etmesi
- WAV dosyasından Türkçe metin çıkarma
- Zaman damgalı sonuçlar ve TXT kaydetme
- Mikrofon/model/ses hatalarının anlaşılır gösterimi
- Seslendirme ile mikrofonun aynı anda başlatılmasını önleme

Uygulamayı anlatmadan önce README'deki elle kontrol listesini kendi bilgisayarında uygula.
