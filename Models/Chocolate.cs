using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CookiesRecepie.Models
{
    public class Chocolate : Ingredient
    {
        public override int ID { get; } = 4;
        public override string Name { get; } = "Chocolate";

        public override string PreparationInstructions() =>
        "Melt in a water bath. Add to other ingredients.";
    }
}