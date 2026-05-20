using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    public partial class ProfileForm : Form
    {
        int userId;

        public ProfileForm(int uid)
        {
            InitializeComponent();
            userId = uid;
        }

        private void ProfileForm_Load(object sender, EventArgs e)
        {
            LoadProfile();
        }

        private void LoadProfile()
        {
            using (SqlConnection con = DB.GetConnection())
            {
                con.Open();

                string query = @"
                SELECT 
                    u.Username,
                    u.Email,
                    u.Phone,
                    u.Role,
                    c.Name
                FROM dbo.Users u
                JOIN dbo.Customers c
                    ON u.UserID = c.UserID
                WHERE u.UserID = @id";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", userId);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtName.Text =
                        dr["Name"].ToString();

                    txtUsername.Text =
                        dr["Username"].ToString();

                    txtEmail.Text =
                        dr["Email"].ToString();

                    txtPhone.Text =
                        dr["Phone"].ToString();

                    txtRole.Text =
                        dr["Role"].ToString();
                }
                else
                {
                    MessageBox.Show("User not found");
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}