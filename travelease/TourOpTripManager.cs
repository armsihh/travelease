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
    public partial class TourOpTripManager : Form
    {
        public TourOpTripManager()
        {
            InitializeComponent();
        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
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

        private void TravelEaseButton_Click(object sender, EventArgs e)
        {
            TourOpLanding f6 = new TourOpLanding();
            f6.Show();
            this.Hide();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void descriptionfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void intitembtn_Click(object sender, EventArgs e)
        {
            int tripId;
            int dayNumber;
            string activity = descriptionfield.Text.Trim();

            if (!int.TryParse(textBox1.Text, out tripId) || !int.TryParse(textBox2.Text, out dayNumber))
            {
                MessageBox.Show("Please enter valid Trip ID and Day Number.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                conn.Open();

                string tripQuery = @"SELECT TripStartDate, TripEndDate 
                             FROM Trip 
                             WHERE TripID = @TripID AND OperatorID = @OperatorID";
                SqlCommand tripCmd = new SqlCommand(tripQuery, conn);
                tripCmd.Parameters.AddWithValue("@TripID", tripId);
                tripCmd.Parameters.AddWithValue("@OperatorID", SessionManager.UserID);

                SqlDataReader reader = tripCmd.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show("Trip not found or does not belong to you.");
                    return;
                }

                DateTime start = reader.GetDateTime(0);
                DateTime end = reader.GetDateTime(1);
                reader.Close();

                int tripDuration = (end - start).Days + 1;
                if (dayNumber < 1 || dayNumber > tripDuration)
                {
                    MessageBox.Show($"Invalid day number. Trip duration is {tripDuration} days.");
                    return;
                }

                string insertQuery = @"INSERT INTO Itinerary (TripID, ItnDayNumber, Activity)
                               VALUES (@TripID, @DayNumber, @Activity)";
                SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                insertCmd.Parameters.AddWithValue("@TripID", tripId);
                insertCmd.Parameters.AddWithValue("@DayNumber", dayNumber);
                insertCmd.Parameters.AddWithValue("@Activity", activity);

                int rows = insertCmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Itinerary entry added.");
                }
                else
                {
                    MessageBox.Show("Failed to add itinerary.");
                }
            }
        }

        private void tripidfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void titlefield_TextChanged(object sender, EventArgs e)
        {

        }

        private void descfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void capfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void categorydropdown_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void destinationfield_TextChanged(object sender, EventArgs e)
        {

        }

        private void pricingpicker_ValueChanged(object sender, EventArgs e)
        {

        }

        private void startdatepicker_ValueChanged(object sender, EventArgs e)
        {

        }

        private void servicecheckbox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void createtripbtn_Click(object sender, EventArgs e)
        {
            string title = titlefield.Text.Trim();
            string description = descfield.Text.Trim();
            DateTime startDate = startdatepicker.Value;
            string capacityText = capfield.Text.Trim();
            decimal price = pricingpicker.Value;
            string operatorId = SessionManager.UserID;

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(capacityText) ||
                destcombo.SelectedValue == null ||
                categorydropdown.SelectedValue == null)
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            if (!int.TryParse(capacityText, out int capacity))
            {
                MessageBox.Show("Capacity must be a valid number.");
                return;
            }

            int durationDays = (int)durationpicker.Value;
            if (durationDays < 1)
            {
                MessageBox.Show("Duration must be at least 1 day.");
                return;
            }

            DateTime endDate = startDate.AddDays(durationDays - 1); // inclusive

            int destinationId = (int)destcombo.SelectedValue;
            int categoryId = (int)categorydropdown.SelectedValue;

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                conn.Open();

                string idQuery = "SELECT ISNULL(MAX(TripID), 0) + 1 FROM Trip";
                SqlCommand idCmd = new SqlCommand(idQuery, conn);
                int newTripId = (int)idCmd.ExecuteScalar();

                string insertQuery = @"INSERT INTO Trip 
            (TripID, TripTitle, TripDescription, TripStartDate, TripEndDate, Capacity, TripPrice, DestinationID, OperatorID, CategoryID)
            VALUES 
            (@TripID, @Title, @Desc, @Start, @End, @Cap, @Price, @Dest, @OpID, @CatID)";

                SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                insertCmd.Parameters.AddWithValue("@TripID", newTripId);
                insertCmd.Parameters.AddWithValue("@Title", title);
                insertCmd.Parameters.AddWithValue("@Desc", description);
                insertCmd.Parameters.AddWithValue("@Start", startDate);
                insertCmd.Parameters.AddWithValue("@End", endDate);
                insertCmd.Parameters.AddWithValue("@Cap", capacity);
                insertCmd.Parameters.AddWithValue("@Price", price);
                insertCmd.Parameters.AddWithValue("@Dest", destinationId);
                insertCmd.Parameters.AddWithValue("@OpID", operatorId);
                insertCmd.Parameters.AddWithValue("@CatID", categoryId);

                int rows = insertCmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Trip created successfully!");
                }
                else
                {
                    MessageBox.Show("Failed to create trip.");
                }
            }
        }


        private void TourOpTripManager_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                conn.Open();

                string destQuery = "SELECT DestinationID, (DestCity + ', ' + DestCountry) AS DisplayName FROM Destination";
                SqlDataAdapter destAdapter = new SqlDataAdapter(destQuery, conn);
                DataTable destTable = new DataTable();
                destAdapter.Fill(destTable);

                destcombo.DataSource = destTable;
                destcombo.DisplayMember = "DisplayName";
                destcombo.ValueMember = "DestinationID";

                string catQuery = "SELECT TripCatID, CategoryName FROM TripCategory";
                SqlDataAdapter catAdapter = new SqlDataAdapter(catQuery, conn);
                DataTable catTable = new DataTable();
                catAdapter.Fill(catTable);

                categorydropdown.DataSource = catTable;
                categorydropdown.DisplayMember = "CategoryName";
                categorydropdown.ValueMember = "TripCatID";
            }
        }
    }
}
