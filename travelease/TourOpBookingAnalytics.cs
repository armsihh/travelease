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
    public partial class TourOpBookingAnalytics : Form
    {
        public TourOpBookingAnalytics()
        {
            InitializeComponent();
        }

        private void perfreportlabel_Click(object sender, EventArgs e)
        {

        }

        private void TripManagerButton_Click(object sender, EventArgs e)
        {
            TourOpTripManager f1 = new TourOpTripManager();
            f1.Show();
            this.Hide();
        }

        private void TripListingsButton_Click(object sender, EventArgs e)
        {
            TourOpTripListings f2 = new TourOpTripListings();
            f2.Show();
            this.Hide();
        }

        private void ResourceCoordButton_Click(object sender, EventArgs e)
        {
            TourOpResourceManager f3 = new TourOpResourceManager();
            f3.Show();
            this.Hide();
        }

        private void BookingManagerButton_Click(object sender, EventArgs e)
        {
            TourOpBookingManager f4 = new TourOpBookingManager();
            f4.Show();
            this.Hide();
        }

        private void PerfAnalyticsButton_Click(object sender, EventArgs e)
        {
            TourOpBookingAnalytics f5 = new TourOpBookingAnalytics();
            f5.Show();
            this.Hide();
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
            TourOpLanding f6 = new TourOpLanding();
            f6.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void TourOpBookingAnalytics_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                conn.Open();

                string reviewQuery = @"
            SELECT 
                t.TripTitle,
                tr.TravFirstname,
                tr.TravLastName,
                r.ReviewRating,
                r.ReviewDate,
                r.ReviewComment
            FROM Review r
            JOIN Trip t ON r.TripID = t.TripID
            JOIN Traveler tr ON r.TravelerID = tr.TravelerID
            WHERE t.OperatorID = @OperatorID";

                SqlCommand cmd = new SqlCommand(reviewQuery, conn);
                cmd.Parameters.AddWithValue("@OperatorID", SessionManager.UserID);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dt.Columns.Add("TravelerFullName", typeof(string));
                foreach (DataRow row in dt.Rows)
                {
                    row["TravelerFullName"] = row["TravFirstname"] + " " + row["TravLastName"];
                }

                dataGridView1.DataSource = dt;

                if (dataGridView1.Columns.Contains("TravFirstname"))
                    dataGridView1.Columns["TravFirstname"].Visible = false;
                if (dataGridView1.Columns.Contains("TravLastName"))
                    dataGridView1.Columns["TravLastName"].Visible = false;

            }
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }

}
