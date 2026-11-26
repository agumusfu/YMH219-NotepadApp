using System.Text;
using System.Text.Json;
using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>
/// Not koleksiyonunu System.Text.Json ile kalıcı olarak kaydeden/yükleyen ve
/// StreamWriter ile düz metin (.txt) olarak dışa aktaran servis sınıfı.
/// </summary>
public class NoteStorageService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public string StorageFilePath { get; }

    public NoteStorageService(string? customPath = null)
    {
        if (!string.IsNullOrWhiteSpace(customPath))
        {
            StorageFilePath = customPath;
        }
        else
        {
            string appDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "YMH219-NotepadApp");
            Directory.CreateDirectory(appDir);
            StorageFilePath = Path.Combine(appDir, "notes.json");
        }
    }

    public (List<NoteItem> Notes, bool Warning, string Message) LoadNotes()
    {
        try
        {
            if (!File.Exists(StorageFilePath))
            {
                return (new List<NoteItem>(), false, "Kayıt dosyası bulunamadı, yeni not defteri başlatıldı.");
            }

            string json = File.ReadAllText(StorageFilePath, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(json))
            {
                return (new List<NoteItem>(), false, "Not dosyası boş.");
            }

            var notes = JsonSerializer.Deserialize<List<NoteItem>>(json, JsonOptions);
            if (notes == null)
            {
                return (new List<NoteItem>(), true, "Not dosyası okunamadı, boş liste ile devam ediliyor.");
            }

            return (notes, false, $"{notes.Count} adet not başarıyla yüklendi.");
        }
        catch (JsonException ex)
        {
            // Bozuk JSON dosyasını yedekle ki veri kaybolmasın
            string backupPath = StorageFilePath + $".corrupt_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            try { File.Copy(StorageFilePath, backupPath, overwrite: true); } catch { }

            return (new List<NoteItem>(), true,
                $"Not dosyası bozuk (JSON hatası): {ex.Message}\nBozuk dosya yedeklendi: {backupPath}");
        }
        catch (Exception ex)
        {
            return (new List<NoteItem>(), true, $"Notlar yüklenirken beklenmeyen bir hata oluştu: {ex.Message}");
        }
    }

    public (bool Success, string Message) SaveNotes(List<NoteItem> notes)
    {
        try
        {
            string? dir = Path.GetDirectoryName(StorageFilePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            string json = JsonSerializer.Serialize(notes, JsonOptions);
            string tempFile = StorageFilePath + ".tmp";
            File.WriteAllText(tempFile, json, Encoding.UTF8);
            File.Move(tempFile, StorageFilePath, overwrite: true);

            return (true, $"{notes.Count} not kaydedildi ({DateTime.Now:HH:mm:ss}).");
        }
        catch (Exception ex)
        {
            return (false, $"Notlar kaydedilemedi: {ex.Message}");
        }
    }

    public (bool Success, string Message) ExportNoteToTxt(NoteItem note, string targetFilePath)
    {
        try
        {
            string? dir = Path.GetDirectoryName(targetFilePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            using var writer = new StreamWriter(targetFilePath, false, Encoding.UTF8);
            writer.WriteLine("=================================================================");
            writer.WriteLine($"  Başlık:      {note.Title}");
            writer.WriteLine($"  Kategori:    {note.Category}");
            writer.WriteLine($"  Oluşturma:   {note.CreatedAt:yyyy-MM-dd HH:mm:ss}");
            writer.WriteLine($"  Düzenleme:   {note.UpdatedAt:yyyy-MM-dd HH:mm:ss}");
            writer.WriteLine("=================================================================");
            writer.WriteLine();
            writer.WriteLine(note.Content);

            return (true, $"Not başarıyla .txt olarak dışa aktarıldı:\n{targetFilePath}");
        }
        catch (Exception ex)
        {
            return (false, $"Dışa aktarma hatası: {ex.Message}");
        }
    }
}
