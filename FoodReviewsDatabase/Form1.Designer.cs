namespace FoodReviewsDatabase
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.RestaurantsLabel = new System.Windows.Forms.Label();
            this.FiltersLabel = new System.Windows.Forms.Label();
            this.RestaurantsListBox = new System.Windows.Forms.ListBox();
            this.SearchRestaurants = new System.Windows.Forms.TextBox();
            this.SearchLabel = new System.Windows.Forms.Label();
            this.RatingLabel = new System.Windows.Forms.Label();
            this.TagsLabel = new System.Windows.Forms.Label();
            this.RestaurantReviewsLabel = new System.Windows.Forms.Label();
            this.ReviewsListBox = new System.Windows.Forms.ListBox();
            this.SignInLabel = new System.Windows.Forms.Label();
            this.EmailLabel = new System.Windows.Forms.Label();
            this.PasswordLabel = new System.Windows.Forms.Label();
            this.EnteredEmail = new System.Windows.Forms.TextBox();
            this.EnteredPassword = new System.Windows.Forms.TextBox();
            this.EnterRestaurantSearch = new System.Windows.Forms.Button();
            this.SelectedRestaurantRating = new System.Windows.Forms.Label();
            this.SelectedRestaurantTags = new System.Windows.Forms.Label();
            this.ReviewRatingLabel = new System.Windows.Forms.Label();
            this.ReviewDescriptionLabel = new System.Windows.Forms.Label();
            this.ReviewDateLabel = new System.Windows.Forms.Label();
            this.SelectedReviewRating = new System.Windows.Forms.Label();
            this.SelectedReviewDate = new System.Windows.Forms.Label();
            this.SelectedReviewDescription = new System.Windows.Forms.Label();
            this.EnterLoginDetails = new System.Windows.Forms.Button();
            this.LoginMessage = new System.Windows.Forms.Label();
            this.LogOut = new System.Windows.Forms.Button();
            this.SignedInAsLabel = new System.Windows.Forms.Label();
            this.LeaveReviewLabel = new System.Windows.Forms.Label();
            this.LeaveReviewRatingLabel = new System.Windows.Forms.Label();
            this.LeaveReviewDescriptionLabel = new System.Windows.Forms.Label();
            this.EnteredReviewRating = new System.Windows.Forms.TextBox();
            this.EnteredReviewDescription = new System.Windows.Forms.TextBox();
            this.LeaveReview = new System.Windows.Forms.Button();
            this.ReviewOutputMessage = new System.Windows.Forms.Label();
            this.EditReviewButton = new System.Windows.Forms.Button();
            this.DeleteReviewButton = new System.Windows.Forms.Button();
            this.CancelDeleteButton = new System.Windows.Forms.Button();
            this.ConfirmDeleteButton = new System.Windows.Forms.Button();
            this.DeleteReviewMessage = new System.Windows.Forms.Label();
            this.FiltersListBox = new System.Windows.Forms.ListBox();
            this.AfterDatePicker = new System.Windows.Forms.DateTimePicker();
            this.BeforeDatePicker = new System.Windows.Forms.DateTimePicker();
            this.AfterDateLabel = new System.Windows.Forms.Label();
            this.BeforeDateLabel = new System.Windows.Forms.Label();
            this.ActivateDateRange = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // RestaurantsLabel
            // 
            this.RestaurantsLabel.AutoSize = true;
            this.RestaurantsLabel.Font = new System.Drawing.Font("MV Boli", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RestaurantsLabel.Location = new System.Drawing.Point(98, 36);
            this.RestaurantsLabel.Name = "RestaurantsLabel";
            this.RestaurantsLabel.Size = new System.Drawing.Size(197, 40);
            this.RestaurantsLabel.TabIndex = 0;
            this.RestaurantsLabel.Text = "Restaurants:";
            this.RestaurantsLabel.Click += new System.EventHandler(this.RestaurantsLabel_Click);
            // 
            // FiltersLabel
            // 
            this.FiltersLabel.AutoSize = true;
            this.FiltersLabel.Font = new System.Drawing.Font("MV Boli", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FiltersLabel.Location = new System.Drawing.Point(557, 36);
            this.FiltersLabel.Name = "FiltersLabel";
            this.FiltersLabel.Size = new System.Drawing.Size(117, 40);
            this.FiltersLabel.TabIndex = 1;
            this.FiltersLabel.Text = "Filters:";
            this.FiltersLabel.Click += new System.EventHandler(this.FiltersLabel_Click);
            // 
            // RestaurantsListBox
            // 
            this.RestaurantsListBox.BackColor = System.Drawing.Color.DarkGray;
            this.RestaurantsListBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.RestaurantsListBox.FormattingEnabled = true;
            this.RestaurantsListBox.ItemHeight = 20;
            this.RestaurantsListBox.Location = new System.Drawing.Point(102, 110);
            this.RestaurantsListBox.Margin = new System.Windows.Forms.Padding(2);
            this.RestaurantsListBox.Name = "RestaurantsListBox";
            this.RestaurantsListBox.Size = new System.Drawing.Size(201, 600);
            this.RestaurantsListBox.TabIndex = 2;
            this.RestaurantsListBox.SelectedIndexChanged += new System.EventHandler(this.RestaurantsListBox_SelectedIndexChanged);
            // 
            // SearchRestaurants
            // 
            this.SearchRestaurants.BackColor = System.Drawing.Color.DarkGray;
            this.SearchRestaurants.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.SearchRestaurants.Location = new System.Drawing.Point(102, 76);
            this.SearchRestaurants.Margin = new System.Windows.Forms.Padding(2);
            this.SearchRestaurants.Name = "SearchRestaurants";
            this.SearchRestaurants.Size = new System.Drawing.Size(201, 19);
            this.SearchRestaurants.TabIndex = 3;
            this.SearchRestaurants.TextChanged += new System.EventHandler(this.SearchRestaurants_TextChanged);
            // 
            // SearchLabel
            // 
            this.SearchLabel.AutoSize = true;
            this.SearchLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchLabel.Location = new System.Drawing.Point(19, 78);
            this.SearchLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.SearchLabel.Name = "SearchLabel";
            this.SearchLabel.Size = new System.Drawing.Size(75, 24);
            this.SearchLabel.TabIndex = 4;
            this.SearchLabel.Text = "Search:";
            // 
            // RatingLabel
            // 
            this.RatingLabel.AutoSize = true;
            this.RatingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RatingLabel.Location = new System.Drawing.Point(8, 743);
            this.RatingLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.RatingLabel.Name = "RatingLabel";
            this.RatingLabel.Size = new System.Drawing.Size(88, 29);
            this.RatingLabel.TabIndex = 6;
            this.RatingLabel.Text = "Rating:";
            // 
            // TagsLabel
            // 
            this.TagsLabel.AutoSize = true;
            this.TagsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TagsLabel.Location = new System.Drawing.Point(23, 823);
            this.TagsLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.TagsLabel.Name = "TagsLabel";
            this.TagsLabel.Size = new System.Drawing.Size(74, 29);
            this.TagsLabel.TabIndex = 7;
            this.TagsLabel.Text = "Tags:";
            this.TagsLabel.Click += new System.EventHandler(this.TagsLabel_Click);
            // 
            // RestaurantReviewsLabel
            // 
            this.RestaurantReviewsLabel.AutoSize = true;
            this.RestaurantReviewsLabel.Font = new System.Drawing.Font("MV Boli", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RestaurantReviewsLabel.Location = new System.Drawing.Point(781, 36);
            this.RestaurantReviewsLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.RestaurantReviewsLabel.Name = "RestaurantReviewsLabel";
            this.RestaurantReviewsLabel.Size = new System.Drawing.Size(352, 31);
            this.RestaurantReviewsLabel.TabIndex = 8;
            this.RestaurantReviewsLabel.Text = "Selected Restaurant Reviews:";
            // 
            // ReviewsListBox
            // 
            this.ReviewsListBox.BackColor = System.Drawing.Color.DarkGray;
            this.ReviewsListBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ReviewsListBox.FormattingEnabled = true;
            this.ReviewsListBox.ItemHeight = 20;
            this.ReviewsListBox.Location = new System.Drawing.Point(786, 78);
            this.ReviewsListBox.Margin = new System.Windows.Forms.Padding(2);
            this.ReviewsListBox.Name = "ReviewsListBox";
            this.ReviewsListBox.Size = new System.Drawing.Size(230, 360);
            this.ReviewsListBox.TabIndex = 9;
            this.ReviewsListBox.SelectedIndexChanged += new System.EventHandler(this.ReviewsListBox_SelectedIndexChanged);
            // 
            // SignInLabel
            // 
            this.SignInLabel.AutoSize = true;
            this.SignInLabel.Font = new System.Drawing.Font("MV Boli", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SignInLabel.Location = new System.Drawing.Point(1130, 36);
            this.SignInLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.SignInLabel.Name = "SignInLabel";
            this.SignInLabel.Size = new System.Drawing.Size(126, 40);
            this.SignInLabel.TabIndex = 10;
            this.SignInLabel.Text = "Sign In:";
            // 
            // EmailLabel
            // 
            this.EmailLabel.AutoSize = true;
            this.EmailLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EmailLabel.Location = new System.Drawing.Point(1130, 86);
            this.EmailLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.EmailLabel.Name = "EmailLabel";
            this.EmailLabel.Size = new System.Drawing.Size(80, 26);
            this.EmailLabel.TabIndex = 11;
            this.EmailLabel.Text = "E-Mail:";
            // 
            // PasswordLabel
            // 
            this.PasswordLabel.AutoSize = true;
            this.PasswordLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PasswordLabel.Location = new System.Drawing.Point(1130, 137);
            this.PasswordLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.PasswordLabel.Name = "PasswordLabel";
            this.PasswordLabel.Size = new System.Drawing.Size(114, 26);
            this.PasswordLabel.TabIndex = 12;
            this.PasswordLabel.Text = "Password:";
            // 
            // EnteredEmail
            // 
            this.EnteredEmail.BackColor = System.Drawing.Color.DarkGray;
            this.EnteredEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.EnteredEmail.Location = new System.Drawing.Point(1259, 86);
            this.EnteredEmail.Margin = new System.Windows.Forms.Padding(2);
            this.EnteredEmail.Name = "EnteredEmail";
            this.EnteredEmail.Size = new System.Drawing.Size(365, 19);
            this.EnteredEmail.TabIndex = 13;
            this.EnteredEmail.TextChanged += new System.EventHandler(this.EnteredEmail_TextChanged);
            // 
            // EnteredPassword
            // 
            this.EnteredPassword.BackColor = System.Drawing.Color.DarkGray;
            this.EnteredPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.EnteredPassword.Location = new System.Drawing.Point(1259, 137);
            this.EnteredPassword.Margin = new System.Windows.Forms.Padding(2);
            this.EnteredPassword.Name = "EnteredPassword";
            this.EnteredPassword.Size = new System.Drawing.Size(365, 19);
            this.EnteredPassword.TabIndex = 14;
            // 
            // EnterRestaurantSearch
            // 
            this.EnterRestaurantSearch.BackColor = System.Drawing.Color.DarkGray;
            this.EnterRestaurantSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.EnterRestaurantSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EnterRestaurantSearch.Location = new System.Drawing.Point(315, 74);
            this.EnterRestaurantSearch.Margin = new System.Windows.Forms.Padding(2);
            this.EnterRestaurantSearch.Name = "EnterRestaurantSearch";
            this.EnterRestaurantSearch.Size = new System.Drawing.Size(100, 31);
            this.EnterRestaurantSearch.TabIndex = 15;
            this.EnterRestaurantSearch.Text = "Enter";
            this.EnterRestaurantSearch.UseVisualStyleBackColor = false;
            this.EnterRestaurantSearch.Click += new System.EventHandler(this.EnterRestaurantSearch_Click);
            // 
            // SelectedRestaurantRating
            // 
            this.SelectedRestaurantRating.AutoSize = true;
            this.SelectedRestaurantRating.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SelectedRestaurantRating.Location = new System.Drawing.Point(104, 746);
            this.SelectedRestaurantRating.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.SelectedRestaurantRating.Name = "SelectedRestaurantRating";
            this.SelectedRestaurantRating.Size = new System.Drawing.Size(18, 26);
            this.SelectedRestaurantRating.TabIndex = 16;
            this.SelectedRestaurantRating.Text = " ";
            // 
            // SelectedRestaurantTags
            // 
            this.SelectedRestaurantTags.AutoSize = true;
            this.SelectedRestaurantTags.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SelectedRestaurantTags.Location = new System.Drawing.Point(104, 826);
            this.SelectedRestaurantTags.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.SelectedRestaurantTags.Name = "SelectedRestaurantTags";
            this.SelectedRestaurantTags.Size = new System.Drawing.Size(18, 26);
            this.SelectedRestaurantTags.TabIndex = 17;
            this.SelectedRestaurantTags.Text = " ";
            // 
            // ReviewRatingLabel
            // 
            this.ReviewRatingLabel.AutoSize = true;
            this.ReviewRatingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReviewRatingLabel.Location = new System.Drawing.Point(647, 465);
            this.ReviewRatingLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ReviewRatingLabel.Name = "ReviewRatingLabel";
            this.ReviewRatingLabel.Size = new System.Drawing.Size(68, 24);
            this.ReviewRatingLabel.TabIndex = 18;
            this.ReviewRatingLabel.Text = "Rating:";
            // 
            // ReviewDescriptionLabel
            // 
            this.ReviewDescriptionLabel.AutoSize = true;
            this.ReviewDescriptionLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReviewDescriptionLabel.Location = new System.Drawing.Point(647, 566);
            this.ReviewDescriptionLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ReviewDescriptionLabel.Name = "ReviewDescriptionLabel";
            this.ReviewDescriptionLabel.Size = new System.Drawing.Size(109, 24);
            this.ReviewDescriptionLabel.TabIndex = 19;
            this.ReviewDescriptionLabel.Text = "Description:";
            // 
            // ReviewDateLabel
            // 
            this.ReviewDateLabel.AutoSize = true;
            this.ReviewDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReviewDateLabel.Location = new System.Drawing.Point(647, 514);
            this.ReviewDateLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ReviewDateLabel.Name = "ReviewDateLabel";
            this.ReviewDateLabel.Size = new System.Drawing.Size(53, 24);
            this.ReviewDateLabel.TabIndex = 20;
            this.ReviewDateLabel.Text = "Date:";
            // 
            // SelectedReviewRating
            // 
            this.SelectedReviewRating.AutoSize = true;
            this.SelectedReviewRating.Location = new System.Drawing.Point(782, 467);
            this.SelectedReviewRating.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.SelectedReviewRating.Name = "SelectedReviewRating";
            this.SelectedReviewRating.Size = new System.Drawing.Size(13, 20);
            this.SelectedReviewRating.TabIndex = 21;
            this.SelectedReviewRating.Text = " ";
            // 
            // SelectedReviewDate
            // 
            this.SelectedReviewDate.AutoSize = true;
            this.SelectedReviewDate.Location = new System.Drawing.Point(782, 516);
            this.SelectedReviewDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.SelectedReviewDate.Name = "SelectedReviewDate";
            this.SelectedReviewDate.Size = new System.Drawing.Size(13, 20);
            this.SelectedReviewDate.TabIndex = 22;
            this.SelectedReviewDate.Text = " ";
            // 
            // SelectedReviewDescription
            // 
            this.SelectedReviewDescription.AutoSize = true;
            this.SelectedReviewDescription.Location = new System.Drawing.Point(783, 568);
            this.SelectedReviewDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.SelectedReviewDescription.Name = "SelectedReviewDescription";
            this.SelectedReviewDescription.Size = new System.Drawing.Size(13, 20);
            this.SelectedReviewDescription.TabIndex = 23;
            this.SelectedReviewDescription.Text = " ";
            // 
            // EnterLoginDetails
            // 
            this.EnterLoginDetails.BackColor = System.Drawing.Color.DarkGray;
            this.EnterLoginDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EnterLoginDetails.Location = new System.Drawing.Point(1477, 184);
            this.EnterLoginDetails.Margin = new System.Windows.Forms.Padding(2);
            this.EnterLoginDetails.Name = "EnterLoginDetails";
            this.EnterLoginDetails.Size = new System.Drawing.Size(138, 27);
            this.EnterLoginDetails.TabIndex = 24;
            this.EnterLoginDetails.Text = "Enter";
            this.EnterLoginDetails.UseVisualStyleBackColor = false;
            this.EnterLoginDetails.Click += new System.EventHandler(this.EnterLoginDetails_Click);
            // 
            // LoginMessage
            // 
            this.LoginMessage.AutoSize = true;
            this.LoginMessage.Location = new System.Drawing.Point(1360, 64);
            this.LoginMessage.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LoginMessage.Name = "LoginMessage";
            this.LoginMessage.Size = new System.Drawing.Size(13, 20);
            this.LoginMessage.TabIndex = 25;
            this.LoginMessage.Text = " ";
            this.LoginMessage.Click += new System.EventHandler(this.LoginMessage_Click);
            // 
            // LogOut
            // 
            this.LogOut.BackColor = System.Drawing.Color.DarkGray;
            this.LogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LogOut.Location = new System.Drawing.Point(1363, 19);
            this.LogOut.Margin = new System.Windows.Forms.Padding(2);
            this.LogOut.Name = "LogOut";
            this.LogOut.Size = new System.Drawing.Size(252, 32);
            this.LogOut.TabIndex = 26;
            this.LogOut.Text = "Log Out";
            this.LogOut.UseVisualStyleBackColor = false;
            this.LogOut.Click += new System.EventHandler(this.LogOut_Click);
            // 
            // SignedInAsLabel
            // 
            this.SignedInAsLabel.AutoSize = true;
            this.SignedInAsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SignedInAsLabel.Location = new System.Drawing.Point(1029, 854);
            this.SignedInAsLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.SignedInAsLabel.Name = "SignedInAsLabel";
            this.SignedInAsLabel.Size = new System.Drawing.Size(216, 37);
            this.SignedInAsLabel.TabIndex = 27;
            this.SignedInAsLabel.Text = "Signed In As: ";
            // 
            // LeaveReviewLabel
            // 
            this.LeaveReviewLabel.AutoSize = true;
            this.LeaveReviewLabel.Font = new System.Drawing.Font("MV Boli", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LeaveReviewLabel.Location = new System.Drawing.Point(1047, 248);
            this.LeaveReviewLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LeaveReviewLabel.Name = "LeaveReviewLabel";
            this.LeaveReviewLabel.Size = new System.Drawing.Size(174, 31);
            this.LeaveReviewLabel.TabIndex = 28;
            this.LeaveReviewLabel.Text = "Leave Review:";
            // 
            // LeaveReviewRatingLabel
            // 
            this.LeaveReviewRatingLabel.AutoSize = true;
            this.LeaveReviewRatingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LeaveReviewRatingLabel.Location = new System.Drawing.Point(1086, 312);
            this.LeaveReviewRatingLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LeaveReviewRatingLabel.Name = "LeaveReviewRatingLabel";
            this.LeaveReviewRatingLabel.Size = new System.Drawing.Size(68, 24);
            this.LeaveReviewRatingLabel.TabIndex = 29;
            this.LeaveReviewRatingLabel.Text = "Rating:";
            this.LeaveReviewRatingLabel.Click += new System.EventHandler(this.LeaveReviewRatingLabel_Click);
            // 
            // LeaveReviewDescriptionLabel
            // 
            this.LeaveReviewDescriptionLabel.AutoSize = true;
            this.LeaveReviewDescriptionLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LeaveReviewDescriptionLabel.Location = new System.Drawing.Point(1048, 367);
            this.LeaveReviewDescriptionLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LeaveReviewDescriptionLabel.Name = "LeaveReviewDescriptionLabel";
            this.LeaveReviewDescriptionLabel.Size = new System.Drawing.Size(109, 24);
            this.LeaveReviewDescriptionLabel.TabIndex = 30;
            this.LeaveReviewDescriptionLabel.Text = "Description:";
            // 
            // EnteredReviewRating
            // 
            this.EnteredReviewRating.BackColor = System.Drawing.Color.DarkGray;
            this.EnteredReviewRating.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.EnteredReviewRating.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EnteredReviewRating.Location = new System.Drawing.Point(1168, 310);
            this.EnteredReviewRating.Margin = new System.Windows.Forms.Padding(2);
            this.EnteredReviewRating.Name = "EnteredReviewRating";
            this.EnteredReviewRating.Size = new System.Drawing.Size(50, 22);
            this.EnteredReviewRating.TabIndex = 31;
            // 
            // EnteredReviewDescription
            // 
            this.EnteredReviewDescription.BackColor = System.Drawing.Color.DarkGray;
            this.EnteredReviewDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.EnteredReviewDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EnteredReviewDescription.Location = new System.Drawing.Point(1168, 367);
            this.EnteredReviewDescription.Margin = new System.Windows.Forms.Padding(2);
            this.EnteredReviewDescription.MinimumSize = new System.Drawing.Size(390, 207);
            this.EnteredReviewDescription.Multiline = true;
            this.EnteredReviewDescription.Name = "EnteredReviewDescription";
            this.EnteredReviewDescription.Size = new System.Drawing.Size(390, 308);
            this.EnteredReviewDescription.TabIndex = 32;
            // 
            // LeaveReview
            // 
            this.LeaveReview.BackColor = System.Drawing.Color.DarkGray;
            this.LeaveReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LeaveReview.Location = new System.Drawing.Point(1324, 688);
            this.LeaveReview.Margin = new System.Windows.Forms.Padding(2);
            this.LeaveReview.Name = "LeaveReview";
            this.LeaveReview.Size = new System.Drawing.Size(234, 30);
            this.LeaveReview.TabIndex = 33;
            this.LeaveReview.Text = "LeaveReview";
            this.LeaveReview.UseVisualStyleBackColor = false;
            this.LeaveReview.Click += new System.EventHandler(this.LeaveReview_Click);
            // 
            // ReviewOutputMessage
            // 
            this.ReviewOutputMessage.AutoSize = true;
            this.ReviewOutputMessage.Location = new System.Drawing.Point(1165, 752);
            this.ReviewOutputMessage.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ReviewOutputMessage.Name = "ReviewOutputMessage";
            this.ReviewOutputMessage.Size = new System.Drawing.Size(0, 20);
            this.ReviewOutputMessage.TabIndex = 34;
            // 
            // EditReviewButton
            // 
            this.EditReviewButton.BackColor = System.Drawing.Color.DarkGray;
            this.EditReviewButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EditReviewButton.Location = new System.Drawing.Point(1168, 774);
            this.EditReviewButton.Margin = new System.Windows.Forms.Padding(2);
            this.EditReviewButton.Name = "EditReviewButton";
            this.EditReviewButton.Size = new System.Drawing.Size(183, 37);
            this.EditReviewButton.TabIndex = 35;
            this.EditReviewButton.Text = "Edit";
            this.EditReviewButton.UseVisualStyleBackColor = false;
            this.EditReviewButton.Click += new System.EventHandler(this.EditReviewButton_Click);
            // 
            // DeleteReviewButton
            // 
            this.DeleteReviewButton.BackColor = System.Drawing.Color.DarkGray;
            this.DeleteReviewButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeleteReviewButton.Location = new System.Drawing.Point(1378, 774);
            this.DeleteReviewButton.Margin = new System.Windows.Forms.Padding(2);
            this.DeleteReviewButton.Name = "DeleteReviewButton";
            this.DeleteReviewButton.Size = new System.Drawing.Size(181, 37);
            this.DeleteReviewButton.TabIndex = 36;
            this.DeleteReviewButton.Text = "Delete";
            this.DeleteReviewButton.UseVisualStyleBackColor = false;
            this.DeleteReviewButton.Click += new System.EventHandler(this.DeleteReviewButton_Click);
            // 
            // CancelDeleteButton
            // 
            this.CancelDeleteButton.BackColor = System.Drawing.Color.DarkGray;
            this.CancelDeleteButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CancelDeleteButton.Location = new System.Drawing.Point(458, 862);
            this.CancelDeleteButton.Margin = new System.Windows.Forms.Padding(2);
            this.CancelDeleteButton.Name = "CancelDeleteButton";
            this.CancelDeleteButton.Size = new System.Drawing.Size(187, 29);
            this.CancelDeleteButton.TabIndex = 37;
            this.CancelDeleteButton.Text = "No";
            this.CancelDeleteButton.UseVisualStyleBackColor = false;
            this.CancelDeleteButton.Click += new System.EventHandler(this.CancelDeleteButton_Click);
            // 
            // ConfirmDeleteButton
            // 
            this.ConfirmDeleteButton.BackColor = System.Drawing.Color.DarkGray;
            this.ConfirmDeleteButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ConfirmDeleteButton.Location = new System.Drawing.Point(169, 862);
            this.ConfirmDeleteButton.Margin = new System.Windows.Forms.Padding(2);
            this.ConfirmDeleteButton.Name = "ConfirmDeleteButton";
            this.ConfirmDeleteButton.Size = new System.Drawing.Size(187, 29);
            this.ConfirmDeleteButton.TabIndex = 38;
            this.ConfirmDeleteButton.Text = "Yes";
            this.ConfirmDeleteButton.UseVisualStyleBackColor = false;
            this.ConfirmDeleteButton.Click += new System.EventHandler(this.ConfirmDeleteButton_Click);
            // 
            // DeleteReviewMessage
            // 
            this.DeleteReviewMessage.AutoSize = true;
            this.DeleteReviewMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteReviewMessage.Location = new System.Drawing.Point(97, 901);
            this.DeleteReviewMessage.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.DeleteReviewMessage.Name = "DeleteReviewMessage";
            this.DeleteReviewMessage.Size = new System.Drawing.Size(655, 26);
            this.DeleteReviewMessage.TabIndex = 39;
            this.DeleteReviewMessage.Text = "Are you sure you want to delete this review (cannot be recovered)?";
            // 
            // FiltersListBox
            // 
            this.FiltersListBox.BackColor = System.Drawing.Color.DarkGray;
            this.FiltersListBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.FiltersListBox.FormattingEnabled = true;
            this.FiltersListBox.ItemHeight = 20;
            this.FiltersListBox.Location = new System.Drawing.Point(564, 78);
            this.FiltersListBox.Margin = new System.Windows.Forms.Padding(2);
            this.FiltersListBox.Name = "FiltersListBox";
            this.FiltersListBox.Size = new System.Drawing.Size(188, 360);
            this.FiltersListBox.TabIndex = 40;
            this.FiltersListBox.SelectedIndexChanged += new System.EventHandler(this.FiltersListBox_SelectedIndexChanged);
            // 
            // AfterDatePicker
            // 
            this.AfterDatePicker.Location = new System.Drawing.Point(1031, 120);
            this.AfterDatePicker.Margin = new System.Windows.Forms.Padding(2);
            this.AfterDatePicker.Name = "AfterDatePicker";
            this.AfterDatePicker.Size = new System.Drawing.Size(162, 26);
            this.AfterDatePicker.TabIndex = 41;
            this.AfterDatePicker.ValueChanged += new System.EventHandler(this.AfterDatePicker_ValueChanged);
            // 
            // BeforeDatePicker
            // 
            this.BeforeDatePicker.Location = new System.Drawing.Point(1031, 201);
            this.BeforeDatePicker.Margin = new System.Windows.Forms.Padding(2);
            this.BeforeDatePicker.Name = "BeforeDatePicker";
            this.BeforeDatePicker.Size = new System.Drawing.Size(162, 26);
            this.BeforeDatePicker.TabIndex = 42;
            this.BeforeDatePicker.Value = new System.DateTime(2024, 1, 12, 0, 0, 0, 0);
            this.BeforeDatePicker.ValueChanged += new System.EventHandler(this.BeforeDatePicker_ValueChanged);
            // 
            // AfterDateLabel
            // 
            this.AfterDateLabel.AutoSize = true;
            this.AfterDateLabel.Location = new System.Drawing.Point(1032, 83);
            this.AfterDateLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.AfterDateLabel.Name = "AfterDateLabel";
            this.AfterDateLabel.Size = new System.Drawing.Size(79, 20);
            this.AfterDateLabel.TabIndex = 43;
            this.AfterDateLabel.Text = "AfterDate";
            // 
            // BeforeDateLabel
            // 
            this.BeforeDateLabel.AutoSize = true;
            this.BeforeDateLabel.Location = new System.Drawing.Point(1032, 162);
            this.BeforeDateLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.BeforeDateLabel.Name = "BeforeDateLabel";
            this.BeforeDateLabel.Size = new System.Drawing.Size(100, 20);
            this.BeforeDateLabel.TabIndex = 44;
            this.BeforeDateLabel.Text = "Before Date:";
            // 
            // ActivateDateRange
            // 
            this.ActivateDateRange.AutoSize = true;
            this.ActivateDateRange.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ActivateDateRange.Location = new System.Drawing.Point(1205, 201);
            this.ActivateDateRange.Margin = new System.Windows.Forms.Padding(2);
            this.ActivateDateRange.Name = "ActivateDateRange";
            this.ActivateDateRange.Size = new System.Drawing.Size(198, 28);
            this.ActivateDateRange.TabIndex = 45;
            this.ActivateDateRange.Text = "Activate Date Range";
            this.ActivateDateRange.UseVisualStyleBackColor = true;
            this.ActivateDateRange.CheckedChanged += new System.EventHandler(this.ActivateDateRange_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkCyan;
            this.ClientSize = new System.Drawing.Size(1634, 907);
            this.Controls.Add(this.ActivateDateRange);
            this.Controls.Add(this.BeforeDateLabel);
            this.Controls.Add(this.AfterDateLabel);
            this.Controls.Add(this.BeforeDatePicker);
            this.Controls.Add(this.AfterDatePicker);
            this.Controls.Add(this.FiltersListBox);
            this.Controls.Add(this.DeleteReviewMessage);
            this.Controls.Add(this.ConfirmDeleteButton);
            this.Controls.Add(this.CancelDeleteButton);
            this.Controls.Add(this.DeleteReviewButton);
            this.Controls.Add(this.EditReviewButton);
            this.Controls.Add(this.ReviewOutputMessage);
            this.Controls.Add(this.LeaveReview);
            this.Controls.Add(this.EnteredReviewDescription);
            this.Controls.Add(this.EnteredReviewRating);
            this.Controls.Add(this.LeaveReviewDescriptionLabel);
            this.Controls.Add(this.LeaveReviewRatingLabel);
            this.Controls.Add(this.LeaveReviewLabel);
            this.Controls.Add(this.SignedInAsLabel);
            this.Controls.Add(this.LogOut);
            this.Controls.Add(this.LoginMessage);
            this.Controls.Add(this.EnterLoginDetails);
            this.Controls.Add(this.SelectedReviewDescription);
            this.Controls.Add(this.SelectedReviewDate);
            this.Controls.Add(this.SelectedReviewRating);
            this.Controls.Add(this.ReviewDateLabel);
            this.Controls.Add(this.ReviewDescriptionLabel);
            this.Controls.Add(this.ReviewRatingLabel);
            this.Controls.Add(this.SelectedRestaurantTags);
            this.Controls.Add(this.SelectedRestaurantRating);
            this.Controls.Add(this.EnterRestaurantSearch);
            this.Controls.Add(this.EnteredPassword);
            this.Controls.Add(this.EnteredEmail);
            this.Controls.Add(this.PasswordLabel);
            this.Controls.Add(this.EmailLabel);
            this.Controls.Add(this.SignInLabel);
            this.Controls.Add(this.ReviewsListBox);
            this.Controls.Add(this.RestaurantReviewsLabel);
            this.Controls.Add(this.TagsLabel);
            this.Controls.Add(this.RatingLabel);
            this.Controls.Add(this.SearchLabel);
            this.Controls.Add(this.SearchRestaurants);
            this.Controls.Add(this.RestaurantsListBox);
            this.Controls.Add(this.FiltersLabel);
            this.Controls.Add(this.RestaurantsLabel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label RestaurantsLabel;
        private System.Windows.Forms.Label FiltersLabel;
        private System.Windows.Forms.ListBox RestaurantsListBox;
        private System.Windows.Forms.TextBox SearchRestaurants;
        private System.Windows.Forms.Label SearchLabel;
        private System.Windows.Forms.Label RatingLabel;
        private System.Windows.Forms.Label TagsLabel;
        private System.Windows.Forms.Label RestaurantReviewsLabel;
        private System.Windows.Forms.ListBox ReviewsListBox;
        private System.Windows.Forms.Label SignInLabel;
        private System.Windows.Forms.Label EmailLabel;
        private System.Windows.Forms.Label PasswordLabel;
        private System.Windows.Forms.TextBox EnteredEmail;
        private System.Windows.Forms.TextBox EnteredPassword;
        private System.Windows.Forms.Button EnterRestaurantSearch;
        private System.Windows.Forms.Label SelectedRestaurantRating;
        private System.Windows.Forms.Label SelectedRestaurantTags;
        private System.Windows.Forms.Label ReviewRatingLabel;
        private System.Windows.Forms.Label ReviewDescriptionLabel;
        private System.Windows.Forms.Label ReviewDateLabel;
        private System.Windows.Forms.Label SelectedReviewRating;
        private System.Windows.Forms.Label SelectedReviewDate;
        private System.Windows.Forms.Label SelectedReviewDescription;
        private System.Windows.Forms.Button EnterLoginDetails;
        private System.Windows.Forms.Label LoginMessage;
        private System.Windows.Forms.Button LogOut;
        private System.Windows.Forms.Label SignedInAsLabel;
        private System.Windows.Forms.Label LeaveReviewLabel;
        private System.Windows.Forms.Label LeaveReviewRatingLabel;
        private System.Windows.Forms.Label LeaveReviewDescriptionLabel;
        private System.Windows.Forms.TextBox EnteredReviewRating;
        private System.Windows.Forms.TextBox EnteredReviewDescription;
        private System.Windows.Forms.Button LeaveReview;
        private System.Windows.Forms.Label ReviewOutputMessage;
        private System.Windows.Forms.Button EditReviewButton;
        private System.Windows.Forms.Button DeleteReviewButton;
        private System.Windows.Forms.Button CancelDeleteButton;
        private System.Windows.Forms.Button ConfirmDeleteButton;
        private System.Windows.Forms.Label DeleteReviewMessage;
        private System.Windows.Forms.ListBox FiltersListBox;
        private System.Windows.Forms.DateTimePicker AfterDatePicker;
        private System.Windows.Forms.DateTimePicker BeforeDatePicker;
        private System.Windows.Forms.Label AfterDateLabel;
        private System.Windows.Forms.Label BeforeDateLabel;
        private System.Windows.Forms.CheckBox ActivateDateRange;
    }
}

