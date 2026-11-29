using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SuperClone;

/// <summary>Super Clone main window. Plain WinForms, no HTML/JS anywhere.
/// Clones are stored as name + URL only. No password is ever stored here;
/// login happens inside each clone's own WebView2 window, once.</summary>
public sealed class MainForm : Form
{
    private List<CloneItem> _clones = new();
    private List<CloneItem> _shown = new();
    private readonly Dictionary<string, CloneWindow> _open = new();

    private TextBox _txtName = null!;
    private TextBox _txtUrl = null!;
    private ComboBox _cmbPreset = null!;
    private ListBox _lst = null!;
    private Label _lblStatus = null!;
    private System.Windows.Forms.Timer _timer = null!;

    private static readonly (string Name, string Url)[] Presets = new[]
    {
        ("Muse", "https://muse.ai"),
        ("Telegram Web", "https://web.telegram.org/a/"),
        ("WhatsApp Web", "https://web.whatsapp.com/"),
        ("Facebook", "https://www.facebook.com/"),
        ("Instagram", "https://www.instagram.com/"),
        ("Gmail", "https://mail.google.com/"),
        ("YouTube", "https://www.youtube.com/"),
        ("X", "https://x.com/"),
        ("TikTok", "https://www.tiktok.com/"),
        ("Custom...", ""),
    };

    public MainForm()
    {
        Text = "Super Clone";
        Width = 920;
        Height = 580;
        MinimumSize = new Size(700, 420);
        StartPosition = FormStartPosition.CenterScreen;
        _clones = CloneStore.Load();
        BuildUi();
        RefreshList();
        FormClosing += (_, _) =>
        {
            foreach (var win in _open.Values.ToList())
            {
                try { win.Close(); } catch { }
            }
        };
        _timer = new System.Windows.Forms.Timer { Interval = 3000 };
        _timer.Tick += (_, _) => RefreshList();
        _timer.Start();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(12),
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(root);

        // Top area: title above the add-clone row. With Dock=Top, the
        // control added last docks first, so title goes in after addPanel.
        var top = new Panel { Dock = DockStyle.Fill, AutoSize = true };
        var title = new Label
        {
            Text = "Super Clone - aik app, unlimited clones, har clone apni alag login",
            Font = new Font(Font, FontStyle.Bold),
            AutoSize = true,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 0, 0, 10),
        };

        // Add-clone row.
        var addPanel = new TableLayoutPanel
        {
            ColumnCount = 6,
            RowCount = 2,
            Dock = DockStyle.Top,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8),
        };
        addPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130f));
        addPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
        addPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170f));
        addPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));
        addPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110f));
        addPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0f));

        addPanel.Controls.Add(new Label { Text = "Clone ka naam", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        _txtName = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "jaise: Muse 1" };
        addPanel.Controls.Add(_txtName, 1, 0);
        addPanel.Controls.Add(new Label { Text = "Preset (site)", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 0);
        _cmbPreset = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        foreach (var p in Presets)
        {
            _cmbPreset.Items.Add(p.Name);
        }
        _cmbPreset.SelectedIndex = 0;
        _cmbPreset.SelectedIndexChanged += (_, _) =>
        {
            var url = Presets[_cmbPreset.SelectedIndex].Url;
            if (!string.IsNullOrEmpty(url))
            {
                _txtUrl.Text = url;
            }
        };
        addPanel.Controls.Add(_cmbPreset, 3, 0);

        addPanel.Controls.Add(new Label { Text = "URL", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        _txtUrl = new TextBox { Dock = DockStyle.Fill, Text = Presets[0].Url };
        addPanel.Controls.Add(_txtUrl, 1, 1);
        addPanel.SetColumnSpan(_txtUrl, 3);
        var btnAdd = new Button { Text = "Clone jodein", Dock = DockStyle.Fill };
        btnAdd.Click += (_, _) => AddClone();
        addPanel.Controls.Add(btnAdd, 4, 1);

        top.Controls.Add(addPanel);
        top.Controls.Add(title);
        root.Controls.Add(top, 0, 0);

        _lst = new ListBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11f) };
        _lst.DoubleClick += (_, _) => OpenSelected();
        root.Controls.Add(_lst, 0, 1);

        var btnPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0, 8, 0, 0),
        };
        var btnOpen = new Button { Text = "Kholein", Width = 110, Height = 34 };
        btnOpen.Click += (_, _) => OpenSelected();
        var btnRename = new Button { Text = "Naam badlein", Width = 120, Height = 34 };
        btnRename.Click += (_, _) => RenameSelected();
        var btnClear = new Button { Text = "Cache saaf karein", Width = 140, Height = 34 };
        btnClear.Click += (_, _) => ClearCacheSelected();
        var btnDelete = new Button { Text = "Hatayein", Width = 110, Height = 34 };
        btnDelete.Click += (_, _) => DeleteSelected();
        btnPanel.Controls.AddRange(new Control[] { btnOpen, btnRename, btnClear, btnDelete });
        root.Controls.Add(btnPanel, 0, 2);

        _lblStatus = new Label
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ForeColor = Color.Gray,
            Margin = new Padding(0, 6, 0, 0),
        };
        root.Controls.Add(_lblStatus, 0, 3);
    }

    private CloneItem? Selected()
    {
        int i = _lst.SelectedIndex;
        if (i < 0 || i >= _shown.Count)
        {
            return null;
        }
        return _shown[i];
    }

    private void RefreshList()
    {
        int sel = _lst.SelectedIndex;
        _shown = _clones.ToList();
        _lst.BeginUpdate();
        _lst.Items.Clear();
        foreach (var c in _shown)
        {
            bool open = _open.ContainsKey(c.Id);
            long size = CloneStore.DirSize(CloneStore.ProfileDir(c.Id));
            _lst.Items.Add(c.Name + "  -  " + c.Url + (open ? "  [khula hai]" : "") + "  -  cache " + CloneStore.FormatBytes(size));
        }
        _lst.EndUpdate();
        if (sel >= 0 && sel < _lst.Items.Count)
        {
            _lst.SelectedIndex = sel;
        }
        int openCount = _open.Count;
        _lblStatus.Text = "Clones: " + _clones.Count + "   |   Khule hue: " + openCount + "   |   Profiles: " + CloneStore.ProfilesDir;
    }

    private void AddClone()
    {
        string name = _txtName.Text.Trim();
        string url = _txtUrl.Text.Trim();
        if (string.IsNullOrEmpty(name))
        {
            MessageBox.Show(this, "Pehle clone ka naam likhein.", "Super Clone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || (uri.Scheme != "http" && uri.Scheme != "https"))
        {
            MessageBox.Show(this, "Sahi URL likhein, jaise https://muse.ai", "Super Clone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _clones.Add(new CloneItem
        {
            Id = "c" + Guid.NewGuid().ToString("N").Substring(0, 12),
            Name = name.Length > 60 ? name.Substring(0, 60) : name,
            Url = url,
        });
        CloneStore.Save(_clones);
        _txtName.Text = "";
        RefreshList();
    }

    private void OpenSelected()
    {
        var clone = Selected();
        if (clone == null)
        {
            return;
        }
        if (_open.TryGetValue(clone.Id, out var existing))
        {
            if (existing.WindowState == FormWindowState.Minimized)
            {
                existing.WindowState = FormWindowState.Normal;
            }
            existing.Activate();
            return;
        }
        var win = new CloneWindow(clone);
        win.FormClosed += (_, _) =>
        {
            _open.Remove(clone.Id);
            RefreshList();
        };
        _open[clone.Id] = win;
        win.Show();
        RefreshList();
    }

    private void RenameSelected()
    {
        var clone = Selected();
        if (clone == null)
        {
            return;
        }
        string? next = Prompt("Naam badlein", "Naya naam likhein:", clone.Name);
        if (string.IsNullOrWhiteSpace(next))
        {
            return;
        }
        clone.Name = next.Trim().Length > 60 ? next.Trim().Substring(0, 60) : next.Trim();
        CloneStore.Save(_clones);
        RefreshList();
    }

    private void ClearCacheSelected()
    {
        var clone = Selected();
        if (clone == null)
        {
            return;
        }
        var ok = MessageBox.Show(this,
            "Cache saaf karne se '" + clone.Name + "' se logout ho jayega aur dobara login karna parega. Phir bhi saaf karein?",
            "Super Clone", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (ok != DialogResult.Yes)
        {
            return;
        }
        if (_open.TryGetValue(clone.Id, out var win))
        {
            win.Close();
            _open.Remove(clone.Id);
        }
        string dir = CloneStore.ProfileDir(clone.Id);
        long freed = CloneStore.DirSize(dir);
        if (!CloneStore.TryDeleteDir(dir))
        {
            MessageBox.Show(this, "Cache delete nahi hua. Clone window band karke dobara koshish karein.", "Super Clone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        Directory.CreateDirectory(dir);
        MessageBox.Show(this, "Cache saaf ho gaya. " + CloneStore.FormatBytes(freed) + " khali hua.", "Super Clone", MessageBoxButtons.OK, MessageBoxIcon.Information);
        RefreshList();
    }

    private void DeleteSelected()
    {
        var clone = Selected();
        if (clone == null)
        {
            return;
        }
        var ok = MessageBox.Show(this,
            "Clone '" + clone.Name + "' hat jayega. Is ki profile aur login bhi delete ho jayegi. Phir bhi hatayein?",
            "Super Clone", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (ok != DialogResult.Yes)
        {
            return;
        }
        if (_open.TryGetValue(clone.Id, out var win))
        {
            win.Close();
            _open.Remove(clone.Id);
        }
        CloneStore.TryDeleteDir(CloneStore.ProfileDir(clone.Id));
        _clones.RemoveAll(c => c.Id == clone.Id);
        CloneStore.Save(_clones);
        RefreshList();
    }

    private static string? Prompt(string title, string label, string value)
    {
        using var dlg = new Form
        {
            Text = title,
            Width = 430,
            Height = 180,
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
        };
        var lbl = new Label { Text = label, Left = 16, Top = 16, Width = 380 };
        var txt = new TextBox { Text = value, Left = 16, Top = 44, Width = 380 };
        var btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, Left = 210, Top = 88, Width = 90 };
        var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Left = 310, Top = 88, Width = 90 };
        dlg.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnCancel });
        dlg.AcceptButton = btnOk;
        dlg.CancelButton = btnCancel;
        return dlg.ShowDialog() == DialogResult.OK ? txt.Text.Trim() : null;
    }
}
