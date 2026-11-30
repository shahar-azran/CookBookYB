using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_Library.Models
{
    public class IngredientAmount : Ingredient
    {
        public double Amount { get; set; }

        public int UnitId { get; set; }
        public IngredientAmount() { }

        public IngredientAmount(double amount, int unitId)
        {
            Amount = amount;
            UnitId = unitId;
        }
    }
}