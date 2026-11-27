using System.Speech.Synthesis;

namespace Homework;

public static class SelfTests
{
    public static string Summary { get; private set; } = "";
    public static Task Run()
    {
        using var service = new SpeechService();
        bool empty = false;
        try { service.Speak(" ", null, 0); } catch (ArgumentException) { empty = true; }
        Ui.Require(empty, "Empty text validation");
        bool missing = false;
        try { using var absent = new OfflineRecognizer("missing-model"); } catch (DirectoryNotFoundException) { missing = true; }
        Ui.Require(missing, "Missing model feedback");
        using var synth = new SpeechSynthesizer();
        Ui.Require(synth.GetInstalledVoices().Count > 0, "No speech voices");
        var turkish = synth.GetInstalledVoices().FirstOrDefault(x => x.VoiceInfo.Culture.Name == "tr-TR");
        using var audio = new MemoryStream();
        if (turkish != null) synth.SelectVoice(turkish.VoiceInfo.Name);
        synth.SetOutputToWaveStream(audio);
        synth.Speak(turkish != null ? "Merhaba dünya. Bugün hava çok güzel. Bu bir konuşma denemesidir." : "Hello world. This is a speech test.");
        synth.SetOutputToNull();
        Ui.Require(audio.Length > 44, "Speech PCM output");
        long bytes = audio.Length;
        string recognized = "";
        if (turkish != null)
        {
            audio.Position = 0;
            recognized = SpeechService.TranscribeWave(audio);
            Ui.Require(!string.IsNullOrWhiteSpace(recognized), "Offline Turkish speech recognition");
        }
        else { using var engine = new OfflineRecognizer(); }
        Summary = $"Empty input and missing model validation passed. TTS generated {bytes} WAV bytes. Voices: {string.Join(", ", service.Voices)}. Turkish audio roundtrip: {recognized}. Live microphone acoustics require manual speech.";
        return Task.CompletedTask;
    }
}
