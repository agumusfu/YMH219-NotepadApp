namespace NotepadApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.menuStrip = new MenuStrip();
        this.mnuFile = new ToolStripMenuItem("Dosya");
        this.mnuNew = new ToolStripMenuItem("Yeni Not", null, btnNewNote_Click) { ShortcutKeys = Keys.Control | Keys.N };
        this.mnuSave = new ToolStripMenuItem("Kaydet", null, btnSaveNote_Click) { ShortcutKeys = Keys.Control | Keys.S };
        this.mnuExport = new ToolStripMenuItem(".txt Dışa Aktar", null, btnExportTxt_Click);
        this.mnuExit = new ToolStripMenuItem("Çıkış", null, (s, e) => Close());
        this.mnuEdit = new ToolStripMenuItem("Biçim");
        this.mnuBold = new ToolStripMenuItem("Kalın", null, btnBold_Click) { ShortcutKeys = Keys.Control | Keys.B };
        this.mnuItalic = new ToolStripMenuItem("İtalik", null, btnItalic_Click) { ShortcutKeys = Keys.Control | Keys.I };
        this.mnuUnderline = new ToolStripMenuItem("Altı Çizili", null, btnUnderline_Click) { ShortcutKeys = Keys.Control | Keys.U };
        this.mnuDelete = new ToolStripMenuItem("Seçili Notu Sil", null, btnDeleteNote_Click);

        this.splitMain = new SplitContainer();
        this.pnlLeft = new Panel();
        this.pnlSearch = new Panel();
        this.lblSearch = new Label();
        this.txtSearch = new TextBox();
        this.lblFilterCat = new Label();
        this.cmbFilterCategory = new ComboBox();
        this.lstNotes = new ListBox();
        this.pnlLeftButtons = new Panel();
        this.btnNewNote = new Button();
        this.btnDeleteNote = new Button();

        this.pnlRight = new Panel();
        this.pnlNoteHeader = new Panel();
        this.lblTitle = new Label();
        this.txtTitle = new TextBox();
        this.lblCategory = new Label();
        this.cmbCategory = new ComboBox();
        this.btnSaveNote = new Button();
        this.btnExportTxt = new Button();

        this.pnlFormat = new Panel();
        this.btnBold = new Button();
        this.btnItalic = new Button();
        this.btnUnderline = new Button();
        this.lblFontSize = new Label();
        this.cmbFontSize = new ComboBox();
        this.lblDates = new Label();

        this.rtbContent = new RichTextBox();

        this.statusStrip = new StatusStrip();
        this.tsslCount = new ToolStripStatusLabel();
        this.tsslStatus = new ToolStripStatusLabel();

        // menuStrip
        menuStrip.BackColor = Color.FromArgb(30, 32, 44);
        menuStrip.ForeColor = Color.White;
        mnuFile.ForeColor = Color.White;
        mnuEdit.ForeColor = Color.White;
        mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuNew, mnuSave, mnuExport, new ToolStripSeparator(), mnuExit });
        mnuEdit.DropDownItems.AddRange(new ToolStripItem[] { mnuBold, mnuItalic, mnuUnderline, new ToolStripSeparator(), mnuDelete });
        menuStrip.Items.AddRange(new ToolStripItem[] { mnuFile, mnuEdit });

        // splitMain
        splitMain.Dock = DockStyle.Fill;
        splitMain.Orientation = Orientation.Vertical;
        splitMain.Size = new Size(1120, 600);
        splitMain.Panel1MinSize = 280;
        splitMain.Panel2MinSize = 550;
        splitMain.SplitterDistance = 330;
        splitMain.Padding = new Padding(8);

        // pnlLeft
        pnlLeft.Dock = DockStyle.Fill;
        pnlLeft.BackColor = Color.FromArgb(28, 30, 42);

        pnlSearch.Dock = DockStyle.Top;
        pnlSearch.Height = 92;
        pnlSearch.Padding = new Padding(8);

        lblSearch.Text = "Ara:";
        lblSearch.ForeColor = Color.LightGray;
        lblSearch.Location = new Point(8, 12);
        lblSearch.AutoSize = true;
        pnlSearch.Controls.Add(lblSearch);

        txtSearch.Location = new Point(52, 8);
        txtSearch.Width = 250;
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.BackColor = Color.FromArgb(48, 52, 68);
        txtSearch.ForeColor = Color.White;
        txtSearch.TextChanged += (s, e) => RefreshNoteList();
        pnlSearch.Controls.Add(txtSearch);

        lblFilterCat.Text = "Kategori:";
        lblFilterCat.ForeColor = Color.LightGray;
        lblFilterCat.Location = new Point(8, 50);
        lblFilterCat.AutoSize = true;
        pnlSearch.Controls.Add(lblFilterCat);

        cmbFilterCategory.Location = new Point(82, 46);
        cmbFilterCategory.Width = 220;
        cmbFilterCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterCategory.FlatStyle = FlatStyle.Flat;
        cmbFilterCategory.BackColor = Color.FromArgb(48, 52, 68);
        cmbFilterCategory.ForeColor = Color.White;
        cmbFilterCategory.Items.AddRange(new object[] { "Tümü", "Genel", "Ders", "Ödev", "Kişisel", "İş" });
        cmbFilterCategory.SelectedIndex = 0;
        cmbFilterCategory.SelectedIndexChanged += (s, e) => RefreshNoteList();
        pnlSearch.Controls.Add(cmbFilterCategory);

        lstNotes.Dock = DockStyle.Fill;
        lstNotes.BackColor = Color.FromArgb(22, 24, 34);
        lstNotes.ForeColor = Color.White;
        lstNotes.BorderStyle = BorderStyle.None;
        lstNotes.Font = new Font("Segoe UI", 10f);
        lstNotes.ItemHeight = 26;
        lstNotes.SelectedIndexChanged += lstNotes_SelectedIndexChanged;

        pnlLeftButtons.Dock = DockStyle.Bottom;
        pnlLeftButtons.Height = 52;
        pnlLeftButtons.Padding = new Padding(8);

        btnNewNote.Text = "Yeni Not";
        btnNewNote.Location = new Point(8, 8);
        btnNewNote.Size = new Size(140, 36);
        btnNewNote.BackColor = Color.FromArgb(0, 150, 100);
        btnNewNote.ForeColor = Color.White;
        btnNewNote.FlatStyle = FlatStyle.Flat;
        btnNewNote.Click += btnNewNote_Click;
        pnlLeftButtons.Controls.Add(btnNewNote);

        btnDeleteNote.Text = "Notu Sil";
        btnDeleteNote.Location = new Point(156, 8);
        btnDeleteNote.Size = new Size(140, 36);
        btnDeleteNote.BackColor = Color.FromArgb(180, 50, 50);
        btnDeleteNote.ForeColor = Color.White;
        btnDeleteNote.FlatStyle = FlatStyle.Flat;
        btnDeleteNote.Click += btnDeleteNote_Click;
        pnlLeftButtons.Controls.Add(btnDeleteNote);

        pnlLeft.Controls.Add(lstNotes);
        pnlLeft.Controls.Add(pnlSearch);
        pnlLeft.Controls.Add(pnlLeftButtons);
        splitMain.Panel1.Controls.Add(pnlLeft);

        // pnlRight
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.BackColor = Color.FromArgb(28, 30, 42);

        pnlNoteHeader.Dock = DockStyle.Top;
        pnlNoteHeader.Height = 58;
        pnlNoteHeader.BackColor = Color.FromArgb(34, 37, 50);
        pnlNoteHeader.Padding = new Padding(8);

        lblTitle.Text = "Başlık:";
        lblTitle.ForeColor = Color.LightGray;
        lblTitle.Location = new Point(10, 18);
        lblTitle.AutoSize = true;
        pnlNoteHeader.Controls.Add(lblTitle);

        txtTitle.Location = new Point(66, 14);
        txtTitle.Width = 240;
        txtTitle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        txtTitle.BackColor = Color.FromArgb(48, 52, 68);
        txtTitle.ForeColor = Color.White;
        pnlNoteHeader.Controls.Add(txtTitle);

        lblCategory.Text = "Kategori:";
        lblCategory.ForeColor = Color.LightGray;
        lblCategory.Location = new Point(318, 18);
        lblCategory.AutoSize = true;
        pnlNoteHeader.Controls.Add(lblCategory);

        cmbCategory.Location = new Point(392, 14);
        cmbCategory.Width = 115;
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.FlatStyle = FlatStyle.Flat;
        cmbCategory.BackColor = Color.FromArgb(48, 52, 68);
        cmbCategory.ForeColor = Color.White;
        cmbCategory.Items.AddRange(new object[] { "Genel", "Ders", "Ödev", "Kişisel", "İş" });
        cmbCategory.SelectedIndex = 0;
        pnlNoteHeader.Controls.Add(cmbCategory);

        btnSaveNote.Text = "Kaydet";
        btnSaveNote.Location = new Point(518, 10);
        btnSaveNote.Size = new Size(105, 36);
        btnSaveNote.BackColor = Color.FromArgb(50, 110, 200);
        btnSaveNote.ForeColor = Color.White;
        btnSaveNote.FlatStyle = FlatStyle.Flat;
        btnSaveNote.Click += btnSaveNote_Click;
        pnlNoteHeader.Controls.Add(btnSaveNote);

        btnExportTxt.Text = ".txt Dışa Aktar";
        btnExportTxt.Location = new Point(631, 10);
        btnExportTxt.Size = new Size(140, 36);
        btnExportTxt.BackColor = Color.FromArgb(0, 140, 130);
        btnExportTxt.ForeColor = Color.White;
        btnExportTxt.FlatStyle = FlatStyle.Flat;
        btnExportTxt.Click += btnExportTxt_Click;
        pnlNoteHeader.Controls.Add(btnExportTxt);

        // pnlFormat
        pnlFormat.Dock = DockStyle.Top;
        pnlFormat.Height = 44;
        pnlFormat.BackColor = Color.FromArgb(30, 32, 44);
        pnlFormat.Padding = new Padding(8, 4, 8, 4);

        btnBold.Text = "B";
        btnBold.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnBold.Location = new Point(10, 6);
        btnBold.Size = new Size(36, 30);
        btnBold.BackColor = Color.FromArgb(52, 56, 72);
        btnBold.ForeColor = Color.White;
        btnBold.FlatStyle = FlatStyle.Flat;
        btnBold.Click += btnBold_Click;
        pnlFormat.Controls.Add(btnBold);

        btnItalic.Text = "I";
        btnItalic.Font = new Font("Segoe UI", 9.5f, FontStyle.Italic);
        btnItalic.Location = new Point(52, 6);
        btnItalic.Size = new Size(36, 30);
        btnItalic.BackColor = Color.FromArgb(52, 56, 72);
        btnItalic.ForeColor = Color.White;
        btnItalic.FlatStyle = FlatStyle.Flat;
        btnItalic.Click += btnItalic_Click;
        pnlFormat.Controls.Add(btnItalic);

        btnUnderline.Text = "U";
        btnUnderline.Font = new Font("Segoe UI", 9.5f, FontStyle.Underline);
        btnUnderline.Location = new Point(94, 6);
        btnUnderline.Size = new Size(36, 30);
        btnUnderline.BackColor = Color.FromArgb(52, 56, 72);
        btnUnderline.ForeColor = Color.White;
        btnUnderline.FlatStyle = FlatStyle.Flat;
        btnUnderline.Click += btnUnderline_Click;
        pnlFormat.Controls.Add(btnUnderline);

        lblFontSize.Text = "Boyut:";
        lblFontSize.ForeColor = Color.LightGray;
        lblFontSize.Location = new Point(146, 12);
        lblFontSize.AutoSize = true;
        pnlFormat.Controls.Add(lblFontSize);

        cmbFontSize.Location = new Point(200, 8);
        cmbFontSize.Width = 65;
        cmbFontSize.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFontSize.FlatStyle = FlatStyle.Flat;
        cmbFontSize.BackColor = Color.FromArgb(48, 52, 68);
        cmbFontSize.ForeColor = Color.White;
        cmbFontSize.Items.AddRange(new object[] { "9", "10", "11", "12", "14", "16", "18" });
        cmbFontSize.SelectedItem = "11";
        cmbFontSize.SelectedIndexChanged += cmbFontSize_SelectedIndexChanged;
        pnlFormat.Controls.Add(cmbFontSize);

        lblDates.Text = "Oluşturma: -  |  Düzenleme: -";
        lblDates.ForeColor = Color.LightSkyBlue;
        lblDates.Location = new Point(285, 12);
        lblDates.AutoSize = true;
        pnlFormat.Controls.Add(lblDates);

        // rtbContent
        rtbContent.Dock = DockStyle.Fill;
        rtbContent.BackColor = Color.FromArgb(20, 22, 32);
        rtbContent.ForeColor = Color.White;
        rtbContent.Font = new Font("Segoe UI", 11f);
        rtbContent.BorderStyle = BorderStyle.None;
        rtbContent.Padding = new Padding(10);

        pnlRight.Controls.Add(rtbContent);
        pnlRight.Controls.Add(pnlFormat);
        pnlRight.Controls.Add(pnlNoteHeader);
        splitMain.Panel2.Controls.Add(pnlRight);

        // statusStrip
        statusStrip.BackColor = Color.FromArgb(30, 32, 44);
        tsslCount.Text = "Toplam Not: 0";
        tsslCount.ForeColor = Color.LightGray;
        tsslStatus.Text = "Hazır";
        tsslStatus.ForeColor = Color.LightGreen;
        statusStrip.Items.Add(tsslCount);
        statusStrip.Items.Add(new ToolStripSeparator());
        statusStrip.Items.Add(tsslStatus);

        // MainForm
        this.Text = "YMH 219 - Not Defteri Uygulaması (JSON & File I/O)";
        this.Size = new Size(1150, 700);
        this.MinimumSize = new Size(1020, 580);
        this.BackColor = Color.FromArgb(24, 26, 36);
        this.MainMenuStrip = menuStrip;
        this.Controls.Add(splitMain);
        this.Controls.Add(menuStrip);
        this.Controls.Add(statusStrip);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.Load += MainForm_Load;
        this.FormClosing += MainForm_FormClosing;
    }

    private MenuStrip menuStrip;
    private ToolStripMenuItem mnuFile, mnuNew, mnuSave, mnuExport, mnuExit, mnuEdit, mnuBold, mnuItalic, mnuUnderline, mnuDelete;
    private SplitContainer splitMain;
    private Panel pnlLeft, pnlSearch, pnlLeftButtons, pnlRight, pnlNoteHeader, pnlFormat;
    private Label lblSearch, lblFilterCat, lblTitle, lblCategory, lblFontSize, lblDates;
    private TextBox txtSearch, txtTitle;
    private ComboBox cmbFilterCategory, cmbCategory, cmbFontSize;
    private ListBox lstNotes;
    private Button btnNewNote, btnDeleteNote, btnSaveNote, btnExportTxt, btnBold, btnItalic, btnUnderline;
    private RichTextBox rtbContent;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel tsslCount, tsslStatus;

    #endregion
}
