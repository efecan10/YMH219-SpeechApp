using System.Speech.Synthesis;
using NAudio.Wave;
using Vosk;
using System.Text.Json;

namespace Homework;

public sealed class OfflineRecognizer : IDisposable
{
    private readonly Model model;
    private readonly VoskRecognizer recognizer;
    public static string ModelPath => Path.Combine(AppContext.BaseDirectory, "Assets", "Models", "vosk-model-small-tr-0.3");
    public OfflineRecognizer(string? path = null)
    {
        path ??= ModelPath;
        if (!Directory.Exists(path)) throw new DirectoryNotFoundException("Türkçe tanıma modeli bulunamadı. Assets/Models klasörünü kontrol et.");
        Vosk.Vosk.SetLogLevel(-1);
        model = new Model(path);
        recognizer = new VoskRecognizer(model, 16000);
        recognizer.SetWords(true);
    }
    public string? Accept(byte[] buffer, int length) => recognizer.AcceptWaveform(buffer, length) ? Parse(recognizer.Result()) : null;
    public string Finish() => Parse(recognizer.FinalResult());
    public void Reset() => recognizer.Reset();
    private static string Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.TryGetProperty("text", out var text) ? text.GetString() ?? "" : "";
    }
    public void Dispose() { recognizer.Dispose(); model.Dispose(); }
}

public sealed class SpeechService : IDisposable
{
    private readonly SpeechSynthesizer synthesizer = new();
    private readonly object audioLock = new();
    private OfflineRecognizer? recognizer;
    private WaveInEvent? microphone;
    private bool disposed;
    private int generation;
    public bool Listening { get; private set; }
    public bool Starting { get; private set; }
    public SynthesizerState SpeakingState => synthesizer.State;
    public event Action<string>? StateChanged;
    public event Action<string>? Recognized;
    public IReadOnlyList<string> Voices => synthesizer.GetInstalledVoices().Where(x => x.Enabled).Select(x => x.VoiceInfo.Name).ToArray();
    public SpeechService()
    {
        synthesizer.StateChanged += (_, e) => StateChanged?.Invoke(e.State switch { SynthesizerState.Speaking => "Metin seslendiriliyor", SynthesizerState.Paused => "Seslendirme duraklatıldı", _ => "Seslendirme hazır" });
        synthesizer.SpeakCompleted += (_, e) => { if (e.Error != null) StateChanged?.Invoke("Seslendirme hatası: " + e.Error.Message); };
    }
    public void Speak(string text, string? voice, int rate)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Seslendirmek için bir metin yaz.");
        if (Listening || Starting) throw new InvalidOperationException("Seslendirmeden önce mikrofonu durdur.");
        if (Voices.Count == 0) throw new InvalidOperationException("Windows üzerinde kullanılabilir konuşma sesi bulunamadı.");
        StopSpeaking();
        if (!string.IsNullOrWhiteSpace(voice)) synthesizer.SelectVoice(voice);
        synthesizer.Rate = rate;
        synthesizer.SetOutputToDefaultAudioDevice();
        synthesizer.SpeakAsync(text);
    }
    public void PauseOrResume()
    {
        if (synthesizer.State == SynthesizerState.Speaking) synthesizer.Pause();
        else if (synthesizer.State == SynthesizerState.Paused) synthesizer.Resume();
    }
    public void StopSpeaking()
    {
        if (synthesizer.State == SynthesizerState.Paused) synthesizer.Resume();
        synthesizer.SpeakAsyncCancelAll();
    }
    public async Task StartListening()
    {
        if (Listening || Starting) return;
        if (synthesizer.State != SynthesizerState.Ready) throw new InvalidOperationException("Önce seslendirmeyi durdur.");
        if (WaveIn.DeviceCount == 0) throw new InvalidOperationException("Mikrofon bulunamadı. Bir ses giriş cihazı bağla.");
        Starting = true;
        int attempt = ++generation;
        StateChanged?.Invoke("Türkçe model hazırlanıyor");
        try
        {
            if (recognizer == null)
            {
                var loaded = await Task.Run(() => new OfflineRecognizer());
                if (disposed || attempt != generation) { loaded.Dispose(); return; }
                recognizer = loaded;
            }
            lock (audioLock) recognizer.Reset();
            microphone = new WaveInEvent { DeviceNumber = 0, WaveFormat = new WaveFormat(16000, 16, 1), BufferMilliseconds = 100 };
            microphone.DataAvailable += (_, e) =>
            {
                try
                {
                    string? text;
                    lock (audioLock) { if (!Listening || disposed) return; text = recognizer?.Accept(e.Buffer, e.BytesRecorded); }
                    if (!string.IsNullOrWhiteSpace(text)) Recognized?.Invoke(text);
                }
                catch (Exception ex) { StateChanged?.Invoke("Ses işleme hatası: " + ex.Message); }
            };
            microphone.RecordingStopped += (_, e) => { if (e.Exception != null) { Listening = false; StateChanged?.Invoke("Mikrofon hatası: " + e.Exception.Message); } };
            Listening = true;
            microphone.StartRecording();
            StateChanged?.Invoke("Mikrofon dinleniyor · Türkçe · Çevrimdışı");
        }
        catch { Listening = false; microphone?.Dispose(); microphone = null; throw; }
        finally { Starting = false; }
    }
    public void StopListening()
    {
        generation++; Starting = false;
        if (!Listening && microphone == null) return;
        Listening = false;
        microphone?.StopRecording(); microphone?.Dispose(); microphone = null;
        string text;
        lock (audioLock) text = recognizer?.Finish() ?? "";
        if (!string.IsNullOrWhiteSpace(text)) Recognized?.Invoke(text);
        StateChanged?.Invoke("Mikrofon durduruldu");
    }
    public static string TranscribeWave(Stream stream)
    {
        using var engine = new OfflineRecognizer();
        using var reader = new WaveFileReader(stream);
        using var resampler = new MediaFoundationResampler(reader, new WaveFormat(16000, 16, 1));
        var parts = new List<string>();
        byte[] buffer = new byte[8000];
        int read;
        while ((read = resampler.Read(buffer, 0, buffer.Length)) > 0)
        {
            string? part = engine.Accept(buffer, read);
            if (!string.IsNullOrWhiteSpace(part)) parts.Add(part);
        }
        parts.Add(engine.Finish());
        return string.Join(" ", parts).Trim();
    }
    public void Dispose()
    {
        disposed = true; generation++; Listening = false;
        microphone?.Dispose();
        lock (audioLock) recognizer?.Dispose();
        synthesizer.Dispose();
    }
}
