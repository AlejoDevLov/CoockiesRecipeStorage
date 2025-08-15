using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CookiesRecepie.Models
{
    public abstract class Ingredient
    {
        public abstract int ID { get; }
        public abstract string Name { get; }

        public abstract string PreparationInstructions();

        public override string ToString() =>  Name;
    }

}