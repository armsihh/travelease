using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;


namespace travelease
{
    public partial class ServiceProviderLanding : Form
    {
        public ServiceProviderLanding()
        {
            InitializeComponent();
        }

        private void servicerequestspanel_Paint(object sender, PaintEventArgs e)
        {
                 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ServiceProviderServiceRequests f1 = new ServiceProviderServiceRequests();
            f1.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ServiceProviderServiceListings f2 = new ServiceProviderServiceListings();
            f2.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ServiceProviderBookingManager f3 = new ServiceProviderBookingManager();
            f3.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ServiceProviderPerformanceReport f4 = new ServiceProviderPerformanceReport();
            f4.Show();
            this.Hide();
        }

        private void servicereportlink_Click(object sender, EventArgs e)
        {
            ServiceProviderServiceRequests f5 = new ServiceProviderServiceRequests();
            f5.Show();
            this.Hide();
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

        private void TravelEaseHomeButton_Click(object sender, EventArgs e)
        {
            ServiceProviderLanding f6 = new ServiceProviderLanding();
            f6.Show();
            this.Hide();
        }

        private void welcomelabel_Click(object sender, EventArgs e)
        {

        }

        private void ServiceProviderLanding_Load(object sender, EventArgs e)
        {
            welcomelabel.Text = "Welcome, " + SessionManager.UserName + ".";
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
