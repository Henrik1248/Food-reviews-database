using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodReviewsDatabase
{
    internal class Restaurant
    {
        public int RestaurantID { get; private set; }
        public string RestaurantName { get; private set; }
        public int RestaurantRating { get; private set; }
        public List<Tag> RestaurantTags { get; private set; }

        public Restaurant(int id, string name, int rating, List<Tag> tags) 
        {
            RestaurantID = id;
            RestaurantName = name;
            RestaurantRating = rating;
            RestaurantTags = tags;
        }
    }
}
