

namespace CookiesRecepie.Repositories
{
    public class FileSystemRepository : Repository
    {
        private readonly RepositoryType _repositoryType;

        protected override string BasePath { get; set; } = "C:\\Users\\alejo\\Programming\\C#\\CookiesRecepie\\CookiesRecepie\\outputs\\recipes";
        private string _directoryPath { get; } = "C:\\Users\\alejo\\Programming\\C#\\CookiesRecepie\\CookiesRecepie\\outputs";

        public FileSystemRepository(RepositoryType repositoryType)
        {
            _repositoryType = repositoryType;

            string extension = repositoryType switch
            {
                RepositoryType.Json => ".json",
                RepositoryType.Txt => ".txt",
                _ => throw new ArgumentOutOfRangeException(nameof(repositoryType), "Unsupported repository type")
            };

            BasePath += extension;
        }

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