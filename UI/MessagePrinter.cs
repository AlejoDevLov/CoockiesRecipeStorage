using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CookiesRecepie.Models;

namespace CookiesRecepie.UI
{
    public abstract class MessagePrinter
    {
        public abstract void InitialMessage();
        public abstract List<int> AskToAddIngredients();
        public abstract void PrintRecipeAdded(List<int> idOfRecipe);
        public abstract void PrintNoneRecipeAddedMessage();
        protected abstract void PrintFinalMessage();
        protected abstract void PrintExistentRecipes();
        protected abstract void PrintIngredient(Ingredient ingredient);
    }
}