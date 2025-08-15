using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CookiesRecepie.Repositories
{
    public abstract class Repository
    {
        protected abstract string BasePath { get; set; }
        public abstract void Save(string recipe);
        public abstract string Read();
        public abstract void CreateDirectory();
        public abstract bool CheckIfLocalFileExists();
    }
}