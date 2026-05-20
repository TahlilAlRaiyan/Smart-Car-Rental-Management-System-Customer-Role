using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    public partial class SearchCarsForm : Form
    {
        public SearchCarsForm()
        {
            InitializeComponent();

            
            cmbType.Items.Add("All");
            cmbType.Items.Add("Sedan");
            cmbType.Items.Add("SUV");
            cmbType.Items.Add("Hatchback");

            cmbType.SelectedIndex = 0;
        }

        
        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = DB.GetConnection())
            {
                con.Open();

                string query = @"SELECT 
                                CarID, ModelName, Brand, CarType,
                                PricePerDay, PricePerHour,
                                AvailabilityStatus, RegistrationNumber,
                                FuelType, SeatCapacity
                                FROM dbo.Cars
                                WHERE 1=1";

                
                if (!string.IsNullOrEmpty(txtModel.Text))
                    query += " AND ModelName LIKE @model";

                if (!string.IsNullOrEmpty(txtBrand.Text))
                    query += " AND Brand LIKE @brand";

                if (cmbType.Text != "All")
                    query += " AND CarType = @type";

                if (!string.IsNullOrEmpty(txtMaxPrice.Text))
                    query += " AND PricePerDay <= @price";

                SqlCommand cmd = new SqlCommand(query, con);

                if (!string.IsNullOrEmpty(txtModel.Text))
                    cmd.Parameters.AddWithValue("@model", "%" + txtModel.Text + "%");

                if (!string.IsNullOrEmpty(txtBrand.Text))
                    cmd.Parameters.AddWithValue("@brand", "%" + txtBrand.Text + "%");

                if (cmbType.Text != "All")
                    cmd.Parameters.AddWithValue("@type", cmbType.Text);

                if (!string.IsNullOrEmpty(txtMaxPrice.Text))
                    cmd.Parameters.AddWithValue("@price", txtMaxPrice.Text);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvCars.DataSource = dt;
            }
        }

        
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtModel.Text = "";
            txtBrand.Text = "";
            txtMaxPrice.Text = "";
            cmbType.SelectedIndex = 0;

            dgvCars.DataSource = null;
        }

        
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}