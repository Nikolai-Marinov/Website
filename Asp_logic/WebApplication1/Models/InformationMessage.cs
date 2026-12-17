using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("information_messages")]
public class InformationMessage
{
    [Key, Column("message_id")]
    public int MessageId { get; set; }

    [MaxLength(160), Column("title")]
    public string? Title { get; set; }

    [Required, MaxLength(5000), Column("message")]
    public string Message { get; set; } = string.Empty;

    [Required, MaxLength(450), Column("author_id")]
    public string AuthorId { get; set; } = string.Empty;

    [Required, MaxLength(180), Column("author_name")]
    public string AuthorName { get; set; } = string.Empty;

    [Required, MaxLength(40), Column("author_role")]
    public string AuthorRole { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
