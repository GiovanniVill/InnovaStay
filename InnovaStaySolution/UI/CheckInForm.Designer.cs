namespace UI
{
    partial class CheckInForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTitle = new Label();
            dgvCheckIn = new DataGridView();
            btnConfirmCheckIn = new Button();
            btnClose = new Button();
            colGuest = new DataGridViewTextBoxColumn();
            colRoom = new DataGridViewTextBoxColumn();
            colType = new DataGridViewTextBoxColumn();
            colCheckIn = new DataGridViewTextBoxColumn();
            colCheckOut = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colRoomId = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvCheckIn).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(20, 26, 40);
            lblTitle.Location = new Point(25, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(254, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Process Guest Check-In";
            // 
            // dgvCheckIn
            // 
            dgvCheckIn.AllowUserToAddRows = false;
            dgvCheckIn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCheckIn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCheckIn.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(20, 26, 40);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCheckIn.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCheckIn.ColumnHeadersHeight = 36;
            dgvCheckIn.Columns.AddRange(new DataGridViewColumn[] { colGuest, colRoom, colType, colCheckIn, colCheckOut, colTotal, colStatus, colRoomId });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(46, 125, 50);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCheckIn.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCheckIn.EnableHeadersVisualStyles = false;
            dgvCheckIn.Location = new Point(25, 70);
            dgvCheckIn.MultiSelect = false;
            dgvCheckIn.Name = "dgvCheckIn";
            dgvCheckIn.ReadOnly = true;
            dgvCheckIn.RowHeadersVisible = false;
            dgvCheckIn.RowTemplate.Height = 32;
            dgvCheckIn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCheckIn.Size = new Size(1035, 480);
            dgvCheckIn.TabIndex = 1;
            // 
            // btnConfirmCheckIn
            // 
            btnConfirmCheckIn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnConfirmCheckIn.BackColor = Color.FromArgb(46, 125, 50);
            btnConfirmCheckIn.Cursor = Cursors.Hand;
            btnConfirmCheckIn.FlatAppearance.BorderSize = 0;
            btnConfirmCheckIn.FlatStyle = FlatStyle.Flat;
            btnConfirmCheckIn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirmCheckIn.ForeColor = Color.White;
            btnConfirmCheckIn.Location = new Point(780, 565);
            btnConfirmCheckIn.Name = "btnConfirmCheckIn";
            btnConfirmCheckIn.Size = new Size(160, 36);
            btnConfirmCheckIn.TabIndex = 2;
            btnConfirmCheckIn.Text = "Confirm Check-In";
            btnConfirmCheckIn.UseVisualStyleBackColor = false;
            btnConfirmCheckIn.Click += btnConfirmCheckIn_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.BackColor = Color.White;
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F);
            btnClose.ForeColor = Color.FromArgb(20, 26, 40);
            btnClose.Location = new Point(950, 565);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 36);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // colGuest
            // 
            colGuest.FillWeight = 130F;
            colGuest.HeaderText = "Guest Name";
            colGuest.Name = "colGuest";
            colGuest.ReadOnly = true;
            // 
            // colRoom
            // 
            colRoom.FillWeight = 60F;
            colRoom.HeaderText = "Room #";
            colRoom.Name = "colRoom";
            colRoom.ReadOnly = true;
            // 
            // colType
            // 
            colType.FillWeight = 80F;
            colType.HeaderText = "Room Type";
            colType.Name = "colType";
            colType.ReadOnly = true;
            // 
            // colCheckIn
            // 
            colCheckIn.FillWeight = 85F;
            colCheckIn.HeaderText = "Check-In Date";
            colCheckIn.Name = "colCheckIn";
            colCheckIn.ReadOnly = true;
            // 
            // colCheckOut
            // 
            colCheckOut.FillWeight = 85F;
            colCheckOut.HeaderText = "Check-Out Date";
            colCheckOut.Name = "colCheckOut";
            colCheckOut.ReadOnly = true;
            // 
            // colTotal
            // 
            colTotal.FillWeight = 85F;
            colTotal.HeaderText = "Total Amount";
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 75F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colRoomId
            // 
            colRoomId.HeaderText = "RoomId";
            colRoomId.Name = "colRoomId";
            colRoomId.ReadOnly = true;
            colRoomId.Visible = false;
            // 
            // CheckInForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1100, 650);
            Controls.Add(btnClose);
            Controls.Add(btnConfirmCheckIn);
            Controls.Add(dgvCheckIn);
            Controls.Add(lblTitle);
            Name = "CheckInForm";
            Text = "Process Check-In";
            Load += CheckInForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCheckIn).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvCheckIn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colResId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGuest;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCheckIn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCheckOut;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoomId;
        private System.Windows.Forms.Button btnConfirmCheckIn;
        private System.Windows.Forms.Button btnClose;
    }
}