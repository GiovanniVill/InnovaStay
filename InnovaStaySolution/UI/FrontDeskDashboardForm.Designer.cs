using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    partial class FrontDeskDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        // InnovaStay Theme Colors
        private readonly Color DeepNavy = Color.FromArgb(20, 26, 40);
        private readonly Color OliveGold = Color.FromArgb(184, 172, 102);
        private readonly Color OliveDark = Color.FromArgb(145, 134, 75);
        private readonly Color BorderColor = Color.FromArgb(228, 231, 236);
        private readonly Color TextDark = Color.FromArgb(28, 34, 46);
        private readonly Color TextMuted = Color.FromArgb(115, 122, 134);
        private readonly Color StatusGreen = Color.FromArgb(46, 125, 50);
        private readonly Color DangerRed = Color.FromArgb(220, 53, 69);

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void ApplyFrontDeskThemeAndControls()
        {
            foreach (var btn in GetAllDescendantControls(this).OfType<Button>())
            {
                if (string.Equals(btn.Name, "btnCheckIn", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(btn.Name, "btnOut", StringComparison.OrdinalIgnoreCase))
                {
                    btn.Visible = false;
                    btn.Enabled = false;
                }
            }
        }

        private static IEnumerable<Control> GetAllDescendantControls(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;
                foreach (Control grandChild in GetAllDescendantControls(child))
                    yield return grandChild;
            }
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            lblBrandTitle = new Label();
            lblBrandSub = new Label();
            btnDashboard = new Button();
            btnBilling = new Button();
            btnCheckInOut = new Button();
            btnLogout = new Button();
            panelMainContent = new Panel();
            pnlDashboardWorkspace = new Panel();
            lblWorkspaceTitle = new Label();
            pnlOccupancyCard = new Panel();
            lblOccupancyTitle = new Label();
            pnlRingCanvas = new Panel();
            pnlActivityCard = new Panel();
            lblActivityTitle = new Label();
            dgvActivity = new DataGridView();
            colGuestId = new DataGridViewTextBoxColumn();
            colGuestName = new DataGridViewTextBoxColumn();
            colRoomNumber = new DataGridViewTextBoxColumn();
            colCheckIn = new DataGridViewTextBoxColumn();
            colCheckOut = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            panelSidebar.SuspendLayout();
            panelMainContent.SuspendLayout();
            pnlDashboardWorkspace.SuspendLayout();
            pnlOccupancyCard.SuspendLayout();
            pnlActivityCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActivity).BeginInit();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(236, 232, 204);
            panelSidebar.Controls.Add(lblBrandTitle);
            panelSidebar.Controls.Add(lblBrandSub);
            panelSidebar.Controls.Add(btnDashboard);
            panelSidebar.Controls.Add(btnBilling);
            panelSidebar.Controls.Add(btnCheckInOut);
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(210, 720);
            panelSidebar.TabIndex = 0;
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBrandTitle.Location = new Point(20, 22);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(149, 30);
            lblBrandTitle.TabIndex = 0;
            lblBrandTitle.Text = "INNOVASTAY";
            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = true;
            lblBrandSub.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblBrandSub.Location = new Point(22, 52);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(123, 13);
            lblBrandSub.TabIndex = 1;
            lblBrandSub.Text = "FRONTDESK CONSOLE";
            // 
            // btnDashboard
            // 
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(16, 100);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(178, 40);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnBilling
            // 
            btnBilling.Cursor = Cursors.Hand;
            btnBilling.FlatAppearance.BorderSize = 0;
            btnBilling.FlatStyle = FlatStyle.Flat;
            btnBilling.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBilling.ForeColor = Color.White;
            btnBilling.Location = new Point(16, 150);
            btnBilling.Name = "btnBilling";
            btnBilling.Size = new Size(178, 40);
            btnBilling.TabIndex = 2;
            btnBilling.Text = "Billing / Payment";
            btnBilling.UseVisualStyleBackColor = false;
            btnBilling.Click += btnBilling_Click;
            // 
            // btnCheckInOut
            // 
            btnCheckInOut.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCheckInOut.Cursor = Cursors.Hand;
            btnCheckInOut.FlatAppearance.BorderSize = 0;
            btnCheckInOut.FlatStyle = FlatStyle.Flat;
            btnCheckInOut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCheckInOut.ForeColor = Color.White;
            btnCheckInOut.Location = new Point(16, 216);
            btnCheckInOut.Name = "btnCheckInOut";
            btnCheckInOut.Size = new Size(178, 40);
            btnCheckInOut.TabIndex = 3;
            btnCheckInOut.Text = "Check-In / Check-Out";
            btnCheckInOut.UseVisualStyleBackColor = false;
            btnCheckInOut.Click += btnCheckInOut_Click;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(16, 656);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(178, 40);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Log Out";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // panelMainContent
            // 
            panelMainContent.BackColor = Color.FromArgb(245, 244, 238);
            panelMainContent.Controls.Add(pnlDashboardWorkspace);
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Location = new Point(210, 0);
            panelMainContent.Name = "panelMainContent";
            panelMainContent.Size = new Size(1070, 720);
            panelMainContent.TabIndex = 1;
            // 
            // pnlDashboardWorkspace
            // 
            pnlDashboardWorkspace.BackColor = Color.FromArgb(245, 244, 238);
            pnlDashboardWorkspace.Controls.Add(lblWorkspaceTitle);
            pnlDashboardWorkspace.Controls.Add(pnlOccupancyCard);
            pnlDashboardWorkspace.Controls.Add(pnlActivityCard);
            pnlDashboardWorkspace.Dock = DockStyle.Fill;
            pnlDashboardWorkspace.Location = new Point(0, 0);
            pnlDashboardWorkspace.Name = "pnlDashboardWorkspace";
            pnlDashboardWorkspace.Size = new Size(1070, 720);
            pnlDashboardWorkspace.TabIndex = 0;
            // 
            // lblWorkspaceTitle
            // 
            lblWorkspaceTitle.AutoSize = true;
            lblWorkspaceTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblWorkspaceTitle.Location = new Point(24, 18);
            lblWorkspaceTitle.Name = "lblWorkspaceTitle";
            lblWorkspaceTitle.Size = new Size(222, 28);
            lblWorkspaceTitle.TabIndex = 0;
            lblWorkspaceTitle.Text = "Front Desk Dashboard";
            // 
            // pnlOccupancyCard
            // 
            pnlOccupancyCard.BackColor = Color.White;
            pnlOccupancyCard.BorderStyle = BorderStyle.FixedSingle;
            pnlOccupancyCard.Controls.Add(lblOccupancyTitle);
            pnlOccupancyCard.Controls.Add(pnlRingCanvas);
            pnlOccupancyCard.Location = new Point(24, 62);
            pnlOccupancyCard.Name = "pnlOccupancyCard";
            pnlOccupancyCard.Size = new Size(320, 148);
            pnlOccupancyCard.TabIndex = 1;
            // 
            // lblOccupancyTitle
            // 
            lblOccupancyTitle.AutoSize = true;
            lblOccupancyTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOccupancyTitle.Location = new Point(14, 12);
            lblOccupancyTitle.Name = "lblOccupancyTitle";
            lblOccupancyTitle.Size = new Size(176, 17);
            lblOccupancyTitle.TabIndex = 0;
            lblOccupancyTitle.Text = "Room Occupancy Overview";
            // 
            // pnlRingCanvas
            // 
            pnlRingCanvas.BackColor = Color.White;
            pnlRingCanvas.Location = new Point(14, 38);
            pnlRingCanvas.Name = "pnlRingCanvas";
            pnlRingCanvas.Size = new Size(290, 96);
            pnlRingCanvas.TabIndex = 0;
            // 
            // pnlActivityCard
            // 
            pnlActivityCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlActivityCard.BackColor = Color.White;
            pnlActivityCard.BorderStyle = BorderStyle.FixedSingle;
            pnlActivityCard.Controls.Add(lblActivityTitle);
            pnlActivityCard.Controls.Add(dgvActivity);
            pnlActivityCard.Location = new Point(24, 224);
            pnlActivityCard.Name = "pnlActivityCard";
            pnlActivityCard.Size = new Size(1022, 472);
            pnlActivityCard.TabIndex = 2;
            // 
            // lblActivityTitle
            // 
            lblActivityTitle.AutoSize = true;
            lblActivityTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblActivityTitle.Location = new Point(14, 12);
            lblActivityTitle.Name = "lblActivityTitle";
            lblActivityTitle.Size = new Size(190, 19);
            lblActivityTitle.TabIndex = 0;
            lblActivityTitle.Text = "Active Stays & Guest Activity";
            // 
            // dgvActivity
            // 
            dgvActivity.AllowUserToAddRows = false;
            dgvActivity.AllowUserToDeleteRows = false;
            dgvActivity.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActivity.BackgroundColor = Color.White;
            dgvActivity.BorderStyle = BorderStyle.None;
            dgvActivity.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActivity.Columns.AddRange(new DataGridViewColumn[] { colGuestId, colGuestName, colRoomNumber, colCheckIn, colCheckOut, colTotal, colStatus });
            dgvActivity.Location = new Point(14, 42);
            dgvActivity.Name = "dgvActivity";
            dgvActivity.ReadOnly = true;
            dgvActivity.RowHeadersVisible = false;
            dgvActivity.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActivity.Size = new Size(994, 416);
            dgvActivity.TabIndex = 0;
            // 
            // colGuestId
            // 
            colGuestId.HeaderText = "Guest ID";
            colGuestId.Name = "colGuestId";
            colGuestId.ReadOnly = true;
            // 
            // colGuestName
            // 
            colGuestName.HeaderText = "Guest Name";
            colGuestName.Name = "colGuestName";
            colGuestName.ReadOnly = true;
            // 
            // colRoomNumber
            // 
            colRoomNumber.HeaderText = "Room";
            colRoomNumber.Name = "colRoomNumber";
            colRoomNumber.ReadOnly = true;
            // 
            // colCheckIn
            // 
            colCheckIn.HeaderText = "Check-In";
            colCheckIn.Name = "colCheckIn";
            colCheckIn.ReadOnly = true;
            // 
            // colCheckOut
            // 
            colCheckOut.HeaderText = "Check-Out";
            colCheckOut.Name = "colCheckOut";
            colCheckOut.ReadOnly = true;
            // 
            // colTotal
            // 
            colTotal.HeaderText = "Total";
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // FrontDeskDashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            Controls.Add(panelMainContent);
            Controls.Add(panelSidebar);
            Name = "FrontDeskDashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "InnovaStay - Front Desk Dashboard";
            Load += FrontDeskDashboardForm_Load;
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            panelMainContent.ResumeLayout(false);
            pnlDashboardWorkspace.ResumeLayout(false);
            pnlDashboardWorkspace.PerformLayout();
            pnlOccupancyCard.ResumeLayout(false);
            pnlOccupancyCard.PerformLayout();
            pnlActivityCard.ResumeLayout(false);
            pnlActivityCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActivity).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSidebar;
        private Label lblBrandTitle;
        private Label lblBrandSub;
        private Button btnDashboard;
        private Button btnBilling;
        private Button btnCheckInOut;
        private Button btnLogout;
        private Panel panelMainContent;
        private Panel pnlDashboardWorkspace;
        private Label lblWorkspaceTitle;
        private Panel pnlOccupancyCard;
        private Label lblOccupancyTitle;
        private Panel pnlRingCanvas;
        private Panel pnlActivityCard;
        private Label lblActivityTitle;
        private DataGridView dgvActivity;
        private DataGridViewTextBoxColumn colGuestId;
        private DataGridViewTextBoxColumn colGuestName;
        private DataGridViewTextBoxColumn colRoomNumber;
        private DataGridViewTextBoxColumn colCheckIn;
        private DataGridViewTextBoxColumn colCheckOut;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colStatus;
    }
}