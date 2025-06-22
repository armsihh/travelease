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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using travelease;

namespace travelease
{
    public partial class ServiceProviderSignUp : Form
    {
        public ServiceProviderSignUp()
        {
            InitializeComponent();
        }

        private void signupbutton_Click(object sender, EventArgs e)
        {
            string userID = useridfield.Text.Trim();
            string username = usernamefield.Text.Trim();
            string providername = providernamefield.Text.Trim();
            string email = emailfield.Text.Trim();
            string contact = contactnumberfield.Text.Trim();
            string password = passwordfield.Text;
            string confirmPassword = confirmpassfield.Text;
            string providerRegion = regionfield.Text.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(userID, @"^S\d{4}$"))
            {
                MessageBox.Show("User ID must be in the format S1234.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            string[] allowedRegions = { "Islamabad", "Lahore", "Karachi", "Peshawar", "Quetta", "Multan", "Faisalabad", "Rawalpindi", "Gilgit", "Skardu", "Other" };
            if (!Array.Exists(allowedRegions, region => region.Equals(providerRegion, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Invalid Region selected.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string insertUserQuery = @"
                            INSERT INTO Users 
                            (UserID, AdminID, UserName, UserEmail, UserPassword, UserContactNumber, UserRegistrationDate, RegistrationStatus)
                            VALUES 
                            (@UserID, NULL, @UserName, @UserEmail, @UserPassword, @UserContact, GETDATE(), 'Approved')";

                    string insertProviderQuery = @"
                            INSERT INTO ServiceProvider 
                            (ProviderID, ProviderName, ProviderRegion)
                            VALUES 
                            (@UserID, @ProviderName, @ProviderRegion)";

                    SqlCommand cmdUser = new SqlCommand(insertUserQuery, conn, transaction);
                    SqlCommand cmdProvider = new SqlCommand(insertProviderQuery, conn, transaction);

                    cmdUser.Parameters.AddWithValue("@UserID", userID);
                    cmdUser.Parameters.AddWithValue("@UserName", username);
                    cmdUser.Parameters.AddWithValue("@UserEmail", email);
                    cmdUser.Parameters.AddWithValue("@UserPassword", password);
                    cmdUser.Parameters.AddWithValue("@UserContact", contact);

                    cmdProvider.Parameters.AddWithValue("@UserID", userID);
                    cmdProvider.Parameters.AddWithValue("@ProviderName", providername);
                    cmdProvider.Parameters.AddWithValue("@ProviderRegion", providerRegion);

                    cmdUser.ExecuteNonQuery();
                    cmdProvider.ExecuteNonQuery();

                    transaction.Commit();

                    string selectQuery = "SELECT UserID, UserName FROM Users WHERE UserID = @UserID";
                    SqlCommand cmdSelect = new SqlCommand(selectQuery, conn);
                    cmdSelect.Parameters.AddWithValue("@UserID", userID);

                    using (SqlDataReader reader = cmdSelect.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            SessionManager.UserID = reader.GetString(0);
                            SessionManager.UserName = reader.GetString(1);
                        }
                    }

                    MessageBox.Show("Service Provider signup successful!");
                    ServiceProviderLanding landingForm = new ServiceProviderLanding();
                    landingForm.Show();
                    this.Close();
                }
                catch (SqlException ex)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        MessageBox.Show("Rollback Error: " + rollbackEx.Message);
                    }

                    if (ex.Number == 2627)
                    {
                        MessageBox.Show("User ID or Email already exists.");
                    }
                    else if (ex.Number == 547)
                    {
                        MessageBox.Show("Invalid input. Please check your values.");
                    }
                    else
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void loginbutton_Click(object sender, EventArgs e)
        {
            ServiceProviderLogin f2 = new ServiceProviderLogin();
            f2.Show();
            this.Close();
        }

        private void useridfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void emailfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void confirmpassfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void usernamefield_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void providernamefield_TextChanged(object sender, EventArgs e)
        {

        }

        private void regionfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void contactnumberfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void passwordfield_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
