using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Hostel_Management_System
{
    public partial class StudentsForm : Form
    {
        private int selectedStudentId = 0;
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C# Files\Hostel Management System\HostelDB.mdf"";Integrated Security=True";

        public StudentsForm()
        {
            InitializeComponent();

            // Wire button events
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;
            dataGridViewStudents.CellClick += DataGridViewStudents_CellClick;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            this.Load += StudentsForm_Load;
        }

        private void StudentsForm_Load(object sender, EventArgs e)
        {
            if (cmbGender.Items.Count > 0)
                cmbGender.SelectedIndex = 0;

            LoadStudents();
            ClearFields();
        }

        #region CRUD Operations

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Students 
                                (FirstName, LastName, Email, Phone, Address, DateOfBirth, Gender, GuardianName, GuardianContact, DateOfAdmission)
                                VALUES
                                (@FirstName, @LastName, @Email, @Phone, @Address, @DOB, @Gender, @GuardianName, @GuardianContact, @DateOfAdmission)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SetParameters(cmd);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadStudents();
            ClearFields();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == 0)
            {
                MessageBox.Show("Please select a student to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateForm()) return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Students SET 
                                FirstName=@FirstName, LastName=@LastName, Email=@Email, Phone=@Phone, Address=@Address,
                                DateOfBirth=@DOB, Gender=@Gender, GuardianName=@GuardianName, GuardianContact=@GuardianContact,
                                DateOfAdmission=@DateOfAdmission
                                WHERE StudentID=@StudentID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SetParameters(cmd);
                    cmd.Parameters.AddWithValue("@StudentID", selectedStudentId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Student updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadStudents();
            ClearFields();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == 0)
            {
                MessageBox.Show("Please select a student to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Students WHERE StudentID=@StudentID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@StudentID", selectedStudentId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Student deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadStudents();
            ClearFields();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        #endregion

        #region Helper Methods

        private void LoadStudents(string searchTerm = "")
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT StudentID, FirstName, LastName, Email, Phone, Address, Gender, DateOfBirth, 
                                    GuardianName, GuardianContact, DateOfAdmission
                                     FROM Students
                                     WHERE (@Search='' OR FirstName LIKE '%' + @Search + '%' 
                                         OR LastName LIKE '%' + @Search + '%' 
                                         OR Email LIKE '%' + @Search + '%' 
                                         OR Phone LIKE '%' + @Search + '%')
                                     ORDER BY FirstName, LastName";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Search", searchTerm);
                        DataTable dt = new DataTable();
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dt);
                        dataGridViewStudents.DataSource = dt;

                        if (dataGridViewStudents.Columns.Contains("StudentID"))
                            dataGridViewStudents.Columns["StudentID"].Visible = true; // You can hide if you want

                        dataGridViewStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridViewStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridViewStudents.Rows[e.RowIndex];
            selectedStudentId = Convert.ToInt32(row.Cells["StudentID"].Value);

            txtFirstName.Text = row.Cells["FirstName"].Value?.ToString();
            txtLastName.Text = row.Cells["LastName"].Value?.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
            txtPhone.Text = row.Cells["Phone"].Value?.ToString();
            txtAddress.Text = row.Cells["Address"].Value?.ToString();
            txtGuardianName.Text = row.Cells["GuardianName"].Value?.ToString();
            txtGuardianContact.Text = row.Cells["GuardianContact"].Value?.ToString();
            cmbGender.SelectedItem = row.Cells["Gender"].Value?.ToString() ?? "Male";
            dtpDateOfBirth.Value = row.Cells["DateOfBirth"].Value != DBNull.Value
                ? Convert.ToDateTime(row.Cells["DateOfBirth"].Value)
                : DateTime.Today.AddYears(-18);
            dtpDateOfAdmission.Value = row.Cells["DateOfAdmission"].Value != DBNull.Value
                ? Convert.ToDateTime(row.Cells["DateOfAdmission"].Value)
                : DateTime.Today;
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadStudents(txtSearch.Text.Trim());
        }

        private void ClearFields()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            txtGuardianName.Clear();
            txtGuardianContact.Clear();
            if (cmbGender.Items.Count > 0) cmbGender.SelectedIndex = 0;
            dtpDateOfBirth.Value = DateTime.Today.AddYears(-18);
            dtpDateOfAdmission.Value = DateTime.Today;
            selectedStudentId = 0;
        }

        private void SetParameters(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
            cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
            cmd.Parameters.AddWithValue("@DOB", dtpDateOfBirth.Value.Date);
            cmd.Parameters.AddWithValue("@Gender", cmbGender.SelectedItem?.ToString() ?? "Male");
            cmd.Parameters.AddWithValue("@GuardianName", string.IsNullOrWhiteSpace(txtGuardianName.Text) ? (object)DBNull.Value : txtGuardianName.Text.Trim());
            cmd.Parameters.AddWithValue("@GuardianContact", string.IsNullOrWhiteSpace(txtGuardianContact.Text) ? (object)DBNull.Value : txtGuardianContact.Text.Trim());
            cmd.Parameters.AddWithValue("@DateOfAdmission", dtpDateOfAdmission.Value.Date);
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("First name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Last name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return false;
            }

            return true;
        }

        #endregion
    }
}
