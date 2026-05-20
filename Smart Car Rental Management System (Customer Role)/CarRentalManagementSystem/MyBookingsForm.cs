using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    public partial class MyBookingsForm : Form
    {
        int userId;

        public MyBookingsForm(int uid)
        {
            InitializeComponent();
            userId = uid;
        }

        
        private void MyBookingsForm_Load(object sender, EventArgs e)
        {
            LoadBookings();
        }

        
        private void LoadBookings()
        {
            using (SqlConnection con = DB.GetConnection())
            {
                con.Open();

                string query = @"
                SELECT
                    b.BookingID,
                    c.ModelName,
                    b.StartDate,
                    b.EndDate,
                    b.TotalAmount,
                    b.BookingStatus
                FROM dbo.Bookings b
                INNER JOIN dbo.Customers cu
                    ON b.CustomerID = cu.CustomerID
                INNER JOIN dbo.Cars c
                    ON b.CarID = c.CarID
                WHERE cu.UserID = @uid";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@uid", userId);

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvBookings.DataSource = dt;
            }
        }

        
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBookings();
        }

        
        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking");
                return;
            }

            int bookingId = Convert.ToInt32(
                dgvBookings.SelectedRows[0]
                .Cells["BookingID"].Value);

            string status = dgvBookings.SelectedRows[0]
                .Cells["BookingStatus"].Value.ToString();

            if (status == "Cancelled")
            {
                MessageBox.Show("Booking already cancelled");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to cancel this booking?",
                "Confirm",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = DB.GetConnection())
                {
                    con.Open();

                    
                    string query =
                        "UPDATE dbo.Bookings SET BookingStatus='Cancelled' WHERE BookingID=@id";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@id", bookingId);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Booking Cancelled!");

                    LoadBookings();
                }
            }
        }

        
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}