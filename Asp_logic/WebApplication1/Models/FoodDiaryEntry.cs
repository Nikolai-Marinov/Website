using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("food_diary_entries")]
public class FoodDiaryEntry
{
    [Key, Column("entry_id")] public int EntryId { get; set; }
    [Required, Column("baby_id")] public int BabyId { get; set; }
    [Required, Column("entry_date")] public DateOnly EntryDate { get; set; }
    [Required, MaxLength(20), Column("meal_time")] public string MealTime { get; set; } = "";
    [Required, MaxLength(60), Column("meal_type")] public string MealType { get; set; } = "";
    [Required, MaxLength(300), Column("food_name")] public string FoodName { get; set; } = "";
    [MaxLength(120), Column("portion")] public string? Portion { get; set; }
    [MaxLength(60), Column("amount_eaten")] public string? AmountEaten { get; set; }
    [Column("is_new_food")] public bool IsNewFood { get; set; }
    [MaxLength(60), Column("reaction")] public string? Reaction { get; set; }
    [Column("symptoms")] public string? Symptoms { get; set; }
    [Column("notes")] public string? Notes { get; set; }
    [Column("recorded_at")] public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    public Baby? Baby { get; set; }
    public ICollection<FoodDiaryFile> Files { get; set; } = new List<FoodDiaryFile>();
}
