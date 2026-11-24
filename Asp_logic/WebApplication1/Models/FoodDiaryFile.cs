using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("food_diary_files")]
public class FoodDiaryFile
{
    [Key, Column("file_id")] public int FileId { get; set; }
    [Required, Column("entry_id")] public int EntryId { get; set; }
    [Required, MaxLength(255), Column("file_name")] public string FileName { get; set; } = "";
    [Required, MaxLength(255), Column("stored_file_name")] public string StoredFileName { get; set; } = "";
    [MaxLength(2048), Column("storage_url")] public string? StorageUrl { get; set; }
    [MaxLength(512), Column("storage_public_id")] public string? StoragePublicId { get; set; }
    [Required, MaxLength(100), Column("content_type")] public string ContentType { get; set; } = "application/octet-stream";
    [Column("file_size")] public long FileSize { get; set; }
    [Column("uploaded_at")] public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public FoodDiaryEntry? Entry { get; set; }
}
