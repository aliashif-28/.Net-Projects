using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hostel_Management_System
{
    public partial class AttendanceForm : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C# Files\Hostel Management System\HostelDB.mdf"";Integrated Security=True";
        private DateTime currentDate;

        public AttendanceForm()
        {
            InitializeComponent();
            currentDate = DateTime.Today;
        }

        private void AttendanceForm_Load(object sender, EventArgs e)
        {
            dtpDate.Value = currentDate;
            LoadAttendanceData(currentDate);
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            currentDate = dtpDate.Value;
            LoadAttendanceData(currentDate);
        }

        private void LoadAttendanceData(DateTime date)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT 
                    s.StudentID,
                    s.FirstName + ' ' + s.LastName AS FullName,
                    r.RoomNumber,
                    ISNULL(a.Status, 'Present') AS Status
                FROM Students s
                INNER JOIN Allocations al ON s.StudentID = al.StudentID 
                INNER JOIN Rooms r ON al.RoomID = r.RoomID
                LEFT JOIN Attendance a ON s.StudentID = a.StudentID AND a.Date = @Date
                WHERE al.DateDeallocated IS NULL
                ORDER BY r.RoomNumber, s.FirstName, s.LastName";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    adapter.SelectCommand.Parameters.AddWithValue("@Date", date);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;

                    // Hide StudentID column
                    if (dataGridView1.Columns.Contains("StudentID"))
                        dataGridView1.Columns["StudentID"].Visible = false;

                    // Set friendly headers
                    if (dataGridView1.Columns.Contains("FullName"))
                        dataGridView1.Columns["FullName"].HeaderText = "Student Name";

                    if (dataGridView1.Columns.Contains("RoomNumber"))
                        dataGridView1.Columns["RoomNumber"].HeaderText = "Room Number";

                    if (dataGridView1.Columns.Contains("Status"))
                        dataGridView1.Columns["Status"].HeaderText = "Attendance";

                    // Optional: Fill columns width
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading attendance data: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No students found to mark attendance.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;

                        int studentId = Convert.ToInt32(row.Cells["StudentID"].Value);
                        string status = row.Cells["Status"].Value?.ToString() ?? "Present";

                        // Check if attendance already exists for this date
                        string checkQuery = @"
                            SELECT COUNT(*) FROM Attendance 
                            WHERE StudentID = @StudentID AND Date = @Date";

                        using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                        {
                            checkCommand.Parameters.AddWithValue("@StudentID", studentId);
                            checkCommand.Parameters.AddWithValue("@Date", currentDate);

                            int exists = (int)checkCommand.ExecuteScalar();

                            if (exists > 0)
                            {
                                // Update existing record
                                string updateQuery = @"
                                    UPDATE Attendance SET Status = @Status 
                                    WHERE StudentID = @StudentID AND Date = @Date";

                                using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
                                {
                                    updateCommand.Parameters.AddWithValue("@Status", status);
                                    updateCommand.Parameters.AddWithValue("@StudentID", studentId);
                                    updateCommand.Parameters.AddWithValue("@Date", currentDate);
                                    updateCommand.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                // Insert new record
                                string insertQuery = @"
                                    INSERT INTO Attendance (StudentID, Date, Status) 
                                    VALUES (@StudentID, @Date, @Status)";

                                using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                                {
                                    insertCommand.Parameters.AddWithValue("@StudentID", studentId);
                                    insertCommand.Parameters.AddWithValue("@Date", currentDate);
                                    insertCommand.Parameters.AddWithValue("@Status", status);
                                    insertCommand.ExecuteNonQuery();
                                }
                            }
                        }
                    }

                    MessageBox.Show("Attendance saved successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving attendance: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMarkAllPresent_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    row.Cells["Status"].Value = "Present";
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear attendance for selected date
            if (MessageBox.Show("Are you sure you want to clear all attendance for " +
                currentDate.ToString("dd/MM/yyyy") + "?", "Confirm Clear",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "DELETE FROM Attendance WHERE Date = @Date";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Date", currentDate);
                            int rowsAffected = command.ExecuteNonQuery();

                            MessageBox.Show($"Cleared {rowsAffected} attendance records.", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadAttendanceData(currentDate);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error clearing attendance: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Helper method to get attendance summary
        public (int Present, int Absent) GetAttendanceSummary(DateTime date)
        {
            int present = 0;
            int absent = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT Status, COUNT(*) as Count 
                        FROM Attendance 
                        WHERE Date = @Date 
                        GROUP BY Status";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Date", date);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string status = reader["Status"].ToString();
                                int count = Convert.ToInt32(reader["Count"]);

                                if (status == "Present")
                                    present = count;
                                else if (status == "Absent")
                                    absent = count;
                            }
                        }
                    }
                }
            }
            catch
            {
                // Ignore errors for summary
            }

            return (present, absent);
        }

        // Keyboard shortcuts
        private void AttendanceForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                switch (e.KeyCode)
                {
                    case Keys.S:
                        btnSave.PerformClick();
                        e.Handled = true;
                        break;
                    case Keys.P:
                        btnMarkAllPresent.PerformClick();
                        e.Handled = true;
                        break;
                    case Keys.Delete:
                        btnClear.PerformClick();
                        e.Handled = true;
                        break;
                }
            }
        }

        // Double-click to toggle attendance status
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dataGridView1.Columns["Status"].Index)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                string currentStatus = row.Cells["Status"].Value?.ToString() ?? "Present";
                row.Cells["Status"].Value = currentStatus == "Present" ? "Absent" : "Present";
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}