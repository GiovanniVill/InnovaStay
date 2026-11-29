using System;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogic.Repository;

namespace UI
{
    public partial class GuestManagementForm : Form
    {
        private readonly GuestRepository _guestRepository;
        private Label? _lblHeader;
        private TextBox? _txtSearch;
        private Button? _btnRefresh;
        private DataGridView? _dgvGuests;

        public GuestManagementForm()
        {
            InitializeComponent();
            _guestRepository = new GuestRepository();
            BindInventoryControls();
            LoadGuestInventory();
        }

        private void GuestManagementForm_Load(object? sender, EventArgs e)
        {
            BindInventoryControls();
            LoadGuestInventory();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadGuestInventory();
        }

        private void btnClearSearch_Click(object? sender, EventArgs e)
        {
            if (_txtSearch != null)
            {
                _txtSearch.Clear();
            }
            LoadGuestInventory();
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadGuestInventory();
        }

        private void BindInventoryControls()
        {
            _lblHeader ??= FindControlRecursive<Label>(this);
            _txtSearch ??= FindControlRecursive<TextBox>(this);
            _btnRefresh ??= FindControlRecursive<Button>(this);
            _dgvGuests ??= FindControlRecursive<DataGridView>(this);

            if (_lblHeader != null)
            {
                _lblHeader.Text = "Guest Inventory";
            }

            if (_btnRefresh != null)
            {
                _btnRefresh.Click -= BtnRefresh_Click;
                _btnRefresh.Click += BtnRefresh_Click;
            }

            if (_dgvGuests != null)
            {
                _dgvGuests.ReadOnly = true;
                _dgvGuests.AllowUserToAddRows = false;
                _dgvGuests.AllowUserToDeleteRows = false;
                _dgvGuests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                _dgvGuests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                _dgvGuests.RowHeadersVisible = false;
                _dgvGuests.BackgroundColor = Color.FromArgb(245, 243, 232);
                _dgvGuests.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 22, 33);
                _dgvGuests.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                _dgvGuests.EnableHeadersVisualStyles = false;
            }
        }

        public void LoadGuestInventory()
        {
            if (_dgvGuests == null)
                return;

            try
            {
                string keyword = _txtSearch?.Text.Trim() ?? string.Empty;
                var data = _guestRepository.GetAllGuestInventory(keyword);

                _dgvGuests.AutoGenerateColumns = true;
                _dgvGuests.DataSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load Guest Inventory: {ex.Message}",
                    "Guest Inventory Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private static T? FindControlRecursive<T>(Control root) where T : Control
        {
            foreach (Control child in root.Controls)
            {
                if (child is T match)
                    return match;

                var nested = FindControlRecursive<T>(child);
                if (nested != null)
                    return nested;
            }

            return null;
        }
    }
}