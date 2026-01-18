using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Hostel_Management_System
{
    public partial class RoomsForm : Form
    {
        private int selectedRoomId = 0;
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C# Files\Hostel Management System\HostelDB.mdf"";Integrated Security=True";

        public RoomsForm()
        {
            InitializeComponent();

            // Wire button events
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;
            dataGridView1.CellClick += DataGridView1_CellClick;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            this.Load += RoomsForm_Load;
        }

        private void RoomsForm_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadRooms();
            ClearForm();
        }

        private void SetupDataGridView()
        {
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(224, 224, 224);

            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            headerStyle.BackColor = Color.LightGray;
            headerStyle.ForeColor = Color.Black;
            headerStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle = headerStyle;
            dataGridView1.EnableHeadersVisualStyles = false;

            DataGridViewCellStyle defaultCell = new DataGridViewCellStyle();
            defaultCell.SelectionBackColor = Color.FromArgb(52, 152, 219);
            defaultCell.SelectionForeColor = Color.White;
            dataGridView1.DefaultCellStyle = defaultCell;
        }

        private void LoadRooms(string searchTerm = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT RoomID, RoomNumber, RoomType, Capacity, CurrentOccupancy, RentAmount, Status 
                                     FROM Rooms
                                     WHERE @Search = '' OR RoomNumber LIKE '%' + @Search + '%' 
                                     OR RoomType LIKE '%' + @Search + '%' 
                                     OR Status LIKE '%' + @Search + '%'
                                     ORDER BY RoomNumber";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@Search", searchTerm);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;

                    if (dataGridView1.Columns.Contains("RoomID"))
                        dataGridView1.Columns["RoomID"].Visible = false;

                    if (dataGridView1.Columns.Contains("RoomNumber"))
                        dataGridView1.Columns["RoomNumber"].HeaderText = "Room Number";
                    if (dataGridView1.Columns.Contains("RoomType"))
                        dataGridView1.Columns["RoomType"].HeaderText = "Room Type";
                    if (dataGridView1.Columns.Contains("Capacity"))
                        dataGridView1.Columns["Capacity"].HeaderText = "Capacity";
                    if (dataGridView1.Columns.Contains("CurrentOccupancy"))
                        dataGridView1.Columns["CurrentOccupancy"].HeaderText = "Current Occupancy";
                    if (dataGridView1.Columns.Contains("RentAmount"))
                    {
                        dataGridView1.Columns["RentAmount"].HeaderText = "Rent Amount";
                        dataGridView1.Columns["RentAmount"].DefaultCellStyle.Format = "C2";
                        dataGridView1.Columns["RentAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    if (dataGridView1.Columns.Contains("Status"))
                        dataGridView1.Columns["Status"].HeaderText = "Status";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadRooms(txtSearch.Text.Trim());
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            selectedRoomId = Convert.ToInt32(row.Cells["RoomID"].Value);
            txtRoomNumber.Text = row.Cells["RoomNumber"].Value.ToString();
            cmbRoomType.SelectedItem = row.Cells["RoomType"].Value.ToString();
            txtCapacity.Text = row.Cells["Capacity"].Value.ToString();
            txtRentAmount.Text = row.Cells["RentAmount"].Value.ToString();
            cmbStatus.SelectedItem = row.Cells["Status"].Value.ToString();
            lblCurrentOccupancy.Text = row.Cells["CurrentOccupancy"].Value.ToString();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Rooms (RoomNumber, RoomType, Capacity, RentAmount, Status) 
                                     VALUES (@RoomNumber, @RoomType, @Capacity, @RentAmount, @Status)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SetParameters(cmd);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Room added successfully!");
                        LoadRooms();
                        ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding room: " + ex.Message);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedRoomId == 0) { MessageBox.Show("Select a room to edit."); return; }
            if (!ValidateForm()) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Rooms SET RoomNumber=@RoomNumber, RoomType=@RoomType, Capacity=@Capacity, 
                                     RentAmount=@RentAmount, Status=@Status WHERE RoomID=@RoomID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SetParameters(cmd);
                        cmd.Parameters.AddWithValue("@RoomID", selectedRoomId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Room updated successfully!");
                        LoadRooms();
                        ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating room: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedRoomId == 0) { MessageBox.Show("Select a room to delete."); return; }
            if (MessageBox.Show("Are you sure you want to delete this room?", "Confirm Delete", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Rooms WHERE RoomID=@RoomID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RoomID", selectedRoomId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Room deleted successfully!");
                        LoadRooms();
                        ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting room: " + ex.Message);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtRoomNumber.Clear();
            cmbRoomType.SelectedIndex = 0;
            txtCapacity.Clear();
            txtRentAmount.Clear();
            cmbStatus.SelectedIndex = 0;
            lblCurrentOccupancy.Text = "0";
            selectedRoomId = 0;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text)) { MessageBox.Show("Enter Room Number"); txtRoomNumber.Focus(); return false; }
            if (cmbRoomType.SelectedIndex == -1) { MessageBox.Show("Select Room Type"); cmbRoomType.Focus(); return false; }
            if (!int.TryParse(txtCapacity.Text, out int cap) || cap <= 0) { MessageBox.Show("Invalid Capacity"); txtCapacity.Focus(); return false; }
            if (!decimal.TryParse(txtRentAmount.Text, out decimal rent) || rent <= 0) { MessageBox.Show("Invalid Rent"); txtRentAmount.Focus(); return false; }
            if (cmbStatus.SelectedIndex == -1) { MessageBox.Show("Select Status"); cmbStatus.Focus(); return false; }
            return true;
        }

        private void SetParameters(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text.Trim());
            cmd.Parameters.AddWithValue("@RoomType", cmbRoomType.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@Capacity", Convert.ToInt32(txtCapacity.Text));
            cmd.Parameters.AddWithValue("@RentAmount", Convert.ToDecimal(txtRentAmount.Text));
            cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());
        }
    }
}
