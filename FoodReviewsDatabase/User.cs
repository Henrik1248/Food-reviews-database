using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodReviewsDatabase
{
    internal class User 
    {
        public int UserID { get; private set; }
        public string UserEmail { get; private set; }
        public string UserPassword { get; private set; }
        public string UserFirstName { get; private set; }
        public string UserLastName { get; private set; }
        public User(int id, string email, string password, string firstname, string lastname) 
        {
            UserID = id;
            UserEmail = email;
            UserPassword = password;
            UserFirstName = firstname;
            UserLastName = lastname;
        }
    }
}
