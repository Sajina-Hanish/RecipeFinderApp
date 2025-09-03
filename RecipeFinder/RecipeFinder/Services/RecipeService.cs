using Backend.Models;

namespace Backend.Services;

public class RecipeService
{
    // Our hardcoded list of recipes acting as a database
    private readonly List<Recipe> _recipes = new()
    {
        new Recipe
        {
            Id = 1,
            Title = "Spaghetti Carbonara",
            Ingredients = new List<string> { "Spaghetti", "Eggs", "Parmesan Cheese", "Pancetta", "Black Pepper" },
            Instructions = "1. Cook spaghetti according to package directions. 2. Meanwhile, fry pancetta in a pan until crisp. 3. In a bowl, whisk eggs, grated Parmesan cheese, and a generous amount of black pepper. 4. Drain the cooked spaghetti, reserving some pasta water. 5. Quickly toss the hot spaghetti with the pancetta, then pour in the egg mixture, stirring vigorously to create a creamy sauce without scrambling the eggs. Add a splash of pasta water if needed. Serve immediately.",
            DietaryInfo = "Non-Vegetarian"
        },
        new Recipe
        {
            Id = 2,
            Title = "Tomato and Basil Bruschetta",
            Ingredients = new List<string> { "Baguette", "Tomatoes", "Garlic", "Basil", "Olive Oil" },
            Instructions = "1. Slice the baguette into 1-inch thick pieces and toast until golden brown. 2. Cut a garlic clove in half and rub the cut side over the surface of the toast. 3. Dice the tomatoes and finely chop the basil. In a bowl, mix tomatoes, basil, a drizzle of olive oil, and a pinch of salt and pepper. 4. Spoon the tomato mixture onto the garlic toast and serve immediately.",
            DietaryInfo = "Vegan"
        },
        new Recipe
        {
            Id = 3,
            Title = "Mushroom Risotto",
            Ingredients = new List<string> { "Arborio Rice", "Mushrooms", "Onion", "Vegetable Broth", "Parmesan Cheese", "White Wine" },
            Instructions = "1. In a large pot, sauté finely chopped onion in butter until translucent. Add sliced mushrooms and cook until browned. 2. Add the Arborio rice and toast for a minute. Pour in the white wine and cook until it's absorbed. 3. Begin adding the warm vegetable broth one ladle at a time, stirring continuously and waiting for the liquid to be absorbed before adding more. 4. Continue for about 18-20 minutes until the rice is creamy and al dente. 5. Remove from heat and stir in grated Parmesan cheese.",
            DietaryInfo = "Vegetarian"
        },
        new Recipe
        {
            Id = 4,
            Title = "Caprese Salad",
            Ingredients = new List<string> { "Tomatoes", "Mozzarella", "Basil", "Olive Oil", "Balsamic Glaze" },
            Instructions = "1. Slice ripe tomatoes and fresh mozzarella into ¼-inch thick rounds. 2. Arrange the tomato and mozzarella slices on a platter, alternating them. 3. Tuck fresh basil leaves in between the slices. 4. Drizzle generously with high-quality extra virgin olive oil and balsamic glaze. Season with salt and pepper to taste.",
            DietaryInfo = "Vegetarian"
        },
        new Recipe
        {
            Id = 5,
            Title = "Chicken Stir-Fry",
            Ingredients = new List<string> { "Chicken Breast", "Broccoli", "Bell Pepper", "Soy Sauce", "Ginger", "Garlic" },
            Instructions = "1. Cut chicken breast into bite-sized pieces. Chop broccoli and slice bell pepper. Mince ginger and garlic. 2. In a wok or large skillet, heat oil over high heat. Add the chicken and cook until browned and cooked through. Remove from skillet. 3. Add the vegetables to the skillet and stir-fry for 3-4 minutes until tender-crisp. 4. Return the chicken to the skillet. Add soy sauce, ginger, and garlic, and toss everything to combine. Serve hot with rice.",
            DietaryInfo = "Non-Vegetarian"
        }
    };

    public IEnumerable<Recipe> FindRecipes(List<string> userInputIngredients, string dietaryFilter)
    {
        // Normalize user input to be case-insensitive
        var normalizedUserIngredients = userInputIngredients
            .Select(i => i.Trim().ToLower())
            .ToList();

        var filteredRecipes = _recipes.Where(recipe =>
        {
            // Count how many ingredients from the recipe are present in the user's list
            int matchCount = recipe.Ingredients
                .Count(recipeIngredient => normalizedUserIngredients.Contains(recipeIngredient.ToLower()));

            // Check if the recipe matches the dietary filter (if a filter is provided)
            bool dietaryMatch = string.IsNullOrEmpty(dietaryFilter) ||
                                recipe.DietaryInfo.Equals(dietaryFilter, StringComparison.OrdinalIgnoreCase);

            // The recipe is a match if it has 2 or more matching ingredients AND meets the dietary criteria
            return matchCount >= 2 && dietaryMatch;
        });

        return filteredRecipes;
    }
}