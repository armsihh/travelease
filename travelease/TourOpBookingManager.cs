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
    public partial class TourOpBookingManager : Form
    {
        int selectedbookingid = -1;
        public TourOpBookingManager()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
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

        private void ShowBookingDetails(int bookingID)
        {
            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                conn.Open();

                string query = @"
            SELECT 
                b.BookingID,
                b.BookingStatus,
                b.TravelerID,
                tr.TravFirstname,
                tr.TravLastName,
                t.TripTitle,
                t.TripDescription,
                t.TripStartDate,
                t.TripEndDate,
                p.PaymentMethod,
                p.PaymentAmount,
                p.TransactionDate,
                sb.TravelStatus AS SuccessfulBookingStatus,
                sb.BookingCheckinDate,
                sb.BookingCheckoutDate,
                ab.ReasonOfAbandonment,
                ab.AbandonDate,
                ab.PotentialRevenue,
                ab.Comments,
                dtp.DigitalPassID,
                dtp.PassType,
                dtp.IssuedDate,
                dtp.ValidityPeriod
            FROM Booking b
            JOIN Trip t ON b.TripID = t.TripID
            JOIN Traveler tr ON b.TravelerID = tr.TravelerID
            JOIN Payment p ON b.PaymentID = p.PaymentID
            LEFT JOIN SuccessfulBooking sb ON b.BookingID = sb.SuccessfulBookingID
            LEFT JOIN AbandonedBooking ab ON b.BookingID = ab.AbandonedBookingID
            LEFT JOIN DigitalTravelPass dtp ON b.BookingID = dtp.BookingID
            WHERE b.BookingID = @BookingID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookingID", bookingID);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string details = $"Booking ID: {reader["BookingID"]}\n" +
                                     $"Traveler: {reader["TravFirstname"]} {reader["TravLastName"]}\n" +
                                     $"Trip: {reader["TripTitle"]}\n" +
                                     $"Trip Description: {reader["TripDescription"]}\n" +
                                     $"Trip Dates: {reader["TripStartDate"]} to {reader["TripEndDate"]}\n" +
                                     $"Payment: {reader["PaymentMethod"]} - {reader["PaymentAmount"]} on {reader["TransactionDate"]}\n" +
                                     $"Booking Status: {reader["BookingStatus"]}\n\n" +

                                     $"Successful Booking:\n" +
                                     $"Status: {reader["SuccessfulBookingStatus"]}\n" +
                                     $"Check-in: {reader["BookingCheckinDate"]}, Check-out: {reader["BookingCheckoutDate"]}\n\n" +

                                     $"Abandon Info:\n" +
                                     $"Reason: {reader["ReasonOfAbandonment"]}\n" +
                                     $"Date: {reader["AbandonDate"]}, Revenue: {reader["PotentialRevenue"]}\n" +
                                     $"Comments: {reader["Comments"]}\n\n" +

                                     $"Digital Pass:\n" +
                                     $"Pass ID: {reader["DigitalPassID"]}, Type: {reader["PassType"]}\n" +
                                     $"Issued: {reader["IssuedDate"]}, Validity: {reader["ValidityPeriod"]} days";

                    MessageBox.Show(details, "Booking Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No booking details found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string columnName = dataGridView1.Columns[e.ColumnIndex].Name;

                if (columnName == "ViewDetails")
                {
                    int bookingID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["BookingID"].Value);
                    ShowBookingDetails(bookingID);
                }
                else if (columnName == "Select")
                {
                    var cell = (DataGridViewCheckBoxCell)dataGridView1.Rows[e.RowIndex].Cells["Select"];
                    bool current = Convert.ToBoolean(cell.Value ?? false);
                    cell.Value = !current;

                    if (!current)
                    {
                        selectedbookingid = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["BookingID"].Value);
                    }
                    else
                    {
                        selectedbookingid = -1;
                    }
                }
            }
        }

        private void TourOpBookingManager_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                conn.Open();

                string query = @"
            SELECT 
                b.BookingID,
                t.TripTitle,
                p.PaymentID,
                p.PaymentStatus,
                b.BookingStatus,
                b.TravelerID,
                tr.TravFirstname,
                tr.TravLastName,
                b.TotalCost
            FROM Booking b
            JOIN Trip t ON b.TripID = t.TripID
            JOIN Payment p ON b.PaymentID = p.PaymentID
            JOIN Traveler tr ON b.TravelerID = tr.TravelerID
            WHERE t.OperatorID = @OperatorID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OperatorID", SessionManager.UserID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dt.Columns.Add("TravelerName", typeof(string));
                foreach (DataRow row in dt.Rows)
                {
                    row["TravelerName"] = row["TravFirstname"] + " " + row["TravLastName"];
                }

                dataGridView1.DataSource = dt;

                dataGridView1.Columns["TravFirstname"].Visible = false;
                dataGridView1.Columns["TravLastName"].Visible = false;

                if (!dataGridView1.Columns.Contains("Select"))
                {
                    DataGridViewCheckBoxColumn selectCol = new DataGridViewCheckBoxColumn();
                    selectCol.Name = "Select";
                    selectCol.HeaderText = "Select";
                    selectCol.Width = 50;
                    dataGridView1.Columns.Insert(0, selectCol);
                }

                if (!dataGridView1.Columns.Contains("ViewDetails"))
                {
                    DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn();
                    btnCol.Name = "ViewDetails";
                    btnCol.HeaderText = "Details";
                    btnCol.Text = "View Details";
                    btnCol.UseColumnTextForButtonValue = true;
                    btnCol.Width = 100;
                    dataGridView1.Columns.Add(btnCol);
                }

                nodatalbl.Visible = dt.Rows.Count == 0;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}


