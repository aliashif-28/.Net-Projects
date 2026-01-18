using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Hostel_Management_System
{
    public partial class FeesForm : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C# Files\Hostel Management System\HostelDB.mdf"";Integrated Security=True";
        private int selectedFeeId = 0;
        private int selectedStudentId = 0;
        private decimal roomRentAmount = 0;

        public FeesForm()
        {
            InitializeComponent();

            // Correct event wiring
            btnGenerate.Click += btnGenerate_Click;
            btnMarkPaid.Click += btnMarkPaid_Click;
            btnClear.Click += btnClear_Click;
            btnGenerate.Click += btnGenerateForAll_Click;

            dataGridView1.CellClick += dataGridView1_CellClick;
            cmbStudents.SelectedIndexChanged += cmbStudents_SelectedIndexChanged;
            txtSearch.TextChanged += txtSearch_TextChanged;

            LoadFees();
            LoadStudents();
            ClearForm();
            SetupComboBoxes();
            UpdateOverdueFees();
        }

        private void SetupComboBoxes()
        {
            if (cmbMonth.Items.Count == 0)
            {
                string[] months = {
                    "January","February","March","April","May","June",
                    "July","August","September","October","November","December"
                };
                cmbMonth.Items.AddRange(months);
            }

            cmbMonth.SelectedIndex = DateTime.Now.Month - 1;
            numericYear.Value = DateTime.Now.Year;
            numericYear.Minimum = 2020;
            numericYear.Maximum = 2030;
        }

        private void LoadFees()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT f.FeeID, s.StudentID, s.FirstName + ' ' + s.LastName as StudentName, 
                                    f.Amount, f.Month, f.Year, f.PaidDate, f.Status,
                                    r.RoomNumber, r.RoomType
                                    FROM Fees f
                                    INNER JOIN Students s ON f.StudentID = s.StudentID
                                    LEFT JOIN Allocations a ON s.StudentID = a.StudentID AND a.DateDeallocated IS NULL
                                    LEFT JOIN Rooms r ON a.RoomID = r.RoomID
                                    ORDER BY f.Year DESC, f.Month DESC, s.FirstName, s.LastName";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                    dataGridView1.Columns["FeeID"].Visible = false;
                    dataGridView1.Columns["StudentID"].Visible = false;

                    // Format columns
                    if (dataGridView1.Columns["Amount"] != null)
                    {
                        dataGridView1.Columns["Amount"].DefaultCellStyle.Format = "C2";
                        dataGridView1.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    if (dataGridView1.Columns["PaidDate"] != null)
                        dataGridView1.Columns["PaidDate"].DefaultCellStyle.Format = "dd/MM/yyyy";

                    // Color coding
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells["Status"].Value != null)
                        {
                            string status = row.Cells["Status"].Value.ToString();
                            if (status == "Paid")
                                row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                            else if (status == "Overdue")
                                row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                            else if (status == "Pending")
                                row.DefaultCellStyle.BackColor = System.Drawing.Color.LightYellow;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading fees: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStudents()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT s.StudentID, s.FirstName + ' ' + s.LastName as FullName 
                                    FROM Students s
                                    INNER JOIN Allocations a ON s.StudentID = a.StudentID 
                                    WHERE a.DateDeallocated IS NULL
                                    ORDER BY s.FirstName, s.LastName";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbStudents.DataSource = dt;
                    cmbStudents.DisplayMember = "FullName";
                    cmbStudents.ValueMember = "StudentID";
                    cmbStudents.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading students: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                if (FeeExists(selectedStudentId, cmbMonth.SelectedIndex + 1, (int)numericYear.Value))
                {
                    MessageBox.Show("Fee already generated for this student for the selected period.", "Fee Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Fees (StudentID, Amount, Month, Year, Status)
                                    VALUES (@StudentID, @Amount, @Month, @Year, 'Pending')";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", selectedStudentId);
                        cmd.Parameters.AddWithValue("@Amount", Convert.ToDecimal(txtAmount.Text));
                        cmd.Parameters.AddWithValue("@Month", cmbMonth.SelectedIndex + 1);
                        cmd.Parameters.AddWithValue("@Year", (int)numericYear.Value);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Fee generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadFees();
                        ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating fee: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMarkPaid_Click(object sender, EventArgs e)
        {
            if (selectedFeeId == 0)
            {
                MessageBox.Show("Please select a fee to mark as paid.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to mark this fee as paid?", "Confirm Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = @"UPDATE Fees SET PaidDate = GETDATE(), Status = 'Paid' WHERE FeeID = @FeeID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@FeeID", selectedFeeId);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Fee marked as paid successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadFees();
                            ClearForm();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error marking fee as paid: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnGenerateForAll_Click(object sender, EventArgs e)
        {
            if (cmbMonth.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a month.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Generate fees for all allocated students for {cmbMonth.Text} {numericYear.Value}?", "Confirm Bulk Generation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = @"INSERT INTO Fees (StudentID, Amount, Month, Year, Status)
                                        SELECT a.StudentID, r.RentAmount, @Month, @Year, 'Pending'
                                        FROM Allocations a
                                        INNER JOIN Rooms r ON a.RoomID = r.RoomID
                                        WHERE a.DateDeallocated IS NULL
                                        AND NOT EXISTS (
                                            SELECT 1 FROM Fees f 
                                            WHERE f.StudentID = a.StudentID 
                                            AND f.Month = @Month AND f.Year = @Year
                                        )";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Month", cmbMonth.SelectedIndex + 1);
                            cmd.Parameters.AddWithValue("@Year", (int)numericYear.Value);
                            int count = cmd.ExecuteNonQuery();
                            MessageBox.Show($"Generated fees for {count} students!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadFees();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error generating bulk fees: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ------------------ Implementations for missing methods ------------------

        private void ClearForm()
        {
            cmbStudents.SelectedIndex = -1;
            cmbMonth.SelectedIndex = DateTime.Now.Month - 1;
            numericYear.Value = DateTime.Now.Year;
            txtAmount.Clear();
            lblStudentInfo.Text = "Select a student...";
            selectedFeeId = 0;
            selectedStudentId = 0;
            roomRentAmount = 0;
            btnMarkPaid.Enabled = false;
        }

        private bool FeeExists(int studentId, int month, int year)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT COUNT(*) FROM Fees WHERE StudentID=@StudentID AND Month=@Month AND Year=@Year";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", studentId);
                        cmd.Parameters.AddWithValue("@Month", month);
                        cmd.Parameters.AddWithValue("@Year", year);
                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
            catch { return false; }
        }

        private bool ValidateForm()
        {
            if (cmbStudents.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a student.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStudents.Focus();
                return false;
            }
            if (cmbMonth.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a month.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMonth.Focus();
                return false;
            }
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid fee amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
                return false;
            }
            return true;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                selectedFeeId = Convert.ToInt32(row.Cells["FeeID"].Value);
                selectedStudentId = Convert.ToInt32(row.Cells["StudentID"].Value);
                btnMarkPaid.Enabled = row.Cells["Status"].Value.ToString() != "Paid";
            }
        }

        private void cmbStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStudents.SelectedValue != null && int.TryParse(cmbStudents.SelectedValue.ToString(), out int id))
            {
                selectedStudentId = id;
                CalculateFeeAmount();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT f.FeeID, s.StudentID, s.FirstName + ' ' + s.LastName as StudentName, 
                                    f.Amount, f.Month, f.Year, f.PaidDate, f.Status,
                                    r.RoomNumber, r.RoomType
                                    FROM Fees f
                                    INNER JOIN Students s ON f.StudentID = s.StudentID
                                    LEFT JOIN Allocations a ON s.StudentID = a.StudentID AND a.DateDeallocated IS NULL
                                    LEFT JOIN Rooms r ON a.RoomID = r.RoomID
                                    WHERE s.FirstName LIKE @Search OR s.LastName LIKE @Search OR r.RoomNumber LIKE @Search
                                    OR f.Status LIKE @Search OR CAST(f.Month AS VARCHAR) LIKE @Search OR CAST(f.Year AS VARCHAR) LIKE @Search
                                    ORDER BY f.Year DESC, f.Month DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@Search", $"%{txtSearch.Text}%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching fees: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateOverdueFees()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Fees SET Status='Overdue' 
                                     WHERE Status='Pending' AND (Year<YEAR(GETDATE()) OR (Year=YEAR(GETDATE()) AND Month<MONTH(GETDATE())))";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        private void CalculateFeeAmount()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT r.RentAmount FROM Allocations a
                                    INNER JOIN Rooms r ON a.RoomID = r.RoomID
                                    WHERE a.StudentID=@StudentID AND a.DateDeallocated IS NULL";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", selectedStudentId);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            roomRentAmount = Convert.ToDecimal(result);
                            txtAmount.Text = roomRentAmount.ToString("F2");
                        }
                        else
                        {
                            roomRentAmount = 0;
                            txtAmount.Text = "0.00";
                        }
                    }
                }
            }
            catch { }
        }
    }
}
