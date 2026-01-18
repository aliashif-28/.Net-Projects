using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Hostel_Management_System
{
    public partial class AllocationsForm : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C# Files\Hostel Management System\HostelDB.mdf"";Integrated Security=True";

        public AllocationsForm()
        {
            InitializeComponent();

            cmbStudents.SelectedIndexChanged += cmbStudents_SelectedIndexChanged;
            cmbRooms.SelectedIndexChanged += cmbRooms_SelectedIndexChanged;
            txtSearch.TextChanged += txtSearch_TextChanged;
            btnAllocate.Click += btnAllocate_Click;
            btnDeallocate.Click += btnDeallocate_Click;
            btnClear.Click += btnClear_Click;
        }

        private void AllocationsForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
            LoadRooms();
            LoadAllocations();
        }

        private void LoadStudents()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT StudentID, FirstName + ' ' + LastName AS FullName FROM Students ORDER BY FirstName, LastName";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Temporarily disable the event handler to prevent errors during binding
                    cmbStudents.SelectedIndexChanged -= cmbStudents_SelectedIndexChanged;

                    cmbStudents.DataSource = dt;
                    cmbStudents.DisplayMember = "FullName";
                    cmbStudents.ValueMember = "StudentID";
                    cmbStudents.SelectedIndex = -1;

                    // Re-enable the event handler
                    cmbStudents.SelectedIndexChanged += cmbStudents_SelectedIndexChanged;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message);
            }
        }

        private void LoadRooms()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT RoomID, RoomNumber FROM Rooms ORDER BY RoomNumber";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Temporarily disable the event handler to prevent errors during binding
                    cmbRooms.SelectedIndexChanged -= cmbRooms_SelectedIndexChanged;

                    cmbRooms.DataSource = dt;
                    cmbRooms.DisplayMember = "RoomNumber";
                    cmbRooms.ValueMember = "RoomID";
                    cmbRooms.SelectedIndex = -1;

                    // Re-enable the event handler
                    cmbRooms.SelectedIndexChanged += cmbRooms_SelectedIndexChanged;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message);
            }
        }

        private void LoadAllocations()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT a.AllocationID, s.FirstName + ' ' + s.LastName AS StudentName,
                               r.RoomNumber, r.RoomType, r.Capacity, r.Status
                        FROM Allocations a
                        INNER JOIN Students s ON a.StudentID = s.StudentID
                        INNER JOIN Rooms r ON a.RoomID = r.RoomID
                        ORDER BY r.RoomNumber, s.FirstName, s.LastName";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;

                    // Hide AllocationID safely
                    if (dataGridView1.Columns.Contains("AllocationID"))
                        dataGridView1.Columns["AllocationID"].Visible = false;

                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridView1.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading allocations: " + ex.Message);
            }
        }

        private void cmbStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblStudentName.Text = cmbStudents.SelectedIndex != -1 ? cmbStudents.Text : "None";
        }

        private void cmbRooms_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRooms.SelectedIndex == -1)
            {
                lblRoomType.Text = "None";
                lblRoomCapacity.Text = "0";
                lblRoomStatus.Text = "None";
                return;
            }

            // Check if the ComboBox is still being populated
            if (cmbRooms.SelectedValue == null || cmbRooms.DataSource == null)
            {
                return; // Exit silently, don't show error during population
            }

            int selectedRoomId;
            if (!int.TryParse(cmbRooms.SelectedValue.ToString(), out selectedRoomId))
            {
                // Don't show error message during form initialization
                lblRoomType.Text = "None";
                lblRoomCapacity.Text = "0";
                lblRoomStatus.Text = "None";
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT RoomType, Capacity, Status FROM Rooms WHERE RoomID = @RoomID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@RoomID", SqlDbType.Int).Value = selectedRoomId;
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            lblRoomType.Text = reader["RoomType"].ToString();
                            lblRoomCapacity.Text = reader["Capacity"].ToString();
                            lblRoomStatus.Text = reader["Status"].ToString();
                        }
                        else
                        {
                            lblRoomType.Text = "None";
                            lblRoomCapacity.Text = "0";
                            lblRoomStatus.Text = "None";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading room details: " + ex.Message);
            }
        }

        private void btnAllocate_Click(object sender, EventArgs e)
        {
            if (cmbStudents.SelectedIndex == -1 || cmbRooms.SelectedIndex == -1)
            {
                MessageBox.Show("Select both student and room.");
                return;
            }

            int studentId = Convert.ToInt32(cmbStudents.SelectedValue);
            int roomId = Convert.ToInt32(cmbRooms.SelectedValue);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if student already allocated
                    string checkQuery = "SELECT COUNT(*) FROM Allocations WHERE StudentID=@StudentID";
                    using (SqlCommand cmdCheck = new SqlCommand(checkQuery, conn))
                    {
                        cmdCheck.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentId;
                        int count = (int)cmdCheck.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("Student is already allocated.");
                            return;
                        }
                    }

                    // Insert allocation
                    string insertQuery = "INSERT INTO Allocations (StudentID, RoomID, DateAllocated) VALUES (@StudentID, @RoomID, @DateAllocated)";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentId;
                        cmd.Parameters.Add("@RoomID", SqlDbType.Int).Value = roomId;
                        cmd.Parameters.Add("@DateAllocated", SqlDbType.Date).Value = DateTime.Today;
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Student allocated successfully!");
                LoadAllocations();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error allocating student: " + ex.Message);
            }
        }

        private void btnDeallocate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an allocation to deallocate.");
                return;
            }

            // Ensure column exists
            if (!dataGridView1.Columns.Contains("AllocationID"))
            {
                MessageBox.Show("AllocationID column not found.");
                return;
            }

            int allocationId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["AllocationID"].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Allocations WHERE AllocationID = @AllocationID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@AllocationID", SqlDbType.Int).Value = allocationId;
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Student deallocated successfully!");
                LoadAllocations();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deallocating student: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbStudents.SelectedIndex = -1;
            cmbRooms.SelectedIndex = -1;
            lblStudentName.Text = "None";
            lblRoomType.Text = "None";
            lblRoomCapacity.Text = "0";
            lblRoomStatus.Text = "None";
            dataGridView1.ClearSelection();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dataGridView1.DataSource != null)
            {
                DataTable dt = dataGridView1.DataSource as DataTable;
                dt.DefaultView.RowFilter = $"StudentName LIKE '%{txtSearch.Text}%' OR RoomNumber LIKE '%{txtSearch.Text}%'";
            }
        }
    }
}