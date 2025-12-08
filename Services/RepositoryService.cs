using CookiesRecepie.Repositories;
using CookiesRecepie.Utilities;

namespace CookiesRecepie.Services
{
    public class RepositoryService(Repository repository)
    {
        private readonly Repository _repository = repository;

        public void Save(List<int> ingredientIDs)
        {
            var ingredientIDsAsString = RecipeFormater.RecipeToString(ingredientIDs);
            if (string.IsNullOrEmpty(ingredientIDsAsString)) return;
            
            if (CheckIfExistentRepository())
            {
                _repository.Save(ingredientIDsAsString);
            }
            else
            {
                _repository.CreateDirectory();
                _repository.Save(ingredientIDsAsString);
            }
        }

        //! modify type of return to a single string
        public string Read()
        {
            if (!_repository.CheckIfLocalFileExists()) return null;
            var recipes = _repository.Read();
            return recipes;
        }

        public bool CheckIfExistentRepository() => _repository.CheckIfLocalFileExists();
    }
}