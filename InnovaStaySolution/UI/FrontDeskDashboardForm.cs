using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class FrontDeskDashboardForm : Form
    {
        private Form? activeForm = null;
        private readonly RoomController _roomController;
        private readonly ReservationController _reservationController;

        private List<RoomModel> _liveRooms = new List<RoomModel>();
        private List<ReservationModel> _liveReservations = new List<ReservationModel>();

        private int _occupancyPercent = 0;
        private int _checkedInCount = 0;
        private int _checkedOutToday = 0;
        private int _availableCount = 0;

        public FrontDeskDashboardForm()
        {
            InitializeComponent();
            _roomController = new RoomController();
            _reservationController = new ReservationController();
        }

        private void FrontDeskDashboardForm_Load(object sender, EventArgs e)
        {
            RefreshAllDatabaseData();
        }

        public void RefreshAllDatabaseData()
        {
            try
            {
                _liveRooms = _roomController.GetAllRooms() ?? new List<RoomModel>();
                _liveReservations = _reservationController.GetActiveStays() ?? new List<ReservationModel>();

                int totalRooms = Math.Max(1, _liveRooms.Count);
                _availableCount = _liveRooms.Count(r =>
                    string.Equals(r.Status?.Trim(), "Available", StringComparison.OrdinalIgnoreCase));

                int occupiedRooms = _liveRooms.Count(r =>
                    string.Equals(r.Status?.Trim(), "Occupied", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(r.Status?.Trim(), "Checked-In", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(r.Status?.Trim(), "CheckedIn", StringComparison.OrdinalIgnoreCase));

                int checkedInReservations = _liveReservations.Count(r =>
                    string.Equals(r.Status?.Trim(), "Checked-In", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(r.Status?.Trim(), "CheckedIn", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(r.Status?.Trim(), "Occupied", StringComparison.OrdinalIgnoreCase));

                _checkedInCount = Math.Max(occupiedRooms, checkedInReservations);

                int reservedCount = _liveRooms.Count(r =>
                    string.Equals(r.Status?.Trim(), "Reserved", StringComparison.OrdinalIgnoreCase));

                _occupancyPercent = (int)Math.Round(((double)(_checkedInCount + reservedCount) / totalRooms) * 100);

                _checkedOutToday = _liveReservations.Count(r =>
                    (string.Equals(r.Status?.Trim(), "Checked-Out", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(r.Status?.Trim(), "CheckedOut", StringComparison.OrdinalIgnoreCase)) &&
                    r.CheckOutDate.Date == DateTime.Today);

                dgvActivity.Rows.Clear();

                foreach (var res in _liveReservations)
                {
                    dgvActivity.Rows.Add(
                        res.GuestId.ToString(),
                        string.IsNullOrWhiteSpace(res.GuestName) ? $"Guest #{res.GuestId}" : res.GuestName,
                        res.RoomNumber,
                        res.CheckInDate.ToString("MM/dd/yyyy"),
                        res.CheckOutDate.ToString("MM/dd/yyyy"),
                        $"PHP {res.TotalAmount:N2}",
                        res.Status
                    );
                }

                pnlRingCanvas.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to refresh dashboard data: {ex.Message}", "Database Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
            {
                var temp = activeForm;
                activeForm = null;
                temp.Close();
            }

            pnlDashboardWorkspace.Visible = false;

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelMainContent.Controls.Add(childForm);
            panelMainContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowDashboardWorkspace();
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BillingForm());
        }

        private void btnCheckInOut_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CheckInOutForm(0));
        }

        private void btnLogout_Click(object sender, EventArgs e)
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

        public void ShowDashboardWorkspace()
        {
            if (activeForm != null)
            {
                var temp = activeForm;
                activeForm = null;
                temp.Close();
            }

            pnlDashboardWorkspace.Visible = true;
            pnlDashboardWorkspace.BringToFront();

            RefreshAllDatabaseData();
        }
    }
}