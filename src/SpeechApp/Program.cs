namespace Homework;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Contains("--self-test"))
        {
            try { SelfTests.Run().GetAwaiter().GetResult(); File.WriteAllText("test-results.txt", "PASS\n" + SelfTests.Summary); return 0; }
            catch (Exception ex) { File.WriteAllText("test-results.txt", "FAIL\n" + ex); return 1; }
        }
        using var form = new MainForm();
        if (args.Length == 2 && args[0] == "--screenshots")
        {
            var folder = Path.GetFullPath(args[1]);
            Directory.CreateDirectory(folder);
            form.Shown += async (_, _) =>
            {
                try
                {
                    for (int i = 1; i <= 2; i++)
                    {
                        await form.PrepareCapture(i);
                        await Task.Delay(250);
                        form.Refresh();
                        form.SaveCapture(Path.Combine(folder, $"screen-{i}.png"));
                    }
                }
                catch (Exception ex) { File.WriteAllText(Path.Combine(folder, "capture-error.txt"), ex.ToString()); Environment.ExitCode = 1; }
                finally { form.Close(); }
            };
        }
        Application.Run(form);
        return Environment.ExitCode;
    }
}
