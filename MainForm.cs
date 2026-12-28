using System.Drawing.Drawing2D;
using System.Text.Json;

namespace PurpleClient;

public sealed class MainForm : Form
{
    private readonly Color bg = Color.FromArgb(17, 13, 27);
    private readonly Color panel = Color.FromArgb(29, 22, 43);
    private readonly Color accent = Color.FromArgb(166, 91, 255);
    private readonly string settingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PurpleClient", "settings.json");
    private readonly Dictionary<string, CheckBox> switches = new();
    private readonly Dictionary<string, TrackBar> sliders = new();
    private Point dragOffset;
    private bool dragging;
    private bool loadingSettings;
    private Keys sceneHotkey = Keys.F6;
    private TestSceneForm? testScene;
    private Button? sceneButton;
    private Button? hotkeyButton;

    public MainForm()
    {
        Text = "PurpleClient";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(760, 610);
        MinimumSize = new Size(700, 540);
        BackColor = bg;
        DoubleBuffered = true;
        BuildUi();
        LoadSettings();
        KeyPreview = true;
        MouseDown += StartDrag; MouseMove += DragWindow; MouseUp += (_, _) => dragging = false;
    }

    private void BuildUi()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Color.FromArgb(24, 18, 36) };
        header.MouseDown += StartDrag; header.MouseMove += DragWindow; header.MouseUp += (_, _) => dragging = false;
        var logo = new Label { Text = "PURPLECLIENT", ForeColor = Color.White, Font = new Font("Segoe UI", 15, FontStyle.Bold), Location = new Point(22, 17), AutoSize = true };
        var sub = new Label { Text = "SECRET NEIGHBOR  •  UI PREVIEW", ForeColor = Color.FromArgb(169, 151, 190), Font = new Font("Segoe UI", 8, FontStyle.Bold), Location = new Point(25, 41), AutoSize = true };
        logo.MouseDown += StartDrag; logo.MouseMove += DragWindow; logo.MouseUp += (_, _) => dragging = false;
        var close = new Button { Text = "×", FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(52, 35, 67), Font = new Font("Segoe UI", 17), Size = new Size(48, 42), Location = new Point(ClientSize.Width - 58, 10), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        close.FlatAppearance.BorderSize = 0; close.Click += (_, _) => Close();
        var min = new Button { Text = "—", FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(52, 35, 67), Size = new Size(42, 42), Location = new Point(ClientSize.Width - 106, 10), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        min.FlatAppearance.BorderSize = 0; min.Click += (_, _) => WindowState = FormWindowState.Minimized;
        header.Controls.AddRange(new Control[] { logo, sub, min, close }); Controls.Add(header);

        var sidebar = new Panel { Dock = DockStyle.Left, Width = 178, BackColor = Color.FromArgb(22, 17, 33) };
        var navTitle = new Label { Text = "CONFIGURATION", ForeColor = Color.FromArgb(144, 126, 164), Font = new Font("Segoe UI", 8, FontStyle.Bold), Location = new Point(18, 25), AutoSize = true };
        var nav = new Label { Text = "◈  Visuals\n\n◈  Movement\n\n◈  Player list\n\n◈  Settings", ForeColor = Color.FromArgb(220, 207, 238), Font = new Font("Segoe UI", 10), Location = new Point(20, 58), AutoSize = true };
        sidebar.Controls.AddRange(new Control[] { navTitle, nav }); Controls.Add(sidebar);

        var content = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(22, 18, 22, 18), BackColor = bg };
        var heading = new Label { Text = "Visuals & movement", ForeColor = Color.White, Font = new Font("Segoe UI", 17, FontStyle.Bold), AutoSize = true, Location = new Point(22, 18) };
        var note = new Label { Text = "Controls affect the local mock scene only; no game process is accessed.", ForeColor = Color.FromArgb(164, 149, 183), Font = new Font("Segoe UI", 8), AutoSize = true, Location = new Point(24, 52) };
        content.Controls.Add(heading); content.Controls.Add(note);
        var y = 88;
        var visual = AddSection(content, "PLAYER VISUALS", ref y);
        AddSwitch(content, "Player ESP", "Highlight player positions", ref y);
        AddSwitch(content, "Neighbor ESP", "Highlight the Neighbor", ref y);
        AddSwitch(content, "Player names", "Display player names", ref y);
        AddSwitch(content, "Player distance", "Show distance labels", ref y);
        y += 12;
        var items = AddSection(content, "ITEM ESP", ref y);
        AddSwitch(content, "Item ESP", "Highlight nearby items", ref y);
        AddSwitch(content, "Item names", "Display item names", ref y);
        AddSwitch(content, "Item distance", "Show distance to items", ref y);
        AddSwitch(content, "Item rarity", "Display rarity labels", ref y);
        AddSwitch(content, "Item boxes", "Draw boxes around items", ref y);
        y += 12;
        var movement = AddSection(content, "MOVEMENT", ref y);
        AddSwitch(content, "Speed hack", "Speed up demo motion in test scene", ref y);
        AddSwitch(content, "NoClip", "Show a ghost path in test scene", ref y);
        AddSwitch(content, "Fly hack", "Animate the demo player vertically", ref y);
        AddSwitch(content, "Teleport", "Show a destination marker in test scene", ref y);
        y += 12;
        var preferences = AddSection(content, "LOCAL UI PREFERENCES", ref y);
        AddSlider(content, "Highlight opacity", 10, 100, 75, "%", ref y);
        AddSlider(content, "Label size", 8, 24, 12, "px", ref y);
        var footer = new Label { Text = "PURPLE THEME  •  SETTINGS SAVE LOCALLY", ForeColor = Color.FromArgb(126, 109, 146), Font = new Font("Segoe UI", 8, FontStyle.Bold), AutoSize = true, Location = new Point(24, y + 18) };
        content.Controls.Add(footer);
        Controls.Add(content);
        sceneButton = new Button { Text = "OPEN TEST SCENE  [F6]", FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(52, 35, 67), ForeColor = Color.White, Font = new Font("Segoe UI", 8, FontStyle.Bold), Size = new Size(175, 34), Location = new Point(190, ClientSize.Height - 49), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
        sceneButton.FlatAppearance.BorderSize = 0; sceneButton.Click += (_, _) => ToggleTestScene();
        hotkeyButton = new Button { Text = "HOTKEY: F6", FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(42, 32, 54), ForeColor = Color.White, Font = new Font("Segoe UI", 8, FontStyle.Bold), Size = new Size(105, 34), Location = new Point(375, ClientSize.Height - 49), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
        hotkeyButton.FlatAppearance.BorderSize = 0; hotkeyButton.Click += (_, _) => CycleSceneHotkey();
        Controls.Add(sceneButton); Controls.Add(hotkeyButton);
        var reset = new Button { Text = "RESET", FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(65, 43, 62), ForeColor = Color.White, Font = new Font("Segoe UI", 8, FontStyle.Bold), Size = new Size(90, 34), Location = new Point(ClientSize.Width - 260, ClientSize.Height - 49), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
        reset.FlatAppearance.BorderSize = 0; reset.Click += (_, _) => ResetSettings();
        Controls.Add(reset);
        var save = new Button { Text = "SAVE SETTINGS", FlatStyle = FlatStyle.Flat, BackColor = accent, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), Size = new Size(130, 34), Location = new Point(ClientSize.Width - 155, ClientSize.Height - 49), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
        save.FlatAppearance.BorderSize = 0; save.Click += (_, _) => SaveSettings();
        Controls.Add(save); save.BringToFront();
    }

    private Panel AddSection(Panel parent, string title, ref int y)
    {
        var p = new Panel { Location = new Point(22, y), Width = 520, Height = 46, BackColor = panel, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        var l = new Label { Text = title, ForeColor = accent, Font = new Font("Segoe UI", 8, FontStyle.Bold), Location = new Point(14, 14), AutoSize = true };
        p.Controls.Add(l); parent.Controls.Add(p); y += 52; return p;
    }

    private void AddSwitch(Panel parent, string key, string description, ref int y)
    {
        var row = new Panel { Location = new Point(22, y), Width = 520, Height = 43, BackColor = Color.FromArgb(24, 19, 35), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        var title = new Label { Text = key, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(13, 4), AutoSize = true };
        var desc = new Label { Text = description, ForeColor = Color.FromArgb(151, 137, 169), Font = new Font("Segoe UI", 7), Location = new Point(14, 23), AutoSize = true };
        var cb = new CheckBox { Appearance = Appearance.Button, Text = "OFF", TextAlign = ContentAlignment.MiddleCenter, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(54, 43, 66), ForeColor = Color.FromArgb(194, 180, 209), Font = new Font("Segoe UI", 7, FontStyle.Bold), Size = new Size(55, 27), Location = new Point(450, 8), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        cb.FlatAppearance.BorderSize = 0; cb.CheckedChanged += (_, _) => { cb.Text = cb.Checked ? "ON" : "OFF"; cb.BackColor = cb.Checked ? accent : Color.FromArgb(54, 43, 66); cb.ForeColor = Color.White; if (!loadingSettings) SaveSettings(false); };
        switches[key] = cb; row.Controls.AddRange(new Control[] { title, desc, cb }); parent.Controls.Add(row); y += 47;
    }

    private void AddSlider(Panel parent, string key, int min, int max, int initial, string unit, ref int y)
    {
        var row = new Panel { Location = new Point(22, y), Width = 520, Height = 52, BackColor = Color.FromArgb(24, 19, 35), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        var title = new Label { Text = key, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(13, 5), AutoSize = true };
        var value = new Label { Text = initial + unit, ForeColor = accent, Font = new Font("Segoe UI", 8, FontStyle.Bold), Location = new Point(475, 7), AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right };
        var bar = new TrackBar { Minimum = min, Maximum = max, Value = initial, TickStyle = TickStyle.None, SmallChange = 1, LargeChange = 5, Location = new Point(8, 22), Size = new Size(500, 27), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        bar.Scroll += (_, _) => { value.Text = bar.Value + unit; if (!loadingSettings) SaveSettings(false); };
        sliders[key] = bar; row.Controls.AddRange(new Control[] { title, value, bar }); parent.Controls.Add(row); y += 56;
    }

    private void LoadSettings()
    {
        loadingSettings = true;
        try
        {
            if (!File.Exists(settingsPath)) return;
            using var doc = JsonDocument.Parse(File.ReadAllText(settingsPath));
            if (doc.RootElement.TryGetProperty("Switches", out var savedSwitches))
                foreach (var item in savedSwitches.EnumerateObject())
                    if (switches.TryGetValue(item.Name, out var cb) && (item.Value.ValueKind == JsonValueKind.True || item.Value.ValueKind == JsonValueKind.False)) cb.Checked = item.Value.GetBoolean();
            if (doc.RootElement.TryGetProperty("Sliders", out var savedSliders))
                foreach (var item in savedSliders.EnumerateObject())
                    if (sliders.TryGetValue(item.Name, out var bar) && item.Value.TryGetInt32(out int v)) bar.Value = Math.Clamp(v, bar.Minimum, bar.Maximum);
            if (doc.RootElement.TryGetProperty("SceneHotkey", out var hotkey) && hotkey.ValueKind == JsonValueKind.String && Enum.TryParse<Keys>(hotkey.GetString(), out var parsed) && (parsed == Keys.F6 || parsed == Keys.F7 || parsed == Keys.F8)) sceneHotkey = parsed;
            UpdateHotkeyLabels();
        }
        catch { }
        finally { loadingSettings = false; }
    }
    private void SaveSettings(bool showMessage = true)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(settingsPath)!);
            var data = new { Switches = switches.ToDictionary(x => x.Key, x => x.Value.Checked), Sliders = sliders.ToDictionary(x => x.Key, x => x.Value.Value), SceneHotkey = sceneHotkey.ToString() };
            File.WriteAllText(settingsPath, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
            if (showMessage) MessageBox.Show("Settings saved.", "PurpleClient", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { if (showMessage) MessageBox.Show(ex.Message, "Save error"); }
    }
    private void ResetSettings()
    {
        var answer = MessageBox.Show("Reset all switches, sliders and the test-scene hotkey to defaults?", "Reset settings", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        loadingSettings = true;
        try
        {
            foreach (var cb in switches.Values) cb.Checked = false;
            if (sliders.TryGetValue("Highlight opacity", out var opacity)) opacity.Value = 75;
            if (sliders.TryGetValue("Label size", out var labelSize)) labelSize.Value = 12;
            sceneHotkey = Keys.F6;
            UpdateHotkeyLabels();
        }
        finally { loadingSettings = false; }

        SaveSettings(false);
        MessageBox.Show("All settings were restored to defaults.", "PurpleClient", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void CycleSceneHotkey()
    {
        sceneHotkey = sceneHotkey == Keys.F6 ? Keys.F7 : sceneHotkey == Keys.F7 ? Keys.F8 : Keys.F6;
        UpdateHotkeyLabels();
        SaveSettings(false);
    }

    private void UpdateHotkeyLabels()
    {
        if (sceneButton != null) sceneButton.Text = $"OPEN TEST SCENE  [{sceneHotkey}]";
        if (hotkeyButton != null) hotkeyButton.Text = $"HOTKEY: {sceneHotkey}";
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == sceneHotkey) { ToggleTestScene(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void ToggleTestScene()
    {
        if (testScene == null || testScene.IsDisposed)
        {
            testScene = new TestSceneForm(key => switches.TryGetValue(key, out var cb) && cb.Checked, key => sliders.TryGetValue(key, out var bar) ? bar.Value : 75);
            testScene.FormClosed += (_, _) => testScene = null;
            testScene.Show(this);
        }
        else testScene.Close();
    }

    private void StartDrag(object? s, MouseEventArgs e) { if (e.Button == MouseButtons.Left) { dragging = true; dragOffset = e.Location; } }
    private void DragWindow(object? s, MouseEventArgs e) { if (dragging) { var p = PointToScreen(e.Location); Location = new Point(p.X - dragOffset.X, p.Y - dragOffset.Y); } }
}
