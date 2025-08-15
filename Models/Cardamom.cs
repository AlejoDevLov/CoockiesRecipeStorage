using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CookiesRecepie.Models
{
    public class Cardamom : Ingredient
    {
        public override int ID { get; } = 6;
        public override string Name { get; } = "Cardamom";

        public override string PreparationInstructions() =>
        "Take half a teaspoon. Add to other ingredients";
    }
}