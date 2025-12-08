
using CookiesRecepie.Models;
using CookiesRecepie.Repositories;
using CookiesRecepie.Services;
using CookiesRecepie.UI;

// create and sort a list with all available ingredients
List<Ingredient> allIngredients =
[
    new Butter(),
    new Cardamom(),
    new Chocolate(),
    new Cinnamon(),
    new CocoaPowder(),
    new CoconutFlour(),
    new Sugar(),
    new WheatFlour()
];

var sortedIngredients = allIngredients.OrderBy(ingredient => ingredient.ID).ToList();

// create and prepare repositories and instances
var repositoryService = new RepositoryService(
        new FileSystemRepository(
            "C:\\Users\\alejo\\Programming\\C#\\CookiesRecepie\\CookiesRecepie\\outputs\\recipes.txt",
            "C:\\Users\\alejo\\Programming\\C#\\CookiesRecepie\\CookiesRecepie\\outputs")
        );

var consoleWritter = new ConsoleWritter(sortedIngredients, repositoryService);

// Start application
CookiesRecipe cookiesRecipe = new ( repositoryService, consoleWritter);
cookiesRecipe.Run();