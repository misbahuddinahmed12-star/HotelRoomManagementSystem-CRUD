using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace HotelRoomManagementSystem_Assignment
{
    public partial class ManageRoomsForm : Form
    {
        string conStr = "Data Source=.\\SQLEXPRESS;Initial Catalog=HotelRoomDB;Integrated Security=True;TrustServerCertificate=True";
        int selectedRoomId = 0;
        LoginForm loginForm;
        bool loggingOut = false;

        public ManageRoomsForm()
        {
            InitializeComponent();
            LoadRooms();
        }

        public ManageRoomsForm(LoginForm login)
        {
            InitializeComponent();
            loginForm = login;
            LoadRooms();
        }

        // READ: load all rooms into the DataGridView
        void LoadRooms()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT RoomID, RoomNumber, RoomType, FloorNo, Capacity, PricePerNight, Status FROM Rooms", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRooms.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load rooms. " + ex.Message);
            }
        }

        // READ with search: filter by room number, room type or status
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            if (keyword == "")
            {
                LoadRooms();
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SELECT RoomID, RoomNumber, RoomType, FloorNo, Capacity, PricePerNight, Status FROM Rooms " +
                        "WHERE RoomNumber LIKE @keyword OR RoomType LIKE @keyword OR Status LIKE @keyword", con);
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRooms.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed. " + ex.Message);
            }
        }

        bool IsValidInput(out int floor, out int capacity, out decimal price)
        {
            floor = 0;
            capacity = 0;
            price = 0;

            if (txtRoomNumber.Text.Trim() == "" || cmbRoomType.Text == "" || cmbStatus.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return false;
            }

            if (!int.TryParse(txtFloor.Text.Trim(), out floor) || floor <= 0)
            {
                MessageBox.Show("Floor must be a positive number.");
                return false;
            }

            if (!int.TryParse(txtCapacity.Text.Trim(), out capacity) || capacity <= 0)
            {
                MessageBox.Show("Capacity must be a positive number.");
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out price) || price <= 0)
            {
                MessageBox.Show("Price must be a positive number.");
                return false;
            }

            return true;
        }

        // CREATE: insert a new room
        private void btnAdd_Click(object sender, EventArgs e)
        {
            int floor, capacity;
            decimal price;
            if (!IsValidInput(out floor, out capacity, out price))
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    SqlCommand check = new SqlCommand(
                        "SELECT COUNT(*) FROM Rooms WHERE RoomNumber=@roomNumber", con);
                    check.Parameters.AddWithValue("@roomNumber", txtRoomNumber.Text.Trim());

                    if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("This room number already exists.");
                        return;
                    }

                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Rooms (RoomNumber, RoomType, FloorNo, Capacity, PricePerNight, Status) " +
                        "VALUES (@roomNumber, @roomType, @floor, @capacity, @price, @status)", con);
                    cmd.Parameters.AddWithValue("@roomNumber", txtRoomNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@roomType", cmbRoomType.Text);
                    cmd.Parameters.AddWithValue("@floor", floor);
                    cmd.Parameters.AddWithValue("@capacity", capacity);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Room added successfully.");
                LoadRooms();
                ClearBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add the room. " + ex.Message);
            }
        }

        // Clicking a grid row fills the input boxes
        private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvRooms.Rows[e.RowIndex];
            selectedRoomId = Convert.ToInt32(row.Cells["RoomID"].Value);
            txtRoomNumber.Text = row.Cells["RoomNumber"].Value.ToString();
            cmbRoomType.Text = row.Cells["RoomType"].Value.ToString();
            txtFloor.Text = row.Cells["FloorNo"].Value.ToString();
            txtCapacity.Text = row.Cells["Capacity"].Value.ToString();
            txtPrice.Text = row.Cells["PricePerNight"].Value.ToString();
            cmbStatus.Text = row.Cells["Status"].Value.ToString();
        }

        // UPDATE: change the selected room
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedRoomId == 0)
            {
                MessageBox.Show("Please select a room from the grid first.");
                return;
            }

            int floor, capacity;
            decimal price;
            if (!IsValidInput(out floor, out capacity, out price))
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    SqlCommand check = new SqlCommand(
                        "SELECT COUNT(*) FROM Rooms WHERE RoomNumber=@roomNumber AND RoomID<>@id", con);
                    check.Parameters.AddWithValue("@roomNumber", txtRoomNumber.Text.Trim());
                    check.Parameters.AddWithValue("@id", selectedRoomId);

                    if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("This room number already exists.");
                        return;
                    }

                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Rooms SET RoomNumber=@roomNumber, RoomType=@roomType, FloorNo=@floor, " +
                        "Capacity=@capacity, PricePerNight=@price, Status=@status WHERE RoomID=@id", con);
                    cmd.Parameters.AddWithValue("@roomNumber", txtRoomNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@roomType", cmbRoomType.Text);
                    cmd.Parameters.AddWithValue("@floor", floor);
                    cmd.Parameters.AddWithValue("@capacity", capacity);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text);
                    cmd.Parameters.AddWithValue("@id", selectedRoomId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Room updated successfully.");
                LoadRooms();
                ClearBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update the room. " + ex.Message);
            }
        }

        // DELETE: remove the selected room after confirmation
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedRoomId == 0)
            {
                MessageBox.Show("Please select a room from the grid first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this room?",
                "Confirm Delete", MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Rooms WHERE RoomID=@id", con);
                    cmd.Parameters.AddWithValue("@id", selectedRoomId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Room deleted successfully.");
                LoadRooms();
                ClearBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the room. " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadRooms();
            ClearBoxes();
        }

        // LOGOUT: go back to the Login form
        private void btnLogout_Click(object sender, EventArgs e)
        {
            loggingOut = true;
            if (loginForm != null)
                loginForm.Show();
            else
                new LoginForm().Show();
            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (!loggingOut && loginForm != null)
                loginForm.Close();
        }

        void ClearBoxes()
        {
            txtRoomNumber.Clear();
            cmbRoomType.SelectedIndex = -1;
            txtFloor.Clear();
            txtCapacity.Clear();
            txtPrice.Clear();
            cmbStatus.SelectedIndex = -1;
            selectedRoomId = 0;
        }
    }
}
