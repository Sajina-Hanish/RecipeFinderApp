namespace Backend.Models;

public class Recipe
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required List<string> Ingredients { get; set; }
    public required string Instructions { get; set; }
    public required string DietaryInfo { get; set; } 
}