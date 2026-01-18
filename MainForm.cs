using Hostel_Management_System;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HostelManagementSystem
{
    public partial class MainForm : Form
    {
        private string userType;
        private string fullName;

        // Database connection string
        private string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C# Files\Hostel Management System\HostelDB.mdf"";Integrated Security=True";

        public MainForm(string userType, string fullName)
        {
            InitializeComponent();
            this.userType = userType;
            this.fullName = fullName;
        }

        public MainForm()
        {
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = "User: " + fullName;
            toolStripStatusLabel2.Text = "Role: " + userType;

            // Show Users menu only for Admin
            usersToolStripMenuItem.Visible = (userType == "Admin");

            // Load Dashboard Data
            LoadDashboardData();
        }

        // 🔹 Function to fetch dashboard data from DB
        private void LoadDashboardData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Total Students
                    string queryStudents = "SELECT COUNT(*) FROM Students";
                    SqlCommand cmdStudents = new SqlCommand(queryStudents, conn);
                    int totalStudents = (int)cmdStudents.ExecuteScalar();
                    labelTotalStudents.Text = "👨‍🎓 Total Students: " + totalStudents;

                    // Total Fees Collected
                    string queryAmount = "SELECT ISNULL(SUM(Amount),0) FROM Fees WHERE Status='Paid'";
                    SqlCommand cmdAmount = new SqlCommand(queryAmount, conn);
                    decimal totalAmount = Convert.ToDecimal(cmdAmount.ExecuteScalar());
                    labelTotalAmount.Text = "💰 Fees Collected: ₹" + totalAmount;

                    // Available Rooms
                    string queryRooms = "SELECT COUNT(*) FROM Rooms WHERE Status='Available'";
                    SqlCommand cmdRooms = new SqlCommand(queryRooms, conn);
                    int availableRooms = (int)cmdRooms.ExecuteScalar();
                    labelAvailableRooms.Text = "🏠 Available Rooms: " + availableRooms;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard data: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔹 Menu Item Events
        private void studentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StudentsForm studentsForm = new StudentsForm();
            studentsForm.ShowDialog();
        }

        private void roomsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RoomsForm roomsForm = new RoomsForm();
            roomsForm.ShowDialog();
        }

        private void allocationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllocationsForm allocationsForm = new AllocationsForm();
            allocationsForm.ShowDialog();
        }

        private void feesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FeesForm feesForm = new FeesForm();
            feesForm.ShowDialog();
        }

        private void attendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AttendanceForm attendanceForm = new AttendanceForm();
            attendanceForm.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UsersForm usersForm = new UsersForm();
            usersForm.ShowDialog();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }
    }
}
