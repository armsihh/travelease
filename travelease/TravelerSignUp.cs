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
    public partial class TravelerSignUp : Form
    {
        public TravelerSignUp()
        {
            InitializeComponent();
        }

        private void signupbutton_Click(object sender, EventArgs e)
        {

            string userID = textBox5.Text.Trim();
            string userName = usernamefield.Text.Trim();
            string firstName = textBox1.Text.Trim();
            string lastName = textBox2.Text.Trim();
            string emailInput = emailfield.Text.Trim();
            string contact = contactfield.Text.Trim();
            string password = passwordfield.Text.Trim();
            string confirmPassword = confirmpassfield.Text.Trim();
            string address = textBox3.Text.Trim();
            string nationality = textBox4.Text.Trim();
            DateTime dob = dateTimePicker1.Value;

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(userID, @"^T\d{4}$"))
            {
                MessageBox.Show("User ID must be in the format T1234.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    SqlCommand userCmd = new SqlCommand(@"
                INSERT INTO Users (UserID, UserName, UserEmail, UserPassword, UserContactNumber, UserRegistrationDate, RegistrationStatus)
                VALUES (@UserID, @UserName, @UserEmail, @UserPassword, @UserContactNumber, @UserRegistrationDate, 'Approved')", conn, transaction);

                    userCmd.Parameters.AddWithValue("@UserID", userID);
                    userCmd.Parameters.AddWithValue("@UserName", userName);
                    userCmd.Parameters.AddWithValue("@UserEmail", emailInput);
                    userCmd.Parameters.AddWithValue("@UserPassword", password);
                    userCmd.Parameters.AddWithValue("@UserContactNumber", contact);
                    userCmd.Parameters.AddWithValue("@UserRegistrationDate", DateTime.Now);

                    userCmd.ExecuteNonQuery();

                    SqlCommand travelerCmd = new SqlCommand(@"
                INSERT INTO Traveler (TravelerID, TravFirstName, TravLastName, Address, TravDOB, TravNationality)
                VALUES (@TravelerID, @FirstName, @LastName, @Address, @DOB, @Nationality)", conn, transaction);

                    travelerCmd.Parameters.AddWithValue("@TravelerID", userID);
                    travelerCmd.Parameters.AddWithValue("@FirstName", firstName);
                    travelerCmd.Parameters.AddWithValue("@LastName", lastName);
                    travelerCmd.Parameters.AddWithValue("@Address", address);
                    travelerCmd.Parameters.AddWithValue("@DOB", dob);
                    travelerCmd.Parameters.AddWithValue("@Nationality", nationality);

                    travelerCmd.ExecuteNonQuery();

                    transaction.Commit();

                    SessionManager.UserID = userID;
                    SessionManager.UserName = userName;

                    MessageBox.Show("Sign-up successful! Awaiting approval.");
                    TravelerLanding f1 = new TravelerLanding(); 
                    f1.Show();  
                    this.Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }


        }

        private void loginbutton_Click(object sender, EventArgs e)
        {
            TravelerLogin f2 = new TravelerLogin();
            f2.Show();
            this.Close();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Nationalitylabel_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Addresslabel_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void TravellerComment_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator1_Click(object sender, EventArgs e)
        {

        }

        private void TravelEaseButton_Click(object sender, EventArgs e)
        {

        }

        private void DOBlabel_Click(object sender, EventArgs e)
        {

        }

        private void confirmpassfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void confirmpasslabel_Click(object sender, EventArgs e)
        {

        }

        private void comment2_Click(object sender, EventArgs e)
        {

        }

        private void Comment1_Click(object sender, EventArgs e)
        {

        }

        private void passwordfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void contactfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void usernamefield_TextChanged(object sender, EventArgs e)
        {

        }

        private void emailfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void emaillabel_Click(object sender, EventArgs e)
        {

        }

        private void usernamelabel_Click(object sender, EventArgs e)
        {

        }

        private void contactlabel_Click(object sender, EventArgs e)
        {

        }

        private void passwordlabel_Click(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void TravelerSignUp_Load(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
