using Microsoft.Data.SqlClient;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace HotelRoomManagementSystem_Assignment
{
    public partial class RegistrationForm : Form
    {
        string conStr = "Data Source=.\\SQLEXPRESS;Initial Catalog=HotelRoomDB;Integrated Security=True;TrustServerCertificate=True";
        LoginForm loginForm;

        public RegistrationForm()
        {
            InitializeComponent();
        }

        public RegistrationForm(LoginForm login)
        {
            InitializeComponent();
            loginForm = login;
        }

        void BackToLogin()
        {
            if (loginForm != null)
                loginForm.Show();
            else
                new LoginForm().Show();
            this.Close();
        }

        // The password is converted to a SHA-256 hash before it is
        // saved, so the Users table never contains a plain password.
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

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtFullName.Text.Trim() == "" || txtPhone.Text.Trim() == "" ||
                txtEmail.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    SqlCommand check = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE Email=@email OR PhoneNumber=@phone", con);
                    check.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    check.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());

                    int count = Convert.ToInt32(check.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("This email or phone number is already registered.");
                        return;
                    }

                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Users (FullName, PhoneNumber, Email, Password, Role) " +
                        "VALUES (@name, @phone, @email, @password, 'Receptionist')", con);
                    cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", HashPassword(txtPassword.Text.Trim()));
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Registration successful. Please login now.");
                BackToLogin();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed. " + ex.Message);
            }
        }

        private void linkBack_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            BackToLogin();
        }
    }
}
