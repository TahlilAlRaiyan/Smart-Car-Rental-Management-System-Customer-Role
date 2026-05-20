using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    public partial class ViewCarsForm : Form
    {
        int userId;

        public ViewCarsForm(int uid)
        {
            InitializeComponent();
            userId = uid;
        }

        
        private void ViewCarsForm_Load(object sender, EventArgs e)
        {
            LoadCars();
        }

        
        private void LoadCars()
        {
            using (SqlConnection con = DB.GetConnection())
            {
                con.Open();

                string query = @"
                SELECT 
                    CarID,
                    ModelName,
                    Brand,
                    CarType,
                    PricePerDay,
                    PricePerHour,
                    AvailabilityStatus,
                    RegistrationNumber,
                    FuelType,
                    SeatCapacity,
                    Image
                FROM dbo.Cars";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgvCars.DataSource = dt;

                
                dgvCars.Columns["Image"].Visible = false;
            }
        }

        
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCars();
        }

        
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
        private void btnBook_Click(object sender, EventArgs e)
        {
            if (dgvCars.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a car first");
                return;
            }

            int carId =
                Convert.ToInt32(
                dgvCars.SelectedRows[0]
                .Cells["CarID"].Value);

            string carName =
                dgvCars.SelectedRows[0]
                .Cells["ModelName"].Value.ToString();

            BookingForm bf =
                new BookingForm(userId, carId, carName);

            bf.ShowDialog();
        }

        
        private void dgvCars_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string imagePath =
                    dgvCars.Rows[e.RowIndex]
                    .Cells["Image"].Value.ToString();

                try
                {
                    pbCarImage.Image =
                        Image.FromFile(imagePath);
                }
                catch
                {
                    pbCarImage.Image = null;

                    MessageBox.Show("Image not found");
                }
            }
        }
    }
}