using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CookiesRecepie.Models
{
    class WheatFlour : Ingredient
    {
        public override int ID { get; } = 1;
        public override string Name { get; } = "Wheat Flour";

        public override string PreparationInstructions() =>
        "Sieve. Add to other ingredients.";
    }
}