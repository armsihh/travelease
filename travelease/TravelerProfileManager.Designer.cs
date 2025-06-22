namespace travelease
{
    partial class TravelerProfileManager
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TravelerProfileManager));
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
            this.tripdashboradbtn = new System.Windows.Forms.ToolStripButton();
            this.TripManagerButton = new System.Windows.Forms.ToolStripButton();
            this.label4 = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.filterpanelbutton = new System.Windows.Forms.Button();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.searchybylabel = new System.Windows.Forms.Label();
            this.searchbydropbox = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.searchbytextbox = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.CloseButton = new System.Windows.Forms.Button();
            this.FilterbyStatusLabel = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.filterdropdownpanel = new System.Windows.Forms.Panel();
            this.dgvTrips = new System.Windows.Forms.DataGridView();
            this.tripID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.preflbl = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.comboboxPreferences = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.travelEaseDataSet = new travelease.TravelEaseDataSet();
            this.preferencesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.preferencesTableAdapter = new travelease.TravelEaseDataSetTableAdapters.PreferencesTableAdapter();
            this.toolStrip1.SuspendLayout();
            this.filterdropdownpanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrips)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.travelEaseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.preferencesBindingSource)).BeginInit();
            this.SuspendLayout();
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
            this.toolStrip1.Size = new System.Drawing.Size(947, 34);
            this.toolStrip1.TabIndex = 36;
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
            // TourOpComment
            // 
            this.TourOpComment.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TourOpComment.Name = "TourOpComment";
            this.TourOpComment.Size = new System.Drawing.Size(108, 31);
            this.TourOpComment.Text = "For Travelers";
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
            // reviewbtn
            // 
            this.reviewbtn.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.reviewbtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.reviewbtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reviewbtn.Image = ((System.Drawing.Image)(resources.GetObject("reviewbtn.Image")));
            this.reviewbtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.reviewbtn.Name = "reviewbtn";
            this.reviewbtn.Size = new System.Drawing.Size(60, 31);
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
            this.digitaltravelpassbtn.Size = new System.Drawing.Size(132, 31);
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
            this.tripsearchbtn.Size = new System.Drawing.Size(86, 31);
            this.tripsearchbtn.Text = "Trip Search";
            this.tripsearchbtn.Click += new System.EventHandler(this.tripsearchbtn_Click);
            // 
            // tripdashboradbtn
            // 
            this.tripdashboradbtn.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tripdashboradbtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tripdashboradbtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tripdashboradbtn.Image = ((System.Drawing.Image)(resources.GetObject("tripdashboradbtn.Image")));
            this.tripdashboradbtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tripdashboradbtn.Name = "tripdashboradbtn";
            this.tripdashboradbtn.Size = new System.Drawing.Size(115, 31);
            this.tripdashboradbtn.Text = "Trip Dashboard";
            this.tripdashboradbtn.Click += new System.EventHandler(this.tripdashboradbtn_Click);
            // 
            // TripManagerButton
            // 
            this.TripManagerButton.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.TripManagerButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.TripManagerButton.Image = ((System.Drawing.Image)(resources.GetObject("TripManagerButton.Image")));
            this.TripManagerButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TripManagerButton.Name = "TripManagerButton";
            this.TripManagerButton.Size = new System.Drawing.Size(148, 31);
            this.TripManagerButton.Text = "Profile Management";
            this.TripManagerButton.Click += new System.EventHandler(this.TripManagerButton_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(391, 158);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(239, 29);
            this.label4.TabIndex = 43;
            this.label4.Text = "View Travel History";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.LinkColor = System.Drawing.Color.DimGray;
            this.linkLabel1.Location = new System.Drawing.Point(674, 162);
            this.linkLabel1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(86, 22);
            this.linkLabel1.TabIndex = 47;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Clear Filters";
            this.linkLabel1.VisitedLinkColor = System.Drawing.Color.Gray;
            // 
            // filterpanelbutton
            // 
            this.filterpanelbutton.BackColor = System.Drawing.Color.LightCyan;
            this.filterpanelbutton.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.filterpanelbutton.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.filterpanelbutton.Location = new System.Drawing.Point(764, 158);
            this.filterpanelbutton.Margin = new System.Windows.Forms.Padding(2);
            this.filterpanelbutton.Name = "filterpanelbutton";
            this.filterpanelbutton.Size = new System.Drawing.Size(141, 26);
            this.filterpanelbutton.TabIndex = 46;
            this.filterpanelbutton.Text = "Filter Listings";
            this.filterpanelbutton.UseVisualStyleBackColor = false;
            this.filterpanelbutton.Click += new System.EventHandler(this.filterpanelbutton_Click);
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Capacity";
            this.Column5.MinimumWidth = 8;
            this.Column5.Name = "Column5";
            this.Column5.Width = 150;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "TripEndDate";
            this.Column4.MinimumWidth = 8;
            this.Column4.Name = "Column4";
            this.Column4.Width = 150;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "TripStartDate";
            this.Column3.MinimumWidth = 8;
            this.Column3.Name = "Column3";
            this.Column3.Width = 150;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "TripDescription";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            this.Column2.Width = 150;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "TripTitle";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.Width = 150;
            // 
            // searchybylabel
            // 
            this.searchybylabel.AutoSize = true;
            this.searchybylabel.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchybylabel.Location = new System.Drawing.Point(14, 43);
            this.searchybylabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.searchybylabel.Name = "searchybylabel";
            this.searchybylabel.Size = new System.Drawing.Size(68, 20);
            this.searchybylabel.TabIndex = 8;
            this.searchybylabel.Text = "Search By:";
            // 
            // searchbydropbox
            // 
            this.searchbydropbox.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchbydropbox.FormattingEnabled = true;
            this.searchbydropbox.Items.AddRange(new object[] {
            "TripID"});
            this.searchbydropbox.Location = new System.Drawing.Point(77, 41);
            this.searchbydropbox.Margin = new System.Windows.Forms.Padding(2);
            this.searchbydropbox.Name = "searchbydropbox";
            this.searchbydropbox.Size = new System.Drawing.Size(92, 28);
            this.searchbydropbox.TabIndex = 9;
            this.searchbydropbox.Text = "...";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(11, 10);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 23);
            this.label5.TabIndex = 18;
            this.label5.Text = "Filters";
            // 
            // searchbytextbox
            // 
            this.searchbytextbox.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchbytextbox.ForeColor = System.Drawing.SystemColors.GrayText;
            this.searchbytextbox.Location = new System.Drawing.Point(172, 41);
            this.searchbytextbox.Margin = new System.Windows.Forms.Padding(2);
            this.searchbytextbox.Name = "searchbytextbox";
            this.searchbytextbox.Size = new System.Drawing.Size(102, 25);
            this.searchbytextbox.TabIndex = 10;
            this.searchbytextbox.Text = "Enter  ID...";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.YellowGreen;
            this.button2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button2.Location = new System.Drawing.Point(715, 63);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(142, 26);
            this.button2.TabIndex = 19;
            this.button2.Text = "Apply Filters";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // CloseButton
            // 
            this.CloseButton.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.CloseButton.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CloseButton.Location = new System.Drawing.Point(833, 10);
            this.CloseButton.Margin = new System.Windows.Forms.Padding(2);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(24, 21);
            this.CloseButton.TabIndex = 26;
            this.CloseButton.Text = "X";
            this.CloseButton.UseVisualStyleBackColor = false;
            this.CloseButton.Click += new System.EventHandler(this.CloseButton_Click);
            // 
            // FilterbyStatusLabel
            // 
            this.FilterbyStatusLabel.AutoSize = true;
            this.FilterbyStatusLabel.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FilterbyStatusLabel.Location = new System.Drawing.Point(332, 44);
            this.FilterbyStatusLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.FilterbyStatusLabel.Name = "FilterbyStatusLabel";
            this.FilterbyStatusLabel.Size = new System.Drawing.Size(118, 20);
            this.FilterbyStatusLabel.TabIndex = 28;
            this.FilterbyStatusLabel.Text = "Select Date Of Trip:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(453, 44);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(2);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(134, 20);
            this.dateTimePicker1.TabIndex = 29;
            // 
            // filterdropdownpanel
            // 
            this.filterdropdownpanel.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.filterdropdownpanel.Controls.Add(this.dateTimePicker1);
            this.filterdropdownpanel.Controls.Add(this.FilterbyStatusLabel);
            this.filterdropdownpanel.Controls.Add(this.CloseButton);
            this.filterdropdownpanel.Controls.Add(this.button2);
            this.filterdropdownpanel.Controls.Add(this.searchbytextbox);
            this.filterdropdownpanel.Controls.Add(this.label5);
            this.filterdropdownpanel.Controls.Add(this.searchbydropbox);
            this.filterdropdownpanel.Controls.Add(this.searchybylabel);
            this.filterdropdownpanel.Location = new System.Drawing.Point(30, 219);
            this.filterdropdownpanel.Margin = new System.Windows.Forms.Padding(2);
            this.filterdropdownpanel.Name = "filterdropdownpanel";
            this.filterdropdownpanel.Size = new System.Drawing.Size(872, 92);
            this.filterdropdownpanel.TabIndex = 45;
            this.filterdropdownpanel.Visible = false;
            this.filterdropdownpanel.Paint += new System.Windows.Forms.PaintEventHandler(this.filterdropdownpanel_Paint);
            // 
            // dgvTrips
            // 
            this.dgvTrips.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvTrips.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrips.Location = new System.Drawing.Point(30, 219);
            this.dgvTrips.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvTrips.Name = "dgvTrips";
            this.dgvTrips.RowHeadersWidth = 62;
            this.dgvTrips.RowTemplate.Height = 28;
            this.dgvTrips.Size = new System.Drawing.Size(875, 191);
            this.dgvTrips.TabIndex = 44;
            this.dgvTrips.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTrips_CellContentClick);
            // 
            // tripID
            // 
            this.tripID.HeaderText = "TripID";
            this.tripID.MinimumWidth = 8;
            this.tripID.Name = "tripID";
            this.tripID.Width = 150;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Location = new System.Drawing.Point(638, 84);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(155, 53);
            this.button1.TabIndex = 42;
            this.button1.Text = "Save Preferences";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // preflbl
            // 
            this.preflbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.preflbl.Location = new System.Drawing.Point(121, 97);
            this.preflbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.preflbl.Name = "preflbl";
            this.preflbl.Size = new System.Drawing.Size(232, 25);
            this.preflbl.TabIndex = 39;
            this.preflbl.Text = "Enter Preferences";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(392, -25);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(246, 29);
            this.label1.TabIndex = 38;
            this.label1.Text = "Update Preferences";
            // 
            // comboboxPreferences
            // 
            this.comboboxPreferences.FormattingEnabled = true;
            this.comboboxPreferences.Location = new System.Drawing.Point(357, 97);
            this.comboboxPreferences.Margin = new System.Windows.Forms.Padding(2);
            this.comboboxPreferences.Name = "comboboxPreferences";
            this.comboboxPreferences.Size = new System.Drawing.Size(160, 21);
            this.comboboxPreferences.TabIndex = 37;
            this.comboboxPreferences.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(391, 44);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(246, 29);
            this.label6.TabIndex = 48;
            this.label6.Text = "Update Preferences";
            // 
            // travelEaseDataSet
            // 
            this.travelEaseDataSet.DataSetName = "TravelEaseDataSet";
            this.travelEaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // preferencesBindingSource
            // 
            this.preferencesBindingSource.DataMember = "Preferences";
            this.preferencesBindingSource.DataSource = this.travelEaseDataSet;
            // 
            // preferencesTableAdapter
            // 
            this.preferencesTableAdapter.ClearBeforeFill = true;
            // 
            // TravelerProfileManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(947, 430);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.filterpanelbutton);
            this.Controls.Add(this.filterdropdownpanel);
            this.Controls.Add(this.dgvTrips);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.preflbl);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboboxPreferences);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "TravelerProfileManager";
            this.Text = "TravelerProfileManager";
            this.Load += new System.EventHandler(this.TravelerProfileManager_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.filterdropdownpanel.ResumeLayout(false);
            this.filterdropdownpanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrips)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.travelEaseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.preferencesBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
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
        private System.Windows.Forms.ToolStripButton tripdashboradbtn;
        private System.Windows.Forms.ToolStripButton TripManagerButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Button filterpanelbutton;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.Label searchybylabel;
        private System.Windows.Forms.ComboBox searchbydropbox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox searchbytextbox;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button CloseButton;
        private System.Windows.Forms.Label FilterbyStatusLabel;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Panel filterdropdownpanel;
        private System.Windows.Forms.DataGridView dgvTrips;
        private System.Windows.Forms.DataGridViewTextBoxColumn tripID;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label preflbl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboboxPreferences;
        private System.Windows.Forms.Label label6;
        private TravelEaseDataSet travelEaseDataSet;
        private System.Windows.Forms.BindingSource preferencesBindingSource;
        private TravelEaseDataSetTableAdapters.PreferencesTableAdapter preferencesTableAdapter;
    }
}