
namespace Homework;

public sealed class MainForm : StudioForm
{
    private SpeechService? speech;
    private readonly RichTextBox text = Ui.Editor();
    private readonly RichTextBox transcript = Ui.Editor(true);
    private readonly ListBox voices = new() { Width = 315, Height = 58, BackColor = Ui.Surface, ForeColor = Color.White, BorderStyle = BorderStyle.None };
    private readonly Label languages = Ui.Label("Türkçe · Vosk çevrimdışı", 315);
    private readonly NumericUpDown rate = new() { Minimum = -10, Maximum = 10, Width = 60 };
    private readonly Label speaking = Ui.Label("● Seslendirme hazır", 400);
    private readonly Label listening = Ui.Label("● Mikrofon kapalı", 400);
    private readonly Button listen;
    private readonly Button stopListen;
    public MainForm() : base("Speech Studio", "Metni sese, konuşmayı metne dönüştür. Türkçe çevrimdışı tanıma ve Windows seslendirme.", "04")
    {
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 10, 0) };
        var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 0, 0) };
        left.Controls.Add(text);
        left.Controls.Add(Ui.Bar(Ui.Button("Oku", (_, _) => Guard(() => Service.Speak(text.Text, voices.SelectedItem?.ToString(), (int)rate.Value)), true), Ui.Button("Duraklat / sürdür", (_, _) => Guard(() => Service.PauseOrResume())), Ui.Button("Durdur", (_, _) => Guard(() => Service.StopSpeaking())), Ui.Button("Temizle", (_, _) => { speech?.StopSpeaking(); text.Clear(); })));
        left.Controls.Add(Ui.Bar(voices, Ui.Label("Hız", 30), rate));
        left.Controls.Add(Ui.Bar(Ui.Label("01 / METİNDEN SESE", 420), speaking));
        listen = Ui.Button("Dinlemeyi başlat", async (_, _) => await StartMicrophone(), true);
        stopListen = Ui.Button("Durdur", (_, _) => Guard(() => { Service.StopListening(); UpdateListening(); }));
        right.Controls.Add(transcript);
        right.Controls.Add(Ui.Bar(listen, stopListen, Ui.Button("Temizle", (_, _) => transcript.Clear()), Ui.Button("TXT kaydet", (_, _) => Save()), Ui.Button("WAV aç", async (_, _) => await OpenWave())));
        right.Controls.Add(Ui.Bar(languages));
        right.Controls.Add(Ui.Bar(Ui.Label("02 / SESTEN METNE", 420), listening));
        grid.Controls.Add(left, 0, 0); grid.Controls.Add(right, 1, 0); Body.Controls.Add(grid);
        text.Text = "Merhaba! Nesne tabanlı programlama dersinin konuşma uygulamasına hoş geldiniz.";
        Shown += (_, _) => InitializeSpeech();
    }
    private SpeechService Service => speech ?? throw new InvalidOperationException("Konuşma altyapısı kullanılamıyor.");
    private void InitializeSpeech()
    {
        Guard(() =>
        {
            speech = new SpeechService();
            speech.StateChanged += state => OnUi(() => { Report(state); speaking.Text = "● " + speech.SpeakingState; UpdateListening(); });
            speech.Recognized += value => OnUi(() => { transcript.AppendText($"[{DateTime.Now:HH:mm:ss}] {value}\n"); });
            voices.Items.AddRange(speech.Voices.ToArray()); if (voices.Items.Count > 0) voices.SelectedIndex = 0;
            for (int i = 0; i < voices.Items.Count; i++) if (voices.Items[i]!.ToString()!.Contains("Tolga")) voices.SelectedIndex = i;
            UpdateListening();
            Report($"{voices.Items.Count} ses · Türkçe çevrimdışı tanıma hazır. İnternet veya API anahtarı gerekmez.");
        });
    }
    private void UpdateListening()
    {
        bool active = speech?.Listening == true || speech?.Starting == true;
        listen.Enabled = !active; stopListen.Enabled = active; languages.Enabled = !active;
        listening.Text = active ? "● Mikrofon dinleniyor" : "● Mikrofon kapalı";
    }
    private async Task StartMicrophone()
    {
        listen.Enabled = false;
        try { await Service.StartListening(); }
        catch (Exception ex) { Report("Mikrofon başlatılamadı: " + ex.Message); }
        finally { if (!IsDisposed) UpdateListening(); }
    }
    private async Task OpenWave()
    {
        using var dialog = new OpenFileDialog { Filter = "WAV ses dosyası|*.wav" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        Report("Ses dosyası Türkçe metne dönüştürülüyor...");
        try
        {
            string result = await Task.Run(() => { using var stream = File.OpenRead(dialog.FileName); return SpeechService.TranscribeWave(stream); });
            if (IsDisposed) return;
            transcript.AppendText($"[{DateTime.Now:HH:mm:ss}] {result}\n");
            Report(string.IsNullOrWhiteSpace(result) ? "Ses dosyasında anlaşılır Türkçe konuşma bulunamadı." : "Ses dosyası dönüştürüldü.");
        }
        catch (Exception ex) { if (!IsDisposed) Report("Ses dosyası okunamadı: " + ex.Message); }
    }
    private void Save()
    {
        using var dialog = new SaveFileDialog { Filter = "Metin dosyası|*.txt", FileName = "konusma-metni.txt" };
        if (dialog.ShowDialog(this) == DialogResult.OK) Guard(() => { File.WriteAllText(dialog.FileName, transcript.Text); Report("Metin kaydedildi."); });
    }
    public override async Task PrepareCapture(int step)
    {
        if (step == 2)
        {
            text.Text = "Merhaba dünya. Bugün hava çok güzel. Bu bir konuşma denemesidir.";
            string source = text.Text;
            string recognized = await Task.Run(() =>
            {
                using var synth = new System.Speech.Synthesis.SpeechSynthesizer();
                var voice = synth.GetInstalledVoices().FirstOrDefault(x => x.VoiceInfo.Culture.Name == "tr-TR");
                if (voice == null) return "Türkçe demo sesi kurulu değil. Mikrofonla Türkçe tanıma kullanılabilir.";
                synth.SelectVoice(voice.VoiceInfo.Name);
                using var stream = new MemoryStream();
                synth.SetOutputToWaveStream(stream); synth.Speak(source); synth.SetOutputToNull(); stream.Position = 0;
                return SpeechService.TranscribeWave(stream);
            });
            transcript.Text = "WAV DOSYASINDAN GERÇEK TANIMA\n\n" + recognized + "\n\nBu sonuç, soldaki metinden üretilen sesin Vosk ile çözümlenmesiyle elde edildi. Mikrofon kaydı değildir.";
            Report("Türkçe ses → metin testi tamamlandı · Çevrimdışı Vosk modeli.");
        }
    }
    protected override void Dispose(bool disposing) { if (disposing) speech?.Dispose(); base.Dispose(disposing); }
}
