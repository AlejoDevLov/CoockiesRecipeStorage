

namespace CookiesRecepie.Repositories
{
    public class FileSystemRepository(string basePath, string directoryPath) : Repository
    {
        protected override string BasePath { get; } = basePath;
        private string _directoryPath { get; } = directoryPath;

        public override void Save(string recipe)
        {
            string previousRecipe = Read();
            if (previousRecipe.Length == 0)
            {
                File.WriteAllText(BasePath, recipe);
            }
            else
            {
                string newRecipe = $"{previousRecipe} {Environment.NewLine} {recipe}";
                File.WriteAllText(BasePath, newRecipe);
            }   
        }

        public override string Read()
        {
            if (CheckIfLocalFileExists()) return File.ReadAllText(BasePath);
            return "";
        }

        public override void CreateDirectory() => Directory.CreateDirectory(_directoryPath);

        public override bool CheckIfLocalFileExists() => File.Exists(BasePath);
    }
}