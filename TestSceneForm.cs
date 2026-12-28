using System.Drawing.Drawing2D;

namespace PurpleClient;

public sealed class TestSceneForm : Form
{
    private readonly Func<string, bool> isEnabled;
    private readonly Func<string, int> getValue;
    private readonly System.Windows.Forms.Timer refresh = new() { Interval = 100 };
    private float phase;

    public TestSceneForm(Func<string, bool> isEnabled, Func<string, int> getValue)
    {
        this.isEnabled = isEnabled;
        this.getValue = getValue;
        Text = "PurpleClient — ESP Sandbox";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(820, 520);
        MinimumSize = new Size(640, 420);
        BackColor = Color.FromArgb(17, 13, 27);
        DoubleBuffered = true;
        refresh.Tick += (_, _) => { phase += isEnabled("Speed hack") ? 0.12f : 0.035f; Invalidate(); };
        refresh.Start();
        FormClosed += (_, _) => refresh.Stop();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.FromArgb(17, 13, 27));
        using var gridPen = new Pen(Color.FromArgb(32, 27, 44), 1);
        for (int x = 0; x < Width; x += 32) g.DrawLine(gridPen, x, 0, x, Height);
        for (int y = 0; y < Height; y += 32) g.DrawLine(gridPen, 0, y, Width, y);

        using var titleFont = new Font("Segoe UI", 15, FontStyle.Bold);
        using var smallFont = new Font("Segoe UI", 9, FontStyle.Regular);
        using var titleBrush = new SolidBrush(Color.White);
        using var mutedBrush = new SolidBrush(Color.FromArgb(169, 151, 190));
        g.DrawString("ESP TEST SCENE", titleFont, titleBrush, 24, 18);
        g.DrawString("LOCAL SANDBOX • MOCK TARGETS ONLY • NO GAME PROCESS ACCESS", smallFont, mutedBrush, 26, 49);

        var opacity = Math.Clamp(getValue("Highlight opacity"), 10, 100) / 100f;
        var alpha = (int)(opacity * 255);
        var labelSize = Math.Clamp(getValue("Label size"), 8, 24);
        using var labelFont = new Font("Segoe UI", labelSize, FontStyle.Bold);
        using var purple = new Pen(Color.FromArgb(alpha, 166, 91, 255), 2.2f);
        using var cyan = new Pen(Color.FromArgb(alpha, 76, 213, 230), 2.2f);
        using var purpleFill = new SolidBrush(Color.FromArgb((int)(opacity * 28), 166, 91, 255));
        using var cyanFill = new SolidBrush(Color.FromArgb((int)(opacity * 28), 76, 213, 230));
        using var textBrush = new SolidBrush(Color.FromArgb(alpha, 230, 220, 245));

        var flyOffset = isEnabled("Fly hack") ? (int)(Math.Sin(phase * 2) * 34) : 0;
        var p1 = new Rectangle(175 + (int)(Math.Sin(phase) * 22), 170 - flyOffset, 72, 132);
        var p2 = new Rectangle(455 + (int)(Math.Cos(phase * 0.8) * 18), 205, 72, 132);
        if (isEnabled("Player ESP"))
        {
            g.FillRectangle(purpleFill, p1); g.DrawRectangle(purple, p1);
            g.FillRectangle(purpleFill, p2); g.DrawRectangle(purple, p2);
        }
        if (isEnabled("Player names"))
        {
            g.DrawString("Player_01", labelFont, textBrush, p1.X, p1.Y - labelSize - 7);
            g.DrawString("Player_02", labelFont, textBrush, p2.X, p2.Y - labelSize - 7);
        }
        if (isEnabled("Player distance"))
        {
            g.DrawString("12.4 m", smallFont, textBrush, p1.X, p1.Bottom + 4);
            g.DrawString("21.8 m", smallFont, textBrush, p2.X, p2.Bottom + 4);
        }
        if (isEnabled("NoClip"))
        {
            using var ghostPen = new Pen(Color.FromArgb(alpha, 92, 224, 190), 2) { DashPattern = new float[] { 5, 4 } };
            g.DrawLine(ghostPen, 80, 390, 740, 390);
            g.DrawString("NOCLIP PATH — SANDBOX", smallFont, Brushes.MediumAquamarine, 84, 370);
        }
        if (isEnabled("Fly hack"))
            g.DrawString("FLIGHT DEMO", smallFont, Brushes.MediumPurple, p1.X - 5, p1.Bottom + 18);
        if (isEnabled("Teleport"))
        {
            using var marker = new Pen(Color.FromArgb(alpha, 255, 190, 85), 2) { DashPattern = new float[] { 4, 3 } };
            g.DrawEllipse(marker, 700, 360, 38, 38);
            g.DrawLine(marker, 719, 350, 719, 408);
            g.DrawLine(marker, 690, 379, 748, 379);
            g.DrawString("TELEPORT MARKER", smallFont, Brushes.Gold, 660, 405);
        }
        if (isEnabled("Neighbor ESP"))
        {
            using var red = new Pen(Color.FromArgb(alpha, 255, 91, 115), 2.5f);
            var neighbor = new Rectangle(630, 145, 78, 145);
            g.DrawRectangle(red, neighbor);
            g.DrawString("NEIGHBOR (DEMO)", smallFont, Brushes.LightCoral, neighbor.X - 30, neighbor.Y - 20);
        }
        if (isEnabled("Item ESP") || isEnabled("Item boxes"))
        {
            var item = new Rectangle(325, 365, 28, 28);
            g.FillRectangle(cyanFill, item); g.DrawRectangle(cyan, item);
            if (isEnabled("Item names")) g.DrawString("Key", smallFont, textBrush, item.X - 3, item.Bottom + 4);
            if (isEnabled("Item distance")) g.DrawString("4.2 m", smallFont, textBrush, item.X - 3, item.Bottom + 20);
            if (isEnabled("Item rarity")) g.DrawString("RARE", smallFont, Brushes.Gold, item.X - 3, item.Y - 18);
        }

        using var footerFont = new Font("Segoe UI", 8, FontStyle.Bold);
        using var footerBrush = new SolidBrush(Color.FromArgb(126, 109, 146));
        g.DrawString("F6  •  CLOSE THIS WINDOW TO RETURN", footerFont, footerBrush, 25, Height - 58);
        g.DrawString("DEMO DATA — NOT CONNECTED TO SECRET NEIGHBOR", footerFont, footerBrush, 25, Height - 40);
    }
}
