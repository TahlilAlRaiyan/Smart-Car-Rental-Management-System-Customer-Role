using System;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();

            txtPassword.UseSystemPasswordChar = true;

            cmbRole.Items.Add("Customer");
            cmbRole.Items.Add("Admin");

            cmbRole.SelectedIndex = 0;
        }

        
        private void ClearErrors()
        {
            lblNameError.Text = "";
            lblUsernameError.Text = "";
            lblPassError.Text = "";
            lblPhoneError.Text = "";
            lblRoleError.Text = "";
        }

        
        private bool ValidateForm()
        {
            bool isValid = true;

            if (string.IsNullOrEmpty(txtName.Text))
            {
                lblNameError.Text = "Please fill up Name";
                isValid = false;
            }

            if (string.IsNullOrEmpty(txtUsername.Text))
            {
                lblUsernameError.Text = "Please fill up Username";
                isValid = false;
            }

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                lblPassError.Text = "Please fill up Password";
                isValid = false;
            }

            if (string.IsNullOrEmpty(txtPhone.Text))
            {
                lblPhoneError.Text = "Please fill up Phone";
                isValid = false;
            }

            if (cmbRole.SelectedIndex == -1)
            {
                lblRoleError.Text = "Please select Role";
                isValid = false;
            }

            return isValid;
        }

        
        private void btnRegister_Click(object sender, EventArgs e)
        {
            ClearErrors();

            if (!ValidateForm())
                return;

            using (SqlConnection con = DB.GetConnection())
            {
                con.Open();

                SqlTransaction tr = con.BeginTransaction();

                try
                {
                    
                    SqlCommand check = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.Users WHERE Username=@u",
                        con, tr);

                    check.Parameters.AddWithValue("@u", txtUsername.Text);

                    if ((int)check.ExecuteScalar() > 0)
                    {
                        lblUsernameError.Text = "Username already exists";
                        tr.Rollback();
                        return;
                    }

                    
                    SqlCommand userCmd = new SqlCommand(@"
                        INSERT INTO dbo.Users
                        (Username, Password, Email, Phone, Role)
                        VALUES
                        (@u,@p,@e,@ph,@r);

                        SELECT SCOPE_IDENTITY();",
                        con, tr);

                    userCmd.Parameters.AddWithValue("@u", txtUsername.Text);
                    userCmd.Parameters.AddWithValue("@p", txtPassword.Text);
                    userCmd.Parameters.AddWithValue("@e", txtEmail.Text);
                    userCmd.Parameters.AddWithValue("@ph", txtPhone.Text);
                    userCmd.Parameters.AddWithValue("@r", cmbRole.Text);

                    int userId =
                        Convert.ToInt32(userCmd.ExecuteScalar());

                    
                    StringBuilder details = new StringBuilder();

                    details.AppendLine("Confirm your details:");
                    details.AppendLine("----------------------");
                    details.AppendLine("Name: " + txtName.Text);
                    details.AppendLine("Username: " + txtUsername.Text);
                    details.AppendLine("Email: " + txtEmail.Text);
                    details.AppendLine("Phone: " + txtPhone.Text);
                    details.AppendLine("Role: " + cmbRole.Text);

                    DialogResult result = MessageBox.Show(
                        details.ToString(),
                        "Confirm Registration",
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Information
                    );

                    if (result == DialogResult.Cancel)
                    {
                        tr.Rollback();
                        return;
                    }

                  
                    
                    if (cmbRole.Text == "Customer")
                    {
                        SqlCommand cusCmd = new SqlCommand(@"
        INSERT INTO dbo.Customers
        (UserID, Name, Phone)
        VALUES
        (@id,@name,@phone)",
                            con, tr);

                        cusCmd.Parameters.AddWithValue("@id", userId);
                        cusCmd.Parameters.AddWithValue("@name", txtName.Text);
                        cusCmd.Parameters.AddWithValue("@phone", txtPhone.Text);

                        cusCmd.ExecuteNonQuery();
                    }

                    tr.Commit();

                    MessageBox.Show("Registration Successful");

                    this.Close();
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}