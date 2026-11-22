using Microsoft.AspNetCore.Http;

namespace WebApplication1.Models;

public class SaveFoodDiaryEntryRequest
{
    public int BabyId { get; set; }
    public DateOnly EntryDate { get; set; }
    public string MealTime { get; set; } = "";
    public string MealType { get; set; } = "";
    public string FoodName { get; set; } = "";
    public string? Portion { get; set; }
    public string? AmountEaten { get; set; }
    public bool IsNewFood { get; set; }
    public string? Reaction { get; set; }
    public string? Symptoms { get; set; }
    public string? Notes { get; set; }
    public List<IFormFile> Files { get; set; } = new();
}
