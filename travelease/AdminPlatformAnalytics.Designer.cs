namespace travelease
{
    partial class AdminPlatformAnalytics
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminPlatformAnalytics));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend6 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.chart2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.TravelEaseButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.AdminComment = new System.Windows.Forms.ToolStripLabel();
            this.LogoutButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.NotifButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.PlatformAnalyticsButton = new System.Windows.Forms.ToolStripButton();
            this.ReviewModeratorButton = new System.Windows.Forms.ToolStripButton();
            this.TourCatManagerButton = new System.Windows.Forms.ToolStripButton();
            this.UserManagerButton = new System.Windows.Forms.ToolStripButton();
            this.welcomelabel = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.chart4 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chart2)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart4)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(70, 6);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 65);
            this.label1.TabIndex = 41;
            this.label1.Text = "User Traffic";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // chart2
            // 
            chartArea4.Name = "ChartArea1";
            this.chart2.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chart2.Legends.Add(legend4);
            this.chart2.Location = new System.Drawing.Point(21, 72);
            this.chart2.Margin = new System.Windows.Forms.Padding(2);
            this.chart2.Name = "chart2";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chart2.Series.Add(series4);
            this.chart2.Size = new System.Drawing.Size(200, 195);
            this.chart2.TabIndex = 39;
            this.chart2.Text = "chart2";
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.DodgerBlue;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TravelEaseButton,
            this.toolStripSeparator1,
            this.AdminComment,
            this.LogoutButton,
            this.toolStripSeparator2,
            this.NotifButton,
            this.toolStripSeparator3,
            this.PlatformAnalyticsButton,
            this.ReviewModeratorButton,
            this.TourCatManagerButton,
            this.UserManagerButton});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(950, 34);
            this.toolStrip1.TabIndex = 42;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // TravelEaseButton
            // 
            this.TravelEaseButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.TravelEaseButton.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TravelEaseButton.Image = ((System.Drawing.Image)(resources.GetObject("TravelEaseButton.Image")));
            this.TravelEaseButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TravelEaseButton.Name = "TravelEaseButton";
            this.TravelEaseButton.Size = new System.Drawing.Size(141, 31);
            this.TravelEaseButton.Text = "TravelEase";
            this.TravelEaseButton.Click += new System.EventHandler(this.TravelEaseButton_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 34);
            // 
            // AdminComment
            // 
            this.AdminComment.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminComment.Name = "AdminComment";
            this.AdminComment.Size = new System.Drawing.Size(94, 31);
            this.AdminComment.Text = "For Admins";
            // 
            // LogoutButton
            // 
            this.LogoutButton.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.LogoutButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.LogoutButton.Image = ((System.Drawing.Image)(resources.GetObject("LogoutButton.Image")));
            this.LogoutButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.LogoutButton.Name = "LogoutButton";
            this.LogoutButton.Size = new System.Drawing.Size(60, 31);
            this.LogoutButton.Text = "Logout";
            this.LogoutButton.Click += new System.EventHandler(this.LogoutButton_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 34);
            // 
            // NotifButton
            // 
            this.NotifButton.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.NotifButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.NotifButton.Image = ((System.Drawing.Image)(resources.GetObject("NotifButton.Image")));
            this.NotifButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.NotifButton.Name = "NotifButton";
            this.NotifButton.Size = new System.Drawing.Size(29, 31);
            this.NotifButton.Text = "Notifications";
            this.NotifButton.Click += new System.EventHandler(this.NotifButton_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 34);
            // 
            // PlatformAnalyticsButton
            // 
            this.PlatformAnalyticsButton.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.PlatformAnalyticsButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.PlatformAnalyticsButton.Image = ((System.Drawing.Image)(resources.GetObject("PlatformAnalyticsButton.Image")));
            this.PlatformAnalyticsButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.PlatformAnalyticsButton.Name = "PlatformAnalyticsButton";
            this.PlatformAnalyticsButton.Size = new System.Drawing.Size(133, 31);
            this.PlatformAnalyticsButton.Text = "Platform Analytics";
            this.PlatformAnalyticsButton.Click += new System.EventHandler(this.PlatformAnalyticsButton_Click);
            // 
            // ReviewModeratorButton
            // 
            this.ReviewModeratorButton.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.ReviewModeratorButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.ReviewModeratorButton.Image = ((System.Drawing.Image)(resources.GetObject("ReviewModeratorButton.Image")));
            this.ReviewModeratorButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ReviewModeratorButton.Name = "ReviewModeratorButton";
            this.ReviewModeratorButton.Size = new System.Drawing.Size(135, 31);
            this.ReviewModeratorButton.Text = "Review Moderator";
            this.ReviewModeratorButton.Click += new System.EventHandler(this.ReviewModeratorButton_Click);
            // 
            // TourCatManagerButton
            // 
            this.TourCatManagerButton.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.TourCatManagerButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.TourCatManagerButton.Image = ((System.Drawing.Image)(resources.GetObject("TourCatManagerButton.Image")));
            this.TourCatManagerButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TourCatManagerButton.Name = "TourCatManagerButton";
            this.TourCatManagerButton.Size = new System.Drawing.Size(169, 31);
            this.TourCatManagerButton.Text = "Tour Category Manager";
            this.TourCatManagerButton.Click += new System.EventHandler(this.TourCatManagerButton_Click);
            // 
            // UserManagerButton
            // 
            this.UserManagerButton.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.UserManagerButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.UserManagerButton.Image = ((System.Drawing.Image)(resources.GetObject("UserManagerButton.Image")));
            this.UserManagerButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.UserManagerButton.Name = "UserManagerButton";
            this.UserManagerButton.Size = new System.Drawing.Size(105, 31);
            this.UserManagerButton.Text = "User Manager";
            this.UserManagerButton.Click += new System.EventHandler(this.UserManagerButton_Click);
            // 
            // welcomelabel
            // 
            this.welcomelabel.AutoSize = true;
            this.welcomelabel.Font = new System.Drawing.Font("Arial Rounded MT Bold", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcomelabel.Location = new System.Drawing.Point(22, 51);
            this.welcomelabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.welcomelabel.Name = "welcomelabel";
            this.welcomelabel.Size = new System.Drawing.Size(265, 32);
            this.welcomelabel.TabIndex = 43;
            this.welcomelabel.Text = "Platform Analytics";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.chart2);
            this.panel1.Location = new System.Drawing.Point(346, 109);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(241, 313);
            this.panel1.TabIndex = 46;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(67, 6);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 64);
            this.label4.TabIndex = 42;
            this.label4.Text = "Booking Trends";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel2.Controls.Add(this.chart4);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(70, 109);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(241, 313);
            this.panel2.TabIndex = 47;
            // 
            // chart4
            // 
            chartArea5.Name = "ChartArea1";
            this.chart4.ChartAreas.Add(chartArea5);
            legend5.Name = "Legend1";
            this.chart4.Legends.Add(legend5);
            this.chart4.Location = new System.Drawing.Point(21, 72);
            this.chart4.Margin = new System.Windows.Forms.Padding(2);
            this.chart4.Name = "chart4";
            series5.ChartArea = "ChartArea1";
            series5.Legend = "Legend1";
            series5.Name = "Series1";
            this.chart4.Series.Add(series5);
            this.chart4.Size = new System.Drawing.Size(200, 195);
            this.chart4.TabIndex = 39;
            this.chart4.Text = "chart4";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.chart1);
            this.panel3.Location = new System.Drawing.Point(627, 109);
            this.panel3.Margin = new System.Windows.Forms.Padding(2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(241, 313);
            this.panel3.TabIndex = 47;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(54, 7);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 64);
            this.label2.TabIndex = 43;
            this.label2.Text = "Revenue Generated";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chart1
            // 
            chartArea6.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea6);
            legend6.Name = "Legend1";
            this.chart1.Legends.Add(legend6);
            this.chart1.Location = new System.Drawing.Point(21, 72);
            this.chart1.Margin = new System.Windows.Forms.Padding(2);
            this.chart1.Name = "chart1";
            series6.ChartArea = "ChartArea1";
            series6.Legend = "Legend1";
            series6.Name = "Series1";
            this.chart1.Series.Add(series6);
            this.chart1.Size = new System.Drawing.Size(200, 195);
            this.chart1.TabIndex = 39;
            this.chart1.Text = "chart1";
            // 
            // AdminPlatformAnalytics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(950, 448);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.welcomelabel);
            this.Controls.Add(this.toolStrip1);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "AdminPlatformAnalytics";
            this.Text = "AdminPlatformAnalytics";
            this.Load += new System.EventHandler(this.AdminPlatformAnalytics_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart2)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart4)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart2;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton TravelEaseButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel AdminComment;
        private System.Windows.Forms.ToolStripButton LogoutButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton NotifButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton PlatformAnalyticsButton;
        private System.Windows.Forms.ToolStripButton ReviewModeratorButton;
        private System.Windows.Forms.ToolStripButton TourCatManagerButton;
        private System.Windows.Forms.ToolStripButton UserManagerButton;
        private System.Windows.Forms.Label welcomelabel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}