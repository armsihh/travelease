namespace travelease
{
    partial class TravelerTripDashBoard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TravelerTripDashBoard));
            this.dgvTrips = new System.Windows.Forms.DataGridView();
            this.TripManagerButton = new System.Windows.Forms.ToolStripButton();
            this.tripdashboradbtn = new System.Windows.Forms.ToolStripButton();
            this.tripsearchbtn = new System.Windows.Forms.ToolStripButton();
            this.digitaltravelpassbtn = new System.Windows.Forms.ToolStripButton();
            this.reviewbtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.LogoutButton = new System.Windows.Forms.ToolStripButton();
            this.TourOpComment = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.TravelEaseButton = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.NotifButton = new System.Windows.Forms.ToolStripButton();
            this.btnconfirmations = new System.Windows.Forms.Button();
            this.btncancellations = new System.Windows.Forms.Button();
            this.btnitinery = new System.Windows.Forms.Button();
            this.btnTrip = new System.Windows.Forms.Button();
            this.lbltripdashboard = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrips)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTrips
            // 
            this.dgvTrips.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvTrips.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrips.Location = new System.Drawing.Point(118, 205);
            this.dgvTrips.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvTrips.Name = "dgvTrips";
            this.dgvTrips.RowHeadersWidth = 62;
            this.dgvTrips.RowTemplate.Height = 28;
            this.dgvTrips.Size = new System.Drawing.Size(673, 125);
            this.dgvTrips.TabIndex = 27;
            this.dgvTrips.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTrips_CellContentClick);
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
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 29);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 29);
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
            // TourOpComment
            // 
            this.TourOpComment.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TourOpComment.Name = "TourOpComment";
            this.TourOpComment.Size = new System.Drawing.Size(91, 26);
            this.TourOpComment.Text = "For Travelers";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 29);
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
            this.toolStrip1.Size = new System.Drawing.Size(954, 29);
            this.toolStrip1.TabIndex = 26;
            this.toolStrip1.Text = "toolStrip1";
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
            // btnconfirmations
            // 
            this.btnconfirmations.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnconfirmations.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnconfirmations.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnconfirmations.Location = new System.Drawing.Point(477, 129);
            this.btnconfirmations.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnconfirmations.Name = "btnconfirmations";
            this.btnconfirmations.Size = new System.Drawing.Size(105, 43);
            this.btnconfirmations.TabIndex = 25;
            this.btnconfirmations.Text = "Show Booking Confirmations";
            this.btnconfirmations.UseVisualStyleBackColor = false;
            // 
            // btncancellations
            // 
            this.btncancellations.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btncancellations.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncancellations.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btncancellations.Location = new System.Drawing.Point(662, 128);
            this.btncancellations.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btncancellations.Name = "btncancellations";
            this.btncancellations.Size = new System.Drawing.Size(111, 44);
            this.btncancellations.TabIndex = 24;
            this.btncancellations.Text = "Show Cancellation Policies";
            this.btncancellations.UseVisualStyleBackColor = false;
            // 
            // btnitinery
            // 
            this.btnitinery.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnitinery.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnitinery.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnitinery.Location = new System.Drawing.Point(308, 129);
            this.btnitinery.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnitinery.Name = "btnitinery";
            this.btnitinery.Size = new System.Drawing.Size(100, 44);
            this.btnitinery.TabIndex = 23;
            this.btnitinery.Text = "Show Itineraries";
            this.btnitinery.UseVisualStyleBackColor = false;
            // 
            // btnTrip
            // 
            this.btnTrip.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnTrip.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrip.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnTrip.Location = new System.Drawing.Point(146, 129);
            this.btnTrip.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnTrip.Name = "btnTrip";
            this.btnTrip.Size = new System.Drawing.Size(100, 45);
            this.btnTrip.TabIndex = 22;
            this.btnTrip.Text = "Show Upcoming Trip";
            this.btnTrip.UseVisualStyleBackColor = false;
            // 
            // lbltripdashboard
            // 
            this.lbltripdashboard.AutoSize = true;
            this.lbltripdashboard.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltripdashboard.Location = new System.Drawing.Point(365, 76);
            this.lbltripdashboard.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbltripdashboard.Name = "lbltripdashboard";
            this.lbltripdashboard.Size = new System.Drawing.Size(144, 25);
            this.lbltripdashboard.TabIndex = 21;
            this.lbltripdashboard.Text = "TripDashboard";
            // 
            // TravelerTripDashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(954, 366);
            this.Controls.Add(this.dgvTrips);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.btnconfirmations);
            this.Controls.Add(this.btncancellations);
            this.Controls.Add(this.btnitinery);
            this.Controls.Add(this.btnTrip);
            this.Controls.Add(this.lbltripdashboard);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "TravelerTripDashBoard";
            this.Text = "TravelerTripDashBoard";
            this.Load += new System.EventHandler(this.TravelerTripDashBoard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrips)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvTrips;
        private System.Windows.Forms.ToolStripButton TripManagerButton;
        private System.Windows.Forms.ToolStripButton tripdashboradbtn;
        private System.Windows.Forms.ToolStripButton tripsearchbtn;
        private System.Windows.Forms.ToolStripButton digitaltravelpassbtn;
        private System.Windows.Forms.ToolStripButton reviewbtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton LogoutButton;
        private System.Windows.Forms.ToolStripLabel TourOpComment;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton TravelEaseButton;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton NotifButton;
        private System.Windows.Forms.Button btnconfirmations;
        private System.Windows.Forms.Button btncancellations;
        private System.Windows.Forms.Button btnitinery;
        private System.Windows.Forms.Button btnTrip;
        private System.Windows.Forms.Label lbltripdashboard;
    }
}