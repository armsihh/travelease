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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace travelease
{
    public partial class TravelerProfileManager : Form
    {
        public TravelerProfileManager()
        {
            InitializeComponent();
        }

        private void TripManagerButton_Click(object sender, EventArgs e)
        {
            TravelerProfileManager f1 = new TravelerProfileManager();
            f1.Show();
            this.Close();
        }

        private void tripdashboradbtn_Click(object sender, EventArgs e)
        {
            TravelerTripDashBoard f2 = new TravelerTripDashBoard();
            f2.Show();
            this.Close();
        }

        private void tripsearchbtn_Click(object sender, EventArgs e)
        {
            TravelerTripSearch f3 = new TravelerTripSearch();
            f3.Show();
            this.Close();
        }

        private void digitaltravelpassbtn_Click(object sender, EventArgs e)
        {
            TravelerDigitalTravelPass f4 = new TravelerDigitalTravelPass();
            f4.Show();
            this.Close();
        }

        private void reviewbtn_Click(object sender, EventArgs e)
        {
            TravelerReview f5 = new TravelerReview();
            f5.Show();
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
            TravelerLanding f6 = new TravelerLanding();
            f6.Show();
            this.Close();
        }

        private void dgvTrips_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void TravelerProfileManager_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Preference FROM Preferences", conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    comboboxPreferences.DataSource = dt;
                    comboboxPreferences.DisplayMember = "Preference";
                    comboboxPreferences.ValueMember = "Preference";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading preferences: " + ex.Message);
            }

            string query = @"
                            SELECT 
                                b.BookingID,
                                t.TripTitle,
                                t.TripStartDate,
                                t.TripEndDate,
                                d.DestCity,
                                d.DestCountry,
                                sb.TravelStatus,
                                b.BookingDate,
                                b.TotalCost
                            FROM Booking b
                            JOIN SuccessfulBooking sb ON b.BookingID = sb.SuccessfulBookingID
                            JOIN Trip t ON b.TripID = t.TripID
                            JOIN Destination d ON t.DestinationID = d.DestinationID
                            WHERE b.TravelerID = @TravelerID
                            AND b.BookingStatus = 'Confirmed'
                            AND sb.TravelStatus = 'Completed';
    ";

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TravelerID", SessionManager.UserID);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvTrips.DataSource = dt;

                if (!dgvTrips.Columns.Contains("ViewDetails"))
                {
                    DataGridViewButtonColumn viewDetailsBtn = new DataGridViewButtonColumn();
                    viewDetailsBtn.Name = "ViewDetails";
                    viewDetailsBtn.HeaderText = "Actions";
                    viewDetailsBtn.Text = "View Details";
                    viewDetailsBtn.UseColumnTextForButtonValue = true;
                    dgvTrips.Columns.Add(viewDetailsBtn);
                }
            }
        }

        private void filterdropdownpanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void filterpanelbutton_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;

        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboboxPreferences.SelectedItem == null)
            {
                MessageBox.Show("Please select a preference.");
                return;
            }

            string selectedPreference = comboboxPreferences.SelectedItem.ToString();

            string query = @"
        INSERT INTO TravellerPreferences (TravellerID, Preference)
        VALUES (@TravellerID, @Preference);
    ";

            try
            {
                using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TravellerID", SessionManager.UserID); 
                        cmd.Parameters.AddWithValue("@Preference", selectedPreference);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Preference added successfully.");
                        }
                        else
                        {
                            MessageBox.Show("Failed to add preference.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding preference: " + ex.Message);
            }
        }
    }
}

