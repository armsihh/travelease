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
    public partial class AdminReviewModerator : Form
    {
        public AdminReviewModerator()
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

        private void filterdropdownpanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void AdminReviewModerator_Load(object sender, EventArgs e)
        {
            string query = @"
        SELECT 
            r.ReviewID,
            t.TripID,
            t.TripTitle,
            u.Username AS TravelerUsername,
            r.ReviewRating,
            r.ReviewDate,
            r.ReviewComment,
            r.Moderated
        FROM 
            Review r
        JOIN Trip t ON r.TripID = t.TripID
        JOIN Traveler tr ON r.TravelerID = tr.TravelerID
        JOIN Users u ON tr.TravelerID = u.UserID;";

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
    }
}
