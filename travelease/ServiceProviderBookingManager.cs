using System;
using System.Collections;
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
    public partial class ServiceProviderBookingManager : Form
    {
        public ServiceProviderBookingManager()
        {
            InitializeComponent();
        }

        private void servicelistingslink_Click(object sender, EventArgs e)
        {
            ServiceProviderServiceListings f3 = new ServiceProviderServiceListings();
            f3.Show();
            this.Hide();
        }

        private void servicereportlink_Click(object sender, EventArgs e)
        {
            ServiceProviderServiceRequests f2 = new ServiceProviderServiceRequests();
            f2.Show();
            this.Hide();
        }

        private void perfreportlink_Click(object sender, EventArgs e)
        {
            ServiceProviderPerformanceReport f4 = new ServiceProviderPerformanceReport();
            f4.Show();
            this.Hide();
        }

        private void logoutbutton_Click(object sender, EventArgs e)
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

        private void filterpanelbutton_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;
        }

        private void clearfilterlabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;
        }

        private void TravelEaseHomeButton_Click(object sender, EventArgs e)
        {
            ServiceProviderLanding f5 = new ServiceProviderLanding();
            f5.Show();
            this.Hide();
        }
        private void LoadBookings()
        {
            string query = @"
                SELECT 
                    b.BookingID,
                    b.TripID,
                    t.TripTitle,
                    b.BookingDate,
                    b.TotalCost,
                    b.BookingStatus,
                    tr.TravelerName
                FROM 
                    Booking b
                JOIN 
                    Trip t ON b.TripID = t.TripID
                JOIN 
                    Traveler tr ON b.TravelerID = tr.TravelerID
                JOIN 
                    TripService ts ON ts.TripID = b.TripID
                JOIN 
                    Service s ON ts.ServiceID = s.ServiceID
                WHERE 
                    s.ServiceProviderID = @ProviderID
                GROUP BY 
                    b.BookingID, b.TripID, t.TripTitle, b.BookingDate, b.TotalCost, b.BookingStatus, tr.TravelerName";

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProviderID", SessionManager.UserID);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                bookingservicetable.DataSource = dt;

                if (bookingservicetable.Columns["DetailsBtn"] == null)
                {
                    DataGridViewButtonColumn detailsBtn = new DataGridViewButtonColumn();
                    detailsBtn.Name = "DetailsBtn";
                    detailsBtn.HeaderText = "Details";
                    detailsBtn.Text = "View Details";
                    detailsBtn.UseColumnTextForButtonValue = true;
                    bookingservicetable.Columns.Add(detailsBtn);
                }
            }
        }

        private void ShowBookingDetails(int bookingID)
        {
            string query = @"
                SELECT 
                    b.BookingID,
                    b.BookingDate,
                    b.TotalCost,
                    b.BookingStatus,
                    p.PaymentMethod,
                    p.PaymentDate,
                    tr.TravelerName,
                    tr.TravelerEmail
                FROM 
                    Booking b
                JOIN 
                    Payment p ON b.PaymentID = p.PaymentID
                JOIN 
                    Traveler tr ON b.TravelerID = tr.TravelerID
                WHERE 
                    b.BookingID = @bookingID";

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@bookingID", bookingID);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string details = $"Booking ID: {reader["BookingID"]}\nDate: {reader["BookingDate"]}\nStatus: {reader["BookingStatus"]}\nTotal Cost: {reader["TotalCost"]}\n\nPayment Method: {reader["PaymentMethod"]}\nPayment Date: {reader["PaymentDate"]}\n\nTraveler: {reader["TravelerName"]}\nEmail: {reader["TravelerEmail"]}";
                    MessageBox.Show(details, "Booking Details");
                }
                else
                {
                    MessageBox.Show("No details found.");
                }
            }
        }

        private void bookingservicetable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                int bookingID = Convert.ToInt32(bookingservicetable.Rows[e.RowIndex].Cells["BookingID"].Value);
                string columnName = bookingservicetable.Columns[e.ColumnIndex].Name;

                if (columnName == "DetailsBtn")
                {
                    ShowBookingDetails(bookingID);
                }
            }
        }

        private void ServiceProviderBookingManager_Load(object sender, EventArgs e)
        {

        }
    }
}
