using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Hostel_Management_System
{
    public partial class StudentDashboardForm : Form
    {
        private readonly string username;

        // ✅ Direct database connection string
        private string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\C# Files\Hostel Management System\HostelDB.mdf;Integrated Security=True;";

        public StudentDashboardForm(string username)
        {
            this.username = username ?? "Student";
            InitializeComponent();

            // set welcome label text
            lblWelcome.Text = $"Welcome, {this.username}!";

            // wire up events
            btnViewRooms.Click += BtnViewRooms_Click;
            btnMyBookings.Click += BtnMyBookings_Click;
            btnPayments.Click += BtnPayments_Click;
            btnProfile.Click += BtnProfile_Click;
            btnLogout.Click += BtnLogout_Click;

            dgvRooms.CellDoubleClick += DgvRooms_CellDoubleClick;
        }

        private void StudentDashboardForm_Load(object sender, EventArgs e)
        {
            LoadAvailableRooms();
        }

        #region Helper Methods

        /// <summary>
        /// Logged in student ka ID nikalne ke liye helper method
        /// </summary>
        private int GetLoggedInStudentId(SqlConnection conn)
        {
            string studentIdQuery = @"
                SELECT s.StudentID
                FROM Students s
                INNER JOIN Users u ON u.Username = @username
                WHERE u.Username = @username";

            using (SqlCommand cmd = new SqlCommand(studentIdQuery, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : -1;
            }
        }

        private DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
        }

        #endregion

        #region Actions

        private void BtnViewRooms_Click(object sender, EventArgs e)
        {
            LoadAvailableRooms();
        }

        private void BtnMyBookings_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            DataGridView dgvBookings = CreateGrid();
            panelMain.Controls.Add(dgvBookings);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    int studentId = GetLoggedInStudentId(conn);

                    if (studentId == -1)
                    {
                        MessageBox.Show("No student profile found for this user.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    string sql = @"
                        SELECT a.AllocationID, r.RoomNumber, r.RoomType, r.RentAmount,
                               a.DateAllocated, a.DateDeallocated
                        FROM Allocations a
                        INNER JOIN Rooms r ON a.RoomID = r.RoomID
                        WHERE a.StudentID = @studentId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvBookings.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load bookings: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPayments_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            DataGridView dgvPayments = CreateGrid();
            panelMain.Controls.Add(dgvPayments);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    int studentId = GetLoggedInStudentId(conn);

                    if (studentId == -1)
                    {
                        MessageBox.Show("No student profile found for this user.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    string sql = @"
                        SELECT FeeID, Amount, Month, Year, PaidDate, Status
                        FROM Fees
                        WHERE StudentID = @studentId
                        ORDER BY Year DESC, Month DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvPayments.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load payments: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnProfile_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string studentQuery = @"
                        SELECT s.StudentID, s.FirstName, s.LastName, s.Email, s.Phone, 
                               s.Address, s.DateOfBirth, s.Gender, 
                               s.GuardianName, s.GuardianContact
                        FROM Students s
                        INNER JOIN Users u ON u.Username = @username
                        WHERE u.Username = @username";

                    using (SqlCommand cmd = new SqlCommand(studentQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            int studentID = Convert.ToInt32(reader["StudentID"]);

                            Panel cardPanel = new Panel
                            {
                                Size = new Size(500, 450),
                                Location = new Point((panelMain.Width - 500) / 2, 20),
                                BorderStyle = BorderStyle.FixedSingle,
                                BackColor = Color.White,
                                AutoScroll = true
                            };
                            panelMain.Controls.Add(cardPanel);

                            int y = 20;

                            void AddLabelTextBox(string labelText, string value, out TextBox textBox)
                            {
                                Label lbl = new Label
                                {
                                    Text = labelText,
                                    Location = new Point(20, y),
                                    AutoSize = true,
                                    Font = new Font("Segoe UI", 10, FontStyle.Bold)
                                };
                                cardPanel.Controls.Add(lbl);

                                textBox = new TextBox
                                {
                                    Text = value,
                                    Location = new Point(180, y - 3),
                                    Width = 280,
                                    Font = new Font("Segoe UI", 10)
                                };
                                cardPanel.Controls.Add(textBox);
                                y += 35;
                            }

                            AddLabelTextBox("First Name:", reader["FirstName"].ToString(), out TextBox txtFirstName);
                            AddLabelTextBox("Last Name:", reader["LastName"].ToString(), out TextBox txtLastName);
                            AddLabelTextBox("Email:", reader["Email"].ToString(), out TextBox txtEmail);
                            AddLabelTextBox("Phone:", reader["Phone"].ToString(), out TextBox txtPhone);
                            AddLabelTextBox("Address:", reader["Address"].ToString(), out TextBox txtAddress);

                            Label lblDOB = new Label
                            {
                                Text = "Date of Birth:",
                                Location = new Point(20, y),
                                AutoSize = true,
                                Font = new Font("Segoe UI", 10, FontStyle.Bold)
                            };
                            cardPanel.Controls.Add(lblDOB);

                            DateTimePicker dtpDOB = new DateTimePicker
                            {
                                Value = reader["DateOfBirth"] != DBNull.Value ? Convert.ToDateTime(reader["DateOfBirth"]) : DateTime.Now,
                                Location = new Point(180, y - 3),
                                Width = 280,
                                Font = new Font("Segoe UI", 10)
                            };
                            cardPanel.Controls.Add(dtpDOB);
                            y += 35;

                            Label lblGender = new Label
                            {
                                Text = "Gender:",
                                Location = new Point(20, y),
                                AutoSize = true,
                                Font = new Font("Segoe UI", 10, FontStyle.Bold)
                            };
                            cardPanel.Controls.Add(lblGender);

                            ComboBox cmbGender = new ComboBox
                            {
                                Location = new Point(180, y - 3),
                                Width = 280,
                                Font = new Font("Segoe UI", 10),
                                DropDownStyle = ComboBoxStyle.DropDownList
                            };
                            cmbGender.Items.AddRange(new string[] { "Male", "Female", "Other" });
                            cmbGender.SelectedItem = reader["Gender"].ToString();
                            cardPanel.Controls.Add(cmbGender);
                            y += 35;

                            AddLabelTextBox("Guardian Name:", reader["GuardianName"].ToString(), out TextBox txtGuardian);
                            AddLabelTextBox("Guardian Contact:", reader["GuardianContact"].ToString(), out TextBox txtGuardianContact);
                            y += 10;

                            Button btnSave = new Button
                            {
                                Text = "Save Changes",
                                Location = new Point(180, y),
                                Width = 150,
                                Height = 35,
                                BackColor = Color.FromArgb(52, 152, 219),
                                ForeColor = Color.White,
                                FlatStyle = FlatStyle.Flat,
                                Font = new Font("Segoe UI", 10, FontStyle.Bold)
                            };
                            btnSave.FlatAppearance.BorderSize = 0;
                            cardPanel.Controls.Add(btnSave);

                            btnSave.Click += (s, ev) =>
                            {
                                try
                                {
                                    using (SqlConnection updateConn = new SqlConnection(connectionString))
                                    {
                                        updateConn.Open();
                                        string updateSql = @"
                                            UPDATE Students
                                            SET FirstName=@FirstName, LastName=@LastName, Email=@Email, Phone=@Phone,
                                                Address=@Address, DateOfBirth=@DOB, Gender=@Gender, GuardianName=@Guardian,
                                                GuardianContact=@GuardianContact
                                            WHERE StudentID=@StudentID";

                                        using (SqlCommand updateCmd = new SqlCommand(updateSql, updateConn))
                                        {
                                            updateCmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                                            updateCmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                                            updateCmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                                            updateCmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                                            updateCmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                                            updateCmd.Parameters.AddWithValue("@DOB", dtpDOB.Value.Date);
                                            updateCmd.Parameters.AddWithValue("@Gender", cmbGender.SelectedItem?.ToString() ?? "");
                                            updateCmd.Parameters.AddWithValue("@Guardian", txtGuardian.Text.Trim());
                                            updateCmd.Parameters.AddWithValue("@GuardianContact", txtGuardianContact.Text.Trim());
                                            updateCmd.Parameters.AddWithValue("@StudentID", studentID);

                                            updateCmd.ExecuteNonQuery();
                                            MessageBox.Show("Profile updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("Failed to update profile: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            };
                        }
                        else
                        {
                            Label lbl = new Label
                            {
                                Text = "Profile not found.",
                                AutoSize = true,
                                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                                Location = new Point(10, 10)
                            };
                            panelMain.Controls.Add(lbl);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load profile: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            var login = new HostelManagementSystem.LoginForm();
            login.Show();
            this.Close();
        }

        #endregion

        #region Data Loading

        private void LoadAvailableRooms()
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(dgvRooms);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"SELECT RoomID, RoomNumber, RoomType, Capacity, CurrentOccupancy, RentAmount, Status
                                   FROM Rooms
                                   WHERE Status = 'Available'
                                   ORDER BY RoomNumber";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRooms.DataSource = dt;
                }

                // Format columns
                if (dgvRooms.Columns.Contains("RoomID"))
                    dgvRooms.Columns["RoomID"].Visible = false;

                if (dgvRooms.Columns.Contains("RentAmount"))
                {
                    dgvRooms.Columns["RentAmount"].DefaultCellStyle.Format = "C2";
                    dgvRooms.Columns["RentAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load rooms: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Interactions

        private void DgvRooms_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvRooms.Rows[e.RowIndex];
            string roomNumber = row.Cells["RoomNumber"].Value?.ToString() ?? "";
            string roomType = row.Cells["RoomType"].Value?.ToString() ?? "";
            string rent = row.Cells["RentAmount"].Value?.ToString() ?? "";

            MessageBox.Show(
                $"Room: {roomNumber}\nType: {roomType}\nRent: {rent}\n\nTo book, use the Allocations page.",
                "Room Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion
    }
}
