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
    public partial class ServiceProviderServiceRequests : Form
    {
        public ServiceProviderServiceRequests()
        {
            InitializeComponent();
        }

        private void LoadServiceRequests()
        {
            
            string query = @"
                SELECT 
                    ts.TripID,
                    t.TripTitle,
                    t.TripStartDate,
                    t.TripEndDate,
                    s.ServiceID,
                    s.ServiceDescription,
                    ts.RequestStatus,
                    ts.OperatorID
                FROM 
                    TripService ts
                JOIN 
                    Trip t ON ts.TripID = t.TripID
                JOIN 
                    Service s ON ts.ServiceID = s.ServiceID
                WHERE 
                    s.ServiceProviderID = @ProviderID";

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                        SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ProviderID", SessionManager.UserID);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

                        servicerequesttable.DataSource = dt;

                        // Clear existing columns (avoid duplicate buttons on reload)
                        if (servicerequesttable.Columns["AcceptBtn"] == null)
                        {
                            DataGridViewButtonColumn acceptBtn = new DataGridViewButtonColumn();
            acceptBtn.Name = "AcceptBtn";
                            acceptBtn.HeaderText = "Accept";
                            acceptBtn.Text = "Accept";
                            acceptBtn.UseColumnTextForButtonValue = true;
                            servicerequesttable.Columns.Add(acceptBtn);
                        }

                        if (servicerequesttable.Columns["RejectBtn"] == null)
                        {
                            DataGridViewButtonColumn rejectBtn = new DataGridViewButtonColumn();
                            rejectBtn.Name = "RejectBtn";
                            rejectBtn.HeaderText = "Reject";
                            rejectBtn.Text = "Reject";
                            rejectBtn.UseColumnTextForButtonValue = true;
                            servicerequesttable.Columns.Add(rejectBtn);
                        }

                        if (servicerequesttable.Columns["DetailsBtn"] == null)
                        {
                            DataGridViewButtonColumn detailsBtn = new DataGridViewButtonColumn();
                            detailsBtn.Name = "DetailsBtn";
                            detailsBtn.HeaderText = "Details";
                            detailsBtn.Text = "View Details";
                            detailsBtn.UseColumnTextForButtonValue = true;
                            servicerequesttable.Columns.Add(detailsBtn);
                        }
            }
        }

        private void ServiceIntegration_Load(object sender, EventArgs e)
        {
            LoadServiceRequests();
        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ShowServiceDetails(int serviceID)
        {
            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                conn.Open();

                string hotelQuery = "SELECT * FROM Hotel WHERE HotelServiceID = @serviceID";
                string transportQuery = "SELECT * FROM Transport WHERE TransportServiceID = @serviceID";
                string guideQuery = "SELECT * FROM Guide WHERE GuideServiceID = @serviceID";

                SqlCommand cmd = new SqlCommand(hotelQuery, conn);
                cmd.Parameters.AddWithValue("@serviceID", serviceID);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string details = $"Hotel Name: {reader["HotelName"]}\nTotal Rooms: {reader["TotalRooms"]}\nAvailable Rooms: {reader["AvailableRooms"]}\nCheck-in Time: {reader["HotelCheckinTime"]}\nCheckout Time: {reader["HotelCheckoutTime"]}";
                    reader.Close();
                    MessageBox.Show(details, "Hotel Details");
                    return;
                }
                reader.Close();

                cmd.CommandText = transportQuery;
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string details = $"Expected Arrival: {reader["ExpectedArrivalTime"]}\nDeparture: {reader["DepartureTime"]}\nArrival Time: {reader["ArrivalTime"]}";
                    reader.Close();
                    MessageBox.Show(details, "Transport Details");
                    return;
                }
                reader.Close();

                cmd.CommandText = guideQuery;
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string details = $"Languages: {reader["Languages"]}\nExperience: {reader["YearsOfExperience"]} years\nArea: {reader["AreaOfSpecialization"]}\nHourly Rate: {reader["HourlyRate"]}\nCertification: {reader["Certification"]}";
                    reader.Close();
                    MessageBox.Show(details, "Guide Details");
                    return;
                }
                reader.Close();

                MessageBox.Show("No specific details found.", "Service Details");
            }
        }

        private void UpdateRequestStatus(int tripID, int serviceID, string status)
        {
            string query = @"UPDATE TripService 
                     SET RequestStatus = @status 
                     WHERE TripID = @tripID AND ServiceID = @serviceID";

            using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@tripID", tripID);
                cmd.Parameters.AddWithValue("@serviceID", serviceID);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Request " + status);
            }
        }

        private void servicerequesttable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                int tripID = Convert.ToInt32(servicerequesttable.Rows[e.RowIndex].Cells["TripID"].Value);
                int serviceID = Convert.ToInt32(servicerequesttable.Rows[e.RowIndex].Cells["ServiceID"].Value);
                string columnName = servicerequesttable.Columns[e.ColumnIndex].Name;

                if (columnName == "AcceptBtn")
                {
                    UpdateRequestStatus(tripID, serviceID, "Approved");
                    LoadServiceRequests();
                }
                else if (columnName == "RejectBtn")
                {
                    UpdateRequestStatus(tripID, serviceID, "Rejected");
                    LoadServiceRequests();
                }
                else if (columnName == "DetailsBtn")
                {
                    ShowServiceDetails(serviceID);
                }
            }
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void filterpanelbutton_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;
        }

        private void filterdropdownpanel_Paint(object sender, PaintEventArgs e)
        {
          
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;
        }

        private void servicereportlink_Click(object sender, EventArgs e)
        {

        }

        private void servicelistingslink_Click(object sender, EventArgs e)
        {
            ServiceProviderServiceListings f2 = new ServiceProviderServiceListings();
            f2.Show();
            this.Hide();
        }

        private void bookingmanagerlink_Click(object sender, EventArgs e)
        {
            ServiceProviderBookingManager f3 = new ServiceProviderBookingManager();
            f3.Show();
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

        private void statuscheckbox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TravelEaseHomeButton_Click(object sender, EventArgs e)
        {
            ServiceProviderLanding f5 = new ServiceProviderLanding();
            f5.Show();
            this.Hide();
        }
    }
}
