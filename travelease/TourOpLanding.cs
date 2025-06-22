using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using travelease;
using System.Data.SqlClient;

namespace travelease
{
    public partial class TourOpLanding : Form
    {
        public TourOpLanding()
        {
            InitializeComponent();
        }

        private void TourOpLanding_Load(object sender, EventArgs e)
        {
            welcomelabel.Text = "Welcome, " + SessionManager.UserName + ".";

            string tourOperatorID = SessionManager.UserID.ToString();

            string query = @"
                    SELECT InquiryID, TravelerID, InqCreationTime, InqComment, InqResponseTime
                    FROM InquiryTicket
                    WHERE TourOperatorID = @TourOperatorID";

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TourOperatorID", tourOperatorID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;

                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    labelNoInquiries.Visible = false; 
                }
                else
                {
                    dataGridView1.DataSource = null;
                    labelNoInquiries.Visible = true; 
                }
            }


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

        private void NotifButton_Click(object sender, EventArgs e)
        {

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

        private void button1_Click(object sender, EventArgs e)
        {
            TourOpTripManager f1 = new TourOpTripManager();
            f1.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            TourOpTripListings f2 = new TourOpTripListings();
            f2.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            TourOpResourceManager f3 = new TourOpResourceManager();
            f3.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            TourOpBookingManager f4 = new TourOpBookingManager();
            f4.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TourOpBookingAnalytics f5 = new TourOpBookingAnalytics();
            f5.Show();
            this.Hide();
        }

        private void welcomelabel_Click(object sender, EventArgs e)
        {
        
        }

        private void labelNoInquiries_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
