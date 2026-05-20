using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    public partial class BookingForm : Form
    {
        int userId;
        int carId;

        public BookingForm(int uid, int cid, string carName)
        {
            InitializeComponent();

            userId = uid;
            carId = cid;

            lblCar.Text = "Car: " + carName;
        }

        
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            
            if (dtpEnd.Value <= dtpStart.Value)
            {
                MessageBox.Show("End date must be after start date");
                return;
            }

            try
            {
                using (SqlConnection con = DB.GetConnection())
                {
                    con.Open();

                    
                    string q1 = "SELECT CustomerID FROM dbo.Customers WHERE UserID=@uid";

                    SqlCommand cmd1 = new SqlCommand(q1, con);
                    cmd1.Parameters.AddWithValue("@uid", userId);

                    object result = cmd1.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("Customer not found!");
                        return;
                    }

                    int customerId = Convert.ToInt32(result);

                    
                    string priceQuery =
                        "SELECT PricePerDay FROM dbo.Cars WHERE CarID=@carid";

                    SqlCommand priceCmd =
                        new SqlCommand(priceQuery, con);

                    priceCmd.Parameters.AddWithValue("@carid", carId);

                    decimal pricePerDay =
                        Convert.ToDecimal(priceCmd.ExecuteScalar());

                    
                    int totalDays =
                        (dtpEnd.Value - dtpStart.Value).Days;

                    if (totalDays <= 0)
                    {
                        totalDays = 1;
                    }

                    
                    decimal totalAmount =
                        totalDays * pricePerDay;

                    
                    string q2 = @"
                    INSERT INTO dbo.Bookings
                    (
                        CustomerID,
                        CarID,
                        StartDate,
                        EndDate,
                        BookingStatus,
                        TotalAmount
                    )
                    VALUES
                    (
                        @cid,
                        @car,
                        @start,
                        @end,
                        'Pending',
                        @amount
                    )";

                    SqlCommand cmd2 =
                        new SqlCommand(q2, con);

                    cmd2.Parameters.AddWithValue("@cid", customerId);
                    cmd2.Parameters.AddWithValue("@car", carId);
                    cmd2.Parameters.AddWithValue("@start", dtpStart.Value);
                    cmd2.Parameters.AddWithValue("@end", dtpEnd.Value);
                    cmd2.Parameters.AddWithValue("@amount", totalAmount);

                    cmd2.ExecuteNonQuery();

                    
                    MessageBox.Show(
                        "Booking Successful!\n\n" +
                        "Total Days: " + totalDays +
                        "\nTotal Amount: " + totalAmount + " BDT"
                    );

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
        private void BookingForm_Load(object sender, EventArgs e)
        {

        }
    }
}