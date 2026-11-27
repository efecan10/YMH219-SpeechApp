namespace Homework;

public static class Ui
{
    public static readonly Color Background = Color.FromArgb(14, 23, 38);
    public static readonly Color Surface = Color.FromArgb(24, 38, 58);
    public static readonly Color Accent = Color.FromArgb(65, 220, 181);
    public static readonly Color Muted = Color.FromArgb(163, 182, 203);
    public static Label Label(string text, int width = 220) => new() { Text = text, AutoSize = false, Width = Math.Max(width, TextRenderer.MeasureText(text, SystemFonts.MessageBoxFont).Width + 20), Height = 34, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Muted, Margin = new Padding(4) };
    public static Button Button(string text, EventHandler action, bool primary = false)
    {
        var button = new Button { Text = text, AutoSize = true, MinimumSize = new Size(115, 38), Height = 38, FlatStyle = FlatStyle.Flat, BackColor = primary ? Accent : Surface, ForeColor = primary ? Background : Color.White, Padding = new Padding(10, 3, 10, 3), Margin = new Padding(4), Cursor = Cursors.Hand };
        button.FlatAppearance.BorderSize = 0;
        button.Click += action;
        return button;
    }
    public static TextBox Input(string text = "", int width = 180) => new() { Text = text, Width = width, BackColor = Surface, ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(4, 9, 4, 4) };
    public static FlowLayoutPanel Bar(params Control[] controls)
    {
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(12), WrapContents = true, BackColor = Background };
        bar.Controls.AddRange(controls);
        return bar;
    }
    public static RichTextBox Editor(bool readOnly = false) => new() { Dock = DockStyle.Fill, BackColor = Surface, ForeColor = Color.White, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 12), ReadOnly = readOnly, Padding = new Padding(12) };
    public static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
}

public class StudioForm : Form
{
    protected readonly Panel Body = new() { Dock = DockStyle.Fill, Padding = new Padding(20, 8, 20, 12) };
    protected readonly Label Status = new() { Dock = DockStyle.Bottom, Height = 42, Padding = new Padding(24, 0, 0, 0), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Ui.Accent, BackColor = Ui.Surface };
    public StudioForm(string title, string subtitle, string number)
    {
        Text = title + " | YMH 219";
        ClientSize = new Size(1080, 720);
        MinimumSize = new Size(1000, 680);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Ui.Background;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Dpi;
        var heading = new Panel { Dock = DockStyle.Top, Height = 142, Padding = new Padding(24) };
        heading.Controls.Add(new Label { Text = subtitle, Location = new Point(26, 99), AutoSize = true, ForeColor = Ui.Muted });
        heading.Controls.Add(new Label { Text = title, Location = new Point(22, 34), AutoSize = true, Font = new Font("Segoe UI Semibold", 26) });
        heading.Controls.Add(new Label { Text = "YMH 219   /   " + number + "   /   EFECAN ÖNAL", Location = new Point(26, 12), AutoSize = true, ForeColor = Ui.Accent, Font = new Font("Segoe UI", 9) });
        Controls.Add(Body);
        Controls.Add(Status);
        Controls.Add(heading);
        Status.Text = "Hazır";
    }
    protected void Report(string text) => Status.Text = text;
    protected void OnUi(Action action)
    {
        if (IsDisposed || Disposing || !IsHandleCreated) return;
        if (InvokeRequired) { try { BeginInvoke(action); } catch (InvalidOperationException) { } }
        else action();
    }
    protected void Guard(Action action)
    {
        try { action(); } catch (Exception ex) { Report("Hata: " + ex.Message); }
    }
    public virtual Task PrepareCapture(int step) => Task.CompletedTask;
    public void SaveCapture(string path)
    {
        using var image = new Bitmap(Width, Height);
        DrawToBitmap(image, new Rectangle(0, 0, Width, Height));
        image.Save(path, System.Drawing.Imaging.ImageFormat.Png);
    }
}
