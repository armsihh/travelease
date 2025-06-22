using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using travelease;

namespace travelease
{
    public partial class AdminSignUp : Form
    {
        public AdminSignUp()
        {
            InitializeComponent();
        }

        private void signupbutton_Click(object sender, EventArgs e)
        {
            string adminId = txtAdminID.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string password = txtPassword.Text.Trim();
            string email = txtEmail.Text.Trim();
            string contact = txtContact.Text.Trim();
            DateTime hireDate = DateTime.Now;

            if (!Regex.IsMatch(adminId, @"^A\d{4}$"))
            {
                MessageBox.Show("Admin ID must be in the format 'A1234'.", "Validation Error");
                return;
            }

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                conn.Open();

                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Administrator WHERE AdminID = @adminId", conn);
                checkCmd.Parameters.AddWithValue("@adminId", adminId);

                int count = (int)checkCmd.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Admin ID already exists. Please choose a different Admin ID.", "Duplicate Error");
                    return;
                }

                SqlCommand cmd = new SqlCommand(@"
            INSERT INTO Administrator (AdminID, AdminPassword, AdmFirstName, AdmLastName, AdmEmail, AdmHireDate, AdmContactNumber)
            VALUES (@adminId, @password, @firstName, @lastName, @email, @hireDate, @contact)", conn);

                cmd.Parameters.AddWithValue("@adminId", adminId);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.Parameters.AddWithValue("@firstName", firstName);
                cmd.Parameters.AddWithValue("@lastName", lastName);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@hireDate", hireDate);
                cmd.Parameters.AddWithValue("@contact", contact);

                try
                {
                    cmd.ExecuteNonQuery(); // for session manager set up

                    SessionManager.UserID = adminId;
                    SessionManager.UserName = firstName + " " + lastName;

                    MessageBox.Show("Admin account created successfully!");
                    AdminLanding f1 = new AdminLanding();
                    f1.Show();
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

        }

        private void loginbutton_Click(object sender, EventArgs e)
        {
            AdminLogin f2 = new AdminLogin();
            f2.Show();
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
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

        private void AdminSignUp_Load(object sender, EventArgs e)
        {

        }
    }
}

