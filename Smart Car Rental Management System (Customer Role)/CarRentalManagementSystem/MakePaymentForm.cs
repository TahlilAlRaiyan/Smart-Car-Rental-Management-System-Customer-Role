using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    public partial class MakePaymentForm : Form
    {
        int userId;

        public MakePaymentForm(int uid)
        {
            InitializeComponent();
            userId = uid;
        }

        
        private void MakePaymentForm_Load(object sender, EventArgs e)
        {
            
            cmbMethod.Items.Add("Bkash");
            cmbMethod.Items.Add("Nagad");
            cmbMethod.Items.Add("Cash");

            LoadPayments();
        }

        
        private void LoadPayments()
        {
            using (SqlConnection con = DB.GetConnection())
            {
                con.Open();

                string query = @"
                SELECT
                    b.BookingID,
                    c.ModelName,
                    b.TotalAmount,
                    b.BookingStatus
                FROM dbo.Bookings b
                INNER JOIN dbo.Customers cu
                    ON b.CustomerID = cu.CustomerID
                INNER JOIN dbo.Cars c
                    ON b.CarID = c.CarID
                WHERE cu.UserID = @uid
                AND b.BookingStatus != 'Paid'
                AND b.BookingStatus != 'Cancelled'";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@uid", userId);

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvPayments.DataSource = dt;
            }
        }

        
        private void btnPay_Click(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking");
                return;
            }

            if (cmbMethod.SelectedIndex == -1)
            {
                MessageBox.Show("Please select payment method");
                return;
            }

            int bookingId = Convert.ToInt32(
                dgvPayments.SelectedRows[0]
                .Cells["BookingID"].Value);

            decimal amount = Convert.ToDecimal(
                dgvPayments.SelectedRows[0]
                .Cells["TotalAmount"].Value);

            string paymentMethod = cmbMethod.Text;

            using (SqlConnection con = DB.GetConnection())
            {
                con.Open();

                
                string query = @"
                INSERT INTO dbo.Payments
                (
                    BookingID,
                    Amount,
                    PaymentDate,
                    PaymentMethod,
                    PaymentStatus,
                    TransactionRef
                )
                VALUES
                (
                    @bid,
                    @amount,
                    GETDATE(),
                    @method,
                    'Paid',
                    @trx
                )";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@bid", bookingId);
                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.Parameters.AddWithValue("@method", paymentMethod);

                
                string trx =
                    "TRX" + DateTime.Now.Ticks;

                cmd.Parameters.AddWithValue("@trx", trx);

                cmd.ExecuteNonQuery();

                
                string update =
                    "UPDATE dbo.Bookings SET BookingStatus='Paid' WHERE BookingID=@id";

                SqlCommand updateCmd =
                    new SqlCommand(update, con);

                updateCmd.Parameters.AddWithValue("@id", bookingId);

                updateCmd.ExecuteNonQuery();

                MessageBox.Show("Payment Successful!");

                LoadPayments();
            }
        }

        
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPayments();
        }

        
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}