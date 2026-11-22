
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("symptom_report_files")]
public class SymptomReportFile
{
    [Key]
    [Column("file_id")]
    public int FileId { get; set; }

    [Required]
    [Column("symptom_id")]
    public int SymptomId { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("file_name")]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [Column("stored_file_name")]
    public string StoredFileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("content_type")]
    public string ContentType { get; set; } = string.Empty;

    [Column("file_size")]
    public long FileSize { get; set; }

    [Column("uploaded_at")]
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(SymptomId))]
    public Symptom? Symptom { get; set; }
}
