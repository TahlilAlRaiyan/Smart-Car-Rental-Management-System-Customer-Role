using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            
            lblUserError.Text = "";
            lblPassError.Text = "";

            bool isValid = true;

            
            if (string.IsNullOrEmpty(txtUsername.Text))
            {
                lblUserError.Text = "Please fill up Username";
                isValid = false;
            }

            
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                lblPassError.Text = "Please fill up Password";
                isValid = false;
            }

            
            if (!isValid)
                return;

            using (SqlConnection con = DB.GetConnection())
            {
                con.Open();

                string query = @"SELECT UserID, Role 
                                 FROM dbo.Users
                                 WHERE Username=@u 
                                 AND Password=@p";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    int userId = Convert.ToInt32(dr["UserID"]);
                    string role = dr["Role"].ToString();

                    MessageBox.Show("Logged in successfully");

                    DashboardForm d = new DashboardForm(userId, role);
                    d.FormClosed += (s, args) => this.Show();

                    d.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password");
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm r = new RegisterForm();

            r.FormClosed += (s, args) => this.Show();

            r.Show();
            this.Hide();
        }
    }
}
