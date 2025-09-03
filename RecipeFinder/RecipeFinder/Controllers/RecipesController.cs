using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using System.Text.Json;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    
    private const string ApiKey = "20578093c9df41f19b8b380904e381df";

    public RecipesController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchRecipes([FromQuery] List<string> ingredients)
    {
        if (ingredients == null || !ingredients.Any())
        {
            return BadRequest("Please provide at least one ingredient.");
        }

        // Create a single comma-separated string of ingredients
        var ingredientsString = string.Join(",", ingredients);

        // The Spoonacular API endpoint for searching by ingredients
        var requestUrl = $"https://api.spoonacular.com/recipes/findByIngredients?ingredients={ingredientsString}&number=12&apiKey={ApiKey}";

        var client = _httpClientFactory.CreateClient();

        try
        {
            var response = await client.GetAsync(requestUrl);

            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();

                // Deserialize the JSON array into a list of our SpoonacularRecipe model
                var recipes = JsonSerializer.Deserialize<List<SpoonacularRecipe>>(jsonResponse);

                return Ok(recipes);
            }

            // Handle non-success status codes from the API
            return StatusCode((int)response.StatusCode, "Error fetching data from Spoonacular API.");
        }
        catch (HttpRequestException e)
        {
            // Handle network errors
            return StatusCode(503, $"Service unavailable. Could not connect to Spoonacular API. {e.Message}");
        }
    }
}