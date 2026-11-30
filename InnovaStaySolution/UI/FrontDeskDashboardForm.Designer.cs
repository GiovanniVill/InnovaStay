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

        private static readonly Color SidebarCream = Color.FromArgb(236, 232, 204);
        private static readonly Color DeepNavy = Color.FromArgb(20, 26, 40);
        private static readonly Color OliveGold = Color.FromArgb(184, 172, 102);
        private static readonly Color OliveDark = Color.FromArgb(145, 134, 75);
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
            LayoutRoomCategoryCards();
            Resize += (s, e) =>
            {
                StyleSidePanel();
                LayoutRoomCategoryCards();
            };
            dgvActivity.CellFormatting += DgvActivity_CellFormatting;
        }

        private void StyleSidePanel()
        {
            Control? sidePanel = panelSidebar
                              ?? this.Controls.Find("pnlSidebar", true).FirstOrDefault()
                              ?? this.Controls.Find("pnlSideMenu", true).FirstOrDefault()
                              ?? this.Controls.Find("panel1", true).FirstOrDefault();

            if (sidePanel == null) return;

            sidePanel.BackColor = SidebarCream;
            sidePanel.Dock = DockStyle.Left;
            sidePanel.Width = 210;

            foreach (Control c in sidePanel.Controls)
            {
                if (c is Label lbl)
                {
                    lbl.ForeColor = lbl.Text.Contains("INNOVASTAY", StringComparison.OrdinalIgnoreCase)
                        ? DeepNavy
                        : OliveDark;
                }
            }

            int btnWidth = Math.Max(140, sidePanel.ClientSize.Width - 28);
            int y = 100;

            void ApplyNavButtonStyle(Button? btn, Color backColor, bool isLogout = false)
            {
                if (btn == null) return;
                btn.Enabled = true;
                btn.Visible = true;
                btn.UseVisualStyleBackColor = false;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = backColor;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                btn.Size = new Size(btnWidth, 40);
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
                    y += 50;
                }
            }

            ApplyNavButtonStyle(btnDashboard, OliveGold);
            ApplyNavButtonStyle(btnBilling, OliveGold);
            ApplyNavButtonStyle(btnCheckInOut, OliveGold);
            ApplyNavButtonStyle(btnLogout, DangerRed, isLogout: true);
        }

        private void LayoutRoomCategoryCards()
        {
            if (pnlDashboardWorkspace == null ||
                pnlSingleCard == null ||
                pnlDeluxeCard == null ||
                pnlSuiteCard == null)
                return;

            int leftMargin = 24;
            int rightMargin = 24;
            int gap = 16;
            int topY = 62;
            int cardHeight = 132;
            int availableWidth = Math.Max(360, pnlDashboardWorkspace.ClientSize.Width - leftMargin - rightMargin);
            int cardWidth = Math.Max(120, (availableWidth - (gap * 2)) / 3);

            Panel[] cards = { pnlSingleCard, pnlDeluxeCard, pnlSuiteCard };
            Label[] titles = { lblSingleTitle, lblDeluxeTitle, lblSuiteTitle };
            Label[] counts = { lblSingleCount, lblDeluxeCount, lblSuiteCount };

            for (int i = 0; i < cards.Length; i++)
            {
                int x = leftMargin + i * (cardWidth + gap);
                cards[i].Location = new Point(x, topY);
                cards[i].Size = new Size(cardWidth, cardHeight);

                titles[i].Location = new Point(16, 14);

                counts[i].Location = new Point(
                    Math.Max(16, (cardWidth - counts[i].Width) / 2),
                    52
                );
            }

            if (pnlActivityCard != null)
            {
                int activityTop = topY + cardHeight + 16;
                pnlActivityCard.Location = new Point(leftMargin, activityTop);
                pnlActivityCard.Size = new Size(
                    availableWidth,
                    Math.Max(220, pnlDashboardWorkspace.ClientSize.Height - activityTop - 20)
                );

                if (dgvActivity != null)
                {
                    int gridLeft = 14;
                    int gridTop = 42;
                    int rightPad = 14;
                    int bottomPad = 14;
                    dgvActivity.Location = new Point(gridLeft, gridTop);
                    dgvActivity.Size = new Size(
                        Math.Max(200, pnlActivityCard.ClientSize.Width - gridLeft - rightPad),
                        Math.Max(140, pnlActivityCard.ClientSize.Height - gridTop - bottomPad)
                    );
                }
            }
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
            pnlSingleCard = new Panel();
            lblSingleTitle = new Label();
            lblSingleCount = new Label();
            pnlDeluxeCard = new Panel();
            lblDeluxeTitle = new Label();
            lblDeluxeCount = new Label();
            pnlSuiteCard = new Panel();
            lblSuiteTitle = new Label();
            lblSuiteCount = new Label();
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
            pnlSingleCard.SuspendLayout();
            pnlDeluxeCard.SuspendLayout();
            pnlSuiteCard.SuspendLayout();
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
            lblBrandTitle.ForeColor = Color.FromArgb(20, 26, 40);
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
            lblBrandSub.ForeColor = Color.FromArgb(145, 134, 75);
            lblBrandSub.Location = new Point(22, 52);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(123, 13);
            lblBrandSub.TabIndex = 1;
            lblBrandSub.Text = "FRONTDESK CONSOLE";
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(184, 172, 102);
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
            btnBilling.BackColor = Color.FromArgb(184, 172, 102);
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
            btnCheckInOut.BackColor = Color.FromArgb(184, 172, 102);
            btnCheckInOut.Cursor = Cursors.Hand;
            btnCheckInOut.FlatAppearance.BorderSize = 0;
            btnCheckInOut.FlatStyle = FlatStyle.Flat;
            btnCheckInOut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCheckInOut.ForeColor = Color.White;
            btnCheckInOut.Location = new Point(16, 200);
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
            btnLogout.BackColor = Color.FromArgb(220, 53, 69);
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
            pnlDashboardWorkspace.Controls.Add(pnlSingleCard);
            pnlDashboardWorkspace.Controls.Add(pnlDeluxeCard);
            pnlDashboardWorkspace.Controls.Add(pnlSuiteCard);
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
            lblWorkspaceTitle.ForeColor = Color.FromArgb(20, 26, 40);
            lblWorkspaceTitle.Location = new Point(24, 18);
            lblWorkspaceTitle.Name = "lblWorkspaceTitle";
            lblWorkspaceTitle.Size = new Size(222, 28);
            lblWorkspaceTitle.TabIndex = 0;
            lblWorkspaceTitle.Text = "Front Desk Dashboard";
            // 
            // pnlSingleCard
            // 
            pnlSingleCard.BackColor = Color.White;
            pnlSingleCard.BorderStyle = BorderStyle.FixedSingle;
            pnlSingleCard.Controls.Add(lblSingleTitle);
            pnlSingleCard.Controls.Add(lblSingleCount);
            pnlSingleCard.Location = new Point(24, 62);
            pnlSingleCard.Name = "pnlSingleCard";
            pnlSingleCard.Size = new Size(330, 132);
            pnlSingleCard.TabIndex = 1;
            // 
            // lblSingleTitle
            // 
            lblSingleTitle.AutoSize = true;
            lblSingleTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSingleTitle.ForeColor = Color.FromArgb(20, 26, 40);
            lblSingleTitle.Location = new Point(16, 14);
            lblSingleTitle.Name = "lblSingleTitle";
            lblSingleTitle.Size = new Size(72, 19);
            lblSingleTitle.TabIndex = 0;
            lblSingleTitle.Text = "SINGLE";
            // 
            // lblSingleCount
            // 
            lblSingleCount.AutoSize = true;
            lblSingleCount.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblSingleCount.ForeColor = Color.FromArgb(145, 134, 75);
            lblSingleCount.Location = new Point(150, 52);
            lblSingleCount.Name = "lblSingleCount";
            lblSingleCount.Size = new Size(34, 41);
            lblSingleCount.TabIndex = 1;
            lblSingleCount.Text = "0";
            // 
            // pnlDeluxeCard
            // 
            pnlDeluxeCard.BackColor = Color.White;
            pnlDeluxeCard.BorderStyle = BorderStyle.FixedSingle;
            pnlDeluxeCard.Controls.Add(lblDeluxeTitle);
            pnlDeluxeCard.Controls.Add(lblDeluxeCount);
            pnlDeluxeCard.Location = new Point(370, 62);
            pnlDeluxeCard.Name = "pnlDeluxeCard";
            pnlDeluxeCard.Size = new Size(330, 132);
            pnlDeluxeCard.TabIndex = 2;
            // 
            // lblDeluxeTitle
            // 
            lblDeluxeTitle.AutoSize = true;
            lblDeluxeTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDeluxeTitle.ForeColor = Color.FromArgb(20, 26, 40);
            lblDeluxeTitle.Location = new Point(16, 14);
            lblDeluxeTitle.Name = "lblDeluxeTitle";
            lblDeluxeTitle.Size = new Size(80, 19);
            lblDeluxeTitle.TabIndex = 0;
            lblDeluxeTitle.Text = "DELUXE";
            // 
            // lblDeluxeCount
            // 
            lblDeluxeCount.AutoSize = true;
            lblDeluxeCount.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblDeluxeCount.ForeColor = Color.FromArgb(145, 134, 75);
            lblDeluxeCount.Location = new Point(150, 52);
            lblDeluxeCount.Name = "lblDeluxeCount";
            lblDeluxeCount.Size = new Size(34, 41);
            lblDeluxeCount.TabIndex = 1;
            lblDeluxeCount.Text = "0";
            // 
            // pnlSuiteCard
            // 
            pnlSuiteCard.BackColor = Color.White;
            pnlSuiteCard.BorderStyle = BorderStyle.FixedSingle;
            pnlSuiteCard.Controls.Add(lblSuiteTitle);
            pnlSuiteCard.Controls.Add(lblSuiteCount);
            pnlSuiteCard.Location = new Point(716, 62);
            pnlSuiteCard.Name = "pnlSuiteCard";
            pnlSuiteCard.Size = new Size(330, 132);
            pnlSuiteCard.TabIndex = 3;
            // 
            // lblSuiteTitle
            // 
            lblSuiteTitle.AutoSize = true;
            lblSuiteTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSuiteTitle.ForeColor = Color.FromArgb(20, 26, 40);
            lblSuiteTitle.Location = new Point(16, 14);
            lblSuiteTitle.Name = "lblSuiteTitle";
            lblSuiteTitle.Size = new Size(65, 19);
            lblSuiteTitle.TabIndex = 0;
            lblSuiteTitle.Text = "SUITE";
            // 
            // lblSuiteCount
            // 
            lblSuiteCount.AutoSize = true;
            lblSuiteCount.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblSuiteCount.ForeColor = Color.FromArgb(145, 134, 75);
            lblSuiteCount.Location = new Point(150, 52);
            lblSuiteCount.Name = "lblSuiteCount";
            lblSuiteCount.Size = new Size(34, 41);
            lblSuiteCount.TabIndex = 1;
            lblSuiteCount.Text = "0";
            // 
            // pnlActivityCard
            // 
            pnlActivityCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlActivityCard.BackColor = Color.White;
            pnlActivityCard.BorderStyle = BorderStyle.FixedSingle;
            pnlActivityCard.Controls.Add(lblActivityTitle);
            pnlActivityCard.Controls.Add(dgvActivity);
            pnlActivityCard.Location = new Point(24, 210);
            pnlActivityCard.Name = "pnlActivityCard";
            pnlActivityCard.Size = new Size(1022, 486);
            pnlActivityCard.TabIndex = 4;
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
            dgvActivity.Size = new Size(994, 430);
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
            pnlSingleCard.ResumeLayout(false);
            pnlSingleCard.PerformLayout();
            pnlDeluxeCard.ResumeLayout(false);
            pnlDeluxeCard.PerformLayout();
            pnlSuiteCard.ResumeLayout(false);
            pnlSuiteCard.PerformLayout();
            pnlActivityCard.ResumeLayout(false);
            pnlActivityCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActivity).EndInit();
            ResumeLayout(false);

            ApplyFrontDeskThemeAndControls();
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
        private Panel pnlSingleCard;
        private Label lblSingleTitle;
        private Label lblSingleCount;
        private Panel pnlDeluxeCard;
        private Label lblDeluxeTitle;
        private Label lblDeluxeCount;
        private Panel pnlSuiteCard;
        private Label lblSuiteTitle;
        private Label lblSuiteCount;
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