using System.Text.Json;
using HidSharp;

namespace MacroKeys;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new MainForm());
    }
}

// --- HID keycode definitions ---

enum KeyType { Normal, Modifier, Mouse, Media }

record KeyDef(string Name, byte Code, KeyType Type);

static class HidKeys
{
    public static readonly KeyDef[] All =
    [
        new("None",         0x00, KeyType.Normal),
        new("A",            0x04, KeyType.Normal),
        new("B",            0x05, KeyType.Normal),
        new("C",            0x06, KeyType.Normal),
        new("D",            0x07, KeyType.Normal),
        new("E",            0x08, KeyType.Normal),
        new("F",            0x09, KeyType.Normal),
        new("G",            0x0A, KeyType.Normal),
        new("H",            0x0B, KeyType.Normal),
        new("I",            0x0C, KeyType.Normal),
        new("J",            0x0D, KeyType.Normal),
        new("K",            0x0E, KeyType.Normal),
        new("L",            0x0F, KeyType.Normal),
        new("M",            0x10, KeyType.Normal),
        new("N",            0x11, KeyType.Normal),
        new("O",            0x12, KeyType.Normal),
        new("P",            0x13, KeyType.Normal),
        new("Q",            0x14, KeyType.Normal),
        new("R",            0x15, KeyType.Normal),
        new("S",            0x16, KeyType.Normal),
        new("T",            0x17, KeyType.Normal),
        new("U",            0x18, KeyType.Normal),
        new("V",            0x19, KeyType.Normal),
        new("W",            0x1A, KeyType.Normal),
        new("X",            0x1B, KeyType.Normal),
        new("Y",            0x1C, KeyType.Normal),
        new("Z",            0x1D, KeyType.Normal),
        new("1",            0x1E, KeyType.Normal),
        new("2",            0x1F, KeyType.Normal),
        new("3",            0x20, KeyType.Normal),
        new("4",            0x21, KeyType.Normal),
        new("5",            0x22, KeyType.Normal),
        new("6",            0x23, KeyType.Normal),
        new("7",            0x24, KeyType.Normal),
        new("8",            0x25, KeyType.Normal),
        new("9",            0x26, KeyType.Normal),
        new("0",            0x27, KeyType.Normal),
        new("Enter",        0x28, KeyType.Normal),
        new("Escape",       0x29, KeyType.Normal),
        new("Backspace",    0x2A, KeyType.Normal),
        new("Tab",          0x2B, KeyType.Normal),
        new("Space",        0x2C, KeyType.Normal),
        new("- _",          0x2D, KeyType.Normal),
        new("= +",          0x2E, KeyType.Normal),
        new("[ {",          0x2F, KeyType.Normal),
        new("] }",          0x30, KeyType.Normal),
        new("\\ |",         0x31, KeyType.Normal),
        new("; :",          0x33, KeyType.Normal),
        new("' \"",         0x34, KeyType.Normal),
        new("` ~",          0x35, KeyType.Normal),
        new(", <",          0x36, KeyType.Normal),
        new(". >",          0x37, KeyType.Normal),
        new("/ ?",          0x38, KeyType.Normal),
        new("Caps Lock",    0x39, KeyType.Normal),
        new("F1",           0x3A, KeyType.Normal),
        new("F2",           0x3B, KeyType.Normal),
        new("F3",           0x3C, KeyType.Normal),
        new("F4",           0x3D, KeyType.Normal),
        new("F5",           0x3E, KeyType.Normal),
        new("F6",           0x3F, KeyType.Normal),
        new("F7",           0x40, KeyType.Normal),
        new("F8",           0x41, KeyType.Normal),
        new("F9",           0x42, KeyType.Normal),
        new("F10",          0x43, KeyType.Normal),
        new("F11",          0x44, KeyType.Normal),
        new("F12",          0x45, KeyType.Normal),
        new("Print Screen", 0x46, KeyType.Normal),
        new("Scroll Lock",  0x47, KeyType.Normal),
        new("Pause",        0x48, KeyType.Normal),
        new("Insert",       0x49, KeyType.Normal),
        new("Home",         0x4A, KeyType.Normal),
        new("Page Up",      0x4B, KeyType.Normal),
        new("Delete",       0x4C, KeyType.Normal),
        new("End",          0x4D, KeyType.Normal),
        new("Page Down",    0x4E, KeyType.Normal),
        new("Arrow Right",  0x4F, KeyType.Normal),
        new("Arrow Left",   0x50, KeyType.Normal),
        new("Arrow Down",   0x51, KeyType.Normal),
        new("Arrow Up",     0x52, KeyType.Normal),
        new("Num Lock",     0x53, KeyType.Normal),
        new("Num /",        0x54, KeyType.Normal),
        new("Num *",        0x55, KeyType.Normal),
        new("Num -",        0x56, KeyType.Normal),
        new("Num +",        0x57, KeyType.Normal),
        new("Num Enter",    0x58, KeyType.Normal),
        new("Num 1",        0x59, KeyType.Normal),
        new("Num 2",        0x5A, KeyType.Normal),
        new("Num 3",        0x5B, KeyType.Normal),
        new("Num 4",        0x5C, KeyType.Normal),
        new("Num 5",        0x5D, KeyType.Normal),
        new("Num 6",        0x5E, KeyType.Normal),
        new("Num 7",        0x5F, KeyType.Normal),
        new("Num 8",        0x60, KeyType.Normal),
        new("Num 9",        0x61, KeyType.Normal),
        new("Num 0",        0x62, KeyType.Normal),
        new("Num .",        0x63, KeyType.Normal),
        new("F13",          0x68, KeyType.Normal),
        new("F14",          0x69, KeyType.Normal),
        new("F15",          0x6A, KeyType.Normal),
        new("F16",          0x6B, KeyType.Normal),
        new("F17",          0x6C, KeyType.Normal),
        new("F18",          0x6D, KeyType.Normal),
        new("F19",          0x6E, KeyType.Normal),
        new("F20",          0x6F, KeyType.Normal),
        new("F21",          0x70, KeyType.Normal),
        new("F22",          0x71, KeyType.Normal),
        new("F23",          0x72, KeyType.Normal),
        new("F24",          0x73, KeyType.Normal),
        // Modifiers (bitmask values, go into SP_KEY_CODE)
        new("Left Ctrl",    0x01, KeyType.Modifier),
        new("Left Shift",   0x02, KeyType.Modifier),
        new("Left Alt",     0x04, KeyType.Modifier),
        new("Left Win",     0x08, KeyType.Modifier),
        new("Right Ctrl",   0x10, KeyType.Modifier),
        new("Right Shift",  0x20, KeyType.Modifier),
        new("Right Alt",    0x40, KeyType.Modifier),
        new("Right Win",    0x80, KeyType.Modifier),
        // Mouse
        new("Left Click",   0x01, KeyType.Mouse),
        new("Right Click",  0x02, KeyType.Mouse),
        new("Middle Click", 0x04, KeyType.Mouse),
        // Media
        new("Volume Down",  0x01, KeyType.Media),
        new("Volume Up",    0x02, KeyType.Media),
        new("Play/Pause",   0x04, KeyType.Media),
        new("Prev Track",   0x08, KeyType.Media),
        new("Next Track",   0x10, KeyType.Media),
        new("Mute",         0x20, KeyType.Media),
        new("Calculator",   0x40, KeyType.Media),
    ];

    public static KeyDef? FindByName(string name) =>
        All.FirstOrDefault(k => k.Name == name);

    public static KeyDef? FindByCode(byte code, KeyType type) =>
        All.FirstOrDefault(k => k.Code == code && k.Type == type);

    public static IEnumerable<KeyDef> OfType(KeyType type) =>
        All.Where(k => k.Type == type);

    // Normal keys + None for the key dropdown
    public static KeyDef[] NormalKeys => All.Where(k => k.Type == KeyType.Normal).ToArray();
    public static KeyDef[] ModifierKeys => All.Where(k => k.Type == KeyType.Modifier).ToArray();
    public static KeyDef[] MouseKeys => All.Where(k => k.Type == KeyType.Mouse).ToArray();
    public static KeyDef[] MediaKeys => All.Where(k => k.Type == KeyType.Media).ToArray();
}

// --- Per-key config ---

class KeyConfig
{
    public string Key { get; set; } = "None";           // Normal key name
    public List<string> Modifiers { get; set; } = [];    // Modifier names
    public string? Mouse { get; set; }                   // Mouse action name
    public string? Media { get; set; }                   // Media action name
}

// --- Device communication ---

static class MacroKeyDevice
{
    const int VID = 0x5131;
    const int PID = 0x2019;
    const int USAGE_PAGE = 0xFF00;

    public static HidDevice? FindDevice()
    {
        var devices = DeviceList.Local.GetHidDevices(VID, PID);
        foreach (var dev in devices)
        {
            try
            {
                if (dev.GetMaxOutputReportLength() >= 65)
                {
                    var desc = dev.GetReportDescriptor();
                    foreach (var di in desc.DeviceItems)
                    {
                        foreach (var u in di.Usages.GetAllValues())
                        {
                            if (((uint)u >> 16) == USAGE_PAGE)
                                return dev;
                        }
                    }
                }
            }
            catch { }
        }
        // Fallback: match by report size (vendor interface has 64-byte reports)
        return devices.FirstOrDefault(d =>
        {
            try { return d.GetMaxOutputReportLength() >= 65; }
            catch { return false; }
        });
    }

    public static void WriteKeys(KeyConfig[] keys)
    {
        if (keys.Length != 6)
            throw new ArgumentException("Expected 6 keys");

        var device = FindDevice()
            ?? throw new InvalidOperationException(
                "Macro keyboard not found!\n\n" +
                "Make sure it's plugged in (VID:5131 PID:2019).");

        using var stream = device.Open();

        var keyCodes = new byte[10];
        var spKeyCodes = new byte[10];
        var mouseCodes = new byte[10];
        var mediaCodes = new byte[10];
        var macroFlags = new byte[2]; // all zero = no macros

        for (int i = 0; i < 6; i++)
        {
            var cfg = keys[i];

            // Normal key
            var keyDef = HidKeys.FindByName(cfg.Key);
            if (keyDef != null && keyDef.Type == KeyType.Normal)
                keyCodes[i] = keyDef.Code;

            // Modifiers (OR'd bitmask)
            byte modMask = 0;
            foreach (var modName in cfg.Modifiers)
            {
                var mod = HidKeys.FindByName(modName);
                if (mod != null && mod.Type == KeyType.Modifier)
                    modMask |= mod.Code;
            }
            spKeyCodes[i] = modMask;

            // Mouse
            if (cfg.Mouse != null)
            {
                var m = HidKeys.FindByName(cfg.Mouse);
                if (m != null) mouseCodes[i] = m.Code;
            }

            // Media
            if (cfg.Media != null)
            {
                var m = HidKeys.FindByName(cfg.Media);
                if (m != null) mediaCodes[i] = m.Code;
            }
        }

        // Send commands in the required order
        SendCommand(stream, 0x01, keyCodes);
        SendCommand(stream, 0x02, spKeyCodes);
        SendCommand(stream, 0x03, macroFlags);
        SendCommand(stream, 0x04, new byte[11]);  // macro split indices
        SendCommand(stream, 0x05, new byte[10]);  // macro SP keycodes
        SendCommand(stream, 0x06, new byte[10]);  // macro SP key indices
        SendCommand(stream, 0x08, mouseCodes);
        SendCommand(stream, 0x09, mediaCodes);
        SendCommand(stream, 0x0A, new byte[10]);  // macro delays
        SendCommand(stream, 0x0B, new byte[10]);  // macro delay indices
        SendCommand(stream, 0x07, new byte[34]);  // macro keycodes (last)
    }

    static void SendCommand(HidStream stream, byte cmd, byte[] data)
    {
        var buf = new byte[65];
        buf[0] = 0x00; // Report ID
        buf[1] = cmd;
        Array.Copy(data, 0, buf, 2, Math.Min(data.Length, 63));

        stream.Write(buf);

        // Wait for ACK (HidSharp prepends a 0x00 report ID byte)
        var resp = new byte[65];
        stream.ReadTimeout = 1000;
        try
        {
            int read = stream.Read(resp, 0, 65);
            if (read >= 4 && resp[1] == 0x55 && resp[2] == 0x55 && resp[3] == 0x55)
                return; // ACK OK
        }
        catch (TimeoutException) { }

        throw new IOException($"No ACK for command 0x{cmd:X2}");
    }
}

// --- GUI ---

class MainForm : Form
{
    const int KEY_COUNT = 6;
    readonly KeyPanel[] _keyPanels = new KeyPanel[KEY_COUNT];
    readonly Label _statusLabel;

    // Physical key order from our raw input test:
    // Key 1=F16, Key 2=F13, Key 3=F17, Key 4=F14, Key 5=F18, Key 6=F15
    static readonly string[] KeyLabels =
        ["Key 1 (top-left)", "Key 2 (top-right)",
         "Key 3 (mid-left)", "Key 4 (mid-right)",
         "Key 5 (bot-left)", "Key 6 (bot-right)"];

    public MainForm()
    {
        Text = "MacroKeys Programmer";
        Size = new Size(520, 560);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        var mainPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            RowCount = 5,
            ColumnCount = 2,
        };
        mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        // 3 rows for key pairs, 1 for buttons, 1 for status
        for (int i = 0; i < 3; i++)
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 30));
        mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));

        // Create key panels in 3x2 grid
        for (int i = 0; i < KEY_COUNT; i++)
        {
            _keyPanels[i] = new KeyPanel(KeyLabels[i]);
            int row = i / 2;
            int col = i % 2;
            mainPanel.Controls.Add(_keyPanels[i], col, row);
        }

        // Buttons
        var btnPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 5, 0, 0),
        };

        var writeBtn = new Button { Text = "Write to Device", Width = 130, Height = 35 };
        writeBtn.Click += OnWrite;
        var readBtn = new Button { Text = "Test Connection", Width = 120, Height = 35 };
        readBtn.Click += OnTestConnection;
        btnPanel.Controls.Add(writeBtn);
        btnPanel.Controls.Add(readBtn);
        mainPanel.Controls.Add(btnPanel, 0, 3);
        mainPanel.SetColumnSpan(btnPanel, 2);

        _statusLabel = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Text = "Ready. Configure keys and click Write.",
        };
        mainPanel.Controls.Add(_statusLabel, 0, 4);
        mainPanel.SetColumnSpan(_statusLabel, 2);

        Controls.Add(mainPanel);
    }

    void OnTestConnection(object? sender, EventArgs e)
    {
        try
        {
            var dev = MacroKeyDevice.FindDevice();
            if (dev != null)
            {
                string name;
                try { name = dev.GetProductName(); }
                catch { name = "CH552 Macro Keyboard"; }
                _statusLabel.Text = $"Found: {name} (VID:5131 PID:2019)";
            }
            else
                _statusLabel.Text = "Device not found! Check USB connection.";
        }
        catch (Exception ex)
        {
            _statusLabel.Text = $"Error: {ex.Message}";
        }
    }

    void OnWrite(object? sender, EventArgs e)
    {
        try
        {
            var configs = new KeyConfig[KEY_COUNT];
            for (int i = 0; i < KEY_COUNT; i++)
                configs[i] = _keyPanels[i].GetConfig();

            MacroKeyDevice.WriteKeys(configs);
            _statusLabel.Text = "Written to device! Keys are now programmed.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _statusLabel.Text = "Write failed.";
        }
    }
}

class KeyPanel : GroupBox
{
    readonly ComboBox _keyCombo;
    readonly CheckBox _chkCtrl, _chkShift, _chkAlt, _chkWin;
    readonly ComboBox _mouseCombo, _mediaCombo;

    public KeyPanel(string label)
    {
        Text = label;
        Dock = DockStyle.Fill;
        Margin = new Padding(4);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            Padding = new Padding(2),
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 65));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        // Row 0: Key
        layout.Controls.Add(new Label { Text = "Key:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 0);
        _keyCombo = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        foreach (var k in HidKeys.NormalKeys)
            _keyCombo.Items.Add(k.Name);
        _keyCombo.SelectedIndex = 0;
        layout.Controls.Add(_keyCombo, 1, 0);

        // Row 1: Modifiers
        layout.Controls.Add(new Label { Text = "Mods:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 1);
        var modPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        _chkCtrl = new CheckBox { Text = "Ctrl", AutoSize = true };
        _chkShift = new CheckBox { Text = "Shift", AutoSize = true };
        _chkAlt = new CheckBox { Text = "Alt", AutoSize = true };
        _chkWin = new CheckBox { Text = "Win", AutoSize = true };
        modPanel.Controls.AddRange([_chkCtrl, _chkShift, _chkAlt, _chkWin]);
        layout.Controls.Add(modPanel, 1, 1);

        // Row 2: Mouse
        layout.Controls.Add(new Label { Text = "Mouse:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 2);
        _mouseCombo = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        _mouseCombo.Items.Add("None");
        foreach (var k in HidKeys.MouseKeys)
            _mouseCombo.Items.Add(k.Name);
        _mouseCombo.SelectedIndex = 0;
        layout.Controls.Add(_mouseCombo, 1, 2);

        // Row 3: Media
        layout.Controls.Add(new Label { Text = "Media:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 3);
        _mediaCombo = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        _mediaCombo.Items.Add("None");
        foreach (var k in HidKeys.MediaKeys)
            _mediaCombo.Items.Add(k.Name);
        _mediaCombo.SelectedIndex = 0;
        layout.Controls.Add(_mediaCombo, 1, 3);

        Controls.Add(layout);
    }

    public KeyConfig GetConfig()
    {
        var cfg = new KeyConfig
        {
            Key = _keyCombo.SelectedItem?.ToString() ?? "None",
        };

        if (_chkCtrl.Checked) cfg.Modifiers.Add("Left Ctrl");
        if (_chkShift.Checked) cfg.Modifiers.Add("Left Shift");
        if (_chkAlt.Checked) cfg.Modifiers.Add("Left Alt");
        if (_chkWin.Checked) cfg.Modifiers.Add("Left Win");

        var mouse = _mouseCombo.SelectedItem?.ToString();
        if (mouse != null && mouse != "None") cfg.Mouse = mouse;

        var media = _mediaCombo.SelectedItem?.ToString();
        if (media != null && media != "None") cfg.Media = media;

        return cfg;
    }
}
