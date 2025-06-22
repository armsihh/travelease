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
    public partial class TravelerReview : Form
    {
        public TravelerReview()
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
