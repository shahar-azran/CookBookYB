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
    public class AdminController : ControllerBase
    {
        DBContext dbContext;
        UOWRepository uOWRepository;
        UOWModelCreator uOWModelCreator;

        public AdminController()
        {
            this.dbContext = new DBContext();
            this.uOWModelCreator = new UOWModelCreator();
            this.uOWRepository = new UOWRepository(this.dbContext, this.uOWModelCreator);
        }

        [HttpPost]
        public bool DeleteRecipe(string adminId, int recipeId)
        {
            bool isDeleted = false;
            try
            {
                this.dbContext.OpenConnection();
                if (!this.uOWRepository.UserRepository.IsUserAdmin(adminId))
                {
                    return false;
                }
                isDeleted = this.uOWRepository.RecipeRepository.AdminDelete(recipeId);
            }
            catch (Exception ex)
            {
                string error = ex.Message;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
            return isDeleted;
        }
        [HttpPost]
        public bool MakeAdmin(string userId)
        {
            try
            {
                this.dbContext.OpenConnection();
                if (this.uOWRepository.UserRepository.IsUserAdmin(userId)) return true;
                return this.uOWRepository.UserRepository.MakeAdmin(userId);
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
        public bool AddCategory(Catagories category)
        {
            try
            {
                this.dbContext.OpenConnection();
                return this.uOWRepository.CatagoriesRepository.Insert(category);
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
        public bool DeleteCategory(string catId)
        {
            try
            {
                this.dbContext.OpenConnection();
                return this.uOWRepository.CatagoriesRepository.Delete(catId);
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
        public bool UpdateCategory(Catagories category)
        {
            try
            {
                this.dbContext.OpenConnection();
                return this.uOWRepository.CatagoriesRepository.Update(category);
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
        public bool DeleteIngredient(string ingredientId)
        {
            try
            {
                this.dbContext.OpenConnection();
                return this.uOWRepository.IngredientRepository.Delete(ingredientId);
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
        public bool UpdateIngredient(Ingredient ingredient)
        {
            try
            {
                this.dbContext.OpenConnection();
                return this.uOWRepository.IngredientRepository.Update(ingredient);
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
        public bool AddUnit(Unit unit)
        {
            try
            {
                this.dbContext.OpenConnection();
                return this.uOWRepository.UnitRepository.Insert(unit);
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
        public bool DeleteUnit(string unitId)
        {
            try
            {
                this.dbContext.OpenConnection();
                return this.uOWRepository.UnitRepository.Delete(unitId);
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
        public bool UpdateUnit(Unit unit)
        {
            try
            {
                this.dbContext.OpenConnection();
                return this.uOWRepository.UnitRepository.Update(unit);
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
