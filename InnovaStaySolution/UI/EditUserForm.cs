using System;
using System.Windows.Forms;
using BusinessLogic.Controller;

namespace UI
{
    public partial class EditUserForm : Form
    {
        private readonly UserController _userController;
        private readonly int _userId;

        public EditUserForm(int userId, string username, string role)
        {
            InitializeComponent();

            _userController = new UserController();
            _userId = userId;

            txtUserId.Text = userId.ToString();
            txtUsername.Text = username;

            string normalizedRole = role.Replace(" ", "");
            cmbRole.SelectedItem = cmbRole.Items.Contains(normalizedRole) ? normalizedRole : "FrontDesk";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string newPassword = txtPassword.Text.Trim();
            string role = cmbRole.SelectedItem?.ToString() ?? "Front Desk";

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Username cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var (success, errorMsg) = _userController.UpdateUser(_userId, username, username, role, "Active", newPassword);

            if (success)
            {
                MessageBox.Show("User account updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(errorMsg, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}