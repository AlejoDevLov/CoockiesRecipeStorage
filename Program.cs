
using CookiesRecepie.Models;
using CookiesRecepie.Repositories;
using CookiesRecepie.Services;
using CookiesRecepie.UI;
using CookiesRecepie.Utilities;

// create and sort a list with all available ingredients
var allIngredients = new List<Ingredient>
{
    new Butter(),
    new Cardamom(),
    new Chocolate(),
    new Cinnamon(),
    new CocoaPowder(),
    new CoconutFlour(),
    new Sugar(),
    new WheatFlour()
};
allIngredients.Sort((a, b) => string.Compare(a.ID.ToString(), b.ID.ToString()));

// create and prepare repositories and instances
var repositoryType = RepositoryType.Txt;
var fsRepository = new FileSystemRepository(repositoryType);
var repositoryService = new RepositoryService(fsRepository, allIngredients);
var consoleWritter = new ConsoleWritter(allIngredients, repositoryService);

// Start application
consoleWritter.InitialMessage();
var userIDChoices = consoleWritter.AskToAddIngredients();
var userValidIDChoiches = UserInputValidator.ValidateIngredientsIDs(userIDChoices);

if (userValidIDChoiches.Count > 0)
{
    consoleWritter.PrintRecipeAdded(userValidIDChoiches);
}
else
{
    consoleWritter.PrintNoneRecipeAddedMessage();
}

// Save recipe in the repository
repositoryService.Save(userValidIDChoiches);