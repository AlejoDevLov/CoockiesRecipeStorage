using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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