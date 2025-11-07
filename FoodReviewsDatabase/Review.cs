using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace FoodReviewsDatabase
{
    internal class Review
    {
        public int ReviewID { get; private set; }
        public int UserID { get; private set; }
        public int RestaurantID { get; private set; }
        public DateTime ReviewDate { get; private set; }
        public int ReviewRating { get; private set; }
        public string ReviewDescription { get; private set; }
        public Review(int reviewID, int userID, int restaurantID, DateTime date, int rating, string description)
        {
            ReviewID = reviewID;
            UserID = userID;
            RestaurantID = restaurantID;
            ReviewDate = date;
            ReviewRating = rating;
            ReviewDescription = description;
        }
    }
}
