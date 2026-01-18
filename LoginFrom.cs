using Hostel_Management_System;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HostelManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT UserType, FullName FROM Users WHERE Username = @Username AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string userType = reader["UserType"].ToString();
                                string fullName = reader["FullName"].ToString();

                                MessageBox.Show($"Welcome, {fullName}!", "Login Successful",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                                this.Hide();

                                // Open the dashboard based on user type
                                if (userType.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                                {
                                    MainForm adminForm = new MainForm(userType, fullName);
                                    adminForm.ShowDialog();
                                }
                                else if (userType.Equals("Student", StringComparison.OrdinalIgnoreCase))
                                {
                                    StudentDashboardForm studentForm = new StudentDashboardForm(username);
                                    studentForm.ShowDialog();
                                }

                                this.Show();
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password.", "Login Failed",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            if (!DatabaseHelper.TestConnection())
            {
                MessageBox.Show("Database connection failed. Please check your connection settings.",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }

            // Optional: Set default focus
            txtUsername.Focus();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
