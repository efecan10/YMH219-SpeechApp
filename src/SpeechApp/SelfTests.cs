using System.Speech.Synthesis;
using System.Speech.Recognition;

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
        try { service.StartListening(null); } catch (InvalidOperationException) { missing = true; }
        Ui.Require(missing, "Missing recognizer feedback");
        using var synth = new SpeechSynthesizer();
        Ui.Require(synth.GetInstalledVoices().Count > 0, "No installed speech voices");
        using var audio = new MemoryStream();
        synth.SetOutputToWaveStream(audio); synth.Speak("Hello world. This is a speech test.");
        Ui.Require(audio.Length > 44, "Speech PCM output");
        var recognizers = SpeechRecognitionEngine.InstalledRecognizers();
        Summary = $"Empty input and missing recognizer validation passed. TTS generated {audio.Length} WAV bytes. Voices: {string.Join(", ", service.Voices)}. Recognizers: {string.Join(", ", recognizers.Select(x => x.Culture.Name))}. Microphone requires live manual speech.";
        return Task.CompletedTask;
    }
}
