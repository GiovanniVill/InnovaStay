using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class UserManagementForm
    {
        private System.ComponentModel.IContainer components = null;

        // InnovaStay Theme Colors
        private static readonly Color OliveGold = Color.FromArgb(184, 172, 102);
        private static readonly Color OliveHover = Color.FromArgb(160, 150, 85);
        private static readonly Color SidebarCream = Color.FromArgb(238, 236, 203);
        private static readonly Color TableHeaderNavy = Color.FromArgb(20, 26, 40);
        private static readonly Color SelectionTan = Color.FromArgb(226, 222, 190);
        private static readonly Color DangerRed = Color.FromArgb(220, 53, 69);
        private static readonly Color DangerHover = Color.FromArgb(200, 35, 51);
        private static readonly Color HeaderGray = Color.FromArgb(195, 198, 202);

        private Panel? _headerPanel;
        private Label? _lblHeaderTitle;
        private Label? _lblSearch;
        private TextBox? _txtSearch;
        private Button? _btnClearSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void ApplyUserManagementDesign()
        {
            BackColor = SidebarCream;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            if (cmbRole != null && cmbRole.Items.Count == 0)
            {
                cmbRole.Items.AddRange(new object[] { "Admin", "FrontDesk" });
            }

            if (panel1 != null)
            {
                panel1.BorderStyle = BorderStyle.None;
                panel1.Dock = DockStyle.Left;
                panel1.BackColor = SidebarCream;

                foreach (Control c in panel1.Controls)
                {
                    string nameLower = c.Name.ToLower();
                    string textLower = c.Text.ToLower();
                    if (nameLower.Contains("status") || textLower == "status")
                    {
                        c.Visible = false;
                    }
                }
            }

            TextBoxBase[] textboxes = { txtFullName, txtUsername, txtPassword };
            foreach (var tb in textboxes)
            {
                if (tb == null) continue;
                tb.Font = new Font("Segoe UI", 10F);
                tb.BorderStyle = BorderStyle.FixedSingle;
            }

            if (txtPassword != null)
            {
                txtPassword.UseSystemPasswordChar = true;
            }

            if (cmbRole != null)
            {
                cmbRole.Font = new Font("Segoe UI", 10F);
                cmbRole.FlatStyle = FlatStyle.Flat;
            }

            Button[] primaryBtns = { btnAddUser, btnUpdateUser, btnClearUser };
            foreach (var btn in primaryBtns)
            {
                if (btn == null) continue;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = OliveGold;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;
                btn.MouseEnter += (s, e) => btn.BackColor = OliveHover;
                btn.MouseLeave += (s, e) => btn.BackColor = OliveGold;
            }

            if (btnDeleteUser != null)
            {
                btnDeleteUser.FlatStyle = FlatStyle.Flat;
                btnDeleteUser.FlatAppearance.BorderSize = 0;
                btnDeleteUser.BackColor = DangerRed;
                btnDeleteUser.ForeColor = Color.White;
                btnDeleteUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                btnDeleteUser.Cursor = Cursors.Hand;
                btnDeleteUser.MouseEnter += (s, e) => btnDeleteUser.BackColor = DangerHover;
                btnDeleteUser.MouseLeave += (s, e) => btnDeleteUser.BackColor = DangerRed;
            }

            if (dgvUsers != null)
            {
                dgvUsers.Dock = DockStyle.Fill;
                dgvUsers.BackgroundColor = Color.White;
                dgvUsers.BorderStyle = BorderStyle.None;
                dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvUsers.GridColor = Color.FromArgb(230, 233, 236);
                dgvUsers.RowHeadersVisible = false;
                dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvUsers.MultiSelect = false;
                dgvUsers.AllowUserToResizeRows = false;
                dgvUsers.RowTemplate.Height = 36;
                dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dgvUsers.EnableHeadersVisualStyles = false;
                dgvUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                dgvUsers.ColumnHeadersHeight = 38;
                dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = TableHeaderNavy;
                dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvUsers.ColumnHeadersDefaultCellStyle.SelectionBackColor = TableHeaderNavy;
                dgvUsers.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
                dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

                dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
                dgvUsers.DefaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
                dgvUsers.DefaultCellStyle.SelectionBackColor = SelectionTan;
                dgvUsers.DefaultCellStyle.SelectionForeColor = TableHeaderNavy;
                dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 246);
                dgvUsers.AlternatingRowsDefaultCellStyle.SelectionBackColor = SelectionTan;
                dgvUsers.AlternatingRowsDefaultCellStyle.SelectionForeColor = TableHeaderNavy;
            }

            BuildTopHeaderAndSearchBar();
        }

        private void BuildTopHeaderAndSearchBar()
        {
            if (dgvUsers == null || _headerPanel != null) return;

            _headerPanel = new Panel
            {
                Name = "pnlUserHeader",
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = HeaderGray
            };

            _lblHeaderTitle = new Label
            {
                Text = "User Accounts List",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = TableHeaderNavy,
                AutoSize = true,
                Location = new Point(14, 11)
            };

            _lblSearch = new Label
            {
                Text = "Search:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = TableHeaderNavy,
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            _txtSearch = new TextBox
            {
                Name = "txtSearchUsersDynamic",
                PlaceholderText = "Username or role...",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Size = new Size(230, 26),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            _btnClearSearch = new Button
            {
                Name = "btnClearSearchUsersDynamic",
                Text = "Clear",
                Size = new Size(65, 26),
                FlatStyle = FlatStyle.Flat,
                BackColor = OliveGold,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            _btnClearSearch.FlatAppearance.BorderSize = 0;
            _btnClearSearch.MouseEnter += (s, e) => _btnClearSearch.BackColor = OliveHover;
            _btnClearSearch.MouseLeave += (s, e) => _btnClearSearch.BackColor = OliveGold;

            int headerW = _headerPanel.Width > 0 ? _headerPanel.Width : 800;
            _btnClearSearch.Location = new Point(headerW - 80, 9);
            _txtSearch.Location = new Point(_btnClearSearch.Left - 238, 9);
            _lblSearch.Location = new Point(_txtSearch.Left - 58, 13);

            _txtSearch.TextChanged += (s, e) => ApplySearchFilter();
            _btnClearSearch.Click += (s, e) =>
            {
                if (_txtSearch != null) _txtSearch.Text = string.Empty;
                ApplySearchFilter();
            };

            _headerPanel.Controls.Add(_lblHeaderTitle);
            _headerPanel.Controls.Add(_lblSearch);
            _headerPanel.Controls.Add(_txtSearch);
            _headerPanel.Controls.Add(_btnClearSearch);

            Controls.Add(_headerPanel);
            _headerPanel.BringToFront();
            dgvUsers.BringToFront();
        }

        private void FormatGridColumnsDesign()
        {
            if (dgvUsers == null || dgvUsers.Columns.Count == 0) return;

            if (dgvUsers.Columns.Contains("UserID"))
                dgvUsers.Columns["UserID"].Visible = false;

            if (dgvUsers.Columns.Contains("FullName"))
            {
                dgvUsers.Columns["FullName"].Visible = true;
                dgvUsers.Columns["FullName"].HeaderText = "Full Name";
            }

            if (dgvUsers.Columns.Contains("IsLocked"))
                dgvUsers.Columns["IsLocked"].Visible = false;

            if (dgvUsers.Columns.Contains("PasswordHash"))
                dgvUsers.Columns["PasswordHash"].Visible = false;

            if (dgvUsers.Columns.Contains("CreatedAt"))
                dgvUsers.Columns["CreatedAt"].DefaultCellStyle.Format = "MM/dd/yyyy hh:mm tt";
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            cmbRole = new ComboBox();
            btnAddUser = new Button();
            btnUpdateUser = new Button();
            btnDeleteUser = new Button();
            btnClearUser = new Button();
            dgvUsers = new DataGridView();
            label4 = new Label();
            label6 = new Label();
            panel1 = new Panel();
            label3 = new Label();
            txtUsername = new MaskedTextBox();
            txtPassword = new MaskedTextBox();
            label1 = new Label();
            txtFullName = new MaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Admin", "FrontDesk" });
            cmbRole.Location = new Point(98, 161);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(220, 28);
            cmbRole.TabIndex = 4;
            // 
            // btnAddUser
            // 
            btnAddUser.Location = new Point(192, 304);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(127, 47);
            btnAddUser.TabIndex = 6;
            btnAddUser.Text = "Add User";
            btnAddUser.UseVisualStyleBackColor = true;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // btnUpdateUser
            // 
            btnUpdateUser.Location = new Point(194, 379);
            btnUpdateUser.Name = "btnUpdateUser";
            btnUpdateUser.Size = new Size(125, 47);
            btnUpdateUser.TabIndex = 7;
            btnUpdateUser.Text = "Update";
            btnUpdateUser.UseVisualStyleBackColor = true;
            btnUpdateUser.Click += btnUpdateUser_Click;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.Location = new Point(192, 452);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(126, 43);
            btnDeleteUser.TabIndex = 8;
            btnDeleteUser.Text = "Delete";
            btnDeleteUser.UseVisualStyleBackColor = true;
            btnDeleteUser.Click += btnDeleteUser_Click;
            // 
            // btnClearUser
            // 
            btnClearUser.Location = new Point(192, 524);
            btnClearUser.Name = "btnClearUser";
            btnClearUser.Size = new Size(125, 43);
            btnClearUser.TabIndex = 9;
            btnClearUser.Text = "Clear";
            btnClearUser.UseVisualStyleBackColor = true;
            btnClearUser.Click += btnClearUser_Click;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Location = new Point(0, 0);
            dgvUsers.Margin = new Padding(0);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(1459, 888);
            dgvUsers.TabIndex = 10;
            dgvUsers.CellClick += dgvUsers_CellClick;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 112);
            label4.Name = "label4";
            label4.Size = new Size(70, 20);
            label4.TabIndex = 13;
            label4.Text = "Password";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 165);
            label6.Name = "label6";
            label6.Size = new Size(39, 20);
            label6.TabIndex = 15;
            label6.Text = "Role";
            // 
            // panel1
            // 
            panel1.Controls.Add(txtFullName);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnClearUser);
            panel1.Controls.Add(btnDeleteUser);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(btnUpdateUser);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnAddUser);
            panel1.Controls.Add(txtUsername);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(cmbRole);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(18, 27, 18, 27);
            panel1.Size = new Size(343, 888);
            panel1.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 59);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 12;
            label3.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(98, 55);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(220, 27);
            txtUsername.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(98, 108);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(220, 27);
            txtPassword.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 219);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 16;
            label1.Text = "Full Name";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(98, 216);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(220, 27);
            txtFullName.TabIndex = 17;
            // 
            // UserManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(1459, 888);
            Controls.Add(panel1);
            Controls.Add(dgvUsers);
            FormBorderStyle = FormBorderStyle.None;
            Name = "UserManagementForm";
            Text = "UserManagementForm";
            Load += UserManagementForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbRole;
        private Button btnAddUser;
        private Button btnUpdateUser;
        private Button btnDeleteUser;
        private Button btnClearUser;
        private DataGridView dgvUsers;
        private Label label4;
        private Label label6;
        private Panel panel1;
        private Label label3;
        private MaskedTextBox txtUsername;
        private MaskedTextBox txtPassword;
        private MaskedTextBox txtFullName;
        private Label label1;
    }
}