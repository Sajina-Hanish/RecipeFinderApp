// This model represents an ingredient's details
using System.Text.Json.Serialization;
namespace Backend.Models;

public class IngredientInfo
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("original")]
    public string? Original { get; set; }
}