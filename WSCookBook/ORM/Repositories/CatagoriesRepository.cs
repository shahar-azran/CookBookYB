using DTO_Library.Models;
using System;
using System.Collections.Generic;
using System.Data;
using WSCookBook.ORM.ModelCreator;
using WSCookBook.ORM.Repositories;
namespace WSCookBook.ORM.Repositories
{
    public class CatagoriesRepository : Repository, I_Repository<Catagories>
    {
        public CatagoriesRepository(DBContext dBContext, UOWModelCreator modelCreator) : base(dBContext, modelCreator)
        {
        }

        public bool Delete(string id)
        {
            string sql = $"DELETE FROM Catagories WHERE CatId = {id}";
            return this.dBContext.ChangeData(sql) > 0;
        }

        public bool Insert(Catagories obj)
        {
            string sql = "INSERT INTO Catagories (CatagoryName) VALUES (@CatagoryName)";
            this.dBContext.AddParameter("@CatagoryName", obj.CatagoryName);
            return this.dBContext.ChangeData(sql) > 0;
        }

        public Catagories Select(int id)
        {
            string sql = @$"SELECT Catagories.CatId, Catagories.CatagoryName FROM Catagories WHERE Catagories.CatId = {id}";
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                reader.Read();
                return this.modelCreator.CatagoriesCreator.CreateModel(reader);
            }
            return null;
        }

        public List<Catagories> SelectAll()
        {
            List<Catagories> catagoriesList = new List<Catagories>();
            string sql = $"SELECT * FROM Catagories";
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                while (reader.Read())
                {
                    catagoriesList.Add(this.modelCreator.CatagoriesCreator.CreateModel(reader));
                }
            }
            return catagoriesList;
        }

        public bool Update(Catagories item)
        {
            string sql = "UPDATE Catagories SET CatagoryName = @CatagoryName WHERE CatId = @CatId";
            this.dBContext.AddParameter("@CatagoryName", item.CatagoryName);
            this.dBContext.AddParameter("@CatId", item.CatId);
            return this.dBContext.ChangeData(sql) > 0;
        }

        Catagories I_Repository<Catagories>.Select(string id)
        {
            string sql = $"SELECT * FROM Catagories WHERE CatagoryId = @CatagoryId";
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                reader.Read();
                return this.modelCreator.CatagoriesCreator.CreateModel(reader);
            }
            return null;
        }
    }
}
