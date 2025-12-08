using CookiesRecepie.Services;

namespace CookiesRecepie.Utilities
{
    public class RecipeValidator
    {
        public static bool CheckFolderAndFile(RepositoryService repositoryService)
        {
            var recipesFromFile = repositoryService.Read();
            if (repositoryService.CheckIfExistentRepository() && recipesFromFile != "") return true;
            return false;
        }
    }
}