using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    partial class FrontDeskDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        // InnovaStay Theme Colors
        private static readonly Color DeepNavy = Color.FromArgb(20, 26, 40);
        private static readonly Color OliveGold = Color.FromArgb(184, 172, 102);
        private static readonly Color OliveDark = Color.FromArgb(145, 134, 75);
        private static readonly Color NavCheckInGreen = Color.FromArgb(34, 110, 68);
        private static readonly Color NavLogoutRed = Color.FromArgb(180, 55, 45);
        private static readonly Color NavSubtleText = Color.FromArgb(195, 200, 212);
        private static readonly Color BorderColor = Color.FromArgb(228, 231, 236);
        private static readonly Color TextDark = Color.FromArgb(28, 34, 46);
        private static readonly Color TextMuted = Color.FromArgb(115, 122, 134);
        private static readonly Color StatusGreen = Color.FromArgb(46, 125, 50);
        private static readonly Color DangerRed = Color.FromArgb(220, 53, 69);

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
            DoubleBuffered = true;
            WindowState = FormWindowState.Maximized;

            foreach (var btn in GetAllDescendantControls(this).OfType<Button>())
            {
                if (string.Equals(btn.Name, "btnCheckIn", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(btn.Name, "btnOut", StringComparison.OrdinalIgnoreCase))
                {
                    btn.Visible = false;
                    btn.Enabled = false;
                }
            }

            StyleSidePanel();
            Resize += (s, e) => StyleSidePanel();
            dgvActivity.CellFormatting += DgvActivity_CellFormatting;
            pnlRingCanvas.Paint += PnlRingCanvas_Paint;
        }

        private void StyleSidePanel()
        {
            Control? sidePanel = panelSidebar
                              ?? this.Controls.Find("pnlSidebar", true).FirstOrDefault()
                              ?? this.Controls.Find("pnlSideMenu", true).FirstOrDefault()
                              ?? this.Controls.Find("panel1", true).FirstOrDefault();

            if (sidePanel == null) return;

            sidePanel.BackColor = DeepNavy;

            foreach (Control c in sidePanel.Controls)
            {
                if (c is Label lbl)
                {
                    lbl.ForeColor = lbl.Text.Contains("INNOVASTAY", StringComparison.OrdinalIgnoreCase)
                        ? Color.White
                        : NavSubtleText;
                }
            }

            int btnWidth = Math.Max(140, sidePanel.ClientSize.Width - 28);
            int y = 115;

            void ApplyNavButtonStyle(Button? btn, Color backColor, bool isLogout = false)
            {
                if (btn == null) return;
                btn.UseVisualStyleBackColor = false;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = backColor;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                btn.Size = new Size(btnWidth, 42);
                btn.Cursor = Cursors.Hand;

                if (isLogout)
                {
                    btn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                    btn.Location = new Point(14, Math.Max(y + 40, sidePanel.ClientSize.Height - 62));
                }
                else
                {
                    btn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                    btn.Location = new Point(14, y);
                    y += 52;
                }
            }

            ApplyNavButtonStyle(btnDashboard, OliveGold);
            ApplyNavButtonStyle(btnBilling, OliveGold);
            ApplyNavButtonStyle(btnCheckInOut, NavCheckInGreen);
            ApplyNavButtonStyle(btnLogout, NavLogoutRed, isLogout: true);
        }

        private void DgvActivity_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvActivity.Columns[e.ColumnIndex].Name == "colStatus" && e.Value != null)
            {
                string val = e.Value.ToString()!;

                if (val.Equals("Checked-In", StringComparison.OrdinalIgnoreCase) || val.Equals("CheckedIn", StringComparison.OrdinalIgnoreCase))
                    e.CellStyle.ForeColor = StatusGreen;
                else if (val.Equals("Pending", StringComparison.OrdinalIgnoreCase) || val.Equals("Confirmed", StringComparison.OrdinalIgnoreCase))
                    e.CellStyle.ForeColor = OliveDark;
                else if (val.Equals("Checked-Out", StringComparison.OrdinalIgnoreCase) || val.Equals("CheckedOut", StringComparison.OrdinalIgnoreCase))
                    e.CellStyle.ForeColor = TextMuted;
                else if (val.Equals("Maintenance", StringComparison.OrdinalIgnoreCase) || val.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                    e.CellStyle.ForeColor = DangerRed;

                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
        }

        private void PnlRingCanvas_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int size = 76;
            Rectangle rect = new Rectangle(6, 6, size, size);

            using var bgPen = new Pen(BorderColor, 8);
            using var activePen = new Pen(OliveGold, 8)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };

            g.DrawArc(bgPen, rect, 0, 360);
            g.DrawArc(activePen, rect, -90, (int)(360 * (_occupancyPercent / 100.0)));

            using var font = new Font("Segoe UI", 12F, FontStyle.Bold);
            using var navyBrush = new SolidBrush(DeepNavy);
            string text = $"{_occupancyPercent}%";
            SizeF tSize = g.MeasureString(text, font);
            g.DrawString(text, font, navyBrush, rect.X + (size / 2) - (tSize.Width / 2), rect.Y + (size / 2) - (tSize.Height / 2));

            int legX = 100;
            DrawLegendItem(g, $"Occupied: {_checkedInCount}", DeepNavy, legX, 10);
            DrawLegendItem(g, $"Checked Out: {_checkedOutToday}", OliveDark, legX, 34);
            DrawLegendItem(g, $"Available: {_availableCount}", StatusGreen, legX, 58);
        }

        private static void DrawLegendItem(Graphics g, string text, Color color, int x, int y)
        {
            using var b = new SolidBrush(color);
            g.FillRectangle(b, x, y + 3, 8, 8);

            using var textBrush = new SolidBrush(TextDark);
            using var font = new Font("Segoe UI", 8.5F);
            g.DrawString(text, font, textBrush, x + 14, y);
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
            panelSidebar.BackColor = Color.DarkKhaki;
            panelSidebar.Controls.Add(lblBrandTitle);
            panelSidebar.Controls.Add(lblBrandSub);
            panelSidebar.Controls.Add(btnDashboard);
            panelSidebar.Controls.Add(btnBilling);
            panelSidebar.Controls.Add(btnCheckInOut);
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Margin = new Padding(3, 4, 3, 4);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(240, 960);
            panelSidebar.TabIndex = 0;
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBrandTitle.Location = new Point(23, 29);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(186, 37);
            lblBrandTitle.TabIndex = 0;
            lblBrandTitle.Text = "INNOVASTAY";
            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = true;
            lblBrandSub.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblBrandSub.Location = new Point(25, 69);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(157, 19);
            lblBrandSub.TabIndex = 1;
            lblBrandSub.Text = "FRONTDESK CONSOLE";
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.Olive;
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(18, 129);
            btnDashboard.Margin = new Padding(3, 4, 3, 4);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(203, 53);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnBilling
            // 
            btnBilling.BackColor = Color.Olive;
            btnBilling.Cursor = Cursors.Hand;
            btnBilling.FlatAppearance.BorderSize = 0;
            btnBilling.FlatStyle = FlatStyle.Flat;
            btnBilling.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBilling.ForeColor = Color.White;
            btnBilling.Location = new Point(18, 196);
            btnBilling.Margin = new Padding(3, 4, 3, 4);
            btnBilling.Name = "btnBilling";
            btnBilling.Size = new Size(203, 53);
            btnBilling.TabIndex = 2;
            btnBilling.Text = "Billing / Payment";
            btnBilling.UseVisualStyleBackColor = false;
            btnBilling.Click += btnBilling_Click;
            // 
            // btnCheckInOut
            // 
            btnCheckInOut.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCheckInOut.BackColor = Color.Olive;
            btnCheckInOut.Cursor = Cursors.Hand;
            btnCheckInOut.FlatAppearance.BorderSize = 0;
            btnCheckInOut.FlatStyle = FlatStyle.Flat;
            btnCheckInOut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCheckInOut.ForeColor = Color.White;
            btnCheckInOut.Location = new Point(18, 257);
            btnCheckInOut.Margin = new Padding(3, 4, 3, 4);
            btnCheckInOut.Name = "btnCheckInOut";
            btnCheckInOut.Size = new Size(203, 53);
            btnCheckInOut.TabIndex = 3;
            btnCheckInOut.Text = "Check-In / Check-Out";
            btnCheckInOut.UseVisualStyleBackColor = false;
            btnCheckInOut.Click += btnCheckInOut_Click;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.BackColor = Color.Crimson;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(18, 875);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(203, 53);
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
            panelMainContent.Location = new Point(240, 0);
            panelMainContent.Margin = new Padding(3, 4, 3, 4);
            panelMainContent.Name = "panelMainContent";
            panelMainContent.Size = new Size(1223, 960);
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
            pnlDashboardWorkspace.Margin = new Padding(3, 4, 3, 4);
            pnlDashboardWorkspace.Name = "pnlDashboardWorkspace";
            pnlDashboardWorkspace.Size = new Size(1223, 960);
            pnlDashboardWorkspace.TabIndex = 0;
            // 
            // lblWorkspaceTitle
            // 
            lblWorkspaceTitle.AutoSize = true;
            lblWorkspaceTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblWorkspaceTitle.Location = new Point(27, 24);
            lblWorkspaceTitle.Name = "lblWorkspaceTitle";
            lblWorkspaceTitle.Size = new Size(275, 35);
            lblWorkspaceTitle.TabIndex = 0;
            lblWorkspaceTitle.Text = "Front Desk Dashboard";
            // 
            // pnlOccupancyCard
            // 
            pnlOccupancyCard.BackColor = Color.White;
            pnlOccupancyCard.BorderStyle = BorderStyle.FixedSingle;
            pnlOccupancyCard.Controls.Add(lblOccupancyTitle);
            pnlOccupancyCard.Controls.Add(pnlRingCanvas);
            pnlOccupancyCard.Location = new Point(27, 83);
            pnlOccupancyCard.Margin = new Padding(3, 4, 3, 4);
            pnlOccupancyCard.Name = "pnlOccupancyCard";
            pnlOccupancyCard.Size = new Size(365, 197);
            pnlOccupancyCard.TabIndex = 1;
            // 
            // lblOccupancyTitle
            // 
            lblOccupancyTitle.AutoSize = true;
            lblOccupancyTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOccupancyTitle.Location = new Point(16, 16);
            lblOccupancyTitle.Name = "lblOccupancyTitle";
            lblOccupancyTitle.Size = new Size(220, 21);
            lblOccupancyTitle.TabIndex = 0;
            lblOccupancyTitle.Text = "Room Occupancy Overview";
            // 
            // pnlRingCanvas
            // 
            pnlRingCanvas.BackColor = Color.White;
            pnlRingCanvas.Location = new Point(16, 51);
            pnlRingCanvas.Margin = new Padding(3, 4, 3, 4);
            pnlRingCanvas.Name = "pnlRingCanvas";
            pnlRingCanvas.Size = new Size(331, 128);
            pnlRingCanvas.TabIndex = 0;
            // 
            // pnlActivityCard
            // 
            pnlActivityCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlActivityCard.BackColor = Color.White;
            pnlActivityCard.BorderStyle = BorderStyle.FixedSingle;
            pnlActivityCard.Controls.Add(lblActivityTitle);
            pnlActivityCard.Controls.Add(dgvActivity);
            pnlActivityCard.Location = new Point(27, 299);
            pnlActivityCard.Margin = new Padding(3, 4, 3, 4);
            pnlActivityCard.Name = "pnlActivityCard";
            pnlActivityCard.Size = new Size(1168, 629);
            pnlActivityCard.TabIndex = 2;
            // 
            // lblActivityTitle
            // 
            lblActivityTitle.AutoSize = true;
            lblActivityTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblActivityTitle.Location = new Point(16, 16);
            lblActivityTitle.Name = "lblActivityTitle";
            lblActivityTitle.Size = new Size(229, 23);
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
            dgvActivity.Location = new Point(16, 56);
            dgvActivity.Margin = new Padding(3, 4, 3, 4);
            dgvActivity.Name = "dgvActivity";
            dgvActivity.ReadOnly = true;
            dgvActivity.RowHeadersVisible = false;
            dgvActivity.RowHeadersWidth = 51;
            dgvActivity.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActivity.Size = new Size(1136, 555);
            dgvActivity.TabIndex = 0;
            // 
            // colGuestId
            // 
            colGuestId.HeaderText = "Guest ID";
            colGuestId.MinimumWidth = 6;
            colGuestId.Name = "colGuestId";
            colGuestId.ReadOnly = true;
            // 
            // colGuestName
            // 
            colGuestName.HeaderText = "Guest Name";
            colGuestName.MinimumWidth = 6;
            colGuestName.Name = "colGuestName";
            colGuestName.ReadOnly = true;
            // 
            // colRoomNumber
            // 
            colRoomNumber.HeaderText = "Room";
            colRoomNumber.MinimumWidth = 6;
            colRoomNumber.Name = "colRoomNumber";
            colRoomNumber.ReadOnly = true;
            // 
            // colCheckIn
            // 
            colCheckIn.HeaderText = "Check-In";
            colCheckIn.MinimumWidth = 6;
            colCheckIn.Name = "colCheckIn";
            colCheckIn.ReadOnly = true;
            // 
            // colCheckOut
            // 
            colCheckOut.HeaderText = "Check-Out";
            colCheckOut.MinimumWidth = 6;
            colCheckOut.Name = "colCheckOut";
            colCheckOut.ReadOnly = true;
            // 
            // colTotal
            // 
            colTotal.HeaderText = "Total";
            colTotal.MinimumWidth = 6;
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // FrontDeskDashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1463, 960);
            Controls.Add(panelMainContent);
            Controls.Add(panelSidebar);
            Margin = new Padding(3, 4, 3, 4);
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