using NotepadApp.Models;
using NotepadApp.Services;

namespace NotepadApp;

public partial class MainForm : Form
{
    private readonly NoteStorageService _storage = new();
    private List<NoteItem> _notes = new();
    private NoteItem? _activeNote;
    private bool _isLoadingSelection;

    public MainForm()
    {
        InitializeComponent();
        try
        {
            if (!string.IsNullOrEmpty(Environment.ProcessPath))
                this.Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath);
        }
        catch { }
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        var (loadedNotes, warning, message) = _storage.LoadNotes();
        _notes = loadedNotes;
        tsslStatus.Text = message;

        if (warning)
        {
            MessageBox.Show(message, "Dosya Yükleme Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        RefreshNoteList();

        if (lstNotes.Items.Count > 0)
        {
            lstNotes.SelectedIndex = 0;
        }
        else
        {
            PrepareNewNoteEditor();
        }
    }

    // ─── Listeleme ve Filtreleme ─────────────────────────────────────────────

    private void RefreshNoteList(Guid? selectId = null)
    {
        _isLoadingSelection = true;
        try
        {
            string query = txtSearch.Text.Trim();
            string catFilter = cmbFilterCategory.SelectedItem?.ToString() ?? "Tümü";

            IEnumerable<NoteItem> filtered = _notes.OrderByDescending(n => n.UpdatedAt);

            if (catFilter != "Tümü")
            {
                filtered = filtered.Where(n => n.Category.Equals(catFilter, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(query))
            {
                filtered = filtered.Where(n =>
                    n.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    n.Content.Contains(query, StringComparison.OrdinalIgnoreCase));
            }

            lstNotes.Items.Clear();
            int indexToSelect = -1;
            int idx = 0;
            foreach (var note in filtered)
            {
                lstNotes.Items.Add(note);
                if (selectId.HasValue && note.Id == selectId.Value)
                    indexToSelect = idx;
                idx++;
            }

            if (indexToSelect >= 0)
            {
                lstNotes.SelectedIndex = indexToSelect;
            }

            tsslCount.Text = $"Toplam Not: {_notes.Count} (Gösterilen: {lstNotes.Items.Count})";
        }
        finally
        {
            _isLoadingSelection = false;
        }
    }

    private void lstNotes_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_isLoadingSelection) return;
        if (lstNotes.SelectedItem is not NoteItem selected) return;

        _activeNote = selected;
        txtTitle.Text = selected.Title;
        cmbCategory.SelectedItem = cmbCategory.Items.Contains(selected.Category) ? selected.Category : "Genel";

        if (!string.IsNullOrWhiteSpace(selected.RtfContent))
        {
            try { rtbContent.Rtf = selected.RtfContent; }
            catch { rtbContent.Text = selected.Content; }
        }
        else
        {
            rtbContent.Text = selected.Content;
        }

        UpdateDatesLabel(selected);
    }

    // ─── CRUD İşlemleri ──────────────────────────────────────────────────────

    private void btnNewNote_Click(object? sender, EventArgs e)
    {
        PrepareNewNoteEditor();
        txtTitle.Focus();
    }

    private void PrepareNewNoteEditor()
    {
        _activeNote = null;
        lstNotes.ClearSelected();
        txtTitle.Clear();
        rtbContent.Clear();
        cmbCategory.SelectedItem = "Genel";
        lblDates.Text = "Yeni Not (Kaydedilmedi)";
    }

    private void btnSaveNote_Click(object? sender, EventArgs e)
    {
        string title = txtTitle.Text.Trim();
        string content = rtbContent.Text;

        if (string.IsNullOrWhiteSpace(title))
        {
            MessageBox.Show("Lütfen not için bir başlık girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTitle.Focus();
            return;
        }

        string category = cmbCategory.SelectedItem?.ToString() ?? "Genel";
        DateTime now = DateTime.Now;

        if (_activeNote == null)
        {
            var newNote = new NoteItem
            {
                Title = title,
                Content = content,
                RtfContent = rtbContent.Rtf,
                Category = category,
                CreatedAt = now,
                UpdatedAt = now
            };
            _notes.Add(newNote);
            _activeNote = newNote;
        }
        else
        {
            _activeNote.Title = title;
            _activeNote.Content = content;
            _activeNote.RtfContent = rtbContent.Rtf;
            _activeNote.Category = category;
            _activeNote.UpdatedAt = now;
        }

        PersistAndNotify();
        UpdateDatesLabel(_activeNote);
        RefreshNoteList(_activeNote.Id);
    }

    private void btnDeleteNote_Click(object? sender, EventArgs e)
    {
        if (_activeNote == null)
        {
            MessageBox.Show("Silmek için listeden bir not seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show($"'{_activeNote.Title}' başlıklı not kalıcı olarak silinecek. Onaylıyor musunuz?",
            "Not Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        _notes.Remove(_activeNote);
        _activeNote = null;
        PersistAndNotify();
        RefreshNoteList();

        if (lstNotes.Items.Count > 0)
            lstNotes.SelectedIndex = 0;
        else
            PrepareNewNoteEditor();
    }

    private void btnExportTxt_Click(object? sender, EventArgs e)
    {
        NoteItem toExport = _activeNote ?? new NoteItem
        {
            Title = string.IsNullOrWhiteSpace(txtTitle.Text) ? "Adsiz_Not" : txtTitle.Text.Trim(),
            Content = rtbContent.Text,
            Category = cmbCategory.SelectedItem?.ToString() ?? "Genel",
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        string safeName = string.Concat(toExport.Title.Split(Path.GetInvalidFileNameChars()));
        if (string.IsNullOrWhiteSpace(safeName)) safeName = "not";

        using var dlg = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"{safeName}.txt"
        };

        if (dlg.ShowDialog() == DialogResult.OK)
        {
            var (ok, msg) = _storage.ExportNoteToTxt(toExport, dlg.FileName);
            MessageBox.Show(msg, ok ? "Dışa Aktarıldı" : "Hata", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }
    }

    // ─── RichTextBox Biçimlendirme ───────────────────────────────────────────

    private void btnBold_Click(object? sender, EventArgs e) => ToggleSelectionStyle(FontStyle.Bold);
    private void btnItalic_Click(object? sender, EventArgs e) => ToggleSelectionStyle(FontStyle.Italic);
    private void btnUnderline_Click(object? sender, EventArgs e) => ToggleSelectionStyle(FontStyle.Underline);

    private void ToggleSelectionStyle(FontStyle style)
    {
        Font current = rtbContent.SelectionFont ?? rtbContent.Font;
        FontStyle newStyle = current.Style.HasFlag(style)
            ? current.Style & ~style
            : current.Style | style;
        rtbContent.SelectionFont = new Font(current.FontFamily, current.Size, newStyle);
        rtbContent.Focus();
    }

    private void cmbFontSize_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (float.TryParse(cmbFontSize.SelectedItem?.ToString(), out float size))
        {
            Font current = rtbContent.SelectionFont ?? rtbContent.Font;
            rtbContent.SelectionFont = new Font(current.FontFamily, size, current.Style);
            rtbContent.Focus();
        }
    }

    // ─── Yardımcılar ─────────────────────────────────────────────────────────

    private void PersistAndNotify()
    {
        var (ok, msg) = _storage.SaveNotes(_notes);
        tsslStatus.Text = msg;
        if (!ok)
        {
            MessageBox.Show(msg, "Kaydetme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateDatesLabel(NoteItem note)
    {
        lblDates.Text = $"Oluşturma: {note.CreatedAt:dd.MM.yyyy HH:mm}  |  Düzenleme: {note.UpdatedAt:dd.MM.yyyy HH:mm}";
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _storage.SaveNotes(_notes);
    }
}
