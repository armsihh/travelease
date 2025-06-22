using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace travelease
{
    public partial class ServiceProviderLogin : Form
    {
        public ServiceProviderLogin()
        {
            InitializeComponent();
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            string emailInput = USER.Text.Trim();
            string passwordInput = Password.Text.Trim();

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(@"
                SELECT UserID, UserName 
                FROM Users 
                WHERE UserEmail COLLATE SQL_Latin1_General_CP1_CI_AS = @email 
                  AND UserPassword COLLATE SQL_Latin1_General_CP1_CI_AS = @password 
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

                    ServiceProviderLanding tForm = new ServiceProviderLanding();
                    tForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid credentials or account not approved.");
                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ServiceProviderSignUp f1 = new ServiceProviderSignUp();
            f1.Show();
            this.Close();
        }

        private void ServiceProviderLogin_Load(object sender, EventArgs e)
        {

        }

        private void USER_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
