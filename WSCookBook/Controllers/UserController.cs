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
    public class UserController : ControllerBase
    {
        DBContext dbContext;
        UOWRepository uOWRepository;
        UOWModelCreator uOWModelCreator;

        public UserController()
        {
            this.dbContext = new DBContext();
            this.uOWModelCreator = new UOWModelCreator();
            this.uOWRepository = new UOWRepository(this.dbContext, this.uOWModelCreator);
        }

        [HttpPost]
        public bool? AddRecipe(Recipes newRecipe)
        {
            if (newRecipe == null || string.IsNullOrEmpty(newRecipe.UserId))
            {
                return false; // חסר מזהה משתמש
            }

            bool isAdded = false;
            try
            {
                this.dbContext.OpenConnection();
                isAdded = uOWRepository.RecipeRepository.Insert(newRecipe);
                if (isAdded && newRecipe.Ingredients != null && newRecipe.Ingredients.Count > 0)
                {
                    int newRecipeId = uOWRepository.RecipeRepository.GetLastInsertedId();
                    foreach (IngredientAmount item in newRecipe.Ingredients)
                    {
                        uOWRepository.RecipeRepository.InsertRecipeIngredient(newRecipeId, item);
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
            return isAdded;
        }
        [HttpPost]
        public bool? LikeRecipe(string userId, int recipeId)
        {
            if (string.IsNullOrEmpty(userId) || recipeId <= 0)
            {
                return false;
            }

            bool isLiked = false;
            try
            {
                this.dbContext.OpenConnection();
                LikedRecipe newLike = new LikedRecipe
                {
                    UserId = userId,
                    RecipeId = recipeId
                };
                isLiked = uOWRepository.LikedRecipeRepository.Insert(newLike);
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
            return isLiked;
        }
        [HttpGet]
        public List<Recipes> GetLikedRecipes(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }

            List<Recipes> likedRecipes = null;
            try
            {
                this.dbContext.OpenConnection();
                likedRecipes = uOWRepository.RecipeRepository.GetLikedRecipesByUserId(userId);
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
            return likedRecipes;
        }
        [HttpPost]
        public bool RateRecipe(Rating newRating)
        {
            if (newRating == null || string.IsNullOrEmpty(newRating.UserId) || newRating.RecipeId <= 0)
            {
                return false;
            }

            bool isRated = false;
            try
            {
                this.dbContext.OpenConnection();
                isRated = uOWRepository.RatingRepository.Insert(newRating);
            }
            catch (Exception ex)
            {
                string error = ex.Message;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
            return isRated;
        }
        [HttpPost]
        public int AddIngredient(Ingredient newIngredient)
        {
            if (newIngredient == null || string.IsNullOrWhiteSpace(newIngredient.IngredientName))
            {
                return 0;
            }

            try
            {
                this.dbContext.OpenConnection();
                int existingId = uOWRepository.IngredientRepository.GetIngredientIdByName(newIngredient.IngredientName);
                if (existingId > 0)
                {
                    return existingId;
                }
                bool isAdded = uOWRepository.IngredientRepository.Insert(newIngredient);
                if (isAdded)
                {
                    return uOWRepository.IngredientRepository.GetLastInsertedId();
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                return -1;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
            return 0;
        }
        [HttpGet]
        public CreateRecipeViewModel GetCreateRecipeViewModel()
        {
            CreateRecipeViewModel viewModel = new CreateRecipeViewModel();
            try
            {
                this.dbContext.OpenConnection();
                viewModel.AvailableCategories = uOWRepository.CatagoriesRepository.SelectAll();
                viewModel.Ingredients = uOWRepository.IngredientRepository.SelectAll();
                viewModel.AvailableUnits = uOWRepository.UnitRepository.SelectAll();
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
            return viewModel;
        }
        [HttpPost]
        public bool UnlikeRecipe(string userId, int recipeId)
        {
            if (string.IsNullOrEmpty(userId) || recipeId <= 0)
            {
                return false;
            }

            try
            {
                this.dbContext.OpenConnection();
                return uOWRepository.LikedRecipeRepository.DeleteLike(userId, recipeId);
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                return false;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
        [HttpGet]
        public List<Recipes> GetMyRecipes(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }

            try
            {
                this.dbContext.OpenConnection();
                return uOWRepository.RecipeRepository.GetRecipesByUserId(userId);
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
        }
        [HttpPost]
        public bool DeleteMyRecipe(string userId, int recipeId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return false;
            }

            try
            {
                this.dbContext.OpenConnection();
                Recipes recipe = uOWRepository.RecipeRepository.Select(recipeId);
                if (recipe == null || recipe.UserId != userId)
                {
                    return false;
                }
                return uOWRepository.RecipeRepository.AdminDelete(recipeId);
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                return false;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
        [HttpPost]
        public bool UpdateProfile(User updatedUser)
        {
            if (updatedUser == null || string.IsNullOrEmpty(updatedUser.UserId))
            {
                return false;
            }

            try
            {
                this.dbContext.OpenConnection();
                return uOWRepository.UserRepository.Update(updatedUser);
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                return false;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
    }
}
