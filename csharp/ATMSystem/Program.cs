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
        string path = Path.Combine(folder, "accounts.db");
        if (!testing)
        {
            Directory.CreateDirectory(folder);
            if (!File.Exists(path))
            {
                // Earlier releases used a single database in the application folder.
                var files = Directory.GetFiles(folder, "*.db");
                if (files.Length == 1)
                {
                    var from = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder
                        { DataSource = files[0], Mode = Microsoft.Data.Sqlite.SqliteOpenMode.ReadOnly, Pooling = false };
                    using var source = new Microsoft.Data.Sqlite.SqliteConnection(from.ToString());
                    source.Open();
                    using var check = source.CreateCommand();
                    check.CommandText = "SELECT count(*) FROM sqlite_master WHERE type='table' AND name IN ('accounts','entries')";
                    if (Convert.ToInt32(check.ExecuteScalar()) == 2)
                    {
                        string temp = Path.Combine(folder, Path.GetRandomFileName());
                        var to = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder { DataSource = temp, Pooling = false };
                        using (var target = new Microsoft.Data.Sqlite.SqliteConnection(to.ToString()))
                        {
                            target.Open();
                            source.BackupDatabase(target);
                        }
                        File.Move(temp, path);
                    }
                }
            }
        }
        using var ledger = new Ledger(testing ? ":memory:" : path);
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