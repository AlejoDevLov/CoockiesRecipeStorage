

namespace CookiesRecepie.Repositories
{
    public abstract class Repository
    {
        protected abstract string BasePath { get; }
        public abstract void Save(string recipe);
        public abstract string Read();
        public abstract void CreateDirectory();
        public abstract bool CheckIfLocalFileExists();
    }
}