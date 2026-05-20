using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    public partial class RentalHistoryForm : Form
    {
        int userId;

        public RentalHistoryForm(int uid)
        {
            InitializeComponent();
            userId = uid;
        }

        
        private void RentalHistoryForm_Load(object sender, EventArgs e)
        {
            LoadHistory();
        }

        
        private void LoadHistory()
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
                WHERE cu.UserID = @uid
                AND b.BookingStatus = 'Paid'";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@uid", userId);

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvHistory.DataSource = dt;
            }
        }

        
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadHistory();
        }

        
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}