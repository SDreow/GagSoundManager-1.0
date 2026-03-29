namespace GagSoundManager.Forms;

using GagSoundManager.Helpers;
using GagSoundManager.Models;

/// <summary>
/// Modal dialog for editing all properties of an existing sound entry.
/// Inspect <see cref="Result"/> after DialogResult.OK.
/// </summary>
internal sealed class EditSoundForm : Form
{
    private readonly string _originalKey;
    private readonly string _originalFileName;

    // Controls
    private TextBox  txtKey      = null!;
    private TextBox  txtText     = null!;
    private ComboBox cmbCategory = null!;
    private TextBox  txtEmote    = null!;
    private TextBox  txtMsg      = null!;

    // ── Public API ────────────────────────────────────────────────────────────

    /// <summary>The edited entry. Populated only when DialogResult == OK.</summary>
    public SoundEntry? Result { get; private set; }

    // ── Constructor ───────────────────────────────────────────────────────────

    public EditSoundForm(SoundEntry entry, IReadOnlyList<string> categories)
    {
        _originalKey      = entry.Key;
        _originalFileName = entry.FileName;
        BuildUI(entry, categories);
    }

    // ── UI construction ───────────────────────────────────────────────────────

    private void BuildUI(SoundEntry entry, IReadOnlyList<string> categories)
    {
        // ── Form ──────────────────────────────────────────────────────────────
        Text            = $"Edit Sound — /{entry.Key}";
        ClientSize      = new Size(620, 540);
        MinimumSize     = new Size(620, 540);
        MaximumSize     = new Size(620, 540);
        StartPosition   = FormStartPosition.CenterParent;
        BackColor       = AppColors.Background;
        Font            = new Font("Segoe UI", 9.5f);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox     = false;
        MinimizeBox     = false;
        ShowInTaskbar   = false;

        // Runtime centering: compute left margin so content is always symmetric.
        const int cw   = 580;                          // content width
        int       left = (ClientSize.Width - cw) / 2; // guaranteed equal margins

        // ── Header ────────────────────────────────────────────────────────────
        var pnlHeader = new Panel
        {
            Location  = new Point(0, 0),
            Size      = new Size(ClientSize.Width, 52),
            BackColor = AppColors.Header,
        };
        pnlHeader.Controls.Add(new Label
        {
            Text      = $"Edit Sound  —  /{entry.Key}",
            ForeColor = AppColors.Gold,
            Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
            Location  = new Point(left, 12),
            AutoSize  = true,
        });

        // ── Content area ──────────────────────────────────────────────────────
        int y = 64;

        // Key
        AddLabel("Slash key  (e.g. myjoke → /myjoke)", ref y, left);
        txtKey = AddTextBox(entry.Key, ref y, left, cw);

        var lblKeyNote = new Label
        {
            Location  = new Point(left, y),
            Size      = new Size(cw, 16),
            Text      = "ℹ  Changing the key changes the slash command permanently.",
            ForeColor = Color.FromArgb(140, 120, 60),
            Font      = new Font("Segoe UI", 8f, FontStyle.Italic),
        };
        y += 22;

        // Text
        AddLabel("Display text  (shown in dropdown and /say)", ref y, left);
        txtText = AddTextBox(entry.Text, ref y, left, cw);

        // Category
        AddLabel("Category", ref y, left);
        cmbCategory = new ComboBox
        {
            Location      = new Point(left, y),
            Size          = new Size(cw, 26),
            Font          = new Font("Segoe UI", 10f),
            DropDownStyle = ComboBoxStyle.DropDown,
        };
        foreach (var cat in categories)
            cmbCategory.Items.Add(cat);

        var idx = cmbCategory.Items.IndexOf(entry.Category);
        if (idx >= 0)
            cmbCategory.SelectedIndex = idx;
        else
        {
            cmbCategory.Items.Add(entry.Category);
            cmbCategory.SelectedIndex = cmbCategory.Items.Count - 1;
        }
        y += 32;

        // Emote (optional)
        AddLabel("Emote  (optional — e.g. dance, roar)", ref y, left);
        txtEmote = AddTextBox(entry.Emote ?? string.Empty, ref y, left, cw);

        // Msg (optional)
        AddLabel("Emote text  (optional — appended to /emote)", ref y, left);
        txtMsg = AddTextBox(entry.Msg ?? string.Empty, ref y, left, cw);

        // Audio file — read-only info
        AddLabel("Audio file  (read-only)", ref y, left);
        var lblFileName = new Label
        {
            Location    = new Point(left, y),
            Size        = new Size(cw, 26),
            Text        = entry.FileName,
            ForeColor   = AppColors.TextMuted,
            Font        = new Font("Segoe UI", 9.5f),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor   = Color.FromArgb(245, 245, 248),
            TextAlign   = ContentAlignment.MiddleLeft,
            Padding     = new Padding(4, 0, 0, 0),
        };
        y += 30;

        // ── Bottom divider + buttons ──────────────────────────────────────────
        var divider = new Panel
        {
            Location  = new Point(0, y + 4),
            Size      = new Size(ClientSize.Width, 1),
            BackColor = AppColors.Border,
        };
        y += 14;

        // Two equal-width buttons filling the content width with a 20px gap
        int btnW = (cw - 20) / 2;
        var btnSave = new Button
        {
            Location  = new Point(left, y + 6),
            Size      = new Size(btnW, 40),
            Text      = "💾  Save Changes",
            Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            BackColor = AppColors.Gold,
            ForeColor = Color.Black,
            Cursor    = Cursors.Hand,
        };
        btnSave.FlatAppearance.BorderSize         = 0;
        btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 175, 60);
        btnSave.Click += btnSave_Click;

        var btnCancel = new Button
        {
            Location  = new Point(left + btnW + 20, y + 6),
            Size      = new Size(btnW, 40),
            Text      = "Cancel",
            Font      = new Font("Segoe UI", 10f),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(235, 235, 245),
            ForeColor = AppColors.TextSecond,
            Cursor    = Cursors.Hand,
        };
        btnCancel.FlatAppearance.BorderColor = AppColors.Border;
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.AddRange([
            pnlHeader,
            lblKeyNote,
            txtKey, txtText, cmbCategory, txtEmote, txtMsg, lblFileName,
            divider, btnSave, btnCancel,
        ]);
    }

    // ── Event handlers ────────────────────────────────────────────────────────

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var key      = TextHelper.SanitizeKey(txtKey.Text.Trim());
        var text     = txtText.Text.Trim();
        var category = (cmbCategory.Text.Trim() is { Length: > 0 } cat) ? cat : "Custom";
        var emote    = txtEmote.Text.Trim();
        var msg      = txtMsg.Text.Trim();

        if (string.IsNullOrWhiteSpace(key))
        {
            MessageBox.Show("Key cannot be empty.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtKey.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            MessageBox.Show("Display text cannot be empty.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtText.Focus();
            return;
        }

        Result = new SoundEntry
        {
            Key      = key,
            Text     = text,
            FileName = _originalFileName, // audio file stays on disk unchanged
            Emote    = string.IsNullOrEmpty(emote) ? null : emote,
            Msg      = string.IsNullOrEmpty(msg)   ? null : msg,
            Category = category,
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    // ── UI helpers ────────────────────────────────────────────────────────────

    private void AddLabel(string text, ref int y, int left)
    {
        Controls.Add(new Label
        {
            Location  = new Point(left, y),
            AutoSize  = true,
            Text      = text,
            ForeColor = AppColors.TextMuted,
            Font      = new Font("Segoe UI", 8f),
        });
        y += 18;
    }

    private TextBox AddTextBox(string value, ref int y, int left, int width)
    {
        var tb = new TextBox
        {
            Location    = new Point(left, y),
            Size        = new Size(width, 26),
            Text        = value,
            Font        = new Font("Segoe UI", 10f),
            BackColor   = Color.White,
            ForeColor   = AppColors.TextPrimary,
            BorderStyle = BorderStyle.FixedSingle,
        };
        y += 34;
        return tb;
    }
}
