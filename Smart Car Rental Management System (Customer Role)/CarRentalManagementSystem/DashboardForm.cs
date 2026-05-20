using System;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    public partial class DashboardForm : Form
    {
        int userId;
        string role;

        public DashboardForm(int uid, string r)
        {
            InitializeComponent();
            userId = uid;
            role = r;
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome to CarOnTheGo!";
        }

        
        private void btnViewCars_Click(object sender, EventArgs e)
        {
            ViewCarsForm vc = new ViewCarsForm(userId);
            vc.ShowDialog();
        }

        
        private void btnSearchCars_Click(object sender, EventArgs e)
        {
            SearchCarsForm sc = new SearchCarsForm();
            sc.ShowDialog();
        }

        
        private void btnProfile_Click(object sender, EventArgs e)
        {
            ProfileForm p = new ProfileForm(userId);
            p.ShowDialog();
        }

        
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm login = new LoginForm();
            login.Show();
        }

        private void btnBookings_Click(object sender, EventArgs e)
        {
            MyBookingsForm mb = new MyBookingsForm(userId);

            mb.ShowDialog();
        }

        private void DashboardForm_Load_1(object sender, EventArgs e)
        {

        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            MakePaymentForm mp = new MakePaymentForm(userId);

            mp.ShowDialog();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            RentalHistoryForm rh = new RentalHistoryForm(userId);

            rh.ShowDialog();
        }
    }
}
