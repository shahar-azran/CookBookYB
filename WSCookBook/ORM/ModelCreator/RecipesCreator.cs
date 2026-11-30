using System.Data;
using DTO_Library.Models;
namespace WSCookBook.ORM.ModelCreator
{
    public class RecipesCreator : I_ModelCreator<Recipes>
    {
        public Recipes CreateModel(IDataReader dataReader)
        {
            Recipes recipes = new Recipes();
            {
                recipes.RecipeId = Convert.ToInt16(dataReader["RecipeId"]);
                recipes.RecipesName = Convert.ToString(dataReader["RecipesName"]);
                recipes.UserId = Convert.ToString(dataReader["UserId"]);
                recipes.CatId = Convert.ToInt16(dataReader["CatId"]);
                recipes.PreperationMethod = Convert.ToString(dataReader["PreperationMethod"]);
                recipes.DishPhoto = Convert.ToString(dataReader["DishPhoto"]);
            }
            return recipes;
        }
    }
}
