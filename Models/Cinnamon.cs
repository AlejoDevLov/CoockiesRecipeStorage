using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CookiesRecepie.Models
{
    public class Cinnamon : Ingredient
    {
        public override int ID { get; } = 7;
        public override string Name { get; } = "Cinnamon";

        public override string PreparationInstructions() =>
        "Take half a teaspoon. Add to other ingredients";
    }
}