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
    public partial class AdminUserManager : Form
    {
        public AdminUserManager()
        {
            InitializeComponent();
        }

        private void UserManagerButton_Click(object sender, EventArgs e)
        {
            AdminUserManager f1 = new AdminUserManager();
            f1.Show();
            this.Close();

        }

        private void TourCatManagerButton_Click(object sender, EventArgs e)
        {

            AdminTourCategoryManager f2 = new AdminTourCategoryManager();
            f2.Show();
            this.Close();

        }

        private void ReviewModeratorButton_Click(object sender, EventArgs e)
        {

            AdminReviewModerator f3 = new AdminReviewModerator();
            f3.Show();
            this.Close();

        }

        private void PlatformAnalyticsButton_Click(object sender, EventArgs e)
        {

            AdminPlatformAnalytics f4 = new AdminPlatformAnalytics();
            f4.Show();
            this.Close();

        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Action", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // go to main log in page
                TravelEaseUserPicker f7 = new TravelEaseUserPicker();
                f7.Show();
                this.Close();
            }
            else
            {
                // do nothing
            }

        }

        private void NotifButton_Click(object sender, EventArgs e)
        {

        }

        private void TravelEaseButton_Click(object sender, EventArgs e)
        {


            AdminLanding f5 = new AdminLanding();
            f5.Show();
            this.Close();
        }

        private void AdminUserManager_Load(object sender, EventArgs e)
        {
            string query = @"
                            SELECT 
                                UserID, 
                                UserName, 
                                UserEmail, 
                                UserContactNumber, 
                                UserRegistrationDate, 
                                RegistrationStatus
                            FROM Users
                            WHERE AdminID = @AdminID";

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AdminID", SessionManager.UserID);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
