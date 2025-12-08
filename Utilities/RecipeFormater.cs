using CookiesRecepie.Models;

namespace CookiesRecepie.Utilities;

public class RecipeFormater
{
    public static string RecipeToString(List<int> ingredientIDs)
    {
        var ingredients = ingredientIDs.Select(ingredientId => ingredientId.ToString() + ",");
        return string.Join("", ingredients);
    }

    public static List<Ingredient> StringOfRecipesToIngredients(List<Ingredient> allIngredients, string stringOfSingleRecipe)
    {
        List<string> recipeIDs = stringOfSingleRecipe.Split(",").ToList();
        recipeIDs.Remove(recipeIDs.Last());

        return recipeIDs.Select(recipeId => allIngredients.First(i => i.ID == int.Parse(recipeId))).ToList();
    }

    public static List<string> SplitRecipes(string stringOfMultipleRecipes)
    {
        return [.. stringOfMultipleRecipes.Split(Environment.NewLine)];
    }
}