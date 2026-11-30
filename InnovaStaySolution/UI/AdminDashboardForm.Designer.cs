namespace UI
{
    partial class AdminDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrandSubtitle = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnRoomMaintenance = new System.Windows.Forms.Button();
            this.btnUserManagement = new System.Windows.Forms.Button();
            this.btnGuestManagement = new System.Windows.Forms.Button();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.pnlContentHost = new System.Windows.Forms.Panel();
            this.pnlMainDashboard = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblHeaderSub = new System.Windows.Forms.Label();
            this.pnlCardRooms = new System.Windows.Forms.Panel();
            this.lblCardRoomsSub = new System.Windows.Forms.Label();
            this.lblCardRoomsVal = new System.Windows.Forms.Label();
            this.lblCardRoomsTitle = new System.Windows.Forms.Label();
            this.pnlCardUsers = new System.Windows.Forms.Panel();
            this.lblCardUsersSub = new System.Windows.Forms.Label();
            this.lblCardUsersVal = new System.Windows.Forms.Label();
            this.lblCardUsersTitle = new System.Windows.Forms.Label();
            this.pnlRightCard2 = new System.Windows.Forms.Panel();
            this.lblSuiteCount = new System.Windows.Forms.Label();
            this.lblSuiteName = new System.Windows.Forms.Label();
            this.lblDoubleCount = new System.Windows.Forms.Label();
            this.lblDoubleName = new System.Windows.Forms.Label();
            this.lblSingleCount = new System.Windows.Forms.Label();
            this.lblSingleName = new System.Windows.Forms.Label();
            this.lblBreakdownTitle = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlContentHost.SuspendLayout();
            this.pnlMainDashboard.SuspendLayout();
            this.pnlCardRooms.SuspendLayout();
            this.pnlCardUsers.SuspendLayout();
            this.pnlRightCard2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(238, 236, 203);
            this.pnlSidebar.Controls.Add(this.lblBrandSubtitle);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnRoomMaintenance);
            this.pnlSidebar.Controls.Add(this.btnUserManagement);
            this.pnlSidebar.Controls.Add(this.btnGuestManagement);
            this.pnlSidebar.Controls.Add(this.btnLogOut);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 720);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblBrandSubtitle
            // 
            this.lblBrandSubtitle.AutoSize = true;
            this.lblBrandSubtitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblBrandSubtitle.ForeColor = System.Drawing.Color.FromArgb(145, 134, 75);
            this.lblBrandSubtitle.Location = new System.Drawing.Point(22, 60);
            this.lblBrandSubtitle.Name = "lblBrandSubtitle";
            this.lblBrandSubtitle.Size = new System.Drawing.Size(99, 13);
            this.lblBrandSubtitle.TabIndex = 5;
            this.lblBrandSubtitle.Text = "ADMIN CONSOLE";
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(145, 134, 75);
            this.lblBrand.Location = new System.Drawing.Point(20, 28);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(149, 30);
            this.lblBrand.TabIndex = 4;
            this.lblBrand.Text = "INNOVASTAY";
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(184, 172, 102);
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(18, 110);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(184, 42);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnRoomMaintenance
            // 
            this.btnRoomMaintenance.BackColor = System.Drawing.Color.FromArgb(184, 172, 102);
            this.btnRoomMaintenance.FlatAppearance.BorderSize = 0;
            this.btnRoomMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRoomMaintenance.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRoomMaintenance.ForeColor = System.Drawing.Color.White;
            this.btnRoomMaintenance.Location = new System.Drawing.Point(18, 162);
            this.btnRoomMaintenance.Name = "btnRoomMaintenance";
            this.btnRoomMaintenance.Size = new System.Drawing.Size(184, 42);
            this.btnRoomMaintenance.TabIndex = 1;
            this.btnRoomMaintenance.Text = "Room Maintenance";
            this.btnRoomMaintenance.UseVisualStyleBackColor = false;
            this.btnRoomMaintenance.Click += new System.EventHandler(this.btnRoomMaintenance_Click);
            // 
            // btnUserManagement
            // 
            this.btnUserManagement.BackColor = System.Drawing.Color.FromArgb(184, 172, 102);
            this.btnUserManagement.FlatAppearance.BorderSize = 0;
            this.btnUserManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserManagement.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUserManagement.ForeColor = System.Drawing.Color.White;
            this.btnUserManagement.Location = new System.Drawing.Point(18, 214);
            this.btnUserManagement.Name = "btnUserManagement";
            this.btnUserManagement.Size = new System.Drawing.Size(184, 42);
            this.btnUserManagement.TabIndex = 2;
            this.btnUserManagement.Text = "User Management";
            this.btnUserManagement.UseVisualStyleBackColor = false;
            this.btnUserManagement.Click += new System.EventHandler(this.btnUserManagement_Click);
            // 
            // btnGuestManagement
            // 
            this.btnGuestManagement.BackColor = System.Drawing.Color.FromArgb(184, 172, 102);
            this.btnGuestManagement.FlatAppearance.BorderSize = 0;
            this.btnGuestManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuestManagement.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGuestManagement.ForeColor = System.Drawing.Color.White;
            this.btnGuestManagement.Location = new System.Drawing.Point(18, 266);
            this.btnGuestManagement.Name = "btnGuestManagement";
            this.btnGuestManagement.Size = new System.Drawing.Size(184, 42);
            this.btnGuestManagement.TabIndex = 3;
            this.btnGuestManagement.Text = "Guest Management";
            this.btnGuestManagement.UseVisualStyleBackColor = false;
            this.btnGuestManagement.Click += new System.EventHandler(this.btnGuestManagement_Click);
            // 
            // btnLogOut
            // 
            this.btnLogOut.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnLogOut.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnLogOut.FlatAppearance.BorderSize = 0;
            this.btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogOut.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogOut.ForeColor = System.Drawing.Color.White;
            this.btnLogOut.Location = new System.Drawing.Point(18, 654);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(184, 42);
            this.btnLogOut.TabIndex = 4;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.UseVisualStyleBackColor = false;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // pnlContentHost
            // 
            this.pnlContentHost.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.pnlContentHost.Controls.Add(this.pnlMainDashboard);
            this.pnlContentHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContentHost.Location = new System.Drawing.Point(220, 0);
            this.pnlContentHost.Name = "pnlContentHost";
            this.pnlContentHost.Size = new System.Drawing.Size(1064, 720);
            this.pnlContentHost.TabIndex = 1;
            // 
            // pnlMainDashboard
            // 
            this.pnlMainDashboard.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.pnlMainDashboard.Controls.Add(this.lblHeaderTitle);
            this.pnlMainDashboard.Controls.Add(this.lblHeaderSub);
            this.pnlMainDashboard.Controls.Add(this.pnlCardRooms);
            this.pnlMainDashboard.Controls.Add(this.pnlCardUsers);
            this.pnlMainDashboard.Controls.Add(this.pnlRightCard2);
            this.pnlMainDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainDashboard.Location = new System.Drawing.Point(0, 0);
            this.pnlMainDashboard.Name = "pnlMainDashboard";
            this.pnlMainDashboard.Padding = new System.Windows.Forms.Padding(24);
            this.pnlMainDashboard.Size = new System.Drawing.Size(1064, 720);
            this.pnlMainDashboard.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 18);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(250, 37);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Admin Workspace";
            // 
            // lblHeaderSub
            // 
            this.lblHeaderSub.AutoSize = true;
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(145, 134, 75);
            this.lblHeaderSub.Location = new System.Drawing.Point(26, 56);
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.Size = new System.Drawing.Size(221, 19);
            this.lblHeaderSub.TabIndex = 1;
            this.lblHeaderSub.Text = "System Overview & Performance";
            // 
            // pnlCardRooms
            // 
            this.pnlCardRooms.BackColor = System.Drawing.Color.White;
            this.pnlCardRooms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardRooms.Controls.Add(this.lblCardRoomsSub);
            this.pnlCardRooms.Controls.Add(this.lblCardRoomsVal);
            this.pnlCardRooms.Controls.Add(this.lblCardRoomsTitle);
            this.pnlCardRooms.Location = new System.Drawing.Point(24, 92);
            this.pnlCardRooms.Name = "pnlCardRooms";
            this.pnlCardRooms.Size = new System.Drawing.Size(500, 110);
            this.pnlCardRooms.TabIndex = 2;
            // 
            // lblCardRoomsSub
            // 
            this.lblCardRoomsSub.AutoSize = true;
            this.lblCardRoomsSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCardRoomsSub.ForeColor = System.Drawing.Color.FromArgb(115, 122, 134);
            this.lblCardRoomsSub.Location = new System.Drawing.Point(16, 74);
            this.lblCardRoomsSub.Name = "lblCardRoomsSub";
            this.lblCardRoomsSub.Size = new System.Drawing.Size(22, 15);
            this.lblCardRoomsSub.TabIndex = 2;
            this.lblCardRoomsSub.Text = "---";
            // 
            // lblCardRoomsVal
            // 
            this.lblCardRoomsVal.AutoSize = true;
            this.lblCardRoomsVal.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblCardRoomsVal.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            this.lblCardRoomsVal.Location = new System.Drawing.Point(14, 36);
            this.lblCardRoomsVal.Name = "lblCardRoomsVal";
            this.lblCardRoomsVal.Size = new System.Drawing.Size(41, 31);
            this.lblCardRoomsVal.TabIndex = 1;
            this.lblCardRoomsVal.Text = "---";
            // 
            // lblCardRoomsTitle
            // 
            this.lblCardRoomsTitle.AutoSize = true;
            this.lblCardRoomsTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCardRoomsTitle.ForeColor = System.Drawing.Color.FromArgb(115, 122, 134);
            this.lblCardRoomsTitle.Location = new System.Drawing.Point(16, 12);
            this.lblCardRoomsTitle.Name = "lblCardRoomsTitle";
            this.lblCardRoomsTitle.Size = new System.Drawing.Size(81, 17);
            this.lblCardRoomsTitle.TabIndex = 0;
            this.lblCardRoomsTitle.Text = "Total Rooms";
            // 
            // pnlCardUsers
            // 
            this.pnlCardUsers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlCardUsers.BackColor = System.Drawing.Color.White;
            this.pnlCardUsers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardUsers.Controls.Add(this.lblCardUsersSub);
            this.pnlCardUsers.Controls.Add(this.lblCardUsersVal);
            this.pnlCardUsers.Controls.Add(this.lblCardUsersTitle);
            this.pnlCardUsers.Location = new System.Drawing.Point(540, 92);
            this.pnlCardUsers.Name = "pnlCardUsers";
            this.pnlCardUsers.Size = new System.Drawing.Size(500, 110);
            this.pnlCardUsers.TabIndex = 3;
            // 
            // lblCardUsersSub
            // 
            this.lblCardUsersSub.AutoSize = true;
            this.lblCardUsersSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCardUsersSub.ForeColor = System.Drawing.Color.FromArgb(115, 122, 134);
            this.lblCardUsersSub.Location = new System.Drawing.Point(16, 74);
            this.lblCardUsersSub.Name = "lblCardUsersSub";
            this.lblCardUsersSub.Size = new System.Drawing.Size(22, 15);
            this.lblCardUsersSub.TabIndex = 2;
            this.lblCardUsersSub.Text = "---";
            // 
            // lblCardUsersVal
            // 
            this.lblCardUsersVal.AutoSize = true;
            this.lblCardUsersVal.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblCardUsersVal.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            this.lblCardUsersVal.Location = new System.Drawing.Point(14, 36);
            this.lblCardUsersVal.Name = "lblCardUsersVal";
            this.lblCardUsersVal.Size = new System.Drawing.Size(41, 31);
            this.lblCardUsersVal.TabIndex = 1;
            this.lblCardUsersVal.Text = "---";
            // 
            // lblCardUsersTitle
            // 
            this.lblCardUsersTitle.AutoSize = true;
            this.lblCardUsersTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCardUsersTitle.ForeColor = System.Drawing.Color.FromArgb(115, 122, 134);
            this.lblCardUsersTitle.Location = new System.Drawing.Point(16, 12);
            this.lblCardUsersTitle.Name = "lblCardUsersTitle";
            this.lblCardUsersTitle.Size = new System.Drawing.Size(112, 17);
            this.lblCardUsersTitle.TabIndex = 0;
            this.lblCardUsersTitle.Text = "Total Users / Staff";
            // 
            // pnlRightCard2
            // 
            this.pnlRightCard2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlRightCard2.BackColor = System.Drawing.Color.White;
            this.pnlRightCard2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRightCard2.Controls.Add(this.lblSuiteCount);
            this.pnlRightCard2.Controls.Add(this.lblSuiteName);
            this.pnlRightCard2.Controls.Add(this.lblDoubleCount);
            this.pnlRightCard2.Controls.Add(this.lblDoubleName);
            this.pnlRightCard2.Controls.Add(this.lblSingleCount);
            this.pnlRightCard2.Controls.Add(this.lblSingleName);
            this.pnlRightCard2.Controls.Add(this.lblBreakdownTitle);
            this.pnlRightCard2.Location = new System.Drawing.Point(24, 218);
            this.pnlRightCard2.Name = "pnlRightCard2";
            this.pnlRightCard2.Size = new System.Drawing.Size(1016, 185);
            this.pnlRightCard2.TabIndex = 8;
            // 
            // lblSuiteCount
            // 
            this.lblSuiteCount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblSuiteCount.AutoSize = true;
            this.lblSuiteCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSuiteCount.ForeColor = System.Drawing.Color.FromArgb(145, 134, 75);
            this.lblSuiteCount.Location = new System.Drawing.Point(920, 132);
            this.lblSuiteCount.Name = "lblSuiteCount";
            this.lblSuiteCount.Size = new System.Drawing.Size(27, 19);
            this.lblSuiteCount.TabIndex = 6;
            this.lblSuiteCount.Text = "---";
            // 
            // lblSuiteName
            // 
            this.lblSuiteName.AutoSize = true;
            this.lblSuiteName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSuiteName.ForeColor = System.Drawing.Color.FromArgb(28, 34, 46);
            this.lblSuiteName.Location = new System.Drawing.Point(18, 132);
            this.lblSuiteName.Name = "lblSuiteName";
            this.lblSuiteName.Size = new System.Drawing.Size(45, 19);
            this.lblSuiteName.TabIndex = 5;
            this.lblSuiteName.Text = "Suites";
            // 
            // lblDoubleCount
            // 
            this.lblDoubleCount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblDoubleCount.AutoSize = true;
            this.lblDoubleCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDoubleCount.ForeColor = System.Drawing.Color.FromArgb(145, 134, 75);
            this.lblDoubleCount.Location = new System.Drawing.Point(920, 94);
            this.lblDoubleCount.Name = "lblDoubleCount";
            this.lblDoubleCount.Size = new System.Drawing.Size(27, 19);
            this.lblDoubleCount.TabIndex = 4;
            this.lblDoubleCount.Text = "---";
            // 
            // lblDoubleName
            // 
            this.lblDoubleName.AutoSize = true;
            this.lblDoubleName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDoubleName.ForeColor = System.Drawing.Color.FromArgb(28, 34, 46);
            this.lblDoubleName.Location = new System.Drawing.Point(18, 94);
            this.lblDoubleName.Name = "lblDoubleName";
            this.lblDoubleName.Size = new System.Drawing.Size(96, 19);
            this.lblDoubleName.TabIndex = 3;
            this.lblDoubleName.Text = "Deluxe Rooms";
            // 
            // lblSingleCount
            // 
            this.lblSingleCount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblSingleCount.AutoSize = true;
            this.lblSingleCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSingleCount.ForeColor = System.Drawing.Color.FromArgb(145, 134, 75);
            this.lblSingleCount.Location = new System.Drawing.Point(920, 56);
            this.lblSingleCount.Name = "lblSingleCount";
            this.lblSingleCount.Size = new System.Drawing.Size(27, 19);
            this.lblSingleCount.TabIndex = 2;
            this.lblSingleCount.Text = "---";
            // 
            // lblSingleName
            // 
            this.lblSingleName.AutoSize = true;
            this.lblSingleName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSingleName.ForeColor = System.Drawing.Color.FromArgb(28, 34, 46);
            this.lblSingleName.Location = new System.Drawing.Point(18, 56);
            this.lblSingleName.Name = "lblSingleName";
            this.lblSingleName.Size = new System.Drawing.Size(91, 19);
            this.lblSingleName.TabIndex = 1;
            this.lblSingleName.Text = "Single Rooms";
            // 
            // lblBreakdownTitle
            // 
            this.lblBreakdownTitle.AutoSize = true;
            this.lblBreakdownTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBreakdownTitle.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            this.lblBreakdownTitle.Location = new System.Drawing.Point(18, 16);
            this.lblBreakdownTitle.Name = "lblBreakdownTitle";
            this.lblBreakdownTitle.Size = new System.Drawing.Size(193, 21);
            this.lblBreakdownTitle.TabIndex = 0;
            this.lblBreakdownTitle.Text = "Room Quick Breakdown";
            // 
            // AdminDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1284, 720);
            this.Controls.Add(this.pnlContentHost);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "AdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "InnovaStay - Admin Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AdminDashboardForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlContentHost.ResumeLayout(false);
            this.pnlMainDashboard.ResumeLayout(false);
            this.pnlMainDashboard.PerformLayout();
            this.pnlCardRooms.ResumeLayout(false);
            this.pnlCardRooms.PerformLayout();
            this.pnlCardUsers.ResumeLayout(false);
            this.pnlCardUsers.PerformLayout();
            this.pnlRightCard2.ResumeLayout(false);
            this.pnlRightCard2.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrandSubtitle;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnRoomMaintenance;
        private System.Windows.Forms.Button btnUserManagement;
        private System.Windows.Forms.Button btnGuestManagement;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.Panel pnlContentHost;
        private System.Windows.Forms.Panel pnlMainDashboard;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Panel pnlCardRooms;
        private System.Windows.Forms.Label lblCardRoomsTitle;
        private System.Windows.Forms.Label lblCardRoomsVal;
        private System.Windows.Forms.Label lblCardRoomsSub;
        private System.Windows.Forms.Panel pnlCardUsers;
        private System.Windows.Forms.Label lblCardUsersTitle;
        private System.Windows.Forms.Label lblCardUsersVal;
        private System.Windows.Forms.Label lblCardUsersSub;
        private System.Windows.Forms.Panel pnlRightCard2;
        private System.Windows.Forms.Label lblBreakdownTitle;
        private System.Windows.Forms.Label lblSingleName;
        private System.Windows.Forms.Label lblSingleCount;
        private System.Windows.Forms.Label lblDoubleName;
        private System.Windows.Forms.Label lblDoubleCount;
        private System.Windows.Forms.Label lblSuiteName;
        private System.Windows.Forms.Label lblSuiteCount;
    }
}