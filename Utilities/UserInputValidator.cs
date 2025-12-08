
namespace CookiesRecepie.Utilities;

public static class UserInputValidator
{
    private static readonly List<int> _validIDs = [1, 2, 3, 4, 5, 6, 7, 8];
    public static List<int> ValidateIngredientsIDs(List<int> userChoices)
    {
        return userChoices.Where( userChoice => _validIDs.Contains(userChoice)).ToList();
    }
}