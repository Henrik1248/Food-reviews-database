using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace FoodReviewsDatabase
{
    public partial class Form1 : Form
    {
        Database database;

        bool signedIn = false;

        List<string> filters = new List<string>() { "Rating Descending", "Rating Ascending", "Date New -> Old", "Date Old -> New" }; //for the filters list box
        List<Review> selectedRestaurantReviews = new List<Review>();
        User user;
        User tempUser;
        List<Review> tempReviews = new List<Review>();
        Restaurant tempRestaurant;
        Review reviewToDelete;
        string tempSearch;                //global variables for easier code later

        public Form1()
        {
            InitializeComponent();
            database = new Database();
            SignedOut();
            FiltersListBox.DataSource = filters;
            FiltersListBox.SelectionMode = SelectionMode.One;
        }
        private void RestaurantsLabel_Click(object sender, EventArgs e)
        {

        }
        private void FiltersLabel_Click(object sender, EventArgs e)
        {

        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void EnterRestaurantSearch_Click(object sender, EventArgs e)      //a search for restaurants has been entered
        {
            string searchRestaurant = SearchRestaurants.Text;
            RestaurantsListBox.DataSource = null;
            List<Restaurant> restaurantsFromSearch = database.SearchRestaurants(searchRestaurant);     //SQL to get restaurants that match the users search
            if (restaurantsFromSearch.Count > 0)
            {
                RestaurantsListBox.DataSource = restaurantsFromSearch;       //shows restaurants selected in a listbox
                RestaurantsListBox.DisplayMember = "RestaurantName";         //shows the name of the restaurant
                RestaurantsListBox.SelectedIndex = 0;

                LeaveReviewLabel.Show();
                LeaveReviewRatingLabel.Show();
                LeaveReviewDescriptionLabel.Show();
                EnteredReviewRating.Show();
                EnteredReviewDescription.Show();
                LeaveReview.Show();                         //allows user to leave review on selected restaurant
            }
            else
            {
                LeaveReviewLabel.Hide();
                LeaveReviewRatingLabel.Hide();
                LeaveReviewDescriptionLabel.Hide();
                EnteredReviewRating.Hide();
                EnteredReviewDescription.Hide();
                LeaveReview.Hide();

                EnteredReviewRating.Text = "";
                EnteredReviewDescription.Text = "";
            }
        }

        private void RestaurantsListBox_SelectedIndexChanged(object sender, EventArgs e)        //selected restaurant is changed
        {
            ReviewsListBox.DataSource = null;
            SelectedReviewRating.Text = "";
            SelectedReviewDate.Text = "";
            SelectedReviewDescription.Text = "";
            ListBox listBox = (ListBox)sender;
            if (listBox.SelectedItem != null)
            {
                Restaurant selectedRestaurant = (Restaurant)listBox.SelectedItem;
                string selectedTags = "";
                for (int i = 0; i < selectedRestaurant.RestaurantTags.Count; i++)
                {
                    if (i == selectedRestaurant.RestaurantTags.Count - 1)
                    {
                        selectedTags = selectedTags + selectedRestaurant.RestaurantTags[i].TagName;
                    }
                    else
                    {
                        selectedTags = selectedTags + selectedRestaurant.RestaurantTags[i].TagName + ", ";
                    }
                }
                SelectedRestaurantTags.Text = selectedTags;               //getting tags for the selected restaurant
                selectedRestaurantReviews = database.GetRestaurantReviews(selectedRestaurant.RestaurantID, (string)FiltersListBox.SelectedItem);      //getting reviews for the selected restaurant

                double totalRating = 0;
                int count = 0;

                foreach (Review review in selectedRestaurantReviews)
                {
                    totalRating += review.ReviewRating;
                    count++;
                }

                totalRating = totalRating / count;
                totalRating = Math.Round(totalRating, 1);            //calculating the average rating of the restaurant based off review ratings for that restaurant
                if (totalRating > 0)
                {
                    SelectedRestaurantRating.Text = totalRating.ToString();
                }
                else
                {
                    SelectedRestaurantRating.Text = "0";             //no reviews/ratings so rating is 0
                }

                //Could update the rating of the restaurant to be the average rating (in the database with SQL)

                if (selectedRestaurantReviews.Count > 0)
                {
                    ReviewsListBox.DataSource = selectedRestaurantReviews;
                    ReviewsListBox.DisplayMember = "ReviewDescription";           //shows restaurant reviews in a listbox
                }

                LeaveReview.Text = "Leave Review";
                EnteredReviewRating.Text = "";
                EnteredReviewDescription.Text = "";
            }
        }
        private void ReviewsListBox_SelectedIndexChanged(object sender, EventArgs e)    //Selected review changed
        {
            DeleteReviewButton.Hide();
            EditReviewButton.Hide();
            ListBox listBox = (ListBox)sender;
            if (listBox.SelectedItem != null)
            {
                Review selectedReview = (Review)listBox.SelectedItem;
                SelectedReviewRating.Text = selectedReview.ReviewRating.ToString();
                string date = selectedReview.ReviewDate.ToString().Substring(0, 10);
                SelectedReviewDate.Text = date;                                          //getting the information about the review

                string formattedReviewDescription = "";
                int counter = 1;
                if (selectedReview.ReviewDescription.Length > 50)
                {
                    for (int i = 0; i < selectedReview.ReviewDescription.Length; i++)
                    {
                        if (counter > 50 && selectedReview.ReviewDescription[i] == ' ')
                        {
                            formattedReviewDescription = formattedReviewDescription + "\n";
                            counter = 1;
                        }
                        else
                        {
                            formattedReviewDescription = formattedReviewDescription + selectedReview.ReviewDescription[i];
                        }
                        counter++;
                    }
                }                                       //formatting the review so that long reviews will go over multiple lines and be readable
                else
                {
                    formattedReviewDescription = selectedReview.ReviewDescription;
                }

                SelectedReviewDescription.Text = formattedReviewDescription;

                if (selectedReview.UserID == user.UserID)
                {
                    DeleteReviewButton.Show();
                    EditReviewButton.Show();                //allow the user to edit and delete the review if they were the one who made it
                }
            }
            LeaveReview.Text = "Leave Review";
            EnteredReviewRating.Text = "";
            EnteredReviewDescription.Text = "";       //clearing the information about leaving a review
        }
        private void EnterLoginDetails_Click(object sender, EventArgs e)
        {
            LoginMessage.Show();
            string eMail = EnteredEmail.Text;
            string password = EnteredPassword.Text;        //reading in the values entered by the user
            if (!(string.IsNullOrWhiteSpace(eMail)) && !(string.IsNullOrWhiteSpace(password)))            //making sure the fields are not blank
            {
                if (database.CheckLoginDetails(eMail) != null)               //check if the email exists in the database
                {
                    user = database.CheckLoginDetails(eMail);                //if the email exists then create an object of that user with that email
                    if (password == user.UserPassword)                       //check the password
                    {
                        LoginMessage.Text = "Logged in successfully";
                        SignedIn();
                    }
                    else
                    {
                        LoginMessage.Text = "Incorrect Login Details";
                    }
                }
                else
                {
                    LoginMessage.Text = "Incorrect Login Details";
                }
            }
            else
            {
                LoginMessage.Text = "Fields cannot be empty";
            }
        }
        private void LoginMessage_Click(object sender, EventArgs e)
        {

        }
        private void TagsLabel_Click(object sender, EventArgs e)
        {

        }
        private void SignedOut()
        {
            signedIn = false;

            user = null;         //set it to no user

            RestaurantsLabel.Hide();
            SearchLabel.Hide();
            SearchRestaurants.Hide();
            EnterRestaurantSearch.Hide();
            RestaurantsListBox.Hide();
            RatingLabel.Hide();
            TagsLabel.Hide();
            SelectedRestaurantRating.Hide();
            SelectedRestaurantTags.Hide();
            FiltersLabel.Hide();
            FiltersListBox.Hide();
            ReviewRatingLabel.Hide();
            ReviewDateLabel.Hide();
            ReviewDescriptionLabel.Hide();
            SelectedReviewRating.Hide();
            SelectedReviewDate.Hide();
            SelectedReviewDescription.Hide();
            RestaurantReviewsLabel.Hide();
            ReviewsListBox.Hide();
            SignedInAsLabel.Hide();
            LogOut.Hide();

            DeleteReviewButton.Hide();
            EditReviewButton.Hide();

            LeaveReviewLabel.Hide();
            LeaveReviewRatingLabel.Hide();
            LeaveReviewDescriptionLabel.Hide();
            EnteredReviewRating.Hide();
            EnteredReviewDescription.Hide();
            LeaveReview.Hide();

            RestaurantsListBox.DataSource = null;
            SelectedRestaurantRating.Text = "";
            SelectedRestaurantTags.Text = "";

            ReviewsListBox.DataSource = null;
            SelectedReviewRating.Text = "";
            SelectedReviewDate.Text = "";
            SelectedReviewDescription.Text = "";

            SearchRestaurants.Text = "";

            EnteredReviewRating.Text = "";
            EnteredReviewDescription.Text = "";

            SignInLabel.Show();
            EmailLabel.Show();
            PasswordLabel.Show();
            EnteredEmail.Show();
            EnteredPassword.Show();
            EnterLoginDetails.Show();
            LoginMessage.Hide();

            ConfirmDeleteButton.Hide();
            CancelDeleteButton.Hide();
            DeleteReviewMessage.Hide();

            AfterDatePicker.Hide();
            AfterDateLabel.Hide();
            BeforeDatePicker.Hide();
            BeforeDateLabel.Hide();
            ActivateDateRange.Hide();

            ReviewOutputMessage.Text = "";
            ReviewOutputMessage.Hide();

            SignedInAsLabel.Text = "Signed In As: ";

            //Hide everything except log in stuff, and clear the values in all text boxes
        }
        private void SignedIn()
        {
            signedIn = true;

            RestaurantsLabel.Show();
            SearchLabel.Show();
            SearchRestaurants.Show();
            EnterRestaurantSearch.Show();
            RestaurantsListBox.Show();
            RatingLabel.Show();
            TagsLabel.Show();
            SelectedRestaurantRating.Show();
            SelectedRestaurantTags.Show();
            FiltersLabel.Show();
            FiltersListBox.Show();
            ReviewRatingLabel.Show();
            ReviewDateLabel.Show();
            ReviewDescriptionLabel.Show();
            SelectedReviewRating.Show();
            SelectedReviewDate.Show();
            SelectedReviewDescription.Show();
            RestaurantReviewsLabel.Show();
            ReviewsListBox.Show();
            SignedInAsLabel.Show();
            LogOut.Show();

            ReviewOutputMessage.Text = "";
            ReviewOutputMessage.Show();

            LeaveReviewLabel.Hide();
            LeaveReviewRatingLabel.Hide();
            LeaveReviewDescriptionLabel.Hide();
            EnteredReviewRating.Hide();
            EnteredReviewDescription.Hide();
            LeaveReview.Hide();

            SignInLabel.Hide();
            EmailLabel.Hide();
            PasswordLabel.Hide();
            EnteredEmail.Hide();
            EnteredPassword.Hide();
            EnterLoginDetails.Hide();

            AfterDatePicker.Show();
            AfterDateLabel.Show();
            BeforeDatePicker.Show();
            BeforeDateLabel.Show();
            ActivateDateRange.Show();

            EnteredEmail.Clear();
            EnteredPassword.Clear();

            SignedInAsLabel.Text = SignedInAsLabel.Text + user.UserFirstName;

            //Show everything except the log in stuff
        }
        private void LogOut_Click(object sender, EventArgs e)
        {
            SignedOut();
        }
        private void LeaveReviewRatingLabel_Click(object sender, EventArgs e)
        {

        }
        private void LeaveReview_Click(object sender, EventArgs e)
        {
            Review tempReview = null;
            if (LeaveReview.Text == "Update Review")          //check if the user is leaving or updating a review
            {
                tempReview = (Review)ReviewsListBox.SelectedItem;
            }

            bool success = false;
            string strRating = EnteredReviewRating.Text;
            string description = EnteredReviewDescription.Text;          //getting values of review
            if ((signedIn && RestaurantsListBox.DataSource != null) && (!string.IsNullOrWhiteSpace(EnteredReviewRating.Text)) && (!string.IsNullOrWhiteSpace(EnteredReviewDescription.Text)))
            {
                int rating = 0;

                bool isInt = false;

                try
                {

                    rating = int.Parse(EnteredReviewRating.Text);
                    isInt = true;
                }
                catch
                {
                    isInt = false;
                    ReviewOutputMessage.Text = "Review Rating must be an integer between 0-5";                      //data validation
                }
                if (((LeaveReview.Text == "Leave Review") && isInt) && (rating >= 0 && rating <= 5))
                {
                    database.LeaveReview(rating, description, (Restaurant)RestaurantsListBox.SelectedItem, user);
                    Restaurant selectedRestaurant = (Restaurant)RestaurantsListBox.SelectedItem;
                    selectedRestaurantReviews = database.GetRestaurantReviews(selectedRestaurant.RestaurantID, (string)FiltersListBox.SelectedItem);

                    ReviewOutputMessage.Text = "Review entered successfully.";

                    EnteredReviewDescription.Clear();
                    EnteredReviewRating.Clear();
                    success = true;                              //adding the review to the database and updating the reviews listbox to add the new review as well

                    UpdateReviewsWithFilter();

                }
                else if ((LeaveReview.Text == "Update Review" && isInt) && (rating >= 0 && rating <= 5))
                {
                    database.UpdateReview(rating, description, (Review)ReviewsListBox.SelectedItem);
                    Restaurant selectedRestaurant = (Restaurant)RestaurantsListBox.SelectedItem;
                    selectedRestaurantReviews = database.GetRestaurantReviews(selectedRestaurant.RestaurantID, (string)FiltersListBox.SelectedItem);

                    ReviewOutputMessage.Text = "Review updated successfully.";

                    EnteredReviewDescription.Clear();
                    EnteredReviewRating.Clear();
                    success = true;                         //updating the selected review in the database and updating the reviews listbox to add the new review as well

                    UpdateReviewsWithFilter();
                }
                else
                {
                    ReviewOutputMessage.Text = "Review Rating must be an integer between 0-5";
                }
            }
            else
            {
                ReviewOutputMessage.Text = "Fields cannot be blank.";                     //error messages
            }
            UpdateRestaurantReviews(strRating, description, success);

            if (tempReview != null && success == false)
            {
                ReviewsListBox.SelectedIndex = ReviewsListBox.FindString(tempReview.ReviewDescription);
                LeaveReview.Text = "Update Review";                                                       //if there is an error updating a review, the button still says "Update review"
            }
        }
        private void UpdateRestaurantReviews(string rating, string description, bool success)
        {
            ReviewsListBox.DataSource = null;
            ReviewsListBox.DataSource = selectedRestaurantReviews;
            ReviewsListBox.DisplayMember = "ReviewDescription";
            ReviewsListBox.Update();            //updating the listbox

            if (!success)
            {
                EnteredReviewRating.Text = rating;
                EnteredReviewDescription.Text = description;
            }
            else
            {
                Restaurant selectedRestaurant = (Restaurant)RestaurantsListBox.SelectedItem;
                selectedRestaurantReviews = database.GetRestaurantReviews(selectedRestaurant.RestaurantID, (string)FiltersListBox.SelectedItem);   //getting the reviews for the selected restaurant
                double totalRating = 0;
                int count = 0;

                foreach (Review review in selectedRestaurantReviews)
                {
                    totalRating += review.ReviewRating;
                    count++;
                }
                totalRating = totalRating / count;
                totalRating = Math.Round(totalRating, 1);            //calculating the average rating of the restaurant
                if (totalRating > 0)
                {
                    SelectedRestaurantRating.Text = totalRating.ToString();
                }
                else
                {
                    SelectedRestaurantRating.Text = "0";
                }
            }
        }
        private void EnteredEmail_TextChanged(object sender, EventArgs e)
        {

        }
        private void EditReviewButton_Click(object sender, EventArgs e)
        {
            LeaveReview.Text = "Update Review";           //setting the button text to "Update review" so that the review will be updated not added when the button is clicked

            Review reviewToUpdate = (Review)ReviewsListBox.SelectedItem;

            EnteredReviewRating.Text = reviewToUpdate.ReviewRating.ToString();
            EnteredReviewDescription.Text = reviewToUpdate.ReviewDescription.ToString();        //getting the current information about the review into the text boxes to be edited
        }

        private void DeleteReviewButton_Click(object sender, EventArgs e)
        {
            reviewToDelete = (Review)ReviewsListBox.SelectedItem;

            tempRestaurant = (Restaurant)RestaurantsListBox.SelectedItem;

            tempSearch = SearchRestaurants.Text;
            tempUser = user;
            tempReviews = database.GetRestaurantReviews(tempRestaurant.RestaurantID, (string)FiltersListBox.SelectedItem);    //storing to be brought back later

            SignedOut();
            DeleteReviewMessage.Show();
            DeleteReviewMessage.Text = "Are you sure you want to delete this review (cannot be recovered)?";
            SignInLabel.Hide();
            EmailLabel.Hide();
            PasswordLabel.Hide();
            EnteredEmail.Hide();
            EnteredPassword.Hide();
            EnterLoginDetails.Hide();          //hiding unecessary things

            SelectedReviewRating.Text = reviewToDelete.ReviewRating.ToString();
            SelectedReviewDate.Text = reviewToDelete.ReviewDate.ToString().Substring(0, 10);      //showing the information about the review to delete
            string formattedReviewDescription = "";

            int counter = 1;

            if (reviewToDelete.ReviewDescription.Length > 70)
            {
                for (int i = 0; i < reviewToDelete.ReviewDescription.Length; i++)
                {
                    if (counter > 70 && reviewToDelete.ReviewDescription[i] == ' ')
                    {
                        formattedReviewDescription = formattedReviewDescription + "\n";
                        counter = 1;
                    }
                    else
                    {
                        formattedReviewDescription = formattedReviewDescription + reviewToDelete.ReviewDescription[i];
                    }
                    counter++;
                }
            }                //formatting description so it can be viewed properly
            else
            {
                formattedReviewDescription = reviewToDelete.ReviewDescription;
            }

            SelectedReviewDescription.Text = formattedReviewDescription;

            ReviewRatingLabel.Show();
            ReviewDateLabel.Show();
            ReviewDescriptionLabel.Show();
            SelectedReviewRating.Show();
            SelectedReviewDate.Show();
            SelectedReviewDescription.Show();

            ConfirmDeleteButton.Show();
            CancelDeleteButton.Show();
            DeleteReviewMessage.Show();        //showing relevant things

            //allows the user to confirm wether or not they want to delete the review
        }

        private void ConfirmDeleteButton_Click(object sender, EventArgs e)
        {
            database.DeleteCurrentReview(reviewToDelete.ReviewID);      //deleting the review from the database
            ConfirmDeleteButton.Hide();
            CancelDeleteButton.Hide();
            DeleteReviewMessage.Text = "Review has been deleted.";  //telling user about the successful deletion of the desired review
            user = tempUser;
            SignedIn();

            RestaurantsListBox.DataSource = null;
            RestaurantsListBox.DataSource = database.SearchRestaurants(tempSearch);
            RestaurantsListBox.DisplayMember = "RestaurantName";
            RestaurantsListBox.SelectedIndex = RestaurantsListBox.FindString(tempRestaurant.RestaurantName);
            RestaurantsListBox.Update();

            LeaveReviewLabel.Show();
            LeaveReviewRatingLabel.Show();
            LeaveReviewDescriptionLabel.Show();
            EnteredReviewRating.Show();
            EnteredReviewDescription.Show();
            LeaveReview.Show();

            Review selectedReview = (Review)ReviewsListBox.SelectedItem;

            SelectedReviewRating.Text = selectedReview.ReviewRating.ToString();
            SelectedReviewDate.Text = selectedReview.ReviewDate.ToString().Substring(0, 10);
            SelectedReviewDescription.Text = selectedReview.ReviewDescription;                 //bringing everything back the way it was before
        }

        private void CancelDeleteButton_Click(object sender, EventArgs e)
        {
            ConfirmDeleteButton.Hide();
            CancelDeleteButton.Hide();
            //DeleteReviewMessage.Hide();
            DeleteReviewMessage.Text = "Review has not been deleted.";
            user = tempUser;
            SignedIn();

            LeaveReviewLabel.Show();
            LeaveReviewRatingLabel.Show();
            LeaveReviewDescriptionLabel.Show();
            EnteredReviewRating.Show();
            EnteredReviewDescription.Show();
            LeaveReview.Show();

            RestaurantsListBox.DataSource = null;
            RestaurantsListBox.DataSource = database.SearchRestaurants(tempSearch);
            RestaurantsListBox.DisplayMember = "RestaurantName";
            RestaurantsListBox.SelectedIndex = RestaurantsListBox.FindString(tempRestaurant.RestaurantName);
            RestaurantsListBox.Update();

            ReviewsListBox.SelectedIndex = ReviewsListBox.FindString(reviewToDelete.ReviewDescription);      //not deleting the review from the database and bringing everything back the way it was before
        }
        private void SearchRestaurants_TextChanged(object sender, EventArgs e)
        {

        }
        private void FiltersListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateReviewsWithFilter();   //getting reviews in order of the selected filter
        }
        private void UpdateReviewsWithFilter()
        {
            string selectedFilter = FiltersListBox.SelectedItem.ToString();
            if (RestaurantsListBox.SelectedItem != null)
            {
                Restaurant selectedRestaurant = (Restaurant)RestaurantsListBox.SelectedItem;
                int restaurantID = selectedRestaurant.RestaurantID;
                GetReviews(restaurantID, selectedFilter);                     //getting reviews with the filter by passing them in as arguements
            }
        }

        private void ActivateDateRange_CheckedChanged(object sender, EventArgs e)
        {
            string selectedFilter = FiltersListBox.SelectedItem.ToString();
            if (RestaurantsListBox.SelectedItem != null)
            {
                Restaurant selectedRestaurant = (Restaurant)RestaurantsListBox.SelectedItem;
                int restaurantID = selectedRestaurant.RestaurantID;
                GetReviews(restaurantID, selectedFilter);          //getting reviews still with the selected filter
            }
        }
        private List<Review> GetReviews(int restaurantID, string selectedFilter)
        {
            List<Review> reviews;
            if (ActivateDateRange.Checked)
            {
                DateTime startDate = AfterDatePicker.Value;
                DateTime endDate = BeforeDatePicker.Value;                      //if the date range is activated get the values from the date boxes
                reviews = database.GetReviewsWithFilter(restaurantID, selectedFilter, startDate, endDate);       //getting all the reviews from the database that fall between the selected date range and ordered by the selected filter
            }
            else
            {
                reviews = database.GetRestaurantReviews(restaurantID, selectedFilter);    //otherwise just get the reviews from any date with the filter as normal (no date range)
            }

            ReviewsListBox.DataSource = null;
            ReviewsListBox.DataSource = reviews;
            ReviewsListBox.DisplayMember = "ReviewDescription";
            ReviewsListBox.Update();                              //update the reviews listbox with the new reviews

            return reviews;   //returning the list of reviews that was fetched
        }

        private void AfterDatePicker_ValueChanged(object sender, EventArgs e)
        {
            Restaurant selectedRestaurant = (Restaurant)RestaurantsListBox.SelectedItem;
            int restaurantID = selectedRestaurant.RestaurantID;
            string selectedFilter = FiltersListBox.SelectedItem.ToString();

            GetReviews(selectedRestaurant.RestaurantID, selectedFilter);                        //updating the reviews with the new date range when a new date is picked (if the date range is activated)
        }

        private void BeforeDatePicker_ValueChanged(object sender, EventArgs e)
        {
            Restaurant selectedRestaurant = (Restaurant)RestaurantsListBox.SelectedItem;
            int restaurantID = selectedRestaurant.RestaurantID;
            string selectedFilter = FiltersListBox.SelectedItem.ToString();

            GetReviews(selectedRestaurant.RestaurantID, selectedFilter);                       //updating the reviews with the new date range when a new date is picked (if the date range is activated)
        }
    }
}

