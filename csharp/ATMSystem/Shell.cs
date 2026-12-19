using System.Drawing.Drawing2D;
using System.Globalization;
using static ATMSystem.Art;
namespace ATMSystem;

internal enum Page { Login, Home, Withdraw, Deposit, Review, Receipt }
internal sealed class Shell : Form
{
    readonly Ledger bank;
    readonly List<Tile> tiles = [];
    readonly System.Windows.Forms.Timer animation = new() { Interval = 16 };
    Page page;
    bool dark = true, hidden, busy;
    int owner, index;
    string input = "", notice = "", token = "";
    long change;
    Entry? receipt;
    float scale, ox, oy;
    long reviewAt;
    Bitmap? frame;
    Color bg, surface, ink, sub, line, accent, soft;
    public static string Money(long cents) => "$" + (cents / 100m).ToString("N2", CultureInfo.InvariantCulture);
    public Shell(Ledger ledger)
    {
        bank = ledger;
        Text = "ATM System";
        DoubleBuffered = true; AutoScaleMode = AutoScaleMode.None; StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(418, 580); var area = Screen.PrimaryScreen!.WorkingArea; ClientSize = new Size(Math.Min(1120, area.Width - 32), Math.Min(760, area.Height - 64));
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        animation.Tick += (_, _) => { Opacity = Math.Min(1, Opacity + .045); if (Opacity >= 1) animation.Stop(); };
        Resize += (_, _) => Render();
        Shown += (_, _) => Render();
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing) { animation.Dispose(); frame?.Dispose(); }
        base.Dispose(disposing);
    }
    protected override void OnPaint(PaintEventArgs e) { if (frame != null) e.Graphics.DrawImageUnscaled(frame, 0, 0); }
    void Button(string label, float x, float y, float w, float h, Action action, int kind = 0, float size = 17, string? name = null)
    {
        if (index == tiles.Count) { Tile created = new(); tiles.Add(created); Controls.Add(created); }
        var t = tiles[index++];
        t.Name = name ?? label; t.Text = label; t.AccessibleName = t.Name; t.TabIndex = index;
        t.Bounds = Rectangle.Round(new RectangleF(ox + x * scale, oy + y * scale, w * scale, h * scale));
        t.BackColor = bg; t.ScalePx = scale; t.SizePx = size * scale; t.Accent = accent;
        t.Fill = kind switch { 1 => Gold, 2 => soft, 3 => bg, _ => surface };
        t.Ink = kind switch { 1 => Navy, 2 => accent, 3 => sub, _ => ink };
        t.Edge = kind == 1 ? Gold : line; if (name != null && (name.Length == 1 || name == "Backspace" || name == "Clear"))
        {
            t.Fill = name.Length == 1 ? C(0xffdf94) : C(0xf5cb72);
            t.Ink = Navy;
            t.Edge = C(0xd6a041);
            t.Accent = Indigo;
        }
        t.Visible = true; t.Invalidate(); t.Run = () => Act(action);
    }
    void Act(Action run)
    {
        if (busy) return;
        busy = true;
        try
        {
            var before = page; notice = ""; run();
            if (page != before && Visible && SystemInformation.IsMenuAnimationEnabled)
            {
                Opacity = .91; animation.Start();
            }
            Render();
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            MessageBox.Show(this, "Could not access your local demo data. Check the data folder and try again.", "ATM System");
        }
        finally { busy = false; }
    }
    void Go(Page next) { input = ""; notice = ""; page = next; }
    void TypeKey(string key)
    {
        if (key == "Clear") { input = ""; return; }
        if (key == "⌫") { if (input.Length > 0) input = input[..^1]; return; }
        if (page == Page.Login) { if (input.Length < 4 && key != ".") input += key; return; }
        if (key == ".") { if (page == Page.Deposit && !input.Contains('.')) input = input.Length == 0 ? "0." : input + "."; return; }
        if (input.Contains('.') ? input.Length - input.IndexOf('.') > 2 : input.Length >= 6) return;
        input = input == "0" ? key : input + key;
    }
    void Submit()
    {
        if (page == Page.Login)
        {
            if (input != Ledger.People[owner].Pin) { notice = "Incorrect PIN. Please try again."; input = ""; return; }
            hidden = false; Go(Page.Home);
        }
        else if (page is Page.Deposit or Page.Withdraw)
        {
            if (!decimal.TryParse(input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount) || amount <= 0)
            {
                notice = "Enter an amount greater than zero."; return;
            }
            change = (long)(amount * 100) * (page == Page.Deposit ? 1 : -1);
            if (change < 0 && change % 500 != 0) { notice = "Choose a multiple of $5."; return; }
            if (bank.Balance(owner) + change < 0) { notice = "Insufficient funds."; return; }
            if (bank.Balance(owner) + change > 99999999999) { notice = "Balance limit reached."; return; }
            token = Guid.NewGuid().ToString("N");
            reviewAt = Environment.TickCount64; page = Page.Review;
        }
        else if (page == Page.Review)
        {
            if (Environment.TickCount64 - reviewAt < SystemInformation.DoubleClickTime) return;
            receipt = bank.Post(owner, change, token);
            if (receipt == null) { Go(Page.Home); notice = "Transaction declined. Check your balance."; return; }
            Go(Page.Receipt);
        }
        else if (page == Page.Receipt) Go(Page.Home);
    }
    void Back()
    {
        if (page == Page.Login) input = "";
        else if (page == Page.Home) { receipt = null; hidden = false; Go(Page.Login); }
        else Go(Page.Home);
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys key)
    {
        if (key == Keys.Escape) { Act(Back); return true; }
        if (key == Keys.Enter)
        {
            if (((long)msg.LParam & 0x40000000) == 0) Act(Submit);
            return true;
        }
        if (page is Page.Login or Page.Withdraw or Page.Deposit)
        {
            string? k = key switch
            {
                >= Keys.D0 and <= Keys.D9 => ((int)key - (int)Keys.D0).ToString(),
                >= Keys.NumPad0 and <= Keys.NumPad9 => ((int)key - (int)Keys.NumPad0).ToString(),
                Keys.Back => "⌫",
                Keys.Delete => "Clear",
                Keys.Decimal or Keys.OemPeriod => ".",
                _ => null
            };
            if (k != null) { Act(() => TypeKey(k)); return true; }
        }
        return base.ProcessCmdKey(ref msg, key);
    }
    void Render()
    {
        if (WindowState == FormWindowState.Minimized || ClientSize.Width < 2 || ClientSize.Height < 2 || IsDisposed) return;
        int width = ClientSize.Width, height = ClientSize.Height;
        bool compact = width / (double)height < 1.09;
        float w = compact ? 560 : 1100, h = compact ? 1000 : 740;
        scale = Math.Min(width / w, height / h); ox = (width - w * scale) / 2; oy = (height - h * scale) / 2;
        bg = dark ? C(0x081329) : C(0xf4f5ff); surface = dark ? C(0x152343) : White;
        ink = dark ? C(0xffffff) : Navy; sub = dark ? C(0xb9c3de) : C(0x4a6076);
        line = dark ? C(0x314371) : C(0xd7e1e9); accent = dark ? Gold : Indigo; soft = dark ? C(0x322f76) : C(0xe6e4ff);
        frame?.Dispose(); frame = new Bitmap(width, height);
        using var g = Graphics.FromImage(frame); g.Clear(bg);
        g.SmoothingMode = SmoothingMode.AntiAlias; g.TranslateTransform(ox, oy); g.ScaleTransform(scale, scale);
        SuspendLayout(); index = 0;
        g.Mark(40, 30, 1, dark ? Gold : C(0xab791e)); g.Txt("ATM System", 84, 46, 170, 27, ink, true);
        if (!compact) g.Txt("DEMO", 265, 47, 85, 14, accent, true);
        Button(dark ? "Light mode" : "Dark mode", w - 302, 21, 135, 50, () => dark = !dark, 0, 15);
        Button(page == Page.Login ? "Demo PIN" : "Sign out", w - 158, 21, 120, 50, () =>
        {
            if (page == Page.Login) notice = "Demo PIN   " + Ledger.People[owner].Pin;
            else { receipt = null; hidden = false; Go(Page.Login); }
        }, 2, 15);
        using var pen = new Pen(line, 1);
        using var trim = new Pen(Gold, 2); g.DrawLine(trim, 40, 91, w - 40, 91);
        float left = compact ? 50 : 54, right = compact ? 50 : 586, top = compact ? 464 : 135;
        string id = "DEMO0" + (owner + 1);
        if (page is Page.Review or Page.Receipt)
        {
            DrawSlip(g, w, h, compact, id);
        }
        else
        {
            bool login = page == Page.Login, home = page == Page.Home;
            float cy = compact ? 170 : 242;
            g.Txt(login ? "Welcome back" : home ? "Hello, " + Ledger.People[owner].Name.Split(' ')[0] : page == Page.Deposit ? "Deposit" : "Withdraw", left - 2, compact ? 131 : 156, 460, compact ? 32 : 40, ink, true);
            if (!compact) g.Txt(login ? "Choose your demo account to get started." : home ? "Your account at a glance." : "Review the amount before confirming.", left, 205, 460, 18, sub);
            g.Card(left, cy, 460, owner, login ? null : bank.Balance(owner), hidden);
            float buttons = cy + 273;
            if (login)
            {
                Button("‹", left, buttons, 63, 57, () => SelectOwner(-1), 0, 28, "Previous account");
                g.Txt(id + "    /    " + Ledger.People[owner].Name, left + 70, buttons + 28, 320, 18, ink, true, 1);
                Button("›", left + 397, buttons, 63, 57, () => SelectOwner(1), 0, 28, "Next account");
                if (!compact) g.Txt("Use the arrows to switch demo accounts", left, 597, 460, 15, sub, false, 1);
            }
            else
            {
                g.Txt(id, left, buttons + 25, 225, 18, sub, true);
                Button(hidden ? "Show balance" : "Hide balance", left + 290, buttons, 170, 50, () => hidden = !hidden, 3, 15);
            }
            if (compact) top = 520;
            if (home) DrawHome(g, right, top, compact);
            else DrawPad(g, right, top, compact);
            if (!compact)
            {
                g.DrawLine(pen, 550, 142, 550, 643);
                g.DrawLine(pen, 40, 680, w - 40, 680);
                g.Txt("ATM System   /   Demo environment", 42, 706, 400, 14, sub, true);
                g.Txt("Fictional funds   •   Stored on this device", w - 460, 706, 420, 14, sub, false, 2);
            }
        }
        for (int i = index; i < tiles.Count; i++) tiles[i].Visible = false;
        ResumeLayout(false); Invalidate();
    }
    void SelectOwner(int step) { owner = (owner + 6 + step) % 6; input = ""; }
    void DrawPad(Graphics g, float x, float y, bool compact)
    {
        bool login = page == Page.Login, withdraw = page == Page.Withdraw;
        float k = compact ? .87f : 1;
        g.Txt(login ? "Enter your PIN" : "Enter amount", x, y + 11, 335, 26, ink, true);
        if (!login) Button("Cancel", x + 356, y - 11, 104, 46, Back, 3, 15);
        float display = y + 49 * k;
        g.Box(new(x, display, 460, 70 * k), surface, 15, line);
        if (login)
        {
            for (int i = 0; i < 4; i++)
            {
                using var b = new SolidBrush(i < input.Length ? accent : line);
                g.FillEllipse(b, x + 155 + i * 44, display + 35 * k - 9, 18, 18);
            }
        }
        else g.Txt("$ " + (input.Length == 0 ? "0" : input), x + 18, display + 35 * k, 423, 31, ink, true, 2);
        var hint = login ? "Use the keypad or your keyboard." : withdraw ? "Select a preset or enter a multiple of $5." : "Enter up to two decimal places.";
        g.Txt(notice == "" ? hint : notice, x, y + 139 * k, 460, 16, notice == "" ? sub : notice.StartsWith("Demo") ? accent : dark ? C(0xff9996) : C(0xad2333), true, 1);
        float start = y + 162 * k;
        if (withdraw)
        {
            int[] values = [20, 50, 100, 200, 400, 600, 800, 1000];
            for (int i = 0; i < 8; i++)
            {
                int value = values[i]; Button("$" + value, x + i % 4 * 116, start + i / 4 * 42 * k, 111, 41 * k, () => input = value.ToString(), 2, 16);
            }
            start += 88 * k;
        }
        float step = (withdraw ? 53 : 75) * k;
        string[] keys = ["1", "2", "3", "4", "5", "6", "7", "8", "9", page == Page.Deposit ? "." : "Clear", "0", "⌫"];
        for (int i = 0; i < 12; i++)
        {
            string key = keys[i];
            Button(key, x + i % 3 * 155, start + i / 3 * step, 150, step - 3, () => TypeKey(key), 0, key == "Clear" ? 16 : 23, key == "⌫" ? "Backspace" : key);
        }
        Button(login ? "Sign in   →" : "Review transaction   →", x, y + 472 * k, 460, 62 * k, Submit, 1, 19);
    }
    void DrawHome(Graphics g, float x, float y, bool compact)
    {
        g.Txt("Quick actions", x, y + 9, 460, 25, ink, true);
        Button("↗   Withdraw", x, y + 47, 225, 84, () => Go(Page.Withdraw), 1, 20);
        Button("↙   Deposit", x + 235, y + 47, 225, 84, () => Go(Page.Deposit), 2, 20);
        g.Txt("Recent activity", x, y + 183, 460, 23, ink, true);
        var history = bank.History(owner);
        if (history.Count == 0)
        {
            g.Box(new(x, y + 220, 460, 155), surface, 20, line);
            g.Txt("No transactions yet", x, y + 280, 460, 20, ink, true, 1);
            g.Txt("Your last three receipts will appear here.", x, y + 316, 460, 16, sub, false, 1);
        }
        for (int i = 0; i < history.Count; i++)
        {
            var e = history[i];
            var label = (e.Change > 0 ? "Deposit    " : "Withdrawal    ") + e.Date.ToString("MMM dd") + "     " + (e.Change > 0 ? "+" : "−") + Money(Math.Abs(e.Change)) + "    ›";
            Button(hidden ? "View receipt    " + e.Date.ToString("MMM dd, HH:mm") : label, x, y + 214 + i * 68, 460, 64, () => { receipt = e; Go(Page.Receipt); }, 0, 17);
        }
        g.Txt(notice, x, y + 444, 460, 16, accent, true, 1);
    }
    void DrawSlip(Graphics g, float width, float height, bool compact, string id)
    {
        bool done = page == Page.Receipt;
        long delta = done ? receipt!.Change : change;
        float x = (width - 460) / 2, y = compact ? 234 : 120;
        g.Box(new(x - 18, y, 496, 442), surface, 22, Gold);
        g.Box(new(x + 201, y + 24, 58, 58), Gold, 29);
        g.Txt(done ? "✓" : "?", x + 201, y + 53, 58, 27, Navy, true, 1);
        g.Txt(done ? "Transaction receipt" : "Review transaction", x, y + 111, 460, 27, ink, true, 1);
        g.Txt(Money(Math.Abs(delta)), x, y + 166, 460, 40, ink, true, 1);
        void Row(string label, string value, int i)
        {
            g.Txt(label, x + 12, y + 230 + i * 43, 165, 16, sub);
            g.Txt(value, x + 170, y + 230 + i * 43, 278, 17, ink, true, 2);
        }
        Row("Operation", delta > 0 ? "Deposit" : "Withdrawal", 0);
        Row("Account", id, 1);
        Row(done ? "Balance after" : "New balance", hidden ? "••••••" : Money(done ? receipt!.Balance : bank.Balance(owner) + delta), 2);
        if (done)
        {
            Row("Reference", receipt!.Id[..12].ToUpperInvariant(), 3);
            Row("Date", receipt.Date.ToString("dd MMM yyyy   HH:mm:ss"), 4);
            Button("Back to account", x, y + 465, 460, 65, Back, 1);
        }
        else
        {
            Row("Fee", "$0.00", 3);
            Button("Cancel", x, y + 465, 162, 65, Back);
            Button("Confirm", x + 171, y + 465, 289, 65, Submit, 1);
        }
    }
    internal void Check(string folder)
    {
        Directory.CreateDirectory(folder);
        void Press(string key) => tiles.First(t => t.Visible && t.Name == key).PerformClick();
        void Grab(string name, int w = 1120, int h = 760)
        {
            ClientSize = new(w, h); Render(); Application.DoEvents();
            foreach (var a in tiles.Where(t => t.Visible))
            {
                if (!ClientRectangle.Contains(a.Bounds) || tiles.Any(b => a != b && b.Visible && a.Bounds.IntersectsWith(b.Bounds))) throw new Exception("Overlap: " + a.Name);
            }
            using var bmp = new Bitmap(Width, Height); DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
            bmp.Save(Path.Combine(folder, name + ".png"));
        }
        Grab("login");
        foreach (var c in "0000") Press(c.ToString()); Press("Sign in   →"); if (page != Page.Login || notice == "") throw new Exception("Wrong PIN");
        Press("Next account"); Press("Previous account");
        foreach (char c in "1234") Press(c.ToString());
        Press("Sign in   →"); Press("↙   Deposit"); Press("5"); Press("0"); Grab("deposit"); Press("Review transaction   →"); Grab("review"); reviewAt = Environment.TickCount64; Press("Confirm"); if (page != Page.Review) throw new Exception("Repeat click"); reviewAt = 0; Press("Confirm");
        Grab("receipt"); Press("Back to account"); Press("↗   Withdraw");
        Grab("withdraw", 540, 925); Press("$20"); Press("Review transaction   →"); Press("Cancel");
        if (bank.Balance(0) != 105000) throw new Exception("Cancel failed");
        Press("↗   Withdraw"); Press("$20"); Press("Review transaction   →"); reviewAt = 0; Press("Confirm"); Press("Back to account");
        if (bank.Balance(0) != 103000 || bank.Post(0, -2000, token) != null || bank.Post(0, -200000, "test") != null) throw new Exception("Ledger");
        Grab("home"); Press("Light mode"); Grab("light"); Press("Sign out"); Grab("small", 480, 680);
    }
}