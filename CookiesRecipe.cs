using CookiesRecepie.Repositories;
using CookiesRecepie.Services;
using CookiesRecepie.UI;
using CookiesRecepie.Utilities;

public class CookiesRecipe
{
    private readonly RepositoryService _repositoryService;
    private readonly MessagePrinter _messagePrinter;

    public CookiesRecipe( RepositoryService repositoryService, MessagePrinter messagePrinter)
    {
        _repositoryService = repositoryService;
        _messagePrinter = messagePrinter;
    }

    public void Run()
    {
        _messagePrinter.InitialMessage();
        var userIDChoices = _messagePrinter.AskToAddIngredients();
        var userValidIDChoiches = UserInputValidator.ValidateIngredientsIDs(userIDChoices);

        if (userValidIDChoiches.Count > 0)
        {
            _messagePrinter.PrintRecipeAdded(userValidIDChoiches);
        }
        else
        {
            _messagePrinter.PrintNoneRecipeAddedMessage();
        }

        // Save recipe in the repository
        _repositoryService.Save(userValidIDChoiches);
    }
}