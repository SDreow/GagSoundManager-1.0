namespace GagSoundManager.Forms;

internal sealed partial class MainForm
{
    // ── Control fields ────────────────────────────────────────────────────────

    // Shared
    private TabControl  tabControl    = null!;
    private TabPage     tabAdd        = null!;
    private TabPage     tabExport     = null!;
    private RichTextBox rtbLog        = null!;

    // Tab 1 — Add Sound
    private Panel       pnlDrop       = null!;
    private Label       lblDropHint   = null!;
    private Label       lblFilePath   = null!;
    private Label       lblBadge      = null!;
    private TextBox     txtKey        = null!;
    private TextBox     txtText       = null!;
    private TextBox     txtMsg        = null!;
    private TextBox     txtEmote      = null!;
    private ComboBox    cmbCategory   = null!;
    private Button      btnAdd        = null!;

    // Tab 2 — Export / Import
    private ListView    lvSounds        = null!;
    private Button      btnExport       = null!;
    private Button      btnRefresh      = null!;
    private Panel       pnlImportDrop   = null!;
    private Label       lblImportHint   = null!;
    private Button      btnBrowseImport = null!;

    // Tab 3 — Manage
    private TabPage          tabManage               = null!;
    private ListView         lvManage                = null!;
    private Button           btnRefreshManage        = null!;
    private Button           btnDeleteSound          = null!;
    private ComboBox         cmbManageCategory       = null!;
    private Button           btnDeleteCategory       = null!;
    private Label            lblDefaultCategoryHint  = null!;
    private TextBox          txtNewCategory          = null!;
    private Button           btnAddCategory          = null!;
    private ContextMenuStrip ctxManage               = null!;

    // ── InitializeComponent ───────────────────────────────────────────────────

    private void InitializeComponent()
    {
        SuspendLayout();

        // ── Form ──────────────────────────────────────────────────────────────
        Text            = "Gag Sound Manager";
        ClientSize      = new Size(720, 960);
        MinimumSize     = new Size(720, 960);
        MaximumSize     = new Size(720, 960);
        StartPosition   = FormStartPosition.CenterScreen;
        BackColor       = AppColors.Background;
        Font            = new Font("Segoe UI", 9.5f);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox     = false;

        // ── Header ────────────────────────────────────────────────────────────
        var pnlHeader = new Panel
        {
            Location  = new Point(0, 0),
            Size      = new Size(720, 68),
            BackColor = AppColors.Header,
        };
        pnlHeader.Controls.AddRange([
            new Label
            {
                Text      = "GAG  Sound Manager",
                ForeColor = AppColors.Gold,
                Font      = new Font("Segoe UI", 15f, FontStyle.Bold),
                Location  = new Point(20, 8),
                AutoSize  = true,
            },
            new Label
            {
                Text      = "WoW TBC Anniversary  ·  GagCustomSoundpack",
                ForeColor = Color.FromArgb(105, 105, 140),
                Font      = new Font("Segoe UI", 8f),
                Location  = new Point(22, 42),
                AutoSize  = true,
            },
        ]);

        // ── TabControl ────────────────────────────────────────────────────────
        tabControl = new TabControl
        {
            Location  = new Point(16, 78),
            Size      = new Size(688, 700),
            Font      = new Font("Segoe UI", 10f),
        };
        tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;

        tabAdd    = new TabPage("  ➕  Add Sound  ");
        tabExport = new TabPage("  📦  Export / Import  ");
        tabManage = new TabPage("  🗑  Manage  ");
        tabControl.TabPages.AddRange([tabAdd, tabExport, tabManage]);

        BuildTabAdd();
        BuildTabExport();
        BuildTabManage();

        // ── Log section ───────────────────────────────────────────────────────
        var divider = new Panel
        {
            Location  = new Point(0, 790),
            Size      = new Size(720, 1),
            BackColor = AppColors.Border,
        };

        var lblLog = new Label
        {
            Location  = new Point(16, 798),
            AutoSize  = true,
            Text      = "LOG",
            ForeColor = AppColors.TextMuted,
            Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold),
        };

        rtbLog = new RichTextBox
        {
            Location    = new Point(16, 815),
            Size        = new Size(688, 132),
            BackColor   = AppColors.Dark,
            ForeColor   = AppColors.LogText,
            Font        = new Font("Consolas", 8.5f),
            ReadOnly    = true,
            BorderStyle = BorderStyle.None,
            ScrollBars  = RichTextBoxScrollBars.Vertical,
        };

        Controls.AddRange([pnlHeader, tabControl, divider, lblLog, rtbLog]);

        ResumeLayout(false);
        PerformLayout();
    }

    // ── Tab 1: Add Sound ──────────────────────────────────────────────────────

    private void BuildTabAdd()
    {
        tabAdd.BackColor = AppColors.Background;
        tabAdd.Padding   = new Padding(0);

        // Drop zone card
        var cardDrop = MakeCard(14, 8, 646, 102);
        pnlDrop = new Panel
        {
            Location  = new Point(7, 7),
            Size      = new Size(632, 88),
            BackColor = AppColors.DropBg,
            AllowDrop = true,
            Cursor    = Cursors.Hand,
        };
        lblDropHint = new Label
        {
            Text      = "Drag & drop an MP3 / OGG here  or  click to browse",
            ForeColor = AppColors.TextMuted,
            Font      = new Font("Segoe UI", 10.5f),
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor    = Cursors.Hand,
        };
        pnlDrop.Controls.Add(lblDropHint);
        cardDrop.Controls.Add(pnlDrop);

        pnlDrop.Paint     += pnlDrop_Paint;
        pnlDrop.DragEnter += pnlDrop_DragEnter;
        pnlDrop.DragLeave += pnlDrop_DragLeave;
        pnlDrop.DragDrop  += pnlDrop_DragDrop;
        pnlDrop.Click     += pnlDrop_Click;
        lblDropHint.Click += lblDropHint_Click;

        // File path + format badge
        lblFilePath = new Label
        {
            Location     = new Point(14, 118),
            Size         = new Size(590, 18),
            ForeColor    = AppColors.TextMuted,
            Font         = new Font("Segoe UI", 7.5f),
            AutoEllipsis = true,
        };
        lblBadge = new Label
        {
            Location  = new Point(608, 115),
            Size      = new Size(52, 22),
            TextAlign = ContentAlignment.MiddleCenter,
            Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
            ForeColor = Color.White,
            Visible   = false,
        };

        // Fields card  (5 fields × 54px + top 14 + bottom 12 = 296)
        var cardFields = MakeCard(14, 144, 646, 296);
        int fy = 14;
        txtKey      = AddTextField(cardFields, ref fy, "Slash key  *");
        txtText     = AddTextField(cardFields, ref fy, "Display text  *");
        txtMsg      = AddTextField(cardFields, ref fy, "Emote message  (optional)");
        txtEmote    = AddTextField(cardFields, ref fy, "WoW emote  (optional)");
        cmbCategory = AddComboField(cardFields, ref fy, "Category");

        // Add button — y = 144 + 296 + 8 = 448
        btnAdd = new Button
        {
            Location  = new Point(14, 450),
            Size      = new Size(646, 46),
            Text      = "+    Add Sound to Addon",
            Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            BackColor = AppColors.Gold,
            ForeColor = AppColors.Header,
            Cursor    = Cursors.Hand,
        };
        btnAdd.FlatAppearance.BorderSize         = 0;
        btnAdd.FlatAppearance.MouseOverBackColor = AppColors.GoldHover;
        btnAdd.Click += btnAdd_Click;

        tabAdd.Controls.AddRange([cardDrop, lblFilePath, lblBadge, cardFields, btnAdd]);
    }

    // ── Tab 2: Export / Import ────────────────────────────────────────────────

    private void BuildTabExport()
    {
        tabExport.BackColor = AppColors.Background;

        // ── Export section ────────────────────────────────────────────────────
        var lblExportTitle = new Label
        {
            Location  = new Point(8, 10),
            AutoSize  = true,
            Text      = "EXPORT  —  select a custom sound to share",
            ForeColor = AppColors.TextSecond,
            Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
        };

        btnRefresh = new Button
        {
            Location  = new Point(538, 7),
            Size      = new Size(122, 24),
            Text      = "⟳  Refresh list",
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(235, 235, 245),
            ForeColor = AppColors.TextSecond,
            Font      = new Font("Segoe UI", 8.5f),
            Cursor    = Cursors.Hand,
        };
        btnRefresh.FlatAppearance.BorderColor = AppColors.Border;
        btnRefresh.Click += btnRefresh_Click;

        lvSounds = new ListView
        {
            Location      = new Point(14, 36),
            Size          = new Size(646, 240),
            View          = View.Details,
            FullRowSelect = true,
            GridLines     = true,
            MultiSelect   = false,
            Font          = new Font("Segoe UI", 9f),
            BackColor     = AppColors.CardBg,
            BorderStyle   = BorderStyle.FixedSingle,
        };
        lvSounds.Columns.AddRange([
            new ColumnHeader { Text = "Slash key",    Width = 130 },
            new ColumnHeader { Text = "Display text", Width = 250 },
            new ColumnHeader { Text = "Category",     Width = 120 },
            new ColumnHeader { Text = "File",         Width = 160 },
        ]);
        lvSounds.SelectedIndexChanged += lvSounds_SelectedIndexChanged;

        btnExport = new Button
        {
            Location  = new Point(14, 284),
            Size      = new Size(646, 40),
            Text      = "💾  Export Selected as .gagsound",
            Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(50, 140, 220),
            ForeColor = Color.White,
            Cursor    = Cursors.Hand,
            Enabled   = false,
        };
        btnExport.FlatAppearance.BorderSize         = 0;
        btnExport.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 120, 200);
        btnExport.Click += btnExport_Click;

        // ── Divider ───────────────────────────────────────────────────────────
        var divider = new Panel
        {
            Location  = new Point(0, 336),
            Size      = new Size(690, 1),
            BackColor = AppColors.Border,
        };

        // ── Import section ────────────────────────────────────────────────────
        var lblImportTitle = new Label
        {
            Location  = new Point(8, 346),
            AutoSize  = true,
            Text      = "IMPORT  —  install a .gagsound package",
            ForeColor = AppColors.TextSecond,
            Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
        };

        pnlImportDrop = new Panel
        {
            Location  = new Point(14, 372),
            Size      = new Size(646, 80),
            BackColor = AppColors.DropBg,
            AllowDrop = true,
            Cursor    = Cursors.Hand,
        };
        lblImportHint = new Label
        {
            Text      = "Drop a .gagsound file here  or  click to browse",
            ForeColor = AppColors.TextMuted,
            Font      = new Font("Segoe UI", 10f),
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor    = Cursors.Hand,
        };
        pnlImportDrop.Controls.Add(lblImportHint);
        pnlImportDrop.Paint     += pnlImportDrop_Paint;
        pnlImportDrop.DragEnter += pnlImportDrop_DragEnter;
        pnlImportDrop.DragLeave += pnlImportDrop_DragLeave;
        pnlImportDrop.DragDrop  += pnlImportDrop_DragDrop;
        pnlImportDrop.Click     += pnlImportDrop_Click;
        lblImportHint.Click     += lblImportHint_Click;

        btnBrowseImport = new Button
        {
            Location  = new Point(14, 460),
            Size      = new Size(646, 40),
            Text      = "📂  Browse & Import .gagsound",
            Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(0, 160, 100),
            ForeColor = Color.White,
            Cursor    = Cursors.Hand,
        };
        btnBrowseImport.FlatAppearance.BorderSize         = 0;
        btnBrowseImport.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 140, 85);
        btnBrowseImport.Click += btnBrowseImport_Click;

        tabExport.Controls.AddRange([
            lblExportTitle, btnRefresh,
            lvSounds, btnExport,
            divider,
            lblImportTitle, pnlImportDrop, btnBrowseImport,
        ]);
    }

    // ── Tab 3: Manage ─────────────────────────────────────────────────────────

    private void BuildTabManage()
    {
        tabManage.BackColor = AppColors.Background;

        // ── Context menu for right-click on sounds ────────────────────────────
        ctxManage = new ContextMenuStrip();
        var ctxEdit   = new ToolStripMenuItem("✏   Edit sound...");
        var ctxDelete = new ToolStripMenuItem("🗑   Delete sound");
        ctxEdit.Font   = new Font("Segoe UI", 9.5f);
        ctxDelete.Font = new Font("Segoe UI", 9.5f);
        ctxEdit.Click   += ctxManageEdit_Click;
        ctxDelete.Click += ctxManageDelete_Click;
        ctxManage.Items.AddRange([ctxEdit, ctxDelete]);
        ctxManage.Opening += ctxManage_Opening;

        // ── Sounds section ────────────────────────────────────────────────────
        var lblSoundsTitle = new Label
        {
            Location  = new Point(8, 10),
            AutoSize  = true,
            Text      = "SOUNDS  —  right-click a sound to edit or delete",
            ForeColor = AppColors.TextSecond,
            Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
        };

        btnRefreshManage = new Button
        {
            Location  = new Point(538, 7),
            Size      = new Size(122, 24),
            Text      = "⟳  Refresh list",
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(235, 235, 245),
            ForeColor = AppColors.TextSecond,
            Font      = new Font("Segoe UI", 8.5f),
            Cursor    = Cursors.Hand,
        };
        btnRefreshManage.FlatAppearance.BorderColor = AppColors.Border;
        btnRefreshManage.Click += btnRefreshManage_Click;

        lvManage = new ListView
        {
            Location         = new Point(14, 36),
            Size             = new Size(646, 260),
            View             = View.Details,
            FullRowSelect    = true,
            GridLines        = true,
            MultiSelect      = false,
            Font             = new Font("Segoe UI", 9f),
            BackColor        = AppColors.CardBg,
            BorderStyle      = BorderStyle.FixedSingle,
            ContextMenuStrip = ctxManage,
        };
        lvManage.Columns.AddRange([
            new ColumnHeader { Text = "Slash key",    Width = 130 },
            new ColumnHeader { Text = "Display text", Width = 250 },
            new ColumnHeader { Text = "Category",     Width = 120 },
            new ColumnHeader { Text = "File",         Width = 160 },
        ]);
        lvManage.SelectedIndexChanged += lvManage_SelectedIndexChanged;

        btnDeleteSound = new Button
        {
            Location  = new Point(14, 304),
            Size      = new Size(646, 38),
            Text      = "🗑   Delete Selected Sound",
            Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(200, 50, 50),
            ForeColor = Color.White,
            Cursor    = Cursors.Hand,
            Enabled   = false,
        };
        btnDeleteSound.FlatAppearance.BorderSize         = 0;
        btnDeleteSound.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 35, 35);
        btnDeleteSound.Click += btnDeleteSound_Click;

        // ── Divider ───────────────────────────────────────────────────────────
        var divider1 = new Panel
        {
            Location  = new Point(0, 354),
            Size      = new Size(690, 1),
            BackColor = AppColors.Border,
        };

        // ── Categories section ────────────────────────────────────────────────
        var lblCatTitle = new Label
        {
            Location  = new Point(14, 364),
            AutoSize  = true,
            Text      = "CATEGORIES",
            ForeColor = AppColors.TextSecond,
            Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
        };

        var lblCatPick = new Label
        {
            Location  = new Point(14, 388),
            AutoSize  = true,
            Text      = "Select category to delete:",
            ForeColor = AppColors.TextMuted,
            Font      = new Font("Segoe UI", 8.5f),
        };

        cmbManageCategory = new ComboBox
        {
            Location      = new Point(14, 406),
            Size          = new Size(646, 26),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle     = FlatStyle.System,
            Font          = new Font("Segoe UI", 10f),
        };
        cmbManageCategory.SelectedIndexChanged += cmbManageCategory_SelectedIndexChanged;

        btnDeleteCategory = new Button
        {
            Location  = new Point(14, 442),
            Size      = new Size(646, 38),
            Text      = "🗑   Delete Category  (move sounds to 'Custom')",
            Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(200, 110, 20),
            ForeColor = Color.White,
            Cursor    = Cursors.Hand,
            Enabled   = false,
        };
        btnDeleteCategory.FlatAppearance.BorderSize         = 0;
        btnDeleteCategory.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 90, 10);
        btnDeleteCategory.Click += btnDeleteCategory_Click;

        lblDefaultCategoryHint = new Label
        {
            Location  = new Point(14, 488),
            Size      = new Size(646, 18),
            Text      = "ℹ  'Custom' is the default protected category and cannot be deleted.",
            ForeColor = Color.FromArgb(140, 120, 60),
            Font      = new Font("Segoe UI", 8.5f, FontStyle.Italic),
            Visible   = false,
        };

        // ── Divider 2 ─────────────────────────────────────────────────────────
        var divider2 = new Panel
        {
            Location  = new Point(0, 512),
            Size      = new Size(690, 1),
            BackColor = AppColors.Border,
        };

        // ── Add new category row ──────────────────────────────────────────────
        var lblNewCat = new Label
        {
            Location  = new Point(14, 522),
            AutoSize  = true,
            Text      = "Create new category:",
            ForeColor = AppColors.TextMuted,
            Font      = new Font("Segoe UI", 8.5f),
        };

        txtNewCategory = new TextBox
        {
            Location    = new Point(14, 540),
            Size        = new Size(474, 28),
            Font        = new Font("Segoe UI", 10f),
            BackColor   = Color.White,
            ForeColor   = AppColors.TextPrimary,
            BorderStyle = BorderStyle.FixedSingle,
        };
        // cue banner registered in ApplyCueBanners() via SetCue()

        btnAddCategory = new Button
        {
            Location  = new Point(496, 539),
            Size      = new Size(164, 30),
            Text      = "➕  Add Category",
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            BackColor = AppColors.Gold,
            ForeColor = Color.Black,
            Cursor    = Cursors.Hand,
        };
        btnAddCategory.FlatAppearance.BorderSize         = 0;
        btnAddCategory.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 175, 60);
        btnAddCategory.Click += btnAddCategory_Click;

        tabManage.Controls.AddRange([
            lblSoundsTitle, btnRefreshManage,
            lvManage, btnDeleteSound,
            divider1,
            lblCatTitle, lblCatPick, cmbManageCategory,
            btnDeleteCategory, lblDefaultCategoryHint,
            divider2,
            lblNewCat, txtNewCategory, btnAddCategory,
        ]);
    }

    // ── Layout helpers ────────────────────────────────────────────────────────

    /// <summary>Creates a white card panel with a 1px border.</summary>
    private static Panel MakeCard(int x, int y, int w, int h)
    {
        var card = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = AppColors.CardBg };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(AppColors.Border, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };
        return card;
    }

    /// <summary>Adds a label + TextBox pair inside a card and advances the y cursor.</summary>
    private static TextBox AddTextField(Panel parent, ref int y, string labelText)
    {
        const int padX = 12;
        parent.Controls.Add(new Label
        {
            Location  = new Point(padX, y),
            AutoSize  = true,
            Text      = labelText,
            ForeColor = AppColors.TextSecond,
            Font      = new Font("Segoe UI", 8.5f),
        });
        y += 19;

        var tb = new TextBox
        {
            Location    = new Point(padX, y),
            Size        = new Size(parent.Width - padX * 2, 24),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor   = Color.FromArgb(250, 250, 254),
            Font        = new Font("Segoe UI", 10f),
        };
        parent.Controls.Add(tb);
        y += 35;
        return tb;
    }

    /// <summary>Adds a label + ComboBox pair inside a card and advances the y cursor.</summary>
    private static ComboBox AddComboField(Panel parent, ref int y, string labelText)
    {
        const int padX = 12;
        parent.Controls.Add(new Label
        {
            Location  = new Point(padX, y),
            AutoSize  = true,
            Text      = labelText,
            ForeColor = AppColors.TextSecond,
            Font      = new Font("Segoe UI", 8.5f),
        });
        y += 19;

        var cb = new ComboBox
        {
            Location           = new Point(padX, y),
            Size               = new Size(parent.Width - padX * 2, 24),
            DropDownStyle      = ComboBoxStyle.DropDown,
            FlatStyle          = FlatStyle.System,
            Font               = new Font("Segoe UI", 10f),
            AutoCompleteMode   = AutoCompleteMode.SuggestAppend,
            AutoCompleteSource = AutoCompleteSource.ListItems,
        };
        parent.Controls.Add(cb);
        y += 35;
        return cb;
    }
}
