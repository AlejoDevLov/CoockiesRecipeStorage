using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CookiesRecepie.Utilities
{
    public static class UserInputValidator
    {
        public static List<int> ValidateIngredientsIDs(List<int> userChoices)
        {
            var validIDs = new HashSet<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            var ingredientIDs = new List<int>();

            foreach (var userChoice in userChoices)
            {
                if (validIDs.Contains(userChoice)) ingredientIDs.Add(userChoice);
            }
            return ingredientIDs;
        }
    }
}