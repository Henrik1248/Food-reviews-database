using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace FoodReviewsDatabase
{
    internal class Database
    {
        
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\FoodReviewsDatabase.mdf;Integrated Security=True";                     //to connect to the database
        public List<Restaurant> SearchRestaurants(string restaurantName)
        {
            List<Restaurant> restaurants = new List<Restaurant>();
            SqlConnection RestaurantsSqlConnection = new SqlConnection(connectionString);
            using (RestaurantsSqlConnection)
            {
                RestaurantsSqlConnection.Open();
                using (SqlCommand searchRestaurantsCmd = new SqlCommand($"SELECT Restaurants.RestaurantID, RestaurantName, RestaurantRating, Tags.TagID, Tags.TagName FROM Restaurants INNER JOIN RestaurantTags On Restaurants.RestaurantID = RestaurantTags.RestaurantID INNER JOIN Tags ON RestaurantTags.TagID = Tags.TagID WHERE RestaurantName LIKE '%' + @Restaurant + '%' ORDER BY RestaurantName ASC", RestaurantsSqlConnection))     //getting all the information like name and tags about the selected restaurant that matches the restaurant search
                {
                    SqlParameter sqlParameterRestaurant = new SqlParameter("@Restaurant", restaurantName);    //passing in the restaurant name to the sql command
                    searchRestaurantsCmd.Parameters.Add(sqlParameterRestaurant);     //adding it to the command
                    SqlDataReader dataReader = searchRestaurantsCmd.ExecuteReader();         //run the command
                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            bool repeatedRestaurant = false;

                            int foundRestaurantID = int.Parse(dataReader[0].ToString());
                            string foundRestaurantName = dataReader[1].ToString();
                            int foundRestaurantRating = int.Parse(dataReader[2].ToString());
                            int foundTagID = int.Parse(dataReader[3].ToString());
                            string foundTagName = dataReader[4].ToString();                        //storing the values read from the database into variables

                            foreach (Restaurant restaurant in restaurants)
                            {
                                if (restaurant.RestaurantName == foundRestaurantName)      //checking if the restaurant has been read before
                                {
                                    restaurant.RestaurantTags.Add(new Tag(foundTagID, foundTagName));
                                    repeatedRestaurant = true;
                                    break;                                                                //if so add the current tag to the list of tags of that restaurant
                                }
                            }
                            if (!repeatedRestaurant)
                            {
                                restaurants.Add(new Restaurant(foundRestaurantID, foundRestaurantName, foundRestaurantRating, new List<Tag>() { new Tag(foundTagID, foundTagName) }));       //otherwise create a new restaurant object for that restaurant and add it to the restaurants list
                            }
                        }
                    }
                    dataReader.Close();
                }
                RestaurantsSqlConnection.Close();
            }
            return restaurants;     //return the list of found restaurants
        }
        public List<Review> GetRestaurantReviews(int restaurantID, string orderBy)
        {
            List<Review> restaurantReviews = new List<Review>();
            SqlConnection RestaurantReviewsSqlConnection = new SqlConnection(connectionString);
            using (RestaurantReviewsSqlConnection)
            {
                SqlCommand searchRestaurantReviewsCmd;
                RestaurantReviewsSqlConnection.Open();
                if (orderBy == "Rating Descending")
                {
                    searchRestaurantReviewsCmd = new SqlCommand($"SELECT *  FROM Reviews WHERE RestaurantID = @RestaurantID ORDER BY ReviewRating DESC", RestaurantReviewsSqlConnection);
                }
                else if (orderBy == "Rating Ascending")
                {
                    searchRestaurantReviewsCmd = new SqlCommand($"SELECT *  FROM Reviews WHERE RestaurantID = @RestaurantID ORDER BY ReviewRating ASC", RestaurantReviewsSqlConnection);
                }
                else if (orderBy == "Date New -> Old")
                {
                    searchRestaurantReviewsCmd = new SqlCommand($"SELECT *  FROM Reviews WHERE RestaurantID = @RestaurantID ORDER BY ReviewDate DESC", RestaurantReviewsSqlConnection);
                }
                else if (orderBy == "Date Old -> New")
                {
                    searchRestaurantReviewsCmd = new SqlCommand($"SELECT *  FROM Reviews WHERE RestaurantID = @RestaurantID ORDER BY ReviewDate ASC", RestaurantReviewsSqlConnection);      //getting the reviews of the selected restaurant (with the matching restaurant ID) ordered by the selected filter
                }
                else
                {
                    searchRestaurantReviewsCmd = new SqlCommand($"SELECT *  FROM Reviews WHERE RestaurantID = @RestaurantID", RestaurantReviewsSqlConnection);     //fail safe just in case there is no selected filter for some reason
                }

                using (searchRestaurantReviewsCmd)
                {
                    SqlParameter sqlParameterRestaurantReviews = new SqlParameter("@RestaurantID", restaurantID);
                    searchRestaurantReviewsCmd.Parameters.Add(sqlParameterRestaurantReviews);     //adding the values to the sql command
                    SqlDataReader dataReader = searchRestaurantReviewsCmd.ExecuteReader();      //run the command
                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            int foundReviewID = int.Parse(dataReader[0].ToString());
                            int foundUserID = int.Parse(dataReader[1].ToString());
                            int foundRestaurantID = int.Parse(dataReader[2].ToString());
                            DateTime foundRestaurantDate = DateTime.Parse(dataReader[3].ToString());
                            int foundReviewRating = int.Parse(dataReader[4].ToString());
                            string foundReviewDescription = dataReader[5].ToString();

                            restaurantReviews.Add(new Review(foundReviewID, foundUserID, foundRestaurantID, foundRestaurantDate, foundReviewRating, foundReviewDescription));     //creating a review object for that review and adding it to the list of reviews
                        }
                    }
                    dataReader.Close();
                }
                RestaurantReviewsSqlConnection.Close();
            }
            return restaurantReviews;
        }
        public User CheckLoginDetails(string email)
        {
            SqlConnection userSqlConnection = new SqlConnection(connectionString);
            using (userSqlConnection)
            {
                userSqlConnection.Open();
                using (SqlCommand searchUsersCmd = new SqlCommand("SELECT * FROM Users WHERE Email = @Email", userSqlConnection))     //get all the information about the user with the matching E-mail
                {
                    SqlParameter sqlParameterSearchUsers = new SqlParameter("@Email", email);
                    searchUsersCmd.Parameters.Add(sqlParameterSearchUsers);        //adding the values to the command
                    SqlDataReader dataReader = searchUsersCmd.ExecuteReader();     //run the command
                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            int foundUserID = int.Parse(dataReader[0].ToString());
                            string foundEmail = dataReader[1].ToString();
                            string foundPassword = dataReader[2].ToString();
                            string foundFirstName = dataReader[3].ToString();
                            string foundLastName = dataReader[4].ToString();

                            User user = new User(foundUserID, foundEmail, foundPassword, foundFirstName, foundLastName);       //creating a user object with the matching E-mail

                            return user;
                        }
                    }
                    dataReader.Close();
                }
                userSqlConnection.Close();
            }
            return null;
        }
        public void LeaveReview(int rating, string description, Restaurant restaurant, User user)
        {
            DateTime date = (DateTime.Now);           //getting the date for the information to add the review
            SqlConnection leaveReviewSqlConnection = new SqlConnection(connectionString);
            using (leaveReviewSqlConnection)
            {
                leaveReviewSqlConnection.Open();
                using (SqlCommand leaveReviewCmd = new SqlCommand("INSERT INTO Reviews VALUES (@UserID, @RestaurantID, @Date, @Rating, @Description )", leaveReviewSqlConnection))    //adding the review to the database
                {
                    SqlParameter sqlParameterUser = new SqlParameter("@UserID", user.UserID);
                    SqlParameter sqlParameterRestaurant = new SqlParameter("@RestaurantID", restaurant.RestaurantID);
                    SqlParameter sqlParameterDate = new SqlParameter("@Date", date);
                    SqlParameter sqlParamaterRating = new SqlParameter("@Rating", rating);
                    SqlParameter sqlParameterDescription = new SqlParameter("@Description", description);
                    leaveReviewCmd.Parameters.Add(sqlParameterUser);
                    leaveReviewCmd.Parameters.Add(sqlParameterRestaurant);
                    leaveReviewCmd.Parameters.Add(sqlParamaterRating);
                    leaveReviewCmd.Parameters.Add(sqlParameterDescription);
                    leaveReviewCmd.Parameters.Add(sqlParameterDate);               //adding the values/information to the sql command    

                    leaveReviewCmd.ExecuteNonQuery();      //run the command
                }
                leaveReviewSqlConnection.Close();
            }
        }
        public void DeleteCurrentReview(int reviewID)
        {
            SqlConnection deleteReviewConnection = new SqlConnection(connectionString);
            using (deleteReviewConnection)
            {
                deleteReviewConnection.Open();
                using (SqlCommand deleteReviewCmd = new SqlCommand("DELETE FROM Reviews WHERE ReviewID = @ReviewID", deleteReviewConnection))     //deleting the review with the matching review ID
                {
                    SqlParameter deleteReviewParameter = new SqlParameter("@ReviewID", reviewID);
                    deleteReviewCmd.Parameters.Add(deleteReviewParameter);

                    deleteReviewCmd.ExecuteNonQuery();     //run the command
                }
                deleteReviewConnection.Close();
            }
        }
        public void UpdateReview(int rating, string description, Review review)
        {
            SqlConnection updateReviewConnection = new SqlConnection(connectionString);
            using (updateReviewConnection)
            {
                updateReviewConnection.Open();
                using (SqlCommand updateReviewCmd = new SqlCommand("UPDATE Reviews SET ReviewRating = @Rating, ReviewDescription = @Description WHERE ReviewID = @ReviewID", updateReviewConnection))     //updating the review with the matching review ID using the new information about the review
                {
                    SqlParameter sqlParameterRating = new SqlParameter("@Rating", rating);
                    SqlParameter sqlParameterDescription = new SqlParameter("@Description", description);
                    SqlParameter sqlParamaterID = new SqlParameter("@ReviewID", review.ReviewID);
                    updateReviewCmd.Parameters.Add(sqlParameterRating);
                    updateReviewCmd.Parameters.Add(sqlParameterDescription); 
                    updateReviewCmd.Parameters.Add(sqlParamaterID);                              //adding the values to the sql command

                    updateReviewCmd.ExecuteNonQuery();      //run the command
                }
                updateReviewConnection.Close();
            }
        }
        public List<Review> GetReviewsWithFilter(int restaurantID, string orderBy, DateTime afterDate, DateTime beforeDate)
        {
            List<Review> restaurantReviews = new List<Review>();
            SqlConnection RestaurantReviewsSqlConnection = new SqlConnection(connectionString);
            using (RestaurantReviewsSqlConnection)
            {
                SqlCommand searchRestaurantReviewsCmd;
                RestaurantReviewsSqlConnection.Open();
                if (orderBy == "Rating Descending")
                {
                    searchRestaurantReviewsCmd = new SqlCommand($"SELECT *  FROM Reviews WHERE (RestaurantID = @RestaurantID and ReviewDate Between @afterDate and @beforeDate) ORDER BY ReviewRating DESC", RestaurantReviewsSqlConnection);
                }
                else if (orderBy == "Rating Ascending")
                {
                    searchRestaurantReviewsCmd = new SqlCommand($"SELECT *  FROM Reviews WHERE (RestaurantID = @RestaurantID and ReviewDate Between @afterDate and @beforeDate) ORDER BY ReviewRating ASC", RestaurantReviewsSqlConnection);
                }
                else if (orderBy == "Date New -> Old")
                {
                    searchRestaurantReviewsCmd = new SqlCommand($"SELECT *  FROM Reviews WHERE (RestaurantID = @RestaurantID and ReviewDate Between @afterDate and @beforeDate) ORDER BY ReviewDate DESC", RestaurantReviewsSqlConnection);
                }
                else if (orderBy == "Date Old -> New")
                {
                    searchRestaurantReviewsCmd = new SqlCommand($"SELECT *  FROM Reviews WHERE (RestaurantID = @RestaurantID and ReviewDate Between @afterDate and @beforeDate) ORDER BY ReviewDate ASC", RestaurantReviewsSqlConnection);       //getting the specific reviews of the selected restaurant with the matching restaurant ID between the selected date ranges and ordered by the selected filter
                }
                else
                {
                    searchRestaurantReviewsCmd = new SqlCommand($"SELECT *  FROM Reviews WHERE (RestaurantID = @RestaurantID and ReviewDate Between @afterDate and @beforeDate)", RestaurantReviewsSqlConnection);    //fail safe, getting reviews between the selected dates just in case there is no selected filter
                }

                using (searchRestaurantReviewsCmd)          
                {
                    SqlParameter sqlParameterRestaurantReviews = new SqlParameter("@RestaurantID", restaurantID);
                    SqlParameter sqlStartDateParameter = new SqlParameter("@afterDate", afterDate);
                    SqlParameter sqlEndDateParameter = new SqlParameter("@beforeDate", beforeDate);
                    searchRestaurantReviewsCmd.Parameters.Add(sqlParameterRestaurantReviews);
                    searchRestaurantReviewsCmd.Parameters.Add(sqlStartDateParameter);
                    searchRestaurantReviewsCmd.Parameters.Add(sqlEndDateParameter);         //adding the values to the sql command
                    SqlDataReader dataReader = searchRestaurantReviewsCmd.ExecuteReader();     //run the command
                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            int foundReviewID = int.Parse(dataReader[0].ToString());
                            int foundUserID = int.Parse(dataReader[1].ToString());
                            int foundRestaurantID = int.Parse(dataReader[2].ToString());
                            DateTime foundRestaurantDate = DateTime.Parse(dataReader[3].ToString());
                            int foundReviewRating = int.Parse(dataReader[4].ToString());
                            string foundReviewDescription = dataReader[5].ToString();

                            restaurantReviews.Add(new Review(foundReviewID, foundUserID, foundRestaurantID, foundRestaurantDate, foundReviewRating, foundReviewDescription));    //for each review create a new review object for that review and it to the list of restaurant reviews
                        }
                    }
                    dataReader.Close();
                }
                RestaurantReviewsSqlConnection.Close();
            }
            return restaurantReviews;
        }
    }
}


