using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using DTO_Library.Models;
using WSCookBook.ORM.ModelCreator;
namespace WSCookBook.ORM.Repositories
{
    public class RatingRepository : Repository, I_Repository<Rating>
    {
        public RatingRepository(DBContext dBContext, UOWModelCreator modelCreator) : base(dBContext, modelCreator)
        {
        }

        public bool Delete(string id)
        {
            string sql = $"DELETE FROM Ratings WHERE RatingId = '{id}'";
            return this.dBContext.ChangeData(sql) > 0;
        }

        public bool Insert(Rating rating)
        {
            string sql = $@"INSERT INTO Ratings (UserId, RecipeId, Score, [Comment]) " +
                         $@"VALUES (@UserId, @RecipeId, @Score, @Comment)";

            this.dBContext.AddParameter("@UserId", rating.UserId);
            this.dBContext.AddParameter("@RecipeId", rating.RecipeId);
            this.dBContext.AddParameter("@Score", rating.Score);
            this.dBContext.AddParameter("@Comment", rating.Comment);

            return this.dBContext.ChangeData(sql) > 0;
        }

        public Rating Select(string id)
        {
            string sql = $"SELECT * FROM Ratings WHERE RatingId = {id}";
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                reader.Read();
                return this.modelCreator.RatingCreator.CreateModel(reader);
            }
            return null;
        }

        public List<Rating> SelectAll()
        {
            List<Rating> ratings = new List<Rating>();
            string sql = $"SELECT * FROM Ratings";
            using (IDataReader reader = this.dBContext.Select(sql))
            {
                while (reader.Read())
                {
                    ratings.Add(this.modelCreator.RatingCreator.CreateModel(reader));
                }
            }
            return ratings;
        }

        public bool Update(Rating item)
        {
            string sql = $"UPDATE Ratings SET UserId = @UserId, RecipeId = @RecipeId, RatingValue = @RatingValue WHERE RatingId = @RatingId";
            this.dBContext.AddParameter("@RatingId", item.RatingID);
            this.dBContext.AddParameter("@UserId", item.UserId);
            this.dBContext.AddParameter("@RecipeId", item.RecipeId);
            this.dBContext.AddParameter("@RatingValue", item.Score);
            return this.dBContext.ChangeData(sql) > 0;
        }

        public List<Rating> GetRatingsByRecipeId(int recipeId)
        {
            List<Rating> ratingsList = new List<Rating>();

            string sql = $@"SELECT Ratings.RatingId, Ratings.UserId, Ratings.RecipeId, Ratings.Comment, Ratings.Score FROM Ratings WHERE Ratings.RecipeId = {recipeId}";

            using (IDataReader reader = this.dBContext.Select(sql))
            {
                while (reader.Read())
                {
                    Rating rating = new Rating
                    {
                        RatingID = Convert.ToInt16(reader["RatingID"]),
                        UserId = Convert.ToString(reader["UserId"]),
                        RecipeId = Convert.ToInt16(reader["RecipeId"]),
                        Score = Convert.ToInt16(reader["Score"]),
                        Comment = reader["Comment"].ToString()
                    };

                    ratingsList.Add(rating);
                }
            }

            return ratingsList;
        }
    }
}
