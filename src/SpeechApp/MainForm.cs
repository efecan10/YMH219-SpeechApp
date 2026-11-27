using System.Speech.Recognition;

namespace Homework;

public sealed class MainForm : StudioForm
{
    private SpeechService? speech;
    private readonly RichTextBox text = Ui.Editor();
    private readonly RichTextBox transcript = Ui.Editor(true);
    private readonly ComboBox voices = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 330 };
    private readonly ComboBox languages = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 330 };
    private readonly NumericUpDown rate = new() { Minimum = -10, Maximum = 10, Width = 60 };
    private readonly Label speaking = Ui.Label("● Seslendirme hazır", 400);
    private readonly Label listening = Ui.Label("● Mikrofon kapalı", 400);
    private IReadOnlyList<RecognizerInfo> recognizers = [];
    private readonly Button listen;
    private readonly Button stopListen;
    public MainForm() : base("Speech Studio", "Metni sese, konuşmayı metne dönüştür. Windows konuşma altyapısıyla yerel çalışır.", "04")
    {
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 10, 0) };
        var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 0, 0) };
        left.Controls.Add(text);
        left.Controls.Add(Ui.Bar(Ui.Button("Oku", (_, _) => Guard(() => Service.Speak(text.Text, voices.SelectedItem?.ToString(), (int)rate.Value)), true), Ui.Button("Duraklat / sürdür", (_, _) => Guard(() => Service.PauseOrResume())), Ui.Button("Durdur", (_, _) => Guard(() => Service.StopSpeaking())), Ui.Button("Temizle", (_, _) => { speech?.StopSpeaking(); text.Clear(); })));
        left.Controls.Add(Ui.Bar(voices, Ui.Label("Hız", 30), rate));
        left.Controls.Add(Ui.Bar(Ui.Label("01 / METİNDEN SESE", 420), speaking));
        listen = Ui.Button("Dinlemeyi başlat", (_, _) => Guard(() => { Service.StartListening(languages.SelectedIndex >= 0 ? recognizers[languages.SelectedIndex] : null); UpdateListening(); }), true);
        stopListen = Ui.Button("Durdur", (_, _) => Guard(() => { Service.StopListening(); UpdateListening(); }));
        right.Controls.Add(transcript);
        right.Controls.Add(Ui.Bar(listen, stopListen, Ui.Button("Temizle", (_, _) => transcript.Clear()), Ui.Button("TXT kaydet", (_, _) => Save())));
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
            speech.Recognized += (value, confidence) => OnUi(() => { transcript.AppendText($"[{DateTime.Now:HH:mm:ss}] {value}  (güven: {confidence:P0})\n"); });
            voices.Items.AddRange(speech.Voices.ToArray()); if (voices.Items.Count > 0) voices.SelectedIndex = 0;
            recognizers = SpeechService.Recognizers;
            languages.Items.AddRange(recognizers.Select(x => x.Culture.DisplayName + " · " + x.Id).ToArray());
            if (languages.Items.Count > 0) languages.SelectedIndex = 0;
            UpdateListening();
            Report($"{voices.Items.Count} ses · {languages.Items.Count} tanıma motoru bulundu. Ses ve tanıma dili seçimini kontrol et.");
            if (recognizers.Count == 0) listening.Text = "Windows tanıma motoru kurulu değil";
        });
    }
    private void UpdateListening()
    {
        bool active = speech?.Listening == true;
        listen.Enabled = !active; stopListen.Enabled = active; languages.Enabled = !active;
        listening.Text = active ? "● Mikrofon dinleniyor" : "● Mikrofon kapalı";
    }
    private void Save()
    {
        using var dialog = new SaveFileDialog { Filter = "Metin dosyası|*.txt", FileName = "konusma-metni.txt" };
        if (dialog.ShowDialog(this) == DialogResult.OK) Guard(() => { File.WriteAllText(dialog.FileName, transcript.Text); Report("Metin kaydedildi."); });
    }
    public override Task PrepareCapture(int step)
    {
        if (step == 2)
        {
            text.Text = "Hello! This is a local text to speech demonstration for the object oriented programming course.";
            transcript.Text = "Mikrofondan tanınan konuşma burada zaman ve güven bilgisiyle gösterilir.\n\n1. Kurulu tanıma dilini seç.\n2. Dinlemeyi başlat.\n3. Seçilen dilde konuş.\n4. Durdur ve TXT kaydet.\n\nBu açıklama bir tanıma sonucu değildir.";
            Report("Dil desteği Windows'ta kurulu seslere ve tanıma motorlarına bağlıdır.");
        }
        return Task.CompletedTask;
    }
    protected override void Dispose(bool disposing) { if (disposing) speech?.Dispose(); base.Dispose(disposing); }
}
