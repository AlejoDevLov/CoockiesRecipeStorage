using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CookiesRecepie.Models
{
    public class Sugar : Ingredient
    {
        public override int ID { get; } = 5;
        public override string Name { get; } = "Sugar";

        public override string PreparationInstructions() =>
        "Add to other ingredients.";
    }
}