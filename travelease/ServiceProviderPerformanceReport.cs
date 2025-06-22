using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace travelease
{
    public partial class ServiceProviderPerformanceReport : Form
    {
        public ServiceProviderPerformanceReport()
        {
            InitializeComponent();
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

        private void servicereportlink_Click(object sender, EventArgs e)
        {
            ServiceProviderServiceRequests f4 = new ServiceProviderServiceRequests();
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

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void PerformanceReport_Load(object sender, EventArgs e)
        {

        }

        private void perfreportlabel_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TravelEaseHomeButton_Click(object sender, EventArgs e)
        {
            ServiceProviderLanding f5 = new ServiceProviderLanding();
            f5.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
