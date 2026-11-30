using System;
using System.Collections.Generic;
using System.Drawing;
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

        public FrontDeskDashboardForm()
        {
            InitializeComponent();
            _roomController = new RoomController();
            _reservationController = new ReservationController();
            ConfigureDockedWorkspace();
        }

        private void ConfigureDockedWorkspace()
        {
            int sidebarWidth = panelSidebar?.Width ?? 210;

            if (panelSidebar != null)
            {
                panelSidebar.Dock = DockStyle.Left;
                panelSidebar.Width = sidebarWidth;
            }

            if (panelMainContent != null)
            {
                panelMainContent.Dock = DockStyle.Fill;
                panelMainContent.Padding = new Padding(sidebarWidth, 0, 0, 0);
            }

            if (pnlDashboardWorkspace != null)
            {
                pnlDashboardWorkspace.Anchor = AnchorStyles.None;
                pnlDashboardWorkspace.Dock = DockStyle.Fill;
                pnlDashboardWorkspace.Padding = new Padding(0);
            }

            if (panelMainContent != null && panelSidebar != null)
            {
                panelMainContent.SendToBack();
                panelSidebar.BringToFront();
            }

            if (btnDashboard != null)
            {
                btnDashboard.Enabled = true;
                btnDashboard.Visible = true;
                btnDashboard.Click -= btnDashboard_Click;
                btnDashboard.Click += btnDashboard_Click;
            }
        }

        private void FixDashboardLeftOffset()
        {
            int sidebarWidth = panelSidebar?.Width ?? 210;

            if (panelMainContent != null)
            {
                panelMainContent.Dock = DockStyle.Fill;
                panelMainContent.Padding = new Padding(sidebarWidth, 0, 0, 0);
            }

            if (pnlDashboardWorkspace != null)
            {
                pnlDashboardWorkspace.Dock = DockStyle.Fill;
                pnlDashboardWorkspace.Padding = new Padding(0);
            }
        }

        private void FrontDeskDashboardForm_Load(object sender, EventArgs e)
        {
            ConfigureDockedWorkspace();
            FixDashboardLeftOffset();
            StyleSidePanel();
            LayoutRoomCategoryCards();
            RefreshAllDatabaseData();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ConfigureDockedWorkspace();
            FixDashboardLeftOffset();
            StyleSidePanel();
            LayoutRoomCategoryCards();
        }

        public void RefreshAllDatabaseData()
        {
            try
            {
                _liveRooms = _roomController.GetAllRooms() ?? new List<RoomModel>();
                _liveReservations = _reservationController.GetActiveStays() ?? new List<ReservationModel>();

                int singleCount = _liveRooms.Count(r =>
                    string.Equals(r.RoomType?.Trim(), "Single", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(r.Status?.Trim(), "Available", StringComparison.OrdinalIgnoreCase));

                int deluxeCount = _liveRooms.Count(r =>
                    string.Equals(r.RoomType?.Trim(), "Deluxe", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(r.Status?.Trim(), "Available", StringComparison.OrdinalIgnoreCase));

                int suiteCount = _liveRooms.Count(r =>
                    string.Equals(r.RoomType?.Trim(), "Suite", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(r.Status?.Trim(), "Available", StringComparison.OrdinalIgnoreCase));

                lblSingleCount.Text = singleCount.ToString();
                lblDeluxeCount.Text = deluxeCount.ToString();
                lblSuiteCount.Text = suiteCount.ToString();
                LayoutRoomCategoryCards();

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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to refresh dashboard data: {ex.Message}", "Database Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DisposeActiveChildForms()
        {
            if (activeForm != null)
            {
                var oldForm = activeForm;
                activeForm = null;
                if (panelMainContent.Controls.Contains(oldForm))
                    panelMainContent.Controls.Remove(oldForm);
                oldForm.Dispose();
            }

            foreach (Control ctrl in panelMainContent.Controls.Cast<Control>().ToList())
            {
                if (ctrl != pnlDashboardWorkspace && ctrl is Form child)
                {
                    panelMainContent.Controls.Remove(child);
                    child.Dispose();
                }
            }
        }

        private void OpenChildForm(Form childForm)
        {
            DisposeActiveChildForms();

            if (pnlDashboardWorkspace != null)
                pnlDashboardWorkspace.Visible = false;

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.AutoScroll = true;
            childForm.Dock = DockStyle.Fill;

            panelMainContent.Controls.Add(childForm);
            panelMainContent.Tag = childForm;
            childForm.Show();
            childForm.BringToFront();

            ConfigureDockedWorkspace();
            FixDashboardLeftOffset();
        }

        private void btnDashboard_Click(object? sender, EventArgs e)
        {
            ShowDashboardWorkspace();
        }

        private void btnBilling_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new BillingForm());
        }

        private void btnCheckInOut_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new CheckInOutForm(0));
        }

        private void btnLogout_Click(object? sender, EventArgs e)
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
            DisposeActiveChildForms();

            if (pnlDashboardWorkspace != null)
            {
                if (!panelMainContent.Controls.Contains(pnlDashboardWorkspace))
                    panelMainContent.Controls.Add(pnlDashboardWorkspace);

                pnlDashboardWorkspace.Anchor = AnchorStyles.None;
                pnlDashboardWorkspace.Dock = DockStyle.Fill;
                pnlDashboardWorkspace.Visible = true;

                foreach (Control child in pnlDashboardWorkspace.Controls)
                {
                    child.Visible = true;
                }

                pnlDashboardWorkspace.BringToFront();
            }

            ConfigureDockedWorkspace();
            FixDashboardLeftOffset();
            StyleSidePanel();
            RefreshAllDatabaseData();
            LayoutRoomCategoryCards();
            pnlDashboardWorkspace?.PerformLayout();
        }
    }
}