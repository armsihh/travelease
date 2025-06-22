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
    public partial class TravelerLanding : Form
    {
        public TravelerLanding()
        {
            InitializeComponent();
        }

        private void ProfileManagementButton_Click(object sender, EventArgs e)
        {
            TravelerProfileManager f1 = new TravelerProfileManager();
            f1.Show();
            this.Close();

        }

        private void TripDashboardButton_Click(object sender, EventArgs e)
        {

            TravelerTripDashBoard f2 = new TravelerTripDashBoard();
            f2.Show();
            this.Close();

        }

        private void TripSearchButton_Click(object sender, EventArgs e)
        {
            
            TravelerTripSearch f3 = new TravelerTripSearch();
            f3.Show();
            this.Close();

        }

        private void DigitalTravelPassButton_Click(object sender, EventArgs e)
        {

            TravelerDigitalTravelPass f4 = new TravelerDigitalTravelPass();
            f4.Show();
            this.Close();

        }

        private void ReviewButton_Click(object sender, EventArgs e)
        {

            TravelerReview f5 = new TravelerReview();
            f5.Show();
            this.Close();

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

        private void notifbutton_Click(object sender, EventArgs e)
        {

        }

        private void TravelEaseHomeButton_Click(object sender, EventArgs e)
        {

            TravelerLanding f6 = new TravelerLanding();
            f6.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TravelerProfileManager f1 = new TravelerProfileManager();
            f1.Show();
            this.Close();

        }

        private void button2_Click(object sender, EventArgs e)
        {

            TravelerTripDashBoard f2 = new TravelerTripDashBoard();
            f2.Show();
            this.Close();


        }

        private void button3_Click(object sender, EventArgs e)
        {
            TravelerTripSearch f3 = new TravelerTripSearch();
            f3.Show();
            this.Close();

        }

        private void button4_Click(object sender, EventArgs e)
        {

            TravelerDigitalTravelPass f4 = new TravelerDigitalTravelPass();
            f4.Show();
            this.Close();

 
        }

        private void button5_Click(object sender, EventArgs e)
        {
            TravelerReview f5 = new TravelerReview();
            f5.Show();
            this.Close();

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void welcomelabel_Click(object sender, EventArgs e)
        {

        }

        private void TravelerLanding_Load(object sender, EventArgs e)
        {
            welcomelabel.Text = "Welcome, " + SessionManager.UserName + ".";
        }
    }
}
