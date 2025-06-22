using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using travelease;
using System.Data.SqlClient;



namespace travelease
{
    public partial class TourOpLogin : Form
    {
        public TourOpLogin()
        {
            InitializeComponent();
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            // handle login logic
            string emailInput = email.Text.Trim();
            string passwordInput = password.Text.Trim();

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT UserID, UserName 
                                          FROM Users 
                                          WHERE UserEmail = @email AND UserPassword = @password 
                                          AND RegistrationStatus = 'Approved'", conn);
                cmd.Parameters.AddWithValue("@email", emailInput);
                cmd.Parameters.AddWithValue("@password", passwordInput);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string userId = reader.GetString(0);
                    string userName = reader.GetString(1);

                    SessionManager.UserID = userId;
                    SessionManager.UserName = userName;

                    reader.Close();

                    SqlCommand insertCmd = new SqlCommand(@"
                INSERT INTO UserLoginTemp (UserID)
                VALUES (@userId)", conn);

                    insertCmd.Parameters.AddWithValue("@userId", userId);

                    insertCmd.ExecuteNonQuery();

                    TourOpLanding f1 = new TourOpLanding();
                    f1.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid credentials or registration not approved.");
                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // go to tour op signup
            TourOpSignup f2 = new TourOpSignup();
            f2.Show();
            this.Hide();
        }

        private void userlabel_Click(object sender, EventArgs e)
        {

        }

        private void email_TextChanged(object sender, EventArgs e)
        {

        }

        private void password_TextChanged(object sender, EventArgs e)
        {

        }

        private void TourOpLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
