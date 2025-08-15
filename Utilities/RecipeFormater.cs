using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CookiesRecepie.Models;

namespace CookiesRecepie.Utilities
{
    public class RecipeFormater
    {

        public static string RecipeToString(List<int> ingredientIDs)
        {
            string ingredientIDsAsString = "";
            foreach (var ingredientID in ingredientIDs)
            {
                ingredientIDsAsString += ingredientID.ToString() + ",";
            }
            return ingredientIDsAsString;
        }

        public static List<Ingredient> StringOfRecipesToIngredients(List<Ingredient> allIngredients, string stringOfSingleRecipe)
        {
            var recipe = new List<Ingredient>();

            List<string> recipeIDs = stringOfSingleRecipe.Split(",").ToList();
            recipeIDs.Remove(recipeIDs.Last());

            foreach (var recipeId in recipeIDs)
            {
                Ingredient? found = allIngredients.FirstOrDefault(i => i.ID == int.Parse(recipeId));
                if (found != null) recipe.Add(found);
            }
            return recipe;
        }

        public static List<string> SplitRecipes(string stringOfMultipleRecipes)
        {
            var recipes = new List<string>();
            recipes = [.. stringOfMultipleRecipes.Split(Environment.NewLine)];
            return recipes;
        }
    }
}