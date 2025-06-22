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
    public partial class TourOpResourceManager : Form
    {
        int selectedTripID = -1;
        int selectedServiceID = -1;

        public TourOpResourceManager()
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

        private void TourOpResourceManager_Load(object sender, EventArgs e)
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

            string query2 = @"
                SELECT 
                    s.ServiceID,
                    s.ServicePrice,
                    s.ServiceDescription,
                    s.Availability,
                    sp.ProviderName,
                    s.TourOperatorID,
                    s.ServiceRating
                FROM 
                    Service s
                JOIN 
                    ServiceProvider sp ON s.ServiceProviderID = sp.ProviderID";

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(query2, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView2.DataSource = dt;
            }


        }

        private void filterdropdownpanel_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView2.Columns[e.ColumnIndex].Name == "SelectServiceCol")
            {
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    row.Cells["SelectServiceCol"].Value = false;
                }

                dataGridView2.Rows[e.RowIndex].Cells["SelectServiceCol"].Value = true;

                selectedServiceID = Convert.ToInt32(dataGridView2.Rows[e.RowIndex].Cells["ServiceID"].Value);
            }
        }

        private void filterbutton_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;
        }

        private void applyfilterbutton_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;
        }

        private void filterbutton2_Click(object sender, EventArgs e)
        {
            panel1.Visible = !panel1.Visible;
        }

        private void applyfilterbutton2_Click(object sender, EventArgs e)
        {
            panel1.Visible = !panel1.Visible;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel1.Visible = !panel1.Visible;
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;
        }

        private void requestservicebutton_Click(object sender, EventArgs e)
        {
            if (selectedTripID == -1)
            {
                MessageBox.Show("Please select a trip first.");
                return;
            }

            if (selectedServiceID == -1)
            {
                MessageBox.Show("Please select a service to request.");
                return;
            }

            string checkQuery = @"
        SELECT COUNT(*) FROM TripService 
        WHERE TripID = @TripID AND ServiceID = @ServiceID";

            string insertQuery = @"
        INSERT INTO TripService (TripID, ServiceID, OperatorID, RequestStatus)
        VALUES (@TripID, @ServiceID, @OperatorID, 'Pending')";

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                conn.Open();

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@TripID", selectedTripID);
                    checkCmd.Parameters.AddWithValue("@ServiceID", selectedServiceID);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("This service has already been requested for the selected trip.");
                        return;
                    }
                }

                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@TripID", selectedTripID);
                    insertCmd.Parameters.AddWithValue("@ServiceID", selectedServiceID);
                    insertCmd.Parameters.AddWithValue("@OperatorID", SessionManager.UserID);

                    int rowsAffected = insertCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Service request sent!");
                    }
                    else
                    {
                        MessageBox.Show("Failed to send request.");
                    }
                }

                conn.Close();
            }
        }

    }

}
