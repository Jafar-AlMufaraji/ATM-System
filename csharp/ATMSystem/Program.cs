namespace ATMSystem;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        bool testing = args.Length == 2 && args[0] == "--check";
        Ledger ledger;
        try { ledger = new Ledger(testing); }
        catch (Exception ex) when (!testing)
        {
            MessageBox.Show("Cannot open ATMSystemV2. Check SQL Server and Windows permissions.\n" + ex.Message, "ATM System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        using var session = ledger;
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