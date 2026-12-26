using Microsoft.Data.SqlClient;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace HotelRoomManagementSystem_Assignment
{
    public partial class LoginForm : Form
    {
        string conStr = "Data Source=.\\SQLEXPRESS;Initial Catalog=HotelRoomDB;Integrated Security=True;TrustServerCertificate=True";

        public LoginForm()
        {
            InitializeComponent();
        }

        // The password is never stored or compared as plain text.
        // It is converted to a SHA-256 hash first.
        string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Please enter email and password.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SELECT FullName FROM Users WHERE Email=@email AND Password=@password", con);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", HashPassword(txtPassword.Text.Trim()));

                    con.Open();
                    object fullName = cmd.ExecuteScalar();

                    if (fullName == null)
                    {
                        MessageBox.Show("Wrong email or password.");
                    }
                    else
                    {
                        MessageBox.Show("Welcome, " + fullName.ToString());
                        new ManageRoomsForm(this).Show();
                        this.Hide();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login failed. " + ex.Message);
            }
        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new RegistrationForm(this).Show();
            this.Hide();
        }
    }
}
