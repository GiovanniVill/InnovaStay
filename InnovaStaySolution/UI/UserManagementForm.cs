using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class UserManagementForm : Form
    {
        private readonly UserController _userController;
        private int _selectedUserId = 0;
        private List<UserModel> _allUsers = new List<UserModel>();

        public UserManagementForm()
        {
            InitializeComponent();
            _userController = new UserController();
        }

        private void UserManagementForm_Load(object sender, EventArgs e)
        {
            ApplyUserManagementDesign();
            HookGridEvents();
            RefreshGridAndInputs();
        }

        private void ApplySearchFilter()
        {
            if (dgvUsers == null) return;

            string query = _txtSearch?.Text.Trim().ToLower() ?? "";

            if (string.IsNullOrEmpty(query))
            {
                dgvUsers.DataSource = null;
                dgvUsers.DataSource = _allUsers;
            }
            else
            {
                var filtered = _allUsers.Where(u =>
                    (!string.IsNullOrEmpty(u.FullName) && u.FullName.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(u.Username) && u.Username.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(u.Role) && u.Role.ToLower().Contains(query))
                ).ToList();

                dgvUsers.DataSource = null;
                dgvUsers.DataSource = filtered;
            }

            FormatGridColumnsDesign();
        }

        private void HookGridEvents()
        {
            if (dgvUsers != null)
            {
                dgvUsers.MouseDown += (s, e) =>
                {
                    var hit = dgvUsers.HitTest(e.X, e.Y);
                    if (hit.Type == DataGridViewHitTestType.None)
                    {
                        ResetForm();
                    }
                };
            }
        }

        private void ResetForm()
        {
            _selectedUserId = 0;
            if (txtFullName != null) txtFullName.Clear();
            if (txtUsername != null) txtUsername.Clear();
            if (txtPassword != null) txtPassword.Clear();
            if (cmbRole != null && cmbRole.Items.Count > 1) cmbRole.SelectedIndex = 1;

            if (btnAddUser != null) btnAddUser.Enabled = true;
            if (btnUpdateUser != null) btnUpdateUser.Enabled = false;
            if (btnDeleteUser != null) btnDeleteUser.Enabled = false;

            if (dgvUsers != null) dgvUsers.ClearSelection();
        }

        private void RefreshGridAndInputs()
        {
            _allUsers = _userController.GetAllUsers() ?? new List<UserModel>();
            ApplySearchFilter();
            ResetForm();
        }

        public void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvUsers == null) return;

            var row = dgvUsers.Rows[e.RowIndex];
            var selectedUser = row.DataBoundItem as UserModel;
            _selectedUserId = selectedUser?.UserID ?? Convert.ToInt32(row.Cells["UserID"].Value);

            if (txtFullName != null) txtFullName.Text = selectedUser?.FullName ?? row.Cells["FullName"]?.Value?.ToString() ?? "";
            if (txtUsername != null) txtUsername.Text = selectedUser?.Username ?? row.Cells["Username"]?.Value?.ToString() ?? "";
            if (txtPassword != null) txtPassword.Text = "";

            if (cmbRole != null)
            {
                string r = selectedUser?.Role ?? row.Cells["Role"]?.Value?.ToString() ?? "";
                cmbRole.SelectedItem = r.Replace(" ", "");
            }

            if (btnAddUser != null) btnAddUser.Enabled = false;
            if (btnUpdateUser != null) btnUpdateUser.Enabled = true;
            if (btnDeleteUser != null) btnDeleteUser.Enabled = true;
        }

        public void btnAddUser_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName?.Text.Trim() ?? "";
            string username = txtUsername?.Text.Trim() ?? "";
            string password = txtPassword?.Text.Trim() ?? "";
            string role = cmbRole?.SelectedItem?.ToString() ?? "FrontDesk";

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Full Name, Username, and Password are required to create a new user account.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var (success, errorMsg) = _userController.AddUser(username, password, fullName, role, "Active");

            if (success)
            {
                MessageBox.Show("User account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshGridAndInputs();
            }
            else
            {
                MessageBox.Show(errorMsg, "Error Creating User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void btnUpdateUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers == null || dgvUsers.SelectedRows.Count == 0 || _selectedUserId <= 0)
            {
                MessageBox.Show("Please select a user from the table to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvUsers.SelectedRows[0];
            var selectedUser = row.DataBoundItem as UserModel;

            int userId = selectedUser?.UserID ?? _selectedUserId;
            string username = selectedUser?.Username ?? row.Cells["Username"]?.Value?.ToString() ?? "";
            string role = selectedUser?.Role ?? row.Cells["Role"]?.Value?.ToString() ?? "FrontDesk";

            using var editModal = new EditUserForm(userId, username, role);
            if (editModal.ShowDialog(this) == DialogResult.OK)
            {
                RefreshGridAndInputs();
            }
        }

        public void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Please select a user from the table to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string user = txtUsername?.Text ?? "this user";
            var confirm = MessageBox.Show($"Are you sure you want to delete user account '{user}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                var (success, errorMsg) = _userController.DeleteUser(_selectedUserId);

                if (success)
                {
                    MessageBox.Show("User deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGridAndInputs();
                }
                else
                {
                    MessageBox.Show(errorMsg, "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void btnClearUser_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}