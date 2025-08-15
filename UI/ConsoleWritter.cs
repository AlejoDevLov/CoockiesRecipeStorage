using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CookiesRecepie.Models;
using CookiesRecepie.Services;
using CookiesRecepie.Utilities;

namespace CookiesRecepie.UI
{
    public class ConsoleWritter(List<Ingredient> allIngredients, RepositoryService repositoryService)
    {
        private readonly List<Ingredient> _allIngredients = allIngredients;
        private readonly RepositoryService _repositoryService = repositoryService;

        public void InitialMessage()
        {
            PrintExistentRecipes();
            Console.WriteLine("Create a new cookie recipe! Available ingredients are:");
            foreach (var ingredient in _allIngredients)
            {
                Console.WriteLine($"{ingredient.ID}. {ingredient.Name}");
            }
        }

        public List<int> AskToAddIngredients()
        {
            var listOfIDs = new List<int>();
            var runLoop = true;
            do
            {
                Console.WriteLine("Add an ingredient by its ID or type anything else if finished.");
                var userInput = Console.ReadLine() ?? "";
                runLoop = int.TryParse(userInput, out int number);
                if (runLoop) listOfIDs.Add(number);
            } while (runLoop);
            return listOfIDs;
        }

        public void PrintRecipeAdded(List<int> idOfRecipe)
        {
            Console.WriteLine("Recipe added:");
            foreach (var id in idOfRecipe)
            {
                Ingredient? ingredient = _allIngredients.FirstOrDefault(ingr => ingr.ID == id);
                if (ingredient != null)
                {
                    PrintIngredient(ingredient);
                }
            }
            PrintFinalMessage();
        }

        public void PrintNoneRecipeAddedMessage() {
            Console.WriteLine("No ingredients have been selected. Recipe will not be saved.");
            PrintFinalMessage();
        }

        private void PrintFinalMessage()
        {
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }

        private void PrintExistentRecipes()
        {
            if (!RecipeValidator.CheckFolderAndFile(_repositoryService)) return;

            var recipesFromFile = repositoryService.Read();
            Console.WriteLine("Existent recipes are:" + Environment.NewLine);
            var listOfRecipesAsString = RecipeFormater.SplitRecipes(recipesFromFile);

            if (listOfRecipesAsString.Count > 0)
            {
                for (var i = 0; i < listOfRecipesAsString.Count; i++)
                {
                    var ingrdients = RecipeFormater.StringOfRecipesToIngredients(_allIngredients, listOfRecipesAsString[i]);
                    Console.WriteLine($"***** {i + 1} *****");
                    foreach (var ingredient in ingrdients)
                    {
                        PrintIngredient(ingredient);
                    }
                }
            }
        }

        private void PrintIngredient(Ingredient ingredient)
        {
            Console.WriteLine($"{ingredient.Name}. {ingredient.PreparationInstructions()}.{Environment.NewLine}");
        }

    }
}