namespace travelease
{
    partial class TravelerTripSearch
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TravelerTripSearch));
            this.tripdashboradbtn = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.TravelEaseButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.TourOpComment = new System.Windows.Forms.ToolStripLabel();
            this.LogoutButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.NotifButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.reviewbtn = new System.Windows.Forms.ToolStripButton();
            this.digitaltravelpassbtn = new System.Windows.Forms.ToolStripButton();
            this.tripsearchbtn = new System.Windows.Forms.ToolStripButton();
            this.TripManagerButton = new System.Windows.Forms.ToolStripButton();
            this.button2 = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvTrips = new System.Windows.Forms.DataGridView();
            this.Maximum = new System.Windows.Forms.NumericUpDown();
            this.Minimum = new System.Windows.Forms.NumericUpDown();
            this.dtEnd = new System.Windows.Forms.DateTimePicker();
            this.dtStart = new System.Windows.Forms.DateTimePicker();
            this.cmbGroupSize = new System.Windows.Forms.ComboBox();
            this.cmbDestination = new System.Windows.Forms.ComboBox();
            this.cmbActivity = new System.Windows.Forms.ComboBox();
            this.txtSearchKeyword = new System.Windows.Forms.TextBox();
            this.PriceRange = new System.Windows.Forms.Label();
            this.EndDate = new System.Windows.Forms.Label();
            this.StartDate = new System.Windows.Forms.Label();
            this.GroupSize = new System.Windows.Forms.Label();
            this.ActivityType = new System.Windows.Forms.Label();
            this.Destination = new System.Windows.Forms.Label();
            this.Search = new System.Windows.Forms.Label();
            this.triplistinglabel = new System.Windows.Forms.Label();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrips)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Maximum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Minimum)).BeginInit();
            this.SuspendLayout();
            // 
            // tripdashboradbtn
            // 
            this.tripdashboradbtn.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tripdashboradbtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tripdashboradbtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tripdashboradbtn.Image = ((System.Drawing.Image)(resources.GetObject("tripdashboradbtn.Image")));
            this.tripdashboradbtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tripdashboradbtn.Name = "tripdashboradbtn";
            this.tripdashboradbtn.Size = new System.Drawing.Size(90, 26);
            this.tripdashboradbtn.Text = "Trip Dashboard";
            this.tripdashboradbtn.Click += new System.EventHandler(this.tripdashboradbtn_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.DodgerBlue;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TravelEaseButton,
            this.toolStripSeparator1,
            this.TourOpComment,
            this.LogoutButton,
            this.toolStripSeparator2,
            this.NotifButton,
            this.toolStripSeparator3,
            this.reviewbtn,
            this.digitaltravelpassbtn,
            this.tripsearchbtn,
            this.tripdashboradbtn,
            this.TripManagerButton});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(934, 29);
            this.toolStrip1.TabIndex = 37;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // TravelEaseButton
            // 
            this.TravelEaseButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.TravelEaseButton.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TravelEaseButton.Image = ((System.Drawing.Image)(resources.GetObject("TravelEaseButton.Image")));
            this.TravelEaseButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TravelEaseButton.Name = "TravelEaseButton";
            this.TravelEaseButton.Size = new System.Drawing.Size(116, 26);
            this.TravelEaseButton.Text = "TravelEase";
            this.TravelEaseButton.Click += new System.EventHandler(this.TravelEaseButton_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 29);
            // 
            // TourOpComment
            // 
            this.TourOpComment.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TourOpComment.Name = "TourOpComment";
            this.TourOpComment.Size = new System.Drawing.Size(91, 26);
            this.TourOpComment.Text = "For Travelers";
            // 
            // LogoutButton
            // 
            this.LogoutButton.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.LogoutButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.LogoutButton.Image = ((System.Drawing.Image)(resources.GetObject("LogoutButton.Image")));
            this.LogoutButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.LogoutButton.Name = "LogoutButton";
            this.LogoutButton.Size = new System.Drawing.Size(49, 26);
            this.LogoutButton.Text = "Logout";
            this.LogoutButton.Click += new System.EventHandler(this.LogoutButton_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 29);
            // 
            // NotifButton
            // 
            this.NotifButton.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.NotifButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.NotifButton.Image = ((System.Drawing.Image)(resources.GetObject("NotifButton.Image")));
            this.NotifButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.NotifButton.Name = "NotifButton";
            this.NotifButton.Size = new System.Drawing.Size(24, 26);
            this.NotifButton.Text = "Notifications";
            this.NotifButton.Click += new System.EventHandler(this.NotifButton_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 29);
            // 
            // reviewbtn
            // 
            this.reviewbtn.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.reviewbtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.reviewbtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reviewbtn.Image = ((System.Drawing.Image)(resources.GetObject("reviewbtn.Image")));
            this.reviewbtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.reviewbtn.Name = "reviewbtn";
            this.reviewbtn.Size = new System.Drawing.Size(48, 26);
            this.reviewbtn.Text = "Review";
            this.reviewbtn.Click += new System.EventHandler(this.reviewbtn_Click);
            // 
            // digitaltravelpassbtn
            // 
            this.digitaltravelpassbtn.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.digitaltravelpassbtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.digitaltravelpassbtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digitaltravelpassbtn.Image = ((System.Drawing.Image)(resources.GetObject("digitaltravelpassbtn.Image")));
            this.digitaltravelpassbtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.digitaltravelpassbtn.Name = "digitaltravelpassbtn";
            this.digitaltravelpassbtn.Size = new System.Drawing.Size(104, 26);
            this.digitaltravelpassbtn.Text = "Digital Travel Pass";
            this.digitaltravelpassbtn.Click += new System.EventHandler(this.digitaltravelpassbtn_Click);
            // 
            // tripsearchbtn
            // 
            this.tripsearchbtn.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tripsearchbtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tripsearchbtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tripsearchbtn.Image = ((System.Drawing.Image)(resources.GetObject("tripsearchbtn.Image")));
            this.tripsearchbtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tripsearchbtn.Name = "tripsearchbtn";
            this.tripsearchbtn.Size = new System.Drawing.Size(68, 26);
            this.tripsearchbtn.Text = "Trip Search";
            this.tripsearchbtn.Click += new System.EventHandler(this.tripsearchbtn_Click);
            // 
            // TripManagerButton
            // 
            this.TripManagerButton.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.TripManagerButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.TripManagerButton.Image = ((System.Drawing.Image)(resources.GetObject("TripManagerButton.Image")));
            this.TripManagerButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TripManagerButton.Name = "TripManagerButton";
            this.TripManagerButton.Size = new System.Drawing.Size(119, 26);
            this.TripManagerButton.Text = "Profile Management";
            this.TripManagerButton.Click += new System.EventHandler(this.TripManagerButton_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button2.Location = new System.Drawing.Point(558, 316);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(175, 66);
            this.button2.TabIndex = 36;
            this.button2.Text = "BookNow";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(318, 78);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(69, 33);
            this.btnSearch.TabIndex = 35;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // dgvTrips
            // 
            this.dgvTrips.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvTrips.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrips.Location = new System.Drawing.Point(425, 63);
            this.dgvTrips.Name = "dgvTrips";
            this.dgvTrips.RowHeadersWidth = 62;
            this.dgvTrips.RowTemplate.Height = 28;
            this.dgvTrips.Size = new System.Drawing.Size(450, 202);
            this.dgvTrips.TabIndex = 34;
            this.dgvTrips.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTrips_CellContentClick);
            // 
            // Maximum
            // 
            this.Maximum.Location = new System.Drawing.Point(150, 396);
            this.Maximum.Name = "Maximum";
            this.Maximum.Size = new System.Drawing.Size(110, 20);
            this.Maximum.TabIndex = 33;
            // 
            // Minimum
            // 
            this.Minimum.Location = new System.Drawing.Point(149, 362);
            this.Minimum.Name = "Minimum";
            this.Minimum.Size = new System.Drawing.Size(110, 20);
            this.Minimum.TabIndex = 32;
            // 
            // dtEnd
            // 
            this.dtEnd.Location = new System.Drawing.Point(149, 318);
            this.dtEnd.Name = "dtEnd";
            this.dtEnd.Size = new System.Drawing.Size(184, 20);
            this.dtEnd.TabIndex = 31;
            // 
            // dtStart
            // 
            this.dtStart.Location = new System.Drawing.Point(149, 273);
            this.dtStart.Name = "dtStart";
            this.dtStart.Size = new System.Drawing.Size(184, 20);
            this.dtStart.TabIndex = 30;
            // 
            // cmbGroupSize
            // 
            this.cmbGroupSize.FormattingEnabled = true;
            this.cmbGroupSize.Location = new System.Drawing.Point(149, 230);
            this.cmbGroupSize.Name = "cmbGroupSize";
            this.cmbGroupSize.Size = new System.Drawing.Size(148, 21);
            this.cmbGroupSize.TabIndex = 29;
            // 
            // cmbDestination
            // 
            this.cmbDestination.FormattingEnabled = true;
            this.cmbDestination.Location = new System.Drawing.Point(149, 182);
            this.cmbDestination.Name = "cmbDestination";
            this.cmbDestination.Size = new System.Drawing.Size(148, 21);
            this.cmbDestination.TabIndex = 28;
            // 
            // cmbActivity
            // 
            this.cmbActivity.FormattingEnabled = true;
            this.cmbActivity.Location = new System.Drawing.Point(148, 130);
            this.cmbActivity.Name = "cmbActivity";
            this.cmbActivity.Size = new System.Drawing.Size(149, 21);
            this.cmbActivity.TabIndex = 27;
            // 
            // txtSearchKeyword
            // 
            this.txtSearchKeyword.Location = new System.Drawing.Point(148, 84);
            this.txtSearchKeyword.Name = "txtSearchKeyword";
            this.txtSearchKeyword.Size = new System.Drawing.Size(149, 20);
            this.txtSearchKeyword.TabIndex = 26;
            // 
            // PriceRange
            // 
            this.PriceRange.AutoSize = true;
            this.PriceRange.Location = new System.Drawing.Point(32, 362);
            this.PriceRange.Name = "PriceRange";
            this.PriceRange.Size = new System.Drawing.Size(63, 13);
            this.PriceRange.TabIndex = 25;
            this.PriceRange.Text = "PriceRange";
            // 
            // EndDate
            // 
            this.EndDate.AutoSize = true;
            this.EndDate.Location = new System.Drawing.Point(32, 318);
            this.EndDate.Name = "EndDate";
            this.EndDate.Size = new System.Drawing.Size(49, 13);
            this.EndDate.TabIndex = 24;
            this.EndDate.Text = "EndDate";
            // 
            // StartDate
            // 
            this.StartDate.AutoSize = true;
            this.StartDate.Location = new System.Drawing.Point(32, 277);
            this.StartDate.Name = "StartDate";
            this.StartDate.Size = new System.Drawing.Size(52, 13);
            this.StartDate.TabIndex = 23;
            this.StartDate.Text = "StartDate";
            // 
            // GroupSize
            // 
            this.GroupSize.AutoSize = true;
            this.GroupSize.Location = new System.Drawing.Point(32, 230);
            this.GroupSize.Name = "GroupSize";
            this.GroupSize.Size = new System.Drawing.Size(56, 13);
            this.GroupSize.TabIndex = 22;
            this.GroupSize.Text = "GroupSize";
            // 
            // ActivityType
            // 
            this.ActivityType.AutoSize = true;
            this.ActivityType.Location = new System.Drawing.Point(26, 130);
            this.ActivityType.Name = "ActivityType";
            this.ActivityType.Size = new System.Drawing.Size(65, 13);
            this.ActivityType.TabIndex = 21;
            this.ActivityType.Text = "ActivityType";
            // 
            // Destination
            // 
            this.Destination.AutoSize = true;
            this.Destination.Location = new System.Drawing.Point(29, 184);
            this.Destination.Name = "Destination";
            this.Destination.Size = new System.Drawing.Size(60, 13);
            this.Destination.TabIndex = 20;
            this.Destination.Text = "Destination";
            // 
            // Search
            // 
            this.Search.AutoSize = true;
            this.Search.Location = new System.Drawing.Point(29, 89);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(64, 13);
            this.Search.TabIndex = 19;
            this.Search.Text = "SearchTrips";
            // 
            // triplistinglabel
            // 
            this.triplistinglabel.AutoSize = true;
            this.triplistinglabel.Font = new System.Drawing.Font("Arial Rounded MT Bold", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.triplistinglabel.Location = new System.Drawing.Point(23, 42);
            this.triplistinglabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.triplistinglabel.Name = "triplistinglabel";
            this.triplistinglabel.Size = new System.Drawing.Size(151, 26);
            this.triplistinglabel.TabIndex = 38;
            this.triplistinglabel.Text = "Search Trips";
            // 
            // TravelerTripSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(934, 453);
            this.Controls.Add(this.triplistinglabel);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.dgvTrips);
            this.Controls.Add(this.Maximum);
            this.Controls.Add(this.Minimum);
            this.Controls.Add(this.dtEnd);
            this.Controls.Add(this.dtStart);
            this.Controls.Add(this.cmbGroupSize);
            this.Controls.Add(this.cmbDestination);
            this.Controls.Add(this.cmbActivity);
            this.Controls.Add(this.txtSearchKeyword);
            this.Controls.Add(this.PriceRange);
            this.Controls.Add(this.EndDate);
            this.Controls.Add(this.StartDate);
            this.Controls.Add(this.GroupSize);
            this.Controls.Add(this.ActivityType);
            this.Controls.Add(this.Destination);
            this.Controls.Add(this.Search);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "TravelerTripSearch";
            this.Text = "TravelerTripSearch";
            this.Load += new System.EventHandler(this.TravelerTripSearch_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrips)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Maximum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Minimum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripButton tripdashboradbtn;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton TravelEaseButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel TourOpComment;
        private System.Windows.Forms.ToolStripButton LogoutButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton NotifButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton reviewbtn;
        private System.Windows.Forms.ToolStripButton digitaltravelpassbtn;
        private System.Windows.Forms.ToolStripButton tripsearchbtn;
        private System.Windows.Forms.ToolStripButton TripManagerButton;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvTrips;
        private System.Windows.Forms.NumericUpDown Maximum;
        private System.Windows.Forms.NumericUpDown Minimum;
        private System.Windows.Forms.DateTimePicker dtEnd;
        private System.Windows.Forms.DateTimePicker dtStart;
        private System.Windows.Forms.ComboBox cmbGroupSize;
        private System.Windows.Forms.ComboBox cmbDestination;
        private System.Windows.Forms.ComboBox cmbActivity;
        private System.Windows.Forms.TextBox txtSearchKeyword;
        private System.Windows.Forms.Label PriceRange;
        private System.Windows.Forms.Label EndDate;
        private System.Windows.Forms.Label StartDate;
        private System.Windows.Forms.Label GroupSize;
        private System.Windows.Forms.Label ActivityType;
        private System.Windows.Forms.Label Destination;
        private System.Windows.Forms.Label Search;
        private System.Windows.Forms.Label triplistinglabel;
    }
}