namespace travelease
{
    partial class TourOpSignup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TourOpSignup));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.TravelEaseButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.TourOpComment = new System.Windows.Forms.ToolStripLabel();
            this.passwordlabel = new System.Windows.Forms.Label();
            this.contactlabel = new System.Windows.Forms.Label();
            this.usernamelabel = new System.Windows.Forms.Label();
            this.emaillabel = new System.Windows.Forms.Label();
            this.emailfield = new System.Windows.Forms.TextBox();
            this.usernamefield = new System.Windows.Forms.TextBox();
            this.contactfield = new System.Windows.Forms.TextBox();
            this.passwordfield = new System.Windows.Forms.TextBox();
            this.signupbutton = new System.Windows.Forms.Button();
            this.Comment1 = new System.Windows.Forms.Label();
            this.comment2 = new System.Windows.Forms.Label();
            this.loginbutton = new System.Windows.Forms.Button();
            this.confirmpasslabel = new System.Windows.Forms.Label();
            this.confirmpassfield = new System.Windows.Forms.TextBox();
            this.opnamefield = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.useridlbl = new System.Windows.Forms.Label();
            this.useridfield = new System.Windows.Forms.TextBox();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.DodgerBlue;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TravelEaseButton,
            this.toolStripSeparator1,
            this.TourOpComment});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(656, 34);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            this.toolStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.toolStrip1_ItemClicked);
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
            this.TourOpComment.Size = new System.Drawing.Size(151, 31);
            this.TourOpComment.Text = "For Tour Operators";
            // 
            // passwordlabel
            // 
            this.passwordlabel.AutoSize = true;
            this.passwordlabel.Location = new System.Drawing.Point(179, 324);
            this.passwordlabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.passwordlabel.Name = "passwordlabel";
            this.passwordlabel.Size = new System.Drawing.Size(114, 16);
            this.passwordlabel.TabIndex = 1;
            this.passwordlabel.Text = "Enter a password:";
            // 
            // contactlabel
            // 
            this.contactlabel.AutoSize = true;
            this.contactlabel.Location = new System.Drawing.Point(179, 281);
            this.contactlabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.contactlabel.Name = "contactlabel";
            this.contactlabel.Size = new System.Drawing.Size(106, 16);
            this.contactlabel.TabIndex = 2;
            this.contactlabel.Text = "Contact Number:";
            // 
            // usernamelabel
            // 
            this.usernamelabel.AutoSize = true;
            this.usernamelabel.Location = new System.Drawing.Point(192, 176);
            this.usernamelabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.usernamelabel.Name = "usernamelabel";
            this.usernamelabel.Size = new System.Drawing.Size(73, 16);
            this.usernamelabel.TabIndex = 4;
            this.usernamelabel.Text = "Username:";
            // 
            // emaillabel
            // 
            this.emaillabel.AutoSize = true;
            this.emaillabel.Location = new System.Drawing.Point(208, 245);
            this.emaillabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.emaillabel.Name = "emaillabel";
            this.emaillabel.Size = new System.Drawing.Size(44, 16);
            this.emaillabel.TabIndex = 5;
            this.emaillabel.Text = "Email:";
            // 
            // emailfield
            // 
            this.emailfield.Location = new System.Drawing.Point(330, 242);
            this.emailfield.Margin = new System.Windows.Forms.Padding(2);
            this.emailfield.Name = "emailfield";
            this.emailfield.Size = new System.Drawing.Size(100, 22);
            this.emailfield.TabIndex = 6;
            this.emailfield.TextChanged += new System.EventHandler(this.emailfield_TextChanged);
            // 
            // usernamefield
            // 
            this.usernamefield.Location = new System.Drawing.Point(330, 170);
            this.usernamefield.Margin = new System.Windows.Forms.Padding(2);
            this.usernamefield.Name = "usernamefield";
            this.usernamefield.Size = new System.Drawing.Size(100, 22);
            this.usernamefield.TabIndex = 7;
            this.usernamefield.TextChanged += new System.EventHandler(this.usernamefield_TextChanged);
            // 
            // contactfield
            // 
            this.contactfield.Location = new System.Drawing.Point(330, 275);
            this.contactfield.Margin = new System.Windows.Forms.Padding(2);
            this.contactfield.Name = "contactfield";
            this.contactfield.Size = new System.Drawing.Size(100, 22);
            this.contactfield.TabIndex = 8;
            this.contactfield.TextChanged += new System.EventHandler(this.contactfield_TextChanged);
            // 
            // passwordfield
            // 
            this.passwordfield.Location = new System.Drawing.Point(330, 321);
            this.passwordfield.Margin = new System.Windows.Forms.Padding(2);
            this.passwordfield.Name = "passwordfield";
            this.passwordfield.Size = new System.Drawing.Size(100, 22);
            this.passwordfield.TabIndex = 9;
            this.passwordfield.UseSystemPasswordChar = true;
            this.passwordfield.TextChanged += new System.EventHandler(this.passwordfield_TextChanged);
            // 
            // signupbutton
            // 
            this.signupbutton.BackColor = System.Drawing.Color.LightCyan;
            this.signupbutton.Location = new System.Drawing.Point(348, 416);
            this.signupbutton.Margin = new System.Windows.Forms.Padding(2);
            this.signupbutton.Name = "signupbutton";
            this.signupbutton.Size = new System.Drawing.Size(92, 40);
            this.signupbutton.TabIndex = 10;
            this.signupbutton.Text = "Sign Up";
            this.signupbutton.UseVisualStyleBackColor = false;
            this.signupbutton.Click += new System.EventHandler(this.signupbutton_Click);
            // 
            // Comment1
            // 
            this.Comment1.AutoSize = true;
            this.Comment1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Comment1.Location = new System.Drawing.Point(28, 59);
            this.Comment1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Comment1.Name = "Comment1";
            this.Comment1.Size = new System.Drawing.Size(458, 23);
            this.Comment1.TabIndex = 12;
            this.Comment1.Text = "Become a Tour Operator at TravelEase today.";
            // 
            // comment2
            // 
            this.comment2.AutoSize = true;
            this.comment2.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comment2.Location = new System.Drawing.Point(30, 92);
            this.comment2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.comment2.Name = "comment2";
            this.comment2.Size = new System.Drawing.Size(230, 19);
            this.comment2.TabIndex = 13;
            this.comment2.Text = "Sign up to join our community.";
            // 
            // loginbutton
            // 
            this.loginbutton.BackColor = System.Drawing.Color.LightCyan;
            this.loginbutton.Location = new System.Drawing.Point(161, 416);
            this.loginbutton.Margin = new System.Windows.Forms.Padding(2);
            this.loginbutton.Name = "loginbutton";
            this.loginbutton.Size = new System.Drawing.Size(136, 40);
            this.loginbutton.TabIndex = 14;
            this.loginbutton.Text = "Back to Login";
            this.loginbutton.UseVisualStyleBackColor = false;
            this.loginbutton.Click += new System.EventHandler(this.loginbutton_Click);
            // 
            // confirmpasslabel
            // 
            this.confirmpasslabel.AutoSize = true;
            this.confirmpasslabel.Location = new System.Drawing.Point(179, 369);
            this.confirmpasslabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.confirmpasslabel.Name = "confirmpasslabel";
            this.confirmpasslabel.Size = new System.Drawing.Size(118, 16);
            this.confirmpasslabel.TabIndex = 15;
            this.confirmpasslabel.Text = "Confirm Password:";
            // 
            // confirmpassfield
            // 
            this.confirmpassfield.Location = new System.Drawing.Point(330, 366);
            this.confirmpassfield.Margin = new System.Windows.Forms.Padding(2);
            this.confirmpassfield.Name = "confirmpassfield";
            this.confirmpassfield.Size = new System.Drawing.Size(100, 22);
            this.confirmpassfield.TabIndex = 16;
            this.confirmpassfield.UseSystemPasswordChar = true;
            this.confirmpassfield.TextChanged += new System.EventHandler(this.confirmpassfield_TextChanged);
            // 
            // opnamefield
            // 
            this.opnamefield.Location = new System.Drawing.Point(330, 204);
            this.opnamefield.Margin = new System.Windows.Forms.Padding(2);
            this.opnamefield.Name = "opnamefield";
            this.opnamefield.Size = new System.Drawing.Size(100, 22);
            this.opnamefield.TabIndex = 18;
            this.opnamefield.TextChanged += new System.EventHandler(this.opnamefield_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(182, 210);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 16);
            this.label1.TabIndex = 17;
            this.label1.Text = "Operator Name:";
            // 
            // useridlbl
            // 
            this.useridlbl.AutoSize = true;
            this.useridlbl.Location = new System.Drawing.Point(208, 134);
            this.useridlbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.useridlbl.Name = "useridlbl";
            this.useridlbl.Size = new System.Drawing.Size(52, 16);
            this.useridlbl.TabIndex = 19;
            this.useridlbl.Text = "UserID:";
            // 
            // useridfield
            // 
            this.useridfield.Location = new System.Drawing.Point(330, 131);
            this.useridfield.Margin = new System.Windows.Forms.Padding(2);
            this.useridfield.Name = "useridfield";
            this.useridfield.Size = new System.Drawing.Size(100, 22);
            this.useridfield.TabIndex = 20;
            this.useridfield.TextChanged += new System.EventHandler(this.useridfield_TextChanged);
            // 
            // TourOpSignup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(656, 462);
            this.Controls.Add(this.useridfield);
            this.Controls.Add(this.useridlbl);
            this.Controls.Add(this.opnamefield);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.confirmpassfield);
            this.Controls.Add(this.confirmpasslabel);
            this.Controls.Add(this.loginbutton);
            this.Controls.Add(this.comment2);
            this.Controls.Add(this.Comment1);
            this.Controls.Add(this.signupbutton);
            this.Controls.Add(this.passwordfield);
            this.Controls.Add(this.contactfield);
            this.Controls.Add(this.usernamefield);
            this.Controls.Add(this.emailfield);
            this.Controls.Add(this.emaillabel);
            this.Controls.Add(this.usernamelabel);
            this.Controls.Add(this.contactlabel);
            this.Controls.Add(this.passwordlabel);
            this.Controls.Add(this.toolStrip1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "TourOpSignup";
            this.Text = "TourOpSignup";
            this.Load += new System.EventHandler(this.TourOpSignup_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton TravelEaseButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel TourOpComment;
        private System.Windows.Forms.Label passwordlabel;
        private System.Windows.Forms.Label contactlabel;
        private System.Windows.Forms.Label usernamelabel;
        private System.Windows.Forms.Label emaillabel;
        private System.Windows.Forms.TextBox emailfield;
        private System.Windows.Forms.TextBox usernamefield;
        private System.Windows.Forms.TextBox contactfield;
        private System.Windows.Forms.TextBox passwordfield;
        private System.Windows.Forms.Button signupbutton;
        private System.Windows.Forms.Label Comment1;
        private System.Windows.Forms.Label comment2;
        private System.Windows.Forms.Button loginbutton;
        private System.Windows.Forms.Label confirmpasslabel;
        private System.Windows.Forms.TextBox confirmpassfield;
        private System.Windows.Forms.TextBox opnamefield;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label useridlbl;
        private System.Windows.Forms.TextBox useridfield;
    }
}