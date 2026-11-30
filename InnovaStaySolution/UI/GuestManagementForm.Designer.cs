using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class GuestManagementForm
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            this.pnlRightContent = new Panel();
            this.dgvGuests = new DataGridView();
            this.pnlHeaderBar = new Panel();
            this.btnDeleteGuest = new Button();
            this.btnClearSearch = new Button();
            this.txtSearch = new TextBox();
            this.lblSearch = new Label();
            this.lblDirectoryTitle = new Label();
            this.pnlRightContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvGuests).BeginInit();
            this.pnlHeaderBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRightContent
            // 
            this.pnlRightContent.BackColor = Color.FromArgb(195, 198, 202);
            this.pnlRightContent.Controls.Add(this.dgvGuests);
            this.pnlRightContent.Controls.Add(this.pnlHeaderBar);
            this.pnlRightContent.Dock = DockStyle.Fill;
            this.pnlRightContent.Location = new Point(0, 0);
            this.pnlRightContent.Name = "pnlRightContent";
            this.pnlRightContent.Size = new Size(1120, 650);
            this.pnlRightContent.TabIndex = 0;
            // 
            // dgvGuests
            // 
            this.dgvGuests.AllowUserToAddRows = false;
            this.dgvGuests.AllowUserToDeleteRows = false;
            this.dgvGuests.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(250, 250, 246);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(226, 222, 190);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(20, 26, 40);
            this.dgvGuests.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvGuests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGuests.BackgroundColor = Color.White;
            this.dgvGuests.BorderStyle = BorderStyle.None;
            this.dgvGuests.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvGuests.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(20, 26, 40);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(20, 26, 40);
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            this.dgvGuests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvGuests.ColumnHeadersHeight = 38;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(226, 222, 190);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(20, 26, 40);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            this.dgvGuests.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvGuests.Dock = DockStyle.Fill;
            this.dgvGuests.EnableHeadersVisualStyles = false;
            this.dgvGuests.GridColor = Color.FromArgb(230, 233, 236);
            this.dgvGuests.Location = new Point(0, 46);
            this.dgvGuests.MultiSelect = false;
            this.dgvGuests.Name = "dgvGuests";
            this.dgvGuests.ReadOnly = true;
            this.dgvGuests.RowHeadersVisible = false;
            this.dgvGuests.RowTemplate.Height = 36;
            this.dgvGuests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvGuests.Size = new Size(1120, 604);
            this.dgvGuests.TabIndex = 1;
            // 
            // pnlHeaderBar
            // 
            this.pnlHeaderBar.BackColor = Color.FromArgb(195, 198, 202);
            this.pnlHeaderBar.Controls.Add(this.btnDeleteGuest);
            this.pnlHeaderBar.Controls.Add(this.btnClearSearch);
            this.pnlHeaderBar.Controls.Add(this.txtSearch);
            this.pnlHeaderBar.Controls.Add(this.lblSearch);
            this.pnlHeaderBar.Controls.Add(this.lblDirectoryTitle);
            this.pnlHeaderBar.Dock = DockStyle.Top;
            this.pnlHeaderBar.Location = new Point(0, 0);
            this.pnlHeaderBar.Name = "pnlHeaderBar";
            this.pnlHeaderBar.Size = new Size(1120, 46);
            this.pnlHeaderBar.TabIndex = 0;
            // 
            // btnDeleteGuest
            // 
            this.btnDeleteGuest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnDeleteGuest.BackColor = Color.FromArgb(180, 55, 45);
            this.btnDeleteGuest.Cursor = Cursors.Hand;
            this.btnDeleteGuest.FlatAppearance.BorderSize = 0;
            this.btnDeleteGuest.FlatStyle = FlatStyle.Flat;
            this.btnDeleteGuest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnDeleteGuest.ForeColor = Color.White;
            this.btnDeleteGuest.Location = new Point(961, 10);
            this.btnDeleteGuest.Name = "btnDeleteGuest";
            this.btnDeleteGuest.Size = new Size(72, 26);
            this.btnDeleteGuest.TabIndex = 4;
            this.btnDeleteGuest.Text = "Delete";
            this.btnDeleteGuest.UseVisualStyleBackColor = false;
            this.btnDeleteGuest.Click += new EventHandler(this.btnDeleteGuest_Click);
            // 
            // btnClearSearch
            // 
            this.btnClearSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnClearSearch.BackColor = Color.FromArgb(184, 172, 102);
            this.btnClearSearch.Cursor = Cursors.Hand;
            this.btnClearSearch.FlatAppearance.BorderSize = 0;
            this.btnClearSearch.FlatStyle = FlatStyle.Flat;
            this.btnClearSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnClearSearch.ForeColor = Color.White;
            this.btnClearSearch.Location = new Point(1039, 10);
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Size = new Size(65, 26);
            this.btnClearSearch.TabIndex = 3;
            this.btnClearSearch.Text = "Refresh";
            this.btnClearSearch.UseVisualStyleBackColor = false;
            this.btnClearSearch.Click += new EventHandler(this.btnClearSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.txtSearch.BorderStyle = BorderStyle.FixedSingle;
            this.txtSearch.Font = new Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new Point(725, 10);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new Size(230, 24);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblSearch.ForeColor = Color.FromArgb(20, 26, 40);
            this.lblSearch.Location = new Point(669, 14);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new Size(48, 15);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Search:";
            // 
            // lblDirectoryTitle
            // 
            this.lblDirectoryTitle.AutoSize = true;
            this.lblDirectoryTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            this.lblDirectoryTitle.ForeColor = Color.FromArgb(20, 26, 40);
            this.lblDirectoryTitle.Location = new Point(16, 12);
            this.lblDirectoryTitle.Name = "lblDirectoryTitle";
            this.lblDirectoryTitle.Size = new Size(198, 21);
            this.lblDirectoryTitle.TabIndex = 0;
            this.lblDirectoryTitle.Text = "Reserved Guests Directory";
            // 
            // GuestManagementForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(238, 236, 203);
            this.ClientSize = new Size(1120, 650);
            this.Controls.Add(this.pnlRightContent);
            this.Font = new Font("Segoe UI", 9.5F);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "GuestManagementForm";
            this.Text = "Reserved Guests";
            this.Load += new EventHandler(this.GuestManagementForm_Load);
            this.pnlRightContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.dgvGuests).EndInit();
            this.pnlHeaderBar.ResumeLayout(false);
            this.pnlHeaderBar.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Panel pnlRightContent;
        private Panel pnlHeaderBar;
        private Label lblDirectoryTitle;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnDeleteGuest;
        private Button btnClearSearch;
        private DataGridView dgvGuests;
    }
}