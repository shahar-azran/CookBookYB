using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DTO_Library.ViewModels;
using WSCookBook.ORM.Repositories;
using WSCookBook.ORM;
using DTO_Library.Models;

namespace WSCookBook.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        DBContext dbContext;
        UOWRepository uOWRepository;
        UOWModelCreator uOWModelCreator;
        public GuestController()
        {
            this.dbContext = new DBContext();
            this.uOWModelCreator = new UOWModelCreator();
            this.uOWRepository = new UOWRepository(this.dbContext, this.uOWModelCreator);

        }
        [HttpGet]
        public AllRecipesViewModel GetAllRecipesViewModel(int page = 1, int currentCatId = 0)
        {
            AllRecipesViewModel allRecipesViewModel = new AllRecipesViewModel();

            allRecipesViewModel.Page = page;
            allRecipesViewModel.recipesPerPage = 6;
            allRecipesViewModel.currentCatId = currentCatId;
            try
            {
                this.dbContext.OpenConnection();
                allRecipesViewModel.RecipeCatagories = uOWRepository.CatagoriesRepository.SelectAll();
                if (currentCatId == 0)
                {
                    allRecipesViewModel.Recipes = uOWRepository.RecipeRepository.GetRecipeByPage(allRecipesViewModel.Page, allRecipesViewModel.recipesPerPage);
                }
                else if (currentCatId != 0)
                {
                    allRecipesViewModel.Recipes = uOWRepository.RecipeRepository.AllRecipesByCatagory(allRecipesViewModel.currentCatId, allRecipesViewModel.Page, allRecipesViewModel.recipesPerPage);
                }

                allRecipesViewModel.PageCount = uOWRepository.RecipeRepository.AllRecipes / allRecipesViewModel.recipesPerPage;

                if (uOWRepository.RecipeRepository.AllRecipes % allRecipesViewModel.recipesPerPage > 0)
                {
                    allRecipesViewModel.PageCount++;
                }
            }
            catch(Exception ex)
            {
                string error = ex.Message;
                return null;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
            return allRecipesViewModel;
        }
        [HttpPost]
        public bool? SignUp(User user)
        {
            bool? signUp = null;
            try
            {
                this.dbContext.OpenConnection();
                signUp =  this.uOWRepository.UserRepository.Insert(user);
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                return null;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
            return signUp;
        }
        [HttpPost]
        public bool Login(string userName, string password)
        {
            try
            {
                this.dbContext.OpenConnection();
                User user = this.uOWRepository.UserRepository.Select(userName, password);

                if (user != null && user.UserPassword == password)
                {
                    user.UserPassword = ""; // מאפסים סיסמה מטעמי אבטחה לפני ההחזרה
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                return false;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
        [HttpGet]
        public RecipeDetailsViewModel GetRecipeDetailsViewModel(int recipeId)
        {
            RecipeDetailsViewModel recipeDetailsViewModel = new RecipeDetailsViewModel();
            try
            {
                this.dbContext.OpenConnection();
                List<IngredientAmount> ingredients = uOWRepository.IngredientRepository.GetIngredientsByRecipeId(recipeId);
                recipeDetailsViewModel.Ingredients = ingredients;
                recipeDetailsViewModel.Recipe = uOWRepository.RecipeRepository.Select(recipeId);
                if (recipeDetailsViewModel.Recipe == null)
                {
                    return null;
                }

                recipeDetailsViewModel.CategoryName = uOWRepository.CatagoriesRepository.Select(recipeDetailsViewModel.Recipe.CatId).CatagoryName;
                recipeDetailsViewModel.Ratings = uOWRepository.RatingRepository.GetRatingsByRecipeId(recipeId);
                if (recipeDetailsViewModel.Ratings.Count > 0)
                {
                    double totalScore = 0;
                    foreach (var rating in recipeDetailsViewModel.Ratings)
                    {
                        totalScore += rating.Score;
                    }
                    recipeDetailsViewModel.AverageScore = totalScore / recipeDetailsViewModel.Ratings.Count;
                }
                else
                {
                    recipeDetailsViewModel.AverageScore = 0;
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                return null;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
            return recipeDetailsViewModel;
        }
        [HttpGet]
        public List<Recipes> SearchRecipes(string search = "", int catId = 0)
        {
            List<Recipes> result = new List<Recipes>();
            try
            {
                this.dbContext.OpenConnection();
                List<Recipes> allRecipes = uOWRepository.RecipeRepository.SelectAll();
                foreach (Recipes r in allRecipes)
                {
                    if ((search == "" || r.RecipesName.ToLower().Contains(search.ToLower())) && (catId == 0 || r.CatId == catId))
                    {
                        result.Add(r);
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                return null;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }

            return result;
        }
    }
}
