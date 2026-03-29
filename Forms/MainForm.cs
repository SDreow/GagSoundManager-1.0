namespace GagSoundManager.Forms;

using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using GagSoundManager.Helpers;
using GagSoundManager.Models;
using GagSoundManager.Services;

internal sealed partial class MainForm : Form
{
    private readonly ISoundService   _soundService;
    private readonly IPackageService _packageService;
    private string _selectedFilePath = string.Empty;

    // Win32 — native cue banner (placeholder) for TextBox controls
    [LibraryImport("user32.dll", EntryPoint = "SendMessageW",
                   StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint SendMessage(nint hWnd, uint msg, nint wParam, string lParam);
    private const uint EM_SETCUEBANNER = 0x1501;

    // ── Constructor ───────────────────────────────────────────────────────────

    internal MainForm(ISoundService soundService, IPackageService packageService)
    {
        _soundService   = soundService;
        _packageService = packageService;

        InitializeComponent();
        CenterMainControls();
        ApplyCueBanners();
        PopulateCategories();
        CheckAddonStatus();
    }

    /// <summary>
    /// Centers the TabControl and log area horizontally at runtime so the
    /// result is pixel-perfect regardless of DPI or WinForms internal borders.
    /// </summary>
    private void CenterMainControls()
    {
        int cx = (ClientSize.Width - tabControl.Width) / 2;
        tabControl.Left = cx;
        rtbLog.Left     = cx;
        rtbLog.Width    = tabControl.Width;
    }

    // ── Initialisation helpers ────────────────────────────────────────────────

    private void ApplyCueBanners()
    {
        SetCue(txtKey,         "e.g.  myjoke  →  type /myjoke in-game");
        SetCue(txtText,        "e.g.  * Something epic! *");
        SetCue(txtMsg,         "Text after the player's name, e.g.  dances wildly");
        SetCue(txtEmote,       "dance / roar / cheer / flex / laugh …");
        SetCue(txtNewCategory, "Category name...");
    }

    private static void SetCue(TextBox tb, string hint) =>
        tb.HandleCreated += (_, _) => SendMessage(tb.Handle, EM_SETCUEBANNER, 0, hint);

    private void PopulateCategories()
    {
        cmbCategory.Items.Clear();
        foreach (var cat in _soundService.GetCategories())
            cmbCategory.Items.Add(cat);
        cmbCategory.Text = "Custom";
    }

    private void CheckAddonStatus()
    {
        if (_soundService.IsAddonAvailable)
            Log($"✓  Addon found: {_soundService.AddonDirectory}", LogKind.Success);
        else
            Log($"⚠  GagCustomSoundpack not found!\n   Expected: {_soundService.AddonDirectory}", LogKind.Warning);
    }

    // ── Tab switching ─────────────────────────────────────────────────────────

    private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (tabControl.SelectedTab == tabExport)
            RefreshSoundList();
        else if (tabControl.SelectedTab == tabManage)
            RefreshManageTab();
    }

    // ═════════════════════════════════════════════════════════════════════════
    // TAB 1 — ADD SOUND
    // ═════════════════════════════════════════════════════════════════════════

    // ── Drop zone ─────────────────────────────────────────────────────────────

    private void pnlDrop_Paint(object sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var color = string.IsNullOrEmpty(_selectedFilePath) ? AppColors.DropBorder : AppColors.Success;
        using var pen = new Pen(color, 2) { DashStyle = DashStyle.Dash };
        e.Graphics.DrawRectangle(pen, 1, 1, pnlDrop.Width - 3, pnlDrop.Height - 3);
    }

    private void pnlDrop_DragEnter(object sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
        {
            e.Effect = DragDropEffects.Copy;
            pnlDrop.BackColor = AppColors.DropHover;
        }
    }

    private void pnlDrop_DragLeave(object sender, EventArgs e) =>
        pnlDrop.BackColor = string.IsNullOrEmpty(_selectedFilePath) ? AppColors.DropBg : AppColors.DropSuccess;

    private void pnlDrop_DragDrop(object sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } files)
            LoadAudioFile(files[0]);
    }

    private void pnlDrop_Click(object sender, EventArgs e)     => OpenAudioFileBrowser();
    private void lblDropHint_Click(object sender, EventArgs e)  => OpenAudioFileBrowser();

    // ── File loading ──────────────────────────────────────────────────────────

    private void OpenAudioFileBrowser()
    {
        using var dlg = new OpenFileDialog
        {
            Title  = "Select an audio file",
            Filter = "Audio files (*.mp3;*.ogg)|*.mp3;*.ogg|All files (*.*)|*.*",
        };
        if (dlg.ShowDialog() == DialogResult.OK)
            LoadAudioFile(dlg.FileName);
    }

    private void LoadAudioFile(string path)
    {
        _selectedFilePath = path;

        var name      = Path.GetFileName(path);
        var nameNoExt = Path.GetFileNameWithoutExtension(path);
        var ext       = Path.GetExtension(path).ToUpperInvariant();

        lblDropHint.Text      = $"✓   {name}";
        lblDropHint.ForeColor = AppColors.Success;
        lblDropHint.Font      = new Font(lblDropHint.Font, FontStyle.Bold);
        lblFilePath.Text      = $"  {path}";
        pnlDrop.BackColor     = AppColors.DropSuccess;
        pnlDrop.Invalidate();

        lblBadge.Text      = ext;
        lblBadge.BackColor = ext is ".MP3" or ".OGG" ? AppColors.Success : AppColors.Warning;
        lblBadge.Visible   = true;

        if (string.IsNullOrWhiteSpace(txtKey.Text))
            txtKey.Text = TextHelper.SanitizeKey(nameNoExt);

        if (string.IsNullOrWhiteSpace(txtText.Text))
            txtText.Text = $"* {nameNoExt} *";
    }

    // ── Add button ────────────────────────────────────────────────────────────

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!TryGetValidInputs(out var entry)) return;

        // Duplicate key check
        if (_soundService.KeyExists(entry.Key))
        {
            var r = MessageBox.Show(
                $"Key  /{entry.Key}  already exists in the addon.\nAdd it again anyway?",
                "Duplicate Key", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r == DialogResult.No) return;
        }

        // Existing file check
        bool overwrite = false;
        var  destPath  = Path.Combine(_soundService.AddonDirectory, "Sounds", entry.FileName);
        if (File.Exists(destPath))
        {
            var r = MessageBox.Show(
                $"File  {entry.FileName}  already exists in Sounds\\.\nOverwrite?",
                "File Exists", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.No) return;
            overwrite = true;
        }

        try
        {
            _soundService.AddSound(entry, _selectedFilePath, overwrite);
            Log($"✓  /{entry.Key}  →  \"{entry.Text}\"  [{entry.Category}]", LogKind.Success);
            ResetAddTab();
        }
        catch (Exception ex)
        {
            ShowError($"Failed to add sound:\n{ex.Message}");
        }
    }

    // ── Validation ────────────────────────────────────────────────────────────

    private bool TryGetValidInputs(out SoundEntry entry)
    {
        entry = null!;

        if (string.IsNullOrEmpty(_selectedFilePath))
        {
            ShowError("Please select an audio file first.");
            return false;
        }
        if (!File.Exists(_selectedFilePath))
        {
            ShowError($"File not found:\n{_selectedFilePath}");
            return false;
        }
        if (!_soundService.IsAddonAvailable)
        {
            ShowError($"GagCustomSoundpack folder not found!\n{_soundService.AddonDirectory}");
            return false;
        }

        var key = TextHelper.SanitizeKey(txtKey.Text.Trim());
        if (string.IsNullOrEmpty(key))
        {
            ShowError("Key is required. Please fill it in.");
            txtKey.Focus();
            return false;
        }

        entry = new SoundEntry
        {
            Key      = key,
            FileName = Path.GetFileName(_selectedFilePath),
            Text     = string.IsNullOrWhiteSpace(txtText.Text)
                           ? $"* {Path.GetFileNameWithoutExtension(_selectedFilePath)} *"
                           : txtText.Text.Trim(),
            Msg      = NullIfEmpty(txtMsg.Text),
            Emote    = NullIfEmpty(txtEmote.Text),
            Category = string.IsNullOrWhiteSpace(cmbCategory.Text) ? "Custom" : cmbCategory.Text.Trim(),
        };
        return true;
    }

    private void ResetAddTab()
    {
        _selectedFilePath = string.Empty;

        lblDropHint.Text      = "Drag & drop an MP3 / OGG here  or  click to browse";
        lblDropHint.ForeColor = AppColors.TextMuted;
        lblDropHint.Font      = new Font(lblDropHint.Font, FontStyle.Regular);
        lblFilePath.Text      = string.Empty;
        lblBadge.Visible      = false;
        pnlDrop.BackColor     = AppColors.DropBg;
        pnlDrop.Invalidate();

        txtKey.Clear();
        txtText.Clear();
        txtMsg.Clear();
        txtEmote.Clear();
        cmbCategory.Text = "Custom";
    }

    // ═════════════════════════════════════════════════════════════════════════
    // TAB 2 — EXPORT / IMPORT
    // ═════════════════════════════════════════════════════════════════════════

    // ── Sound list (export) ───────────────────────────────────────────────────

    private void RefreshSoundList()
    {
        lvSounds.Items.Clear();

        var sounds = _soundService.GetCustomSounds();
        btnExport.Enabled = false;
        foreach (var s in sounds)
        {
            var item = new ListViewItem(s.Key) { Tag = s };
            item.SubItems.Add(s.Text);
            item.SubItems.Add(s.Category);
            item.SubItems.Add(s.FileName);
            lvSounds.Items.Add(item);
        }
    }

    private void lvSounds_SelectedIndexChanged(object sender, EventArgs e) =>
        btnExport.Enabled = lvSounds.SelectedItems.Count > 0;

    private void btnRefresh_Click(object sender, EventArgs e) => RefreshSoundList();

    // ── Export ────────────────────────────────────────────────────────────────

    private void btnExport_Click(object sender, EventArgs e)
    {
        if (lvSounds.SelectedItems.Count == 0) return;

        var entry = (SoundEntry)lvSounds.SelectedItems[0].Tag!;
        var audioPath = Path.Combine(_soundService.AddonDirectory, "Sounds", entry.FileName);

        if (!File.Exists(audioPath))
        {
            ShowError($"Audio file not found in Sounds\\ folder:\n{entry.FileName}");
            return;
        }

        using var dlg = new SaveFileDialog
        {
            Title      = "Export sound package",
            Filter     = $"Gag Sound Package (*{IPackageService.PackageExtension})|*{IPackageService.PackageExtension}",
            FileName   = entry.Key + IPackageService.PackageExtension,
            DefaultExt = IPackageService.PackageExtension.TrimStart('.'),
        };

        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            _packageService.Export(entry, audioPath, dlg.FileName);
            Log($"✓  Exported  /{entry.Key}  →  {Path.GetFileName(dlg.FileName)}", LogKind.Success);

            MessageBox.Show(
                $"Package exported successfully!\n\n{dlg.FileName}\n\n" +
                "Share this file with your group members.\nThey can import it using the Import button.",
                "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError($"Export failed:\n{ex.Message}");
        }
    }

    // ── Import drop zone ──────────────────────────────────────────────────────

    private void pnlImportDrop_Paint(object sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(AppColors.DropBorder, 2) { DashStyle = DashStyle.Dash };
        e.Graphics.DrawRectangle(pen, 1, 1, pnlImportDrop.Width - 3, pnlImportDrop.Height - 3);
    }

    private void pnlImportDrop_DragEnter(object sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
        {
            e.Effect = DragDropEffects.Copy;
            pnlImportDrop.BackColor = AppColors.DropHover;
        }
    }

    private void pnlImportDrop_DragLeave(object sender, EventArgs e) =>
        pnlImportDrop.BackColor = AppColors.DropBg;

    private void pnlImportDrop_DragDrop(object sender, DragEventArgs e)
    {
        pnlImportDrop.BackColor = AppColors.DropBg;
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } files)
            ImportPackage(files[0]);
    }

    private void pnlImportDrop_Click(object sender, EventArgs e)      => OpenPackageBrowser();
    private void lblImportHint_Click(object sender, EventArgs e)       => OpenPackageBrowser();
    private void btnBrowseImport_Click(object sender, EventArgs e)     => OpenPackageBrowser();

    private void OpenPackageBrowser()
    {
        using var dlg = new OpenFileDialog
        {
            Title  = "Select a .gagsound package",
            Filter = $"Gag Sound Package (*{IPackageService.PackageExtension})|*{IPackageService.PackageExtension}|All files (*.*)|*.*",
        };
        if (dlg.ShowDialog() == DialogResult.OK)
            ImportPackage(dlg.FileName);
    }

    // ── Import logic ──────────────────────────────────────────────────────────

    private void ImportPackage(string packagePath)
    {
        if (!File.Exists(packagePath))
        {
            ShowError($"Package file not found:\n{packagePath}");
            return;
        }

        // Preview the package contents before importing
        SoundManifest manifest;
        try
        {
            // Peek without importing — re-use PackageService via a dry-run read
            // (PackageService.Import performs the actual install below)
            using var zip = System.IO.Compression.ZipFile.OpenRead(packagePath);
            var mEntry = zip.GetEntry("manifest.json")
                ?? throw new InvalidDataException("Invalid package: manifest.json missing.");
            using var reader = new System.IO.StreamReader(mEntry.Open());
            manifest = System.Text.Json.JsonSerializer.Deserialize(
                           reader.ReadToEnd(),
                           Models.SoundPackageContext.Default.SoundManifest)
                       ?? throw new InvalidDataException("Corrupt manifest.json.");
        }
        catch (Exception ex)
        {
            ShowError($"Cannot read package:\n{ex.Message}");
            return;
        }

        // Show preview dialog
        var preview =
            $"Key:       /{manifest.Key}\n" +
            $"Text:      {manifest.Text}\n" +
            $"Category:  {manifest.Category}\n" +
            $"File:      {manifest.FileName}\n" +
            (manifest.Msg   is not null ? $"Emote msg: {manifest.Msg}\n"   : "") +
            (manifest.Emote is not null ? $"Emote:     {manifest.Emote}\n" : "");

        var result = MessageBox.Show(
            $"Import this sound?\n\n{preview}",
            "Confirm Import", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (result != DialogResult.Yes) return;

        // Check if the key already exists
        bool overwrite = false;
        if (_soundService.KeyExists(manifest.Key))
        {
            var r = MessageBox.Show(
                $"Key  /{manifest.Key}  already exists.\nImport anyway?",
                "Duplicate Key", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r == DialogResult.No) return;
            overwrite = true;
        }

        try
        {
            _packageService.Import(packagePath, overwrite);
            Log($"✓  Imported  /{manifest.Key}  [{manifest.Category}]", LogKind.Success);
            RefreshSoundList();

            MessageBox.Show(
                $"Sound  /{manifest.Key}  imported successfully!\nReload WoW with /reload to apply.",
                "Import Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError($"Import failed:\n{ex.Message}");
        }
    }

    // ═════════════════════════════════════════════════════════════════════════
    // TAB 3 — MANAGE
    // ═════════════════════════════════════════════════════════════════════════

    private void RefreshManageTab()
    {
        // Refresh sound list
        lvManage.Items.Clear();
        btnDeleteSound.Enabled = false;

        foreach (var s in _soundService.GetCustomSounds())
        {
            var item = new ListViewItem(s.Key) { Tag = s };
            item.SubItems.Add(s.Text);
            item.SubItems.Add(s.Category);
            item.SubItems.Add(s.FileName);
            lvManage.Items.Add(item);
        }

        // Refresh category combo — only categories used in custom sounds
        var categories = _soundService.GetCustomSounds()
            .Select(s => s.Category)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList();

        cmbManageCategory.Items.Clear();
        foreach (var cat in categories)
            cmbManageCategory.Items.Add(cat);

        btnDeleteCategory.Enabled = false;
    }

    // ── Sound deletion ────────────────────────────────────────────────────────

    private void lvManage_SelectedIndexChanged(object sender, EventArgs e) =>
        btnDeleteSound.Enabled = lvManage.SelectedItems.Count > 0;

    private void btnRefreshManage_Click(object sender, EventArgs e) => RefreshManageTab();

    // ── Context menu ──────────────────────────────────────────────────────────

    private void ctxManage_Opening(object sender, System.ComponentModel.CancelEventArgs e)
    {
        // Suppress context menu when no row is selected
        if (lvManage.SelectedItems.Count == 0)
            e.Cancel = true;
    }

    private void ctxManageEdit_Click(object sender, EventArgs e)
    {
        if (lvManage.SelectedItems.Count == 0) return;
        OpenEditDialog((SoundEntry)lvManage.SelectedItems[0].Tag!);
    }

    private void ctxManageDelete_Click(object sender, EventArgs e)
    {
        if (lvManage.SelectedItems.Count == 0) return;
        btnDeleteSound_Click(sender, e); // reuse existing delete logic
    }

    private void OpenEditDialog(SoundEntry entry)
    {
        using var dlg = new EditSoundForm(entry, _soundService.GetCategories());
        if (dlg.ShowDialog(this) != DialogResult.OK || dlg.Result is null) return;

        var updated = dlg.Result;

        // If the key changed, make sure the new key is not already taken
        if (!string.Equals(updated.Key, entry.Key, StringComparison.OrdinalIgnoreCase)
            && _soundService.KeyExists(updated.Key))
        {
            ShowError($"The key  /{updated.Key}  already exists. Choose a different key.");
            return;
        }

        try
        {
            _soundService.UpdateSound(entry.Key, updated);

            Log($"✏  Updated  /{entry.Key}" +
                (string.Equals(entry.Key, updated.Key, StringComparison.Ordinal)
                    ? string.Empty
                    : $"  →  /{updated.Key}"),
                LogKind.Success);

            RefreshManageTab();
            RefreshSoundList();
            PopulateCategories(); // keep Add tab combo in sync
        }
        catch (Exception ex)
        {
            ShowError($"Failed to save changes:\n{ex.Message}");
        }
    }

    private void btnDeleteSound_Click(object sender, EventArgs e)
    {
        if (lvManage.SelectedItems.Count == 0) return;

        var entry = (SoundEntry)lvManage.SelectedItems[0].Tag!;

        var audioPath    = Path.Combine(_soundService.AddonDirectory, "Sounds", entry.FileName);
        var audioExists  = File.Exists(audioPath);

        // Ask whether to also delete the audio file
        bool deleteAudio = false;
        if (audioExists)
        {
            var r = MessageBox.Show(
                $"Remove sound  /{entry.Key}  from gag_data.lua?\n\n" +
                $"Also delete the audio file  {entry.FileName}  from Sounds\\ ?",
                "Delete Sound",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (r == DialogResult.Cancel) return;
            deleteAudio = r == DialogResult.Yes;
        }
        else
        {
            var r = MessageBox.Show(
                $"Remove sound  /{entry.Key}  from gag_data.lua?",
                "Delete Sound",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (r == DialogResult.No) return;
        }

        try
        {
            _soundService.RemoveSound(entry.Key, deleteAudio);
            Log($"🗑  Removed  /{entry.Key}" + (deleteAudio ? $"  +  {entry.FileName}" : string.Empty),
                LogKind.Warning);
            RefreshManageTab();
            RefreshSoundList(); // keep Export tab in sync
        }
        catch (Exception ex)
        {
            ShowError($"Failed to delete sound:\n{ex.Message}");
        }
    }

    // ── Category deletion ─────────────────────────────────────────────────────

    // ── Add Category ─────────────────────────────────────────────────────────

    private void btnAddCategory_Click(object sender, EventArgs e)
    {
        var name = txtNewCategory.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            ShowError("Please type a category name first.");
            txtNewCategory.Focus();
            return;
        }

        try
        {
            _soundService.AddCategory(name);
            txtNewCategory.Clear();
            Log($"📁  Category  \"{name}\"  created.", LogKind.Success);
            RefreshManageTab();
            PopulateCategories(); // keep Add tab combo in sync
        }
        catch (Exception ex)
        {
            ShowError($"Failed to add category:\n{ex.Message}");
        }
    }

    private void cmbManageCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        var isDefault = string.Equals(
            cmbManageCategory.SelectedItem as string,
            _soundService.DefaultCategory,
            StringComparison.OrdinalIgnoreCase);

        // Default category is protected — button disabled, hint label shown
        btnDeleteCategory.Enabled  = cmbManageCategory.SelectedIndex >= 0 && !isDefault;
        lblDefaultCategoryHint.Visible = isDefault;
    }

    private void btnDeleteCategory_Click(object sender, EventArgs e)
    {
        if (cmbManageCategory.SelectedItem is not string category) return;

        // Safeguard: default category must never be deleted
        if (string.Equals(category, _soundService.DefaultCategory, StringComparison.OrdinalIgnoreCase))
            return;

        var sounds = _soundService.GetCustomSounds()
            .Where(s => string.Equals(s.Category, category, StringComparison.OrdinalIgnoreCase))
            .ToList();

        string message;
        if (sounds.Count > 0)
        {
            var soundList = string.Join("\n", sounds.Select(s => $"  • /{s.Key}  ({s.FileName})"));
            message =
                $"Delete category  \"{category}\"?\n\n" +
                $"The following {sounds.Count} sound(s) will be moved to " +
                $"\"{_soundService.DefaultCategory}\":\n\n" +
                $"{soundList}";
        }
        else
        {
            message = $"Category  \"{category}\"  has no sounds. Remove it?";
        }

        var r = MessageBox.Show(
            message,
            "Delete Category",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (r != DialogResult.Yes) return;

        try
        {
            if (sounds.Count > 0)
                _soundService.RenameCategory(category, _soundService.DefaultCategory);

            Log($"🗑  Deleted category \"{category}\"  —  {sounds.Count} sound(s) moved to " +
                $"\"{_soundService.DefaultCategory}\"", LogKind.Warning);

            RefreshManageTab();
            RefreshSoundList();
        }
        catch (Exception ex)
        {
            ShowError($"Failed to delete category:\n{ex.Message}");
        }
    }

    // ═════════════════════════════════════════════════════════════════════════
    // SHARED HELPERS
    // ═════════════════════════════════════════════════════════════════════════

    private void ShowError(string message)
    {
        Log($"✗  {message.Replace("\n", " ")}", LogKind.Error);
        MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void Log(string message, LogKind kind)
    {
        var color = kind switch
        {
            LogKind.Success => AppColors.Success,
            LogKind.Warning => AppColors.Warning,
            LogKind.Error   => AppColors.Error,
            _               => AppColors.LogText,
        };
        rtbLog.SelectionStart  = rtbLog.TextLength;
        rtbLog.SelectionLength = 0;
        rtbLog.SelectionColor  = color;
        rtbLog.AppendText(message + "\n");
        rtbLog.ScrollToCaret();
    }

    private static string? NullIfEmpty(string? s) =>
        string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}

internal enum LogKind { Success, Warning, Error, Info }
