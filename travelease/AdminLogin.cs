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
    public partial class AdminLogin : Form
    {
        public AdminLogin()
        {
            InitializeComponent();
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            string email = USER.Text.Trim();  // Admin email input from TextBox
            string password = Password.Text.Trim();  // Admin password input from TextBox

            // Check if the email and password are not empty
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT AdminID, AdmFirstName, AdmLastName, AdmEmail, AdmHireDate, AdmContactNumber
                        FROM Administrator
                        WHERE AdmEmail = @AdmEmail AND AdminPassword = @AdminPassword
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@AdmEmail", email);
                        cmd.Parameters.AddWithValue("@AdminPassword", password);

                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            reader.Read();

                            // concatenate first and last names for the username
                            string username = reader["AdmFirstName"].ToString() + " " + reader["AdmLastName"].ToString();

                            // Store the admin details in the SessionManager
                            SessionManager.UserID = reader["AdminID"].ToString();
                            SessionManager.UserName = username;

                            AdminLanding f1 = new AdminLanding();
                            f1.Show();
                            this.Close(); 
                        }
                        else
                        {
                            MessageBox.Show("Invalid email or password.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // admin signup
            AdminSignUp f2 = new AdminSignUp();
            f2.Show();
            this.Hide(); 
        }

        private void AdminLogin_Load(object sender, EventArgs e)
        {

        }

        private void USER_TextChanged(object sender, EventArgs e)
        {

        }

        private void Password_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
