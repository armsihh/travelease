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
    public partial class ServiceProviderServiceListings : Form
    {
        public ServiceProviderServiceListings()
        {
            InitializeComponent();
        }

        private void servicerequesttablelabel_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void filterpanelbutton_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            filterdropdownpanel.Visible = !filterdropdownpanel.Visible;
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

        private void servicereportlink_Click(object sender, EventArgs e)
        {
            ServiceProviderServiceRequests f2 = new ServiceProviderServiceRequests();
            f2.Show();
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

        private void TravelEaseHomeButton_Click(object sender, EventArgs e)
        {
            ServiceProviderLanding f5 = new ServiceProviderLanding();
            f5.Show();
            this.Hide();
        }
        
        private void servicestable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ServiceProviderServiceListings_Load(object sender, EventArgs e)
        {
            string query = "SELECT ServiceID, ServiceDescription, ServicePrice, ServiceRating, Availability " +
                           "FROM Service " +
                           "WHERE ServiceProviderID = @ProviderID";

            try
            {
                using (SqlConnection conn = new SqlConnection(SessionManager.ConnectionString))
                {
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, conn);
                    dataAdapter.SelectCommand.Parameters.AddWithValue("@ProviderID", SessionManager.UserID);
                    DataTable dt = new DataTable();
                    dataAdapter.Fill(dt);
                    servicestable.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void filterdropdownpanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
