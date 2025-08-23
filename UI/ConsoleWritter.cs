using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CookiesRecepie.Models;
using CookiesRecepie.Services;
using CookiesRecepie.Utilities;

namespace CookiesRecepie.UI
{
    public class ConsoleWritter(List<Ingredient> allIngredients, RepositoryService repositoryService): MessagePrinter
    {
        private readonly List<Ingredient> allIngredients = allIngredients;
        // private readonly RepositoryService _repositoryService = repositoryService;

        public override void InitialMessage()
        {
            PrintExistentRecipes();
            Console.WriteLine("Create a new cookie recipe! Available ingredients are:");
            foreach (var ingredient in allIngredients)
            {
                Console.WriteLine($"{ingredient.ID}. {ingredient.Name}");
            }
        }

        public override List<int> AskToAddIngredients()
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

        public override void PrintRecipeAdded(List<int> idOfRecipe)
        {
            Console.WriteLine("Recipe added:");
            foreach (var id in idOfRecipe)
            {
                Ingredient? ingredient = allIngredients.FirstOrDefault(ingr => ingr.ID == id);
                if (ingredient != null)
                {
                    PrintIngredient(ingredient);
                }
            }
            PrintFinalMessage();
        }

        public override void PrintNoneRecipeAddedMessage() {
            Console.WriteLine("No ingredients have been selected. Recipe will not be saved.");
            PrintFinalMessage();
        }

        protected override void PrintFinalMessage()
        {
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }

        protected override void PrintExistentRecipes()
        {
            if (!RecipeValidator.CheckFolderAndFile(repositoryService)) return;

            var recipesFromFile = repositoryService.Read();
            Console.WriteLine("Existent recipes are:" + Environment.NewLine);
            var listOfRecipesAsString = RecipeFormater.SplitRecipes(recipesFromFile);

            if (listOfRecipesAsString.Count > 0)
            {
                for (var i = 0; i < listOfRecipesAsString.Count; i++)
                {
                    var ingrdients = RecipeFormater.StringOfRecipesToIngredients(allIngredients, listOfRecipesAsString[i]);
                    Console.WriteLine($"***** {i + 1} *****");
                    foreach (var ingredient in ingrdients)
                    {
                        PrintIngredient(ingredient);
                    }
                }
            }
        }

        protected override void PrintIngredient(Ingredient ingredient)
        {
            Console.WriteLine($"{ingredient.Name}. {ingredient.PreparationInstructions()}.{Environment.NewLine}");
        }

    }
}