using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Hostel_Management_System
{
    public partial class UsersForm : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C# Files\Hostel Management System\HostelDB.mdf"";Integrated Security=True";
        private int currentUserId = 0;

        public UsersForm()
        {
            InitializeComponent();

            // Event wiring
            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            cmbUserType.Items.Clear();
            cmbUserType.Items.AddRange(new string[] { "Admin", "Student" });

            LoadUsers();
            ClearFields();
        }

        #region Button Events
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Users (Username, Password, FullName, UserType)
                                     VALUES (@Username, @Password, @FullName, @UserType)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim()); // plain text
                        cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@UserType", cmbUserType.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsers();
                        ClearFields();
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("Username already exists. Choose a different one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsername.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (currentUserId == 0)
            {
                MessageBox.Show("Select a user to edit.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput(true)) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query;
                    SqlCommand cmd;

                    if (!string.IsNullOrEmpty(txtPassword.Text))
                    {
                        query = @"UPDATE Users SET Username=@Username, Password=@Password, FullName=@FullName, UserType=@UserType
                                  WHERE UserID=@UserID";
                        cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim()); // plain text
                    }
                    else
                    {
                        query = @"UPDATE Users SET Username=@Username, FullName=@FullName, UserType=@UserType
                                  WHERE UserID=@UserID";
                        cmd = new SqlCommand(query, conn);
                    }

                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@UserType", cmbUserType.Text);
                    cmd.Parameters.AddWithValue("@UserID", currentUserId);

                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsers();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("No changes made.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("Username already exists. Choose a different one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsername.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentUserId == 0)
            {
                MessageBox.Show("Select a user to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (IsLastAdmin() && cmbUserType.Text == "Admin")
            {
                MessageBox.Show("Cannot delete the last administrator.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM Users WHERE UserID=@UserID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@UserID", currentUserId);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadUsers();
                            ClearFields();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        #endregion

        #region Helper Methods
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            currentUserId = Convert.ToInt32(row.Cells["UserID"].Value);
            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            cmbUserType.Text = row.Cells["UserType"].Value.ToString();
            txtPassword.Clear();
            txtConfirmPassword.Clear();

            UpdateButtonStates();
        }

        private void LoadUsers(string searchTerm = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT UserID, Username, FullName, UserType, Password as PasswordDisplay
                                     FROM Users
                                     WHERE (UserType IN ('Admin','Student'))
                                     AND (@SearchTerm='' OR Username LIKE '%' + @SearchTerm + '%' 
                                         OR FullName LIKE '%' + @SearchTerm + '%')
                                     ORDER BY FullName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SearchTerm", searchTerm);
                        DataTable dt = new DataTable();
                        new SqlDataAdapter(cmd).Fill(dt);
                        dataGridView1.DataSource = dt;

                        dataGridView1.Columns["UserID"].Visible = false;
                        dataGridView1.Columns["PasswordDisplay"].HeaderText = "Password";
                        dataGridView1.Columns["PasswordDisplay"].Width = 120;
                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            currentUserId = 0;
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            cmbUserType.SelectedIndex = -1;
            UpdateButtonStates();
        }

        private bool ValidateInput(bool isEditMode = false)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text)) { MessageBox.Show("Enter full name"); return false; }
            if (string.IsNullOrWhiteSpace(txtUsername.Text)) { MessageBox.Show("Enter username"); return false; }

            if (!isEditMode || !string.IsNullOrEmpty(txtPassword.Text))
            {
                if (string.IsNullOrEmpty(txtPassword.Text)) { MessageBox.Show("Enter password"); return false; }
                if (txtPassword.Text != txtConfirmPassword.Text) { MessageBox.Show("Passwords do not match"); return false; }
            }

            if (cmbUserType.SelectedIndex == -1) { MessageBox.Show("Select user type"); return false; }
            if (cmbUserType.Text != "Admin" && cmbUserType.Text != "Student") { MessageBox.Show("User type must be Admin or Student"); return false; }

            return true;
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = currentUserId > 0;
            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }

        private bool IsLastAdmin()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Users WHERE UserType='Admin'";
                    return (int)new SqlCommand(query, conn).ExecuteScalar() <= 1;
                }
            }
            catch
            {
                return false;
            }
        }
        #endregion

        private void btnAdd_Click_1(object sender, EventArgs e)
        {

        }
    }
}
