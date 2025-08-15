using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CookiesRecepie.Models
{
    public class CocoaPowder : Ingredient
    {
        public override int ID { get; } = 8;
        public override string Name { get; } = "Cocoa Powder";

        public override string PreparationInstructions() =>
        "Add to other ingredients.";
    }

    
}