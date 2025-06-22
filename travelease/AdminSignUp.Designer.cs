namespace travelease
{
    partial class AdminSignUp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminSignUp));
            this.txtAdminID = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.TravelEaseButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.TourOpComment = new System.Windows.Forms.ToolStripLabel();
            this.loginbutton = new System.Windows.Forms.Button();
            this.comment2 = new System.Windows.Forms.Label();
            this.Comment1 = new System.Windows.Forms.Label();
            this.signupbutton = new System.Windows.Forms.Button();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.emaillabel = new System.Windows.Forms.Label();
            this.usernamelabel = new System.Windows.Forms.Label();
            this.Passwordlbl = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.contactlbl = new System.Windows.Forms.Label();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtAdminID
            // 
            this.txtAdminID.Location = new System.Drawing.Point(373, 150);
            this.txtAdminID.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.txtAdminID.Name = "txtAdminID";
            this.txtAdminID.Size = new System.Drawing.Size(105, 22);
            this.txtAdminID.TabIndex = 49;
            this.txtAdminID.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(227, 155);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 16);
            this.label2.TabIndex = 48;
            this.label2.Text = "AdminID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(227, 239);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 16);
            this.label1.TabIndex = 47;
            this.label1.Text = "LastName";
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
            this.toolStrip1.Size = new System.Drawing.Size(800, 34);
            this.toolStrip1.TabIndex = 35;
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
            this.TourOpComment.Size = new System.Drawing.Size(94, 31);
            this.TourOpComment.Text = "For Admins";
            // 
            // loginbutton
            // 
            this.loginbutton.BackColor = System.Drawing.Color.LightCyan;
            this.loginbutton.Location = new System.Drawing.Point(203, 399);
            this.loginbutton.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.loginbutton.Name = "loginbutton";
            this.loginbutton.Size = new System.Drawing.Size(145, 38);
            this.loginbutton.TabIndex = 46;
            this.loginbutton.Text = "Back to Login";
            this.loginbutton.UseVisualStyleBackColor = false;
            this.loginbutton.Click += new System.EventHandler(this.loginbutton_Click);
            // 
            // comment2
            // 
            this.comment2.AutoSize = true;
            this.comment2.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comment2.Location = new System.Drawing.Point(32, 114);
            this.comment2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.comment2.Name = "comment2";
            this.comment2.Size = new System.Drawing.Size(230, 19);
            this.comment2.TabIndex = 45;
            this.comment2.Text = "Sign up to join our community.";
            // 
            // Comment1
            // 
            this.Comment1.AutoSize = true;
            this.Comment1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Comment1.Location = new System.Drawing.Point(29, 82);
            this.Comment1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Comment1.Name = "Comment1";
            this.Comment1.Size = new System.Drawing.Size(379, 23);
            this.Comment1.TabIndex = 44;
            this.Comment1.Text = "Become a Admin at TravelEase today.";
            // 
            // signupbutton
            // 
            this.signupbutton.BackColor = System.Drawing.Color.LightCyan;
            this.signupbutton.Location = new System.Drawing.Point(409, 399);
            this.signupbutton.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.signupbutton.Name = "signupbutton";
            this.signupbutton.Size = new System.Drawing.Size(99, 38);
            this.signupbutton.TabIndex = 43;
            this.signupbutton.Text = "Sign Up";
            this.signupbutton.UseVisualStyleBackColor = false;
            this.signupbutton.Click += new System.EventHandler(this.signupbutton_Click);
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(373, 274);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(105, 22);
            this.txtEmail.TabIndex = 41;
            this.txtEmail.TextChanged += new System.EventHandler(this.contactfield_TextChanged);
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(373, 192);
            this.txtFirstName.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(105, 22);
            this.txtFirstName.TabIndex = 40;
            this.txtFirstName.TextChanged += new System.EventHandler(this.usernamefield_TextChanged);
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(373, 234);
            this.txtLastName.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(105, 22);
            this.txtLastName.TabIndex = 39;
            this.txtLastName.TextChanged += new System.EventHandler(this.emailfield_TextChanged);
            // 
            // emaillabel
            // 
            this.emaillabel.AutoSize = true;
            this.emaillabel.Location = new System.Drawing.Point(240, 279);
            this.emaillabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.emaillabel.Name = "emaillabel";
            this.emaillabel.Size = new System.Drawing.Size(44, 16);
            this.emaillabel.TabIndex = 38;
            this.emaillabel.Text = "Email:";
            // 
            // usernamelabel
            // 
            this.usernamelabel.AutoSize = true;
            this.usernamelabel.Location = new System.Drawing.Point(227, 197);
            this.usernamelabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.usernamelabel.Name = "usernamelabel";
            this.usernamelabel.Size = new System.Drawing.Size(69, 16);
            this.usernamelabel.TabIndex = 37;
            this.usernamelabel.Text = "FirstName";
            // 
            // Passwordlbl
            // 
            this.Passwordlbl.AutoSize = true;
            this.Passwordlbl.Location = new System.Drawing.Point(219, 358);
            this.Passwordlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Passwordlbl.Name = "Passwordlbl";
            this.Passwordlbl.Size = new System.Drawing.Size(70, 16);
            this.Passwordlbl.TabIndex = 36;
            this.Passwordlbl.Text = "Password:";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(373, 354);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(105, 22);
            this.txtPassword.TabIndex = 42;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextChanged += new System.EventHandler(this.passwordfield_TextChanged);
            // 
            // contactlbl
            // 
            this.contactlbl.AutoSize = true;
            this.contactlbl.Location = new System.Drawing.Point(213, 321);
            this.contactlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.contactlbl.Name = "contactlbl";
            this.contactlbl.Size = new System.Drawing.Size(106, 16);
            this.contactlbl.TabIndex = 50;
            this.contactlbl.Text = "Contact Number:";
            // 
            // txtContact
            // 
            this.txtContact.Location = new System.Drawing.Point(373, 318);
            this.txtContact.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(105, 22);
            this.txtContact.TabIndex = 51;
            // 
            // AdminSignUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtContact);
            this.Controls.Add(this.contactlbl);
            this.Controls.Add(this.txtAdminID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.loginbutton);
            this.Controls.Add(this.comment2);
            this.Controls.Add(this.Comment1);
            this.Controls.Add(this.signupbutton);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.emaillabel);
            this.Controls.Add(this.usernamelabel);
            this.Controls.Add(this.Passwordlbl);
            this.Controls.Add(this.txtPassword);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "AdminSignUp";
            this.Text = "AdminSignUp";
            this.Load += new System.EventHandler(this.AdminSignUp_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtAdminID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton TravelEaseButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel TourOpComment;
        private System.Windows.Forms.Button loginbutton;
        private System.Windows.Forms.Label comment2;
        private System.Windows.Forms.Label Comment1;
        private System.Windows.Forms.Button signupbutton;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label emaillabel;
        private System.Windows.Forms.Label usernamelabel;
        private System.Windows.Forms.Label Passwordlbl;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label contactlbl;
        private System.Windows.Forms.TextBox txtContact;
    }
}