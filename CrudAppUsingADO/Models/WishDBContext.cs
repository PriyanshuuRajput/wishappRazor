using Microsoft.Data.SqlClient;

using System.Data;


namespace CrudAppUsingADO.Models
{
    public class WishDBContext
    {
        private readonly string _connectionString;

        public WishDBContext(string? connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException(nameof(connectionString), "Connection string cannot be null or empty.");

            _connectionString = connectionString;
        }

        // Get all wishes
        public List<Wish> GetAllWishes()
        {
            List<Wish> wishList = new List<Wish>();

            using (SqlConnection con = new(_connectionString))
            {
                try
                {
                    using (SqlCommand cmd = new("spGetAllWishes", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        con.Open();

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                Wish wish = new Wish
                                {
                                    Id = rdr["Id"] != DBNull.Value ? Convert.ToInt32(rdr["Id"]) : 0,
                                    Title = rdr["Title"]?.ToString() ?? string.Empty,
                                    Description = rdr["Description"]?.ToString() ?? string.Empty,
                                    DueDate = rdr["DueDate"] != DBNull.Value ? Convert.ToDateTime(rdr["DueDate"]) : default,
                                    Status = rdr["Status"] != DBNull.Value ? Convert.ToInt32(rdr["Status"]) : 0
                                };

                                wishList.Add(wish);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(" Error: " + ex.Message);
                }
            }

            return wishList;
        }

        //  Add Wish
        public bool AddWish(Wish wish)
        {
            try
            {
                using (SqlConnection con = new(_connectionString))
                {
                    using (SqlCommand cmd = new("spAddWish", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Title", wish.Title);
                        cmd.Parameters.AddWithValue("@Description", (object?)wish.Description ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DueDate", wish.DueDate);
                        cmd.Parameters.AddWithValue("@Status", wish.Status);

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Error in AddWish: " + ex.Message);
                return false;
            }
        }

        // Update Wish
        public bool UpdateWish(Wish wish)
        {
            try
            {
                using (SqlConnection con = new(_connectionString))
                {
                    using (SqlCommand cmd = new("spUpdateWish", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", wish.Id);
                        cmd.Parameters.AddWithValue("@Title", wish.Title);
                        cmd.Parameters.AddWithValue("@Description", (object?)wish.Description ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DueDate", wish.DueDate);
                        cmd.Parameters.AddWithValue("@Status", wish.Status);


                        con.Open();
                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Error in AddWish: " + ex.Message);
                return false;
            }
        }




            // Delete Wish
            public bool DeleteWish(int Id)
        {
            try
            {
                using (SqlConnection con = new(_connectionString))
                {
                    using (SqlCommand cmd = new("spDeleteWish", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", Id);

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Error in DeleteWish: " + ex.Message);
                return false;
            }
        }
      

    }

}

