namespace UI
{
    partial class RoomMaintenanceForm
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
            pnlLeft = new Panel();
            lblRoomType = new Label();
            cmbRoomType = new ComboBox();
            lblRoomRate = new Label();
            txtRoomRate = new TextBox();
            lblBedType = new Label();
            cmbBedType = new ComboBox();
            lblBedCount = new Label();
            nudBedCount = new NumericUpDown();
            lblCapacity = new Label();
            txtCapacity = new TextBox();
            btnAddRoom = new Button();
            btnEditRoom = new Button();
            pnlRight = new Panel();
            pnlHeader = new Panel();
            lblInventoryTitle = new Label();
            lblSearch = new Label();
            txtSearchRooms = new TextBox();
            btnClearSearchRooms = new Button();
            dgvRooms = new DataGridView();
            colOverview = new DataGridViewTextBoxColumn();
            colInclusions = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewCellStyle headerCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle defaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudBedCount).BeginInit();
            pnlRight.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(238, 236, 203);
            pnlLeft.Controls.Add(lblRoomType);
            pnlLeft.Controls.Add(cmbRoomType);
            pnlLeft.Controls.Add(lblRoomRate);
            pnlLeft.Controls.Add(txtRoomRate);
            pnlLeft.Controls.Add(lblBedType);
            pnlLeft.Controls.Add(cmbBedType);
            pnlLeft.Controls.Add(lblBedCount);
            pnlLeft.Controls.Add(nudBedCount);
            pnlLeft.Controls.Add(lblCapacity);
            pnlLeft.Controls.Add(txtCapacity);
            pnlLeft.Controls.Add(btnAddRoom);
            pnlLeft.Controls.Add(btnEditRoom);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(300, 720);
            pnlLeft.TabIndex = 0;
            // 
            // lblRoomType
            // 
            lblRoomType.AutoSize = true;
            lblRoomType.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblRoomType.ForeColor = Color.FromArgb(40, 40, 40);
            lblRoomType.Location = new Point(22, 26);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(73, 17);
            lblRoomType.TabIndex = 0;
            lblRoomType.Text = "Room Type:";
            // 
            // cmbRoomType
            // 
            cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomType.FlatStyle = FlatStyle.Flat;
            cmbRoomType.Font = new Font("Segoe UI", 10F);
            cmbRoomType.FormattingEnabled = true;
            cmbRoomType.Items.AddRange(new object[] { "Single", "Deluxe", "Suite" });
            cmbRoomType.Location = new Point(22, 48);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(254, 25);
            cmbRoomType.TabIndex = 1;
            // 
            // lblRoomRate
            // 
            lblRoomRate.AutoSize = true;
            lblRoomRate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblRoomRate.ForeColor = Color.FromArgb(40, 40, 40);
            lblRoomRate.Location = new Point(22, 88);
            lblRoomRate.Name = "lblRoomRate";
            lblRoomRate.Size = new Size(71, 17);
            lblRoomRate.TabIndex = 2;
            lblRoomRate.Text = "Room Rate:";
            // 
            // txtRoomRate
            // 
            txtRoomRate.BorderStyle = BorderStyle.FixedSingle;
            txtRoomRate.Font = new Font("Segoe UI", 10F);
            txtRoomRate.Location = new Point(22, 110);
            txtRoomRate.Name = "txtRoomRate";
            txtRoomRate.Size = new Size(254, 25);
            txtRoomRate.TabIndex = 3;
            txtRoomRate.Text = "2500.00";
            // 
            // lblBedType
            // 
            lblBedType.AutoSize = true;
            lblBedType.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblBedType.ForeColor = Color.FromArgb(40, 40, 40);
            lblBedType.Location = new Point(22, 150);
            lblBedType.Name = "lblBedType";
            lblBedType.Size = new Size(61, 17);
            lblBedType.TabIndex = 4;
            lblBedType.Text = "Bed Type:";
            // 
            // cmbBedType
            // 
            cmbBedType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBedType.FlatStyle = FlatStyle.Flat;
            cmbBedType.Font = new Font("Segoe UI", 10F);
            cmbBedType.FormattingEnabled = true;
            cmbBedType.Items.AddRange(new object[] { "Single Bed", "Queen Bed", "King Bed" });
            cmbBedType.Location = new Point(22, 172);
            cmbBedType.Name = "cmbBedType";
            cmbBedType.Size = new Size(254, 25);
            cmbBedType.TabIndex = 5;
            // 
            // lblBedCount
            // 
            lblBedCount.AutoSize = true;
            lblBedCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblBedCount.ForeColor = Color.FromArgb(40, 40, 40);
            lblBedCount.Location = new Point(22, 212);
            lblBedCount.Name = "lblBedCount";
            lblBedCount.Size = new Size(88, 17);
            lblBedCount.TabIndex = 6;
            lblBedCount.Text = "Beds (Max 2):";
            // 
            // nudBedCount
            // 
            nudBedCount.BorderStyle = BorderStyle.FixedSingle;
            nudBedCount.Font = new Font("Segoe UI", 10F);
            nudBedCount.Location = new Point(22, 234);
            nudBedCount.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            nudBedCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudBedCount.Name = "nudBedCount";
            nudBedCount.Size = new Size(118, 25);
            nudBedCount.TabIndex = 7;
            nudBedCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCapacity
            // 
            lblCapacity.AutoSize = true;
            lblCapacity.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblCapacity.ForeColor = Color.FromArgb(40, 40, 40);
            lblCapacity.Location = new Point(154, 212);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.Size = new Size(97, 17);
            lblCapacity.TabIndex = 8;
            lblCapacity.Text = "Guest Capacity:";
            // 
            // txtCapacity
            // 
            txtCapacity.BackColor = Color.FromArgb(245, 245, 240);
            txtCapacity.BorderStyle = BorderStyle.FixedSingle;
            txtCapacity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtCapacity.Location = new Point(154, 234);
            txtCapacity.Name = "txtCapacity";
            txtCapacity.ReadOnly = true;
            txtCapacity.Size = new Size(122, 25);
            txtCapacity.TabIndex = 9;
            txtCapacity.TabStop = false;
            txtCapacity.Text = "1 Guest";
            // 
            // btnAddRoom
            // 
            btnAddRoom.BackColor = Color.FromArgb(184, 172, 102);
            btnAddRoom.Cursor = Cursors.Hand;
            btnAddRoom.FlatAppearance.BorderSize = 0;
            btnAddRoom.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 150, 85);
            btnAddRoom.FlatStyle = FlatStyle.Flat;
            btnAddRoom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddRoom.ForeColor = Color.White;
            btnAddRoom.Location = new Point(22, 290);
            btnAddRoom.Name = "btnAddRoom";
            btnAddRoom.Size = new Size(120, 38);
            btnAddRoom.TabIndex = 10;
            btnAddRoom.Text = "Add Room";
            btnAddRoom.UseVisualStyleBackColor = false;
            btnAddRoom.Click += btnAddRoom_Click_1;
            // 
            // btnEditRoom
            // 
            btnEditRoom.BackColor = Color.FromArgb(184, 172, 102);
            btnEditRoom.Cursor = Cursors.Hand;
            btnEditRoom.FlatAppearance.BorderSize = 0;
            btnEditRoom.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 150, 85);
            btnEditRoom.FlatStyle = FlatStyle.Flat;
            btnEditRoom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEditRoom.ForeColor = Color.White;
            btnEditRoom.Location = new Point(156, 290);
            btnEditRoom.Name = "btnEditRoom";
            btnEditRoom.Size = new Size(120, 38);
            btnEditRoom.TabIndex = 11;
            btnEditRoom.Text = "Edit Room";
            btnEditRoom.UseVisualStyleBackColor = false;
            btnEditRoom.Click += btnEditRoom_Click_1;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(dgvRooms);
            pnlRight.Controls.Add(pnlHeader);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(300, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(920, 720);
            pnlRight.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(195, 198, 202);
            pnlHeader.Controls.Add(lblInventoryTitle);
            pnlHeader.Controls.Add(lblSearch);
            pnlHeader.Controls.Add(txtSearchRooms);
            pnlHeader.Controls.Add(btnClearSearchRooms);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(920, 44);
            pnlHeader.TabIndex = 0;
            // 
            // lblInventoryTitle
            // 
            lblInventoryTitle.AutoSize = true;
            lblInventoryTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblInventoryTitle.ForeColor = Color.FromArgb(20, 26, 40);
            lblInventoryTitle.Location = new Point(14, 11);
            lblInventoryTitle.Name = "lblInventoryTitle";
            lblInventoryTitle.Size = new Size(158, 20);
            lblInventoryTitle.TabIndex = 0;
            lblInventoryTitle.Text = "Room Inventory List";
            // 
            // lblSearch
            // 
            lblSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(20, 26, 40);
            lblSearch.Location = new Point(544, 13);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(47, 15);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search:";
            // 
            // txtSearchRooms
            // 
            txtSearchRooms.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearchRooms.BorderStyle = BorderStyle.FixedSingle;
            txtSearchRooms.Font = new Font("Segoe UI", 9.5F);
            txtSearchRooms.Location = new Point(602, 9);
            txtSearchRooms.Name = "txtSearchRooms";
            txtSearchRooms.PlaceholderText = "Room #, type, status...";
            txtSearchRooms.Size = new Size(230, 24);
            txtSearchRooms.TabIndex = 2;
            // 
            // btnClearSearchRooms
            // 
            btnClearSearchRooms.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearSearchRooms.BackColor = Color.FromArgb(184, 172, 102);
            btnClearSearchRooms.Cursor = Cursors.Hand;
            btnClearSearchRooms.FlatAppearance.BorderSize = 0;
            btnClearSearchRooms.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 150, 85);
            btnClearSearchRooms.FlatStyle = FlatStyle.Flat;
            btnClearSearchRooms.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearSearchRooms.ForeColor = Color.White;
            btnClearSearchRooms.Location = new Point(840, 9);
            btnClearSearchRooms.Name = "btnClearSearchRooms";
            btnClearSearchRooms.Size = new Size(65, 26);
            btnClearSearchRooms.TabIndex = 3;
            btnClearSearchRooms.Text = "Clear";
            btnClearSearchRooms.UseVisualStyleBackColor = false;
            // 
            // dgvRooms
            // 
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.AllowUserToDeleteRows = false;
            dgvRooms.AllowUserToResizeColumns = false;
            dgvRooms.AllowUserToResizeRows = false;
            altCellStyle.BackColor = Color.FromArgb(250, 250, 246);
            altCellStyle.SelectionBackColor = Color.FromArgb(238, 236, 203);
            altCellStyle.SelectionForeColor = Color.FromArgb(20, 26, 40);
            dgvRooms.AlternatingRowsDefaultCellStyle = altCellStyle;
            dgvRooms.AutoGenerateColumns = false;
            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.BackgroundColor = Color.FromArgb(245, 246, 248);
            dgvRooms.BorderStyle = BorderStyle.None;
            dgvRooms.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRooms.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerCellStyle.BackColor = Color.FromArgb(20, 26, 40);
            headerCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerCellStyle.ForeColor = Color.White;
            headerCellStyle.SelectionBackColor = Color.FromArgb(20, 26, 40);
            headerCellStyle.SelectionForeColor = Color.White;
            headerCellStyle.WrapMode = DataGridViewTriState.True;
            dgvRooms.ColumnHeadersDefaultCellStyle = headerCellStyle;
            dgvRooms.ColumnHeadersHeight = 38;
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRooms.Columns.AddRange(new DataGridViewColumn[] { colOverview, colInclusions, colPrice });
            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = Color.White;
            defaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            defaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            defaultCellStyle.SelectionBackColor = Color.FromArgb(238, 236, 203);
            defaultCellStyle.SelectionForeColor = Color.FromArgb(20, 26, 40);
            defaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvRooms.DefaultCellStyle = defaultCellStyle;
            dgvRooms.Dock = DockStyle.Fill;
            dgvRooms.EnableHeadersVisualStyles = false;
            dgvRooms.GridColor = Color.FromArgb(222, 226, 232);
            dgvRooms.Location = new Point(0, 44);
            dgvRooms.MultiSelect = false;
            dgvRooms.Name = "dgvRooms";
            dgvRooms.ReadOnly = true;
            dgvRooms.RowHeadersVisible = false;
            dgvRooms.RowTemplate.Height = 185;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.Size = new Size(920, 676);
            dgvRooms.TabIndex = 1;
            // 
            // colOverview
            // 
            colOverview.FillWeight = 44F;
            colOverview.HeaderText = "Room Type & Facilities";
            colOverview.Name = "colOverview";
            colOverview.ReadOnly = true;
            colOverview.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colInclusions
            // 
            colInclusions.FillWeight = 37F;
            colInclusions.HeaderText = "Recommended Configuration & Inclusions";
            colInclusions.Name = "colInclusions";
            colInclusions.ReadOnly = true;
            colInclusions.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPrice
            // 
            colPrice.FillWeight = 19F;
            colPrice.HeaderText = "Price per Night";
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // RoomMaintenanceForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(238, 236, 203);
            ClientSize = new Size(1220, 720);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RoomMaintenanceForm";
            Text = "RoomMaintenanceForm";
            Load += DesignRoomMaintenanceForm_Load_1;
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudBedCount).EndInit();
            pnlRight.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeft;
        private Label lblRoomType;
        private ComboBox cmbRoomType;
        private Label lblRoomRate;
        private TextBox txtRoomRate;
        private Label lblBedType;
        private ComboBox cmbBedType;
        private Label lblBedCount;
        private NumericUpDown nudBedCount;
        private Label lblCapacity;
        private TextBox txtCapacity;
        private Button btnAddRoom;
        private Button btnEditRoom;
        private Panel pnlRight;
        private Panel pnlHeader;
        private Label lblInventoryTitle;
        private Label lblSearch;
        private TextBox txtSearchRooms;
        private Button btnClearSearchRooms;
        private DataGridView dgvRooms;
        private DataGridViewTextBoxColumn colOverview;
        private DataGridViewTextBoxColumn colInclusions;
        private DataGridViewTextBoxColumn colPrice;
    }
}