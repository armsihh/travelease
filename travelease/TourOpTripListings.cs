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
using travelease;

namespace travelease
{
    public partial class TourOpTripListings : Form
    {
        int selectedTripID = -1;

        public TourOpTripListings()
        {
            InitializeComponent();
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

        private void TravelEaseButton_Click(object sender, EventArgs e)
        {
            TourOpLanding f6 = new TourOpLanding();
            f6.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "SelectTripCol")
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    row.Cells["SelectTripCol"].Value = false;
                }

                dataGridView1.Rows[e.RowIndex].Cells["SelectTripCol"].Value = true;

                selectedTripID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["TripID"].Value);
            }
        }

        private void TourOpTripListings_Load(object sender, EventArgs e)
        {
            string query = @"
                            SELECT 
                                Trip.TripID,
                                Trip.TripTitle,
                                Trip.TripDescription,
                                Trip.TripStartDate,
                                Trip.TripEndDate,
                                Trip.Capacity,
                                Destination.DestCity,
                                Destination.DestCountry,
                                TripCategory.CategoryName
                            FROM 
                                Trip
                            JOIN 
                                Destination ON Trip.DestinationID = Destination.DestinationID
                            JOIN 
                                TripCategory ON Trip.CategoryID = TripCategory.TripCatID
                            JOIN 
                                Users ON Trip.OperatorID = Users.UserID
                            WHERE 
                                Trip.OperatorID = @OperatorID
                                AND Users.RegistrationStatus = 'Approved'";

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OperatorID", SessionManager.UserID);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        private void filterdropdownpanel_Paint(object sender, PaintEventArgs e)
        {
        }

        private void filterpanelbutton_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;
        }

        private void applyfilterbutton_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;

        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;
        }

        private void deletetripbtn_Click(object sender, EventArgs e)
        {

        }
    }
}
