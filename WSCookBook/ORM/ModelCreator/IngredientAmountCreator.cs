using System.Data;
using DTO_Library.Models;
namespace WSCookBook.ORM.ModelCreator
{
    public class IngredientAmountCreator : I_ModelCreator<IngredientAmount>
    {
        public IngredientAmount CreateModel(IDataReader reader)
        {
            IngredientAmount ingredientAmount = new IngredientAmount()
            {
                Amount = Convert.ToDouble(reader["Amount"]),
                IngredientID = Convert.ToInt16(reader["IngredientID"]),
                IngredientName = Convert.ToString(reader["IngredientName"]),
                UnitId = Convert.ToInt16(reader["UnitId"])
            };
            
            return ingredientAmount;
        }
    }
}
