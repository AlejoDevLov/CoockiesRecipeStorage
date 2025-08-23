
using CookiesRecepie.Models;
using CookiesRecepie.Repositories;
using CookiesRecepie.Services;
using CookiesRecepie.UI;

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
var fsRepository = new FileSystemRepository(RepositoryType.Txt);
var repositoryService = new RepositoryService(fsRepository, allIngredients);
var consoleWritter = new ConsoleWritter(allIngredients, repositoryService);

// Start application
CookiesRecipe cookiesRecipe = new (fsRepository, repositoryService, consoleWritter);
cookiesRecipe.Run();