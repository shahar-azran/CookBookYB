using DTO_Library.Models;
using System;
using System.Collections.Generic;
using System.Data;
using WSCookBook.ORM.ModelCreator;
namespace WSCookBook.ORM.Repositories
{
    public class RecipeRepository : Repository, I_Repository<Recipes>
    {
        int allRecipes;

        public int AllRecipes
        {
            get { return allRecipes; }
        }
        public RecipeRepository(DBContext dBContext, UOWModelCreator modelCreator) : base(dBContext, modelCreator)
        {
        }
        public bool Delete(string id)
        {
            string sql = $"DELETE FROM Recipes WHERE RecipeId = {id}";
            return this.dBContext.ChangeData(sql) > 0;
        }

        public bool Insert(Recipes recipe)
        {
            string sql = "INSERT INTO Recipes (UserId, CatId, RecipesName, PreperationMethod, DishPhoto) VALUES (@UserId, @CatId, @RecipesName, @PreperationMethod, @DishPhoto)";

            this.dBContext.AddParameter("@UserId", recipe.UserId);
            this.dBContext.AddParameter("@CatId", recipe.CatId);
            this.dBContext.AddParameter("@RecipesName", recipe.RecipesName);
            this.dBContext.AddParameter("@PreperationMethod", recipe.PreperationMethod);
            this.dBContext.AddParameter("@DishPhoto", recipe.DishPhoto);

            return this.dBContext.ChangeData(sql) > 0;
        }

        public Recipes Select(int id)
        {
            string sql = $"SELECT * FROM Recipes WHERE RecipeId = {id}";
            this.dBContext.AddParameter("@RecipeId", id);

            using (IDataReader reader = this.dBContext.Select(sql))
            {
                if (reader.Read())
                {
                    return this.modelCreator.RecipesCreator.CreateModel(reader);
                }
            }
            return null;
        }

        public List<Recipes> SelectAll()
        {
            List<Recipes> recipes = new List<Recipes>();
            string sql = $"SELECT * FROM Recipes";
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                while (reader.Read())
                {
                    recipes.Add(this.modelCreator.RecipesCreator.CreateModel(reader));
                }
            }
            return recipes;
        }

        public bool Update(Recipes item)
        {
            string sql = $"UPDATE Recipes SET UserId = @UserId, CatId = @CatId, RecipesName = @RecipesName, PreperationMethod = @PreperationMethod, DishPhoto = @DishPhoto WHERE RecipeId = @RecipeId";
            this.dBContext.AddParameter("@RecipeId", item.RecipeId);
            this.dBContext.AddParameter("@UserId", item.UserId);
            this.dBContext.AddParameter("@CatId", item.CatId);
            this.dBContext.AddParameter("@RecipesName", item.RecipesName);
            this.dBContext.AddParameter("@PreperationMethod", item.PreperationMethod);
            this.dBContext.AddParameter("@DishPhoto", item.DishPhoto);
            return this.dBContext.ChangeData(sql) > 0;
        }

        internal List<Recipes> GetRecipeByPage(int page, int recipesPerPage)
        {
            List<Recipes> recipes = this.SelectAll();
            this.allRecipes = recipes.Count;
            return recipes.Skip<Recipes>((page - 1) * recipesPerPage).Take(recipesPerPage).ToList<Recipes>();
        }

        internal List<Recipes> AllRecipesByCatagory(int currentCatId, int page, int recipesPerPage)
        {
            List<Recipes> recipes = new List<Recipes>();
            string sql = $"SELECT * FROM Recipes WHERE CatId = {currentCatId}";
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                while (reader.Read())
                {
                    recipes.Add(this.modelCreator.RecipesCreator.CreateModel(reader));
                }
            }
            this.allRecipes = recipes.Count;
            return recipes.Skip((page - 1) * recipesPerPage).Take(recipesPerPage).ToList();
        }

        public List<Recipes> GetRecipesByUserId(string userId)
        {
            List<Recipes> recipes = new List<Recipes>();
            string sql = "SELECT * FROM Recipes WHERE UserId = @UserId";
            this.dBContext.AddParameter("@UserId", userId);
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                while (reader.Read())
                {
                    recipes.Add(this.modelCreator.RecipesCreator.CreateModel(reader));
                }
            }
            return recipes;
        }

        public List<Recipes> GetLikedRecipesByUserId(string userId)
        {
            List<Recipes> recipes = new List<Recipes>();
            string sql = $@"SELECT Recipes.* FROM Recipes " +
                         $@"INNER JOIN LikedRecipes ON Recipes.RecipeId = LikedRecipes.RecipeId " +
                         $@"WHERE LikedRecipes.UserId = '{userId}'";
            this.dBContext.AddParameter("@UserId", userId);
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                while (reader.Read())
                {
                    recipes.Add(this.modelCreator.RecipesCreator.CreateModel(reader));
                }
            }
            return recipes;
        }
        Recipes I_Repository<Recipes>.Select(string id)
        {
            string sql = $"SELECT * FROM Recipes WHERE RecipeId = @RecipeId";
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                reader.Read();
                return this.modelCreator.RecipesCreator.CreateModel(reader);
            }
            return null;
        }
        public bool InsertRecipeIngredient(int recipeId, IngredientAmount item)
        {
            string sql = "INSERT INTO RecipeIngredients (RecipeId, IngredientId, Amount, UnitId) VALUES (@RecipeId, @IngredientId, @Amount, @UnitId)";
            this.dBContext.AddParameter("@RecipeId", recipeId);
            this.dBContext.AddParameter("@IngredientId", item.IngredientID);
            this.dBContext.AddParameter("@Amount", item.Amount);
            this.dBContext.AddParameter("@UnitId", item.UnitId);

            return this.dBContext.ChangeData(sql) > 0;
        }

        public bool AdminDelete(int id)
        {
            // 1. מחיקת הרשומות המקושרות למתכון
            string sqlIngredients = $@"DELETE FROM RecipeIngredients WHERE RecipeId = {id}";
            this.dBContext.AddParameter("@RecipeId", id);
            this.dBContext.ChangeData(sqlIngredients);

            string sqlRatings = $@"DELETE FROM Ratings WHERE RecipeId = {id}";
            this.dBContext.AddParameter("@RecipeId", id);
            this.dBContext.ChangeData(sqlRatings);

            string sqlLikes = $@"DELETE FROM LikedRecipes WHERE RecipeId = {id}";
            this.dBContext.AddParameter("@RecipeId", id);
            this.dBContext.ChangeData(sqlLikes);

            // 2. מחיקת המתכון עצמו
            string sql = $@"DELETE FROM Recipes WHERE RecipeId = {id}";
            this.dBContext.AddParameter("@RecipeId", id);
            return this.dBContext.ChangeData(sql) > 0;
        }

        public int GetLastInsertedId()
        {
            string sql = "SELECT * FROM Recipes";
            int lastId = 0;
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                while (reader.Read())
                {
                    lastId = Convert.ToInt32(reader["RecipeId"]);
                }
            }
            return lastId;
        }
    }
}
