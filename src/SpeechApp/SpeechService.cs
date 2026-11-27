using System.Speech.Recognition;
using System.Speech.Synthesis;

namespace Homework;

public sealed class SpeechService : IDisposable
{
    private readonly SpeechSynthesizer synthesizer = new();
    private SpeechRecognitionEngine? recognizer;
    public bool Listening { get; private set; }
    public SynthesizerState SpeakingState => synthesizer.State;
    public event Action<string>? StateChanged;
    public event Action<string, float>? Recognized;
    public IReadOnlyList<string> Voices => synthesizer.GetInstalledVoices().Where(x => x.Enabled).Select(x => x.VoiceInfo.Name).ToArray();
    public static IReadOnlyList<RecognizerInfo> Recognizers => SpeechRecognitionEngine.InstalledRecognizers().ToArray();
    public SpeechService()
    {
        synthesizer.StateChanged += (_, e) => StateChanged?.Invoke(e.State switch { SynthesizerState.Speaking => "Metin seslendiriliyor", SynthesizerState.Paused => "Seslendirme duraklatıldı", _ => "Seslendirme hazır" });
        synthesizer.SpeakCompleted += (_, e) => { if (e.Error != null) StateChanged?.Invoke("Seslendirme hatası: " + e.Error.Message); };
    }
    public void Speak(string text, string? voice, int rate)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Seslendirmek için bir metin yaz.");
        if (Listening) throw new InvalidOperationException("Seslendirmeden önce mikrofonu durdur.");
        if (Voices.Count == 0) throw new InvalidOperationException("Windows üzerinde kullanılabilir bir konuşma sesi bulunamadı.");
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
    public void StartListening(RecognizerInfo? info)
    {
        if (Listening) return;
        if (info == null) throw new InvalidOperationException("Uyumlu Windows konuşma tanıma motoru bulunamadı. Windows dil seçeneklerinden konuşma bileşeni olan bir dil kurup uygulamayı yeniden aç.");
        if (synthesizer.State != SynthesizerState.Ready) throw new InvalidOperationException("Mikrofonu başlatmadan önce seslendirmeyi durdur.");
        recognizer?.Dispose();
        recognizer = new SpeechRecognitionEngine(info);
        try
        {
            recognizer.LoadGrammar(new DictationGrammar());
            recognizer.SpeechRecognized += (_, e) => { if (Listening) Recognized?.Invoke(e.Result.Text, e.Result.Confidence); };
            recognizer.SpeechRecognitionRejected += (_, _) => StateChanged?.Invoke("Konuşma anlaşılamadı; daha net ve seçilen dilde tekrar dene.");
            recognizer.RecognizeCompleted += (_, e) => { Listening = false; StateChanged?.Invoke(e.Error == null ? "Mikrofon durduruldu" : "Tanıma hatası: " + e.Error.Message); };
            recognizer.SetInputToDefaultAudioDevice();
            Listening = true;
            recognizer.RecognizeAsync(RecognizeMode.Multiple);
            StateChanged?.Invoke("Mikrofon dinleniyor · " + info.Culture.DisplayName);
        }
        catch { Listening = false; recognizer.Dispose(); recognizer = null; throw; }
    }
    public void StopListening()
    {
        if (!Listening) return;
        Listening = false;
        recognizer?.RecognizeAsyncCancel();
        StateChanged?.Invoke("Mikrofon durduruluyor");
    }
    public void Dispose() { Listening = false; recognizer?.Dispose(); synthesizer.Dispose(); }
}
