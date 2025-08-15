using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CookiesRecepie.Models
{
    public class Butter : Ingredient
    {
        public override int ID { get; } = 3;
        public override string Name { get; } = "Butter";

        public override string PreparationInstructions() =>
        "Melt on low heat. Add to other ingredients.";
    }
}