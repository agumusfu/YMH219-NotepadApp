namespace NotepadApp.Models;

/// <summary>
/// Tek bir not kaydını temsil eden serileştirilebilir veri modeli.
/// </summary>
public class NoteItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? RtfContent { get; set; }
    public string Category { get; set; } = "Genel";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public override string ToString()
    {
        string shortTitle = string.IsNullOrWhiteSpace(Title) ? "(Başlıksız)" : Title.Trim();
        return $"[{Category}] {shortTitle}  ({UpdatedAt:dd.MM HH:mm})";
    }
}
