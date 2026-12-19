using System.Drawing.Drawing2D;
namespace ATMSystem;

internal static class Art
{
    public static Color C(int rgb) => Color.FromArgb(255, Color.FromArgb(rgb));
    public static readonly Color Gold = C(0xf5cd75), Indigo = C(0x4238ae), Navy = C(0x081329), White = Color.White;
    public static GraphicsPath Shape(RectangleF r, float radius)
    {
        GraphicsPath p = new();
        float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure(); return p;
    }
    public static void Box(this Graphics g, RectangleF r, Color color, float radius = 18, Color? edge = null)
    {
        using var path = Shape(r, radius);
        using var brush = new SolidBrush(color); g.FillPath(brush, path);
        if (edge.HasValue) { using var pen = new Pen(edge.Value, 1); g.DrawPath(pen, path); }
    }
    public static void Txt(this Graphics g, string s, float x, float y, float w, float size, Color color, bool bold = false, int align = 0)
    {
        using var format = new StringFormat { Alignment = (StringAlignment)align, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap, Trimming = StringTrimming.EllipsisCharacter };
        using var brush = new SolidBrush(color);
        using var font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
        float actual = size * Math.Min(1, w / Math.Max(1, g.MeasureString(s, font, 2000, format).Width));
        using var fitted = new Font("Segoe UI", Math.Max(1, actual), font.Style, GraphicsUnit.Pixel);
        g.DrawString(s, fitted, brush, new RectangleF(x, y - size, w, size * 2), format);
    }
    public static void Mark(this Graphics g, float x, float y, float k, Color color)
    {
        var state = g.Save(); g.TranslateTransform(x, y); g.ScaleTransform(k, k);
        using var b = new SolidBrush(color);
        g.FillPolygon(b, new PointF[] { new(0, 10), new(17, 0), new(34, 10), new(34, 12), new(0, 12) });
        for (int i = 0; i < 3; i++) g.FillRectangle(b, 4 + i * 11, 15, 4, 11);
        g.FillRectangle(b, 0, 29, 34, 3);
        g.Restore(state);
    }
    public static void Card(this Graphics g, float x, float y, float w, int owner, long? balance, bool hide)
    {
        var saved = g.Save(); g.TranslateTransform(x, y); g.ScaleTransform(w / 460, w / 460);
        RectangleF rect = new(0, 0, 460, 252);
        using var p = Shape(rect, 24);
        using var gradient = new LinearGradientBrush(rect, C(0xc69236), C(0xeec365), 27);
        gradient.InterpolationColors = new ColorBlend(5)
        {
            Colors = [C(0xf7d178), C(0xffe8a8), C(0xedbd58), C(0xffdf88), C(0xd6a041)],
            Positions = [0f, .28f, .57f, .8f, 1f]
        };
        g.FillPath(gradient, p); g.SetClip(p, CombineMode.Intersect);
        for (int i = 0; i < 51; i++)
        {
            using var pen = new Pen(Color.FromArgb(40 + i, C(0x794418)), 1.1f);
            g.DrawBezier(pen, 95 + i * 5, 284, 390 + i * 2, 160 + i * 3, 180 + i * 5, 75 - i * 3, 500, 20 + i * 4);
        }
        g.Mark(26, 24, .68f, Navy); g.Txt("ATM System", 56, 35, 140, 18, Navy, true);
        g.Txt("D E B I T", 310, 35, 122, 13, Navy, true, 2);
        if (balance.HasValue)
        {
            g.Txt("Available balance", 24, 91, 250, 16, Navy);
            g.Txt(hide ? "••••••" : Shell.Money(balance.Value), 23, 130, 380, 40, Navy, true);
        }
        else
        {
            g.Box(new(27, 79, 50, 36), C(0xffedbc), 8);
            using var gold = new Pen(C(0x925f20), 1.5f);
            g.DrawLine(gold, 27, 96, 77, 96); g.DrawLine(gold, 42, 79, 42, 115); g.DrawLine(gold, 62, 79, 62, 115);
            g.Txt("••••    ••••    ••••    000" + (owner + 1), 24, 150, 380, 25, Navy, true);
        }
        g.Txt(Ledger.People[owner].Name.ToUpperInvariant(), 24, 215, 275, 16, Navy, true);
        using var b = new SolidBrush(Color.FromArgb(235, Indigo));
        g.FillEllipse(b, 376, 197, 34, 34); using var a = new SolidBrush(Color.FromArgb(215, Navy)); g.FillEllipse(a, 397, 197, 34, 34);
        g.Restore(saved);
    }
}
internal sealed class Tile : Button
{
    public Color Fill, Ink, Edge, Accent;
    public float SizePx, ScalePx;
    public Action? Run;
    bool over;
    public Tile() { SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true); Cursor = Cursors.Hand; TabStop = true; }
    protected override void OnClick(EventArgs e) { base.OnClick(e); Run?.Invoke(); }
    protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { over = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(BackColor);
        RectangleF r = new(2, 2, Width - 4, Height - 4);
        g.Box(r, Fill, 14 * ScalePx, over || Focused ? Accent : Edge);
        if (Fill == Art.Gold)
        {
            using var shape = Art.Shape(r, 14 * ScalePx);
            using var metal = new LinearGradientBrush(r, Art.C(0xffdf88), Art.C(0xe7ac37), 26);
            g.FillPath(metal, shape);
        }
        if (over) g.Box(r, Color.FromArgb(23, Accent), 14 * ScalePx);
        g.Txt(Text, 4, Height / 2f, Width - 8, SizePx, Ink, true, 1);
    }
}