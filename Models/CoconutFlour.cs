using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CookiesRecepie.Models
{
    public class CoconutFlour : Ingredient
    {
        public override int ID { get; } = 2;
        public override string Name { get; } = "Coconut Flour";

        public override string PreparationInstructions() =>
        "Sieve. Add to other ingredients.";
    }
}