using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class AdminDashboardForm : Form
    {
        private readonly RoomController _roomController;
        private readonly UserController _userController;

        private Control? _dashboardMainContent;
        private Panel? _hostPanel;

        public AdminDashboardForm()
        {
            InitializeComponent();
            _roomController = new RoomController();
            _userController = new UserController();
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            _hostPanel = pnlContentHost
                      ?? this.Controls.Find("pnlContentHost", true).FirstOrDefault() as Panel
                      ?? this.Controls.OfType<Panel>().FirstOrDefault(p => p.Dock == DockStyle.Fill);

            _dashboardMainContent = pnlMainDashboard
                                 ?? (_hostPanel != null && _hostPanel.Controls.Count > 0 ? _hostPanel.Controls[0] : null);

            ShowDashboardView();
        }

        public void ShowDashboardView()
        {
            if (_hostPanel != null && _dashboardMainContent != null && !_hostPanel.Controls.Contains(_dashboardMainContent))
            {
                _hostPanel.Controls.Clear();
                _hostPanel.Controls.Add(_dashboardMainContent);
                _dashboardMainContent.BringToFront();
            }

            LoadDashboardMetrics();
        }

        private void LoadDashboardMetrics()
        {
            try
            {
                var rooms = _roomController.GetAllRooms() ?? new List<RoomModel>();

                int totalRooms = rooms.Count;
                int availableRooms = rooms.Count(r => string.Equals(r.Status, "Available", StringComparison.OrdinalIgnoreCase));

                int singleCount = rooms.Count(r => r.RoomType != null && r.RoomType.IndexOf("Single", StringComparison.OrdinalIgnoreCase) >= 0);
                int deluxeCount = rooms.Count(r => r.RoomType != null && r.RoomType.IndexOf("Deluxe", StringComparison.OrdinalIgnoreCase) >= 0);
                int suiteCount = rooms.Count(r => r.RoomType != null && r.RoomType.IndexOf("Suite", StringComparison.OrdinalIgnoreCase) >= 0);

                var users = _userController.GetAllUsers() ?? new List<UserModel>();
                int totalUsers = users.Count;
                int activeUsers = users.Count(u => !u.IsLocked);

                lblCardRoomsVal.Text = $"{totalRooms} Rooms";
                lblCardRoomsSub.Text = $"{availableRooms} Available";

                lblCardUsersVal.Text = $"{totalUsers} Registered";
                lblCardUsersSub.Text = $"{activeUsers} Active Accounts";

                lblSingleName.Text = "Single Rooms";
                lblSingleCount.Text = $"{singleCount} rooms";

                lblDoubleName.Text = "Deluxe Rooms";
                lblDoubleCount.Text = $"{deluxeCount} rooms";

                lblSuiteName.Text = "Suites";
                lblSuiteCount.Text = $"{suiteCount} rooms";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AdminDashboardForm] Error: {ex.Message}");
            }
        }

        private void LoadEmbeddedForm(Form form)
        {
            if (_hostPanel == null)
            {
                form.Show();
                return;
            }

            _hostPanel.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            _hostPanel.Controls.Add(form);
            form.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowDashboardView();
        }

        private void btnRoomMaintenance_Click(object sender, EventArgs e)
        {
            LoadEmbeddedForm(new RoomMaintenanceForm());
        }

        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            LoadEmbeddedForm(new UserManagementForm());
        }

        private void btnGuestManagement_Click(object? sender, EventArgs e)
        {
            LoadEmbeddedForm(new GuestManagementForm());
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to log out?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                UserSession.Clear();
                this.Hide();
                var loginForm = new LoginForm();
                loginForm.FormClosed += (s, args) => this.Close();
                loginForm.Show();
            }
        }
    }
}