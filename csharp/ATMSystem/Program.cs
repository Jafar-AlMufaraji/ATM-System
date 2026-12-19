namespace ATMSystem;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        bool testing = args.Length == 2 && args[0] == "--check";
        string root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string folder = Path.Combine(root, "ATM System");
        string previous = Path.Combine(root, "NovaAtmDemo");
        if (!File.Exists(Path.Combine(folder, "demo.db")) && File.Exists(Path.Combine(previous, "demo.db"))) folder = previous;
        if (!testing) Directory.CreateDirectory(folder);
        using var ledger = new Ledger(testing ? ":memory:" : Path.Combine(folder, "demo.db"));
        using var shell = new Shell(ledger);
        if (testing)
        {
            shell.StartPosition = FormStartPosition.Manual;
            shell.Location = new Point(-9000, -9000); shell.ShowInTaskbar = false;
            shell.Show(); shell.Check(args[1]); return;
        }
        Application.Run(shell);
    }
}