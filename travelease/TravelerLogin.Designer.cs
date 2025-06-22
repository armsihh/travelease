namespace travelease
{
    partial class TravelerLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TravelerLogin));
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.loginbtn = new System.Windows.Forms.Button();
            this.Password = new System.Windows.Forms.TextBox();
            this.USER = new System.Windows.Forms.TextBox();
            this.Passwordlabel = new System.Windows.Forms.Label();
            this.userlabel = new System.Windows.Forms.Label();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.TravelEaseHomeButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.TravelerComment = new System.Windows.Forms.ToolStripLabel();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.LinkColor = System.Drawing.Color.RoyalBlue;
            this.linkLabel1.Location = new System.Drawing.Point(395, 423);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(82, 28);
            this.linkLabel1.TabIndex = 42;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Sign Up";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // loginbtn
            // 
            this.loginbtn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.loginbtn.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginbtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.loginbtn.Location = new System.Drawing.Point(373, 354);
            this.loginbtn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.loginbtn.Name = "loginbtn";
            this.loginbtn.Size = new System.Drawing.Size(123, 49);
            this.loginbtn.TabIndex = 41;
            this.loginbtn.Text = "Login";
            this.loginbtn.UseVisualStyleBackColor = false;
            this.loginbtn.Click += new System.EventHandler(this.loginbtn_Click);
            // 
            // Password
            // 
            this.Password.Location = new System.Drawing.Point(227, 283);
            this.Password.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Password.Name = "Password";
            this.Password.Size = new System.Drawing.Size(440, 22);
            this.Password.TabIndex = 40;
            this.Password.UseSystemPasswordChar = true;
            // 
            // USER
            // 
            this.USER.Location = new System.Drawing.Point(227, 155);
            this.USER.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.USER.Name = "USER";
            this.USER.Size = new System.Drawing.Size(440, 22);
            this.USER.TabIndex = 39;
            // 
            // Passwordlabel
            // 
            this.Passwordlabel.AutoSize = true;
            this.Passwordlabel.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Passwordlabel.Location = new System.Drawing.Point(221, 241);
            this.Passwordlabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Passwordlabel.Name = "Passwordlabel";
            this.Passwordlabel.Size = new System.Drawing.Size(98, 28);
            this.Passwordlabel.TabIndex = 38;
            this.Passwordlabel.Text = "Password";
            // 
            // userlabel
            // 
            this.userlabel.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.userlabel.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userlabel.Location = new System.Drawing.Point(221, 110);
            this.userlabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.userlabel.Name = "userlabel";
            this.userlabel.Size = new System.Drawing.Size(124, 41);
            this.userlabel.TabIndex = 37;
            this.userlabel.Text = "Email";
            this.userlabel.Click += new System.EventHandler(this.userlabel_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.DodgerBlue;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TravelEaseHomeButton,
            this.toolStripSeparator1,
            this.TravelerComment});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 34);
            this.toolStrip1.TabIndex = 36;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // TravelEaseHomeButton
            // 
            this.TravelEaseHomeButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.TravelEaseHomeButton.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TravelEaseHomeButton.Image = ((System.Drawing.Image)(resources.GetObject("TravelEaseHomeButton.Image")));
            this.TravelEaseHomeButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TravelEaseHomeButton.Name = "TravelEaseHomeButton";
            this.TravelEaseHomeButton.Size = new System.Drawing.Size(141, 31);
            this.TravelEaseHomeButton.Text = "TravelEase";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 34);
            // 
            // TravelerComment
            // 
            this.TravelerComment.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TravelerComment.Name = "TravelerComment";
            this.TravelerComment.Size = new System.Drawing.Size(106, 31);
            this.TravelerComment.Text = "For Travelers";
            // 
            // TravelerLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 478);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.loginbtn);
            this.Controls.Add(this.Password);
            this.Controls.Add(this.USER);
            this.Controls.Add(this.Passwordlabel);
            this.Controls.Add(this.userlabel);
            this.Controls.Add(this.toolStrip1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "TravelerLogin";
            this.Text = "TravelerLogin";
            this.Load += new System.EventHandler(this.TravelerLogin_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Button loginbtn;
        private System.Windows.Forms.TextBox Password;
        private System.Windows.Forms.TextBox USER;
        private System.Windows.Forms.Label Passwordlabel;
        private System.Windows.Forms.Label userlabel;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton TravelEaseHomeButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel TravelerComment;
    }
}