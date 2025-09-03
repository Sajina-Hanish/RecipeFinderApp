using System.Text.Json.Serialization;

namespace Backend.Models;

// This model represents a single recipe returned by the findByIngredients endpoint
public class SpoonacularRecipe
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("image")]
    public string? Image { get; set; }

    [JsonPropertyName("usedIngredientCount")]
    public int UsedIngredientCount { get; set; }

    [JsonPropertyName("missedIngredientCount")]
    public int MissedIngredientCount { get; set; }

    [JsonPropertyName("missedIngredients")]
    public List<IngredientInfo>? MissedIngredients { get; set; }

    [JsonPropertyName("usedIngredients")]
    public List<IngredientInfo>? UsedIngredients { get; set; }
}

