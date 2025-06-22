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
    public partial class TourOpSignup : Form
    {
        public TourOpSignup()
        {
            InitializeComponent();
        }

        private void signupbutton_Click(object sender, EventArgs e)
        {
            string userID = useridfield.Text.Trim();
            string username = usernamefield.Text.Trim();
            string email = emailfield.Text.Trim();
            string contact = contactfield.Text.Trim();
            string password = passwordfield.Text;
            string confirmPassword = confirmpassfield.Text;

            if (!System.Text.RegularExpressions.Regex.IsMatch(userID, @"^O\d{4}$"))
            {
                MessageBox.Show("User ID must be in the format O1234.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                string insertUserQuery = @"
            INSERT INTO Users 
            (UserID, AdminID, UserName, UserEmail, UserPassword, UserContactNumber, UserRegistrationDate, RegistrationStatus)
            VALUES 
            (@UserID, NULL, @UserName, @UserEmail, @UserPassword, @UserContact, GETDATE(), 'Approved')";

                string insertTourOpQuery = @"
            INSERT INTO TourOperator 
            (TourOperatorID, OpName, OpRating, OpResponseTime)
            VALUES 
            (@UserID, @UserName, NULL, '01:00:00')";

                SqlCommand cmdUser = new SqlCommand(insertUserQuery, conn);
                SqlCommand cmdTourOp = new SqlCommand(insertTourOpQuery, conn);

                cmdUser.Parameters.AddWithValue("@UserID", userID);
                cmdUser.Parameters.AddWithValue("@UserName", username);
                cmdUser.Parameters.AddWithValue("@UserEmail", email);
                cmdUser.Parameters.AddWithValue("@UserPassword", password); // Store hashed in production
                cmdUser.Parameters.AddWithValue("@UserContact", contact);

                cmdTourOp.Parameters.AddWithValue("@UserID", userID);
                cmdTourOp.Parameters.AddWithValue("@UserName", username);

                try
                {
                    conn.Open();
                    cmdUser.ExecuteNonQuery();
                    cmdTourOp.ExecuteNonQuery();

                    // Fetch back session info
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

                    MessageBox.Show("Signup successful!");
                    TourOpLanding f1 = new TourOpLanding();
                    f1.Show();
                    this.Close();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627) // Unique constraint violation
                    {
                        MessageBox.Show("User ID or Email already exists. Please choose a different one.");
                    }
                    else if (ex.Number == 547)
                    {
                        MessageBox.Show("Invalid input. Please check your contact number or other values.");
                    }
                    else
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
                finally
                {
                    conn.Close();
                }
            }
        }


        private void TourOpSignup_Load(object sender, EventArgs e)
        {

        }

        private void loginbutton_Click(object sender, EventArgs e)
        {
            TourOpLogin f3 = new TourOpLogin();
            f3.Show();
            this.Hide();
        }

        private void useridfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void usernamefield_TextChanged(object sender, EventArgs e)
        {

        }

        private void emailfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void contactfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void passwordfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void confirmpassfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void opnamefield_TextChanged(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
