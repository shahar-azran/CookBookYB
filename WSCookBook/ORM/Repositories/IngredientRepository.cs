using System;
using System.Collections.Generic;
using System.Data;
using DTO_Library.Models;
using WSCookBook.ORM.ModelCreator;

namespace WSCookBook.ORM.Repositories
{
    public class IngredientRepository : Repository, I_Repository<Ingredient>
    {
        public IngredientRepository(DBContext dBContext, UOWModelCreator modelCreator) : base(dBContext, modelCreator)
        {
        }

        public bool Delete(string id)
        {
            string sql = $"DELETE FROM Ingredient WHERE IngredientId = {id}";
            return this.dBContext.ChangeData(sql) > 0;
        }

        public bool Insert(Ingredient ingredient)
        {
            string sql = "INSERT INTO Ingredient (IngredientName) VALUES (@IngredientName)";
            this.dBContext.AddParameter("@IngredientName", ingredient.IngredientName);
            return this.dBContext.ChangeData(sql) > 0;
        }

        public Ingredient Select(int id)
        {
            string sql = $"SELECT * FROM Ingredient WHERE IngredientId = {id}";
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                if (reader.Read())
                {
                    return this.modelCreator.IngredientCreator.CreateModel(reader);
                }
            }
            return null;
        }

        public List<Ingredient> SelectAll()
        {
            List<Ingredient> ingredients = new List<Ingredient>();
            string sql = "SELECT * FROM Ingredient";
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                while (reader.Read())
                {
                    ingredients.Add(this.modelCreator.IngredientCreator.CreateModel(reader));
                }
            }
            return ingredients;
        }

        public bool Update(Ingredient item)
        {
            string sql = "UPDATE Ingredient SET IngredientName = @IngredientName WHERE IngredientId = @IngredientId";
            this.dBContext.AddParameter("@IngredientName", item.IngredientName);
            this.dBContext.AddParameter("@IngredientId", item.IngredientID);
            return this.dBContext.ChangeData(sql) > 0;
        }

        public int GetIngredientIdByName(string name)
        {
            string sql = "SELECT * FROM Ingredient";
            int foundId = 0;
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                while (reader.Read())
                {
                    if (reader["IngredientName"].ToString().Trim().Equals(name.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        foundId = Convert.ToInt32(reader["IngredientId"]);
                    }
                }
            }
            return foundId;
        }

        public int GetLastInsertedId()
        {
            string sql = "SELECT * FROM Ingredient";
            int lastId = 0;
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                while (reader.Read())
                {
                    lastId = Convert.ToInt32(reader["IngredientId"]);
                }
            }
            return lastId;
        }

        public List<IngredientAmount> GetIngredientsByRecipeId(int recipeId)
        {
            List<IngredientAmount> ingredients = new List<IngredientAmount>();
            string sql = $@"SELECT
                              Ingredient.IngredientId,
                              Ingredient.IngredientName,
                              RecipeIngredients.RecipeId,
                              RecipeIngredients.Amount,
                              RecipeIngredients.UnitId
                           FROM
                              Ingredient
                           INNER JOIN
                              RecipeIngredients ON Ingredient.IngredientId = RecipeIngredients.IngredientId
                           WHERE
                              RecipeIngredients.RecipeId = {recipeId};";
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                while (reader.Read())
                {
                    ingredients.Add(this.modelCreator.IngredientAmountCreator.CreateModel(reader));
                }
            }
            return ingredients;
        }

        Ingredient I_Repository<Ingredient>.Select(string id)
        {
            string sql = $"SELECT * FROM Ingredient WHERE IngredientId = {id}";
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                if (reader.Read())
                {
                    return this.modelCreator.IngredientCreator.CreateModel(reader);
                }
            }
            return null;
        }
    }
}