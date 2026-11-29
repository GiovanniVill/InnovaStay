using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using BusinessLogic.Repository;

namespace UI
{
    public partial class GuestManagementForm : Form
    {
        private const string ViewColumnName = "colViewGuest";

        private readonly GuestRepository _guestRepository;
        private Label? _lblHeader;
        private Label? _lblSearchCaption;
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

        private void DgvGuests_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_dgvGuests == null || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (string.Equals(_dgvGuests.Columns[e.ColumnIndex].Name, ViewColumnName, StringComparison.OrdinalIgnoreCase))
            {
                OpenGuestInfoForRow(_dgvGuests.Rows[e.RowIndex]);
            }
        }

        private void BindInventoryControls()
        {
            _txtSearch ??= FindControlRecursive<TextBox>(this);
            _dgvGuests ??= FindControlRecursive<DataGridView>(this);

            foreach (var lbl in FindAllControlsRecursive<Label>(this))
            {
                if (_lblHeader == null && lbl.Font.Size >= 11f)
                {
                    _lblHeader = lbl;
                }
                else if (_lblSearchCaption == null && lbl != _lblHeader)
                {
                    _lblSearchCaption = lbl;
                }
            }

            foreach (var btn in FindAllControlsRecursive<Button>(this))
            {
                if (_btnRefresh == null &&
                    (string.Equals(btn.Name, "btnRefresh", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(btn.Text?.Trim(), "Refresh", StringComparison.OrdinalIgnoreCase)))
                {
                    _btnRefresh = btn;
                }
            }

            if (_lblHeader != null)
            {
                _lblHeader.Text = "Guest Inventory";
            }

            if (_btnRefresh != null && _btnRefresh.Parent != null)
            {
                Control topBar = _btnRefresh.Parent;
                _btnRefresh.Left = topBar.ClientSize.Width - _btnRefresh.Width - 16;

                if (_txtSearch != null)
                {
                    _txtSearch.Width = 190;
                    _txtSearch.Left = _btnRefresh.Left - _txtSearch.Width - 10;

                    if (_lblSearchCaption != null)
                    {
                        _lblSearchCaption.AutoSize = true;
                        _lblSearchCaption.Text = "Search:";
                        _lblSearchCaption.Left = _txtSearch.Left - _lblSearchCaption.Width - 6;
                    }
                }

                _btnRefresh.Click -= BtnRefresh_Click;
                _btnRefresh.Click += BtnRefresh_Click;
            }

            if (_dgvGuests != null)
            {
                _dgvGuests.ReadOnly = true;
                _dgvGuests.MultiSelect = false;
                _dgvGuests.AllowUserToAddRows = false;
                _dgvGuests.AllowUserToDeleteRows = false;
                _dgvGuests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                _dgvGuests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                _dgvGuests.RowHeadersVisible = false;
                _dgvGuests.BackgroundColor = Color.FromArgb(245, 243, 232);
                _dgvGuests.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 22, 33);
                _dgvGuests.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                _dgvGuests.EnableHeadersVisualStyles = false;

                _dgvGuests.CellContentClick -= DgvGuests_CellContentClick;
                _dgvGuests.CellContentClick += DgvGuests_CellContentClick;
            }
        }

        private void EnsureViewButtonColumn()
        {
            if (_dgvGuests == null)
                return;

            if (_dgvGuests.Columns[ViewColumnName] is DataGridViewButtonColumn existingCol)
            {
                existingCol.DisplayIndex = _dgvGuests.Columns.Count - 1;
                return;
            }

            var btnCol = new DataGridViewButtonColumn
            {
                Name = ViewColumnName,
                HeaderText = "Action",
                Text = "View",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                Width = 85,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            btnCol.DefaultCellStyle.BackColor = Color.FromArgb(184, 172, 102);
            btnCol.DefaultCellStyle.ForeColor = Color.White;
            btnCol.DefaultCellStyle.SelectionBackColor = Color.FromArgb(145, 134, 75);
            btnCol.DefaultCellStyle.SelectionForeColor = Color.White;

            _dgvGuests.Columns.Add(btnCol);
            btnCol.DisplayIndex = _dgvGuests.Columns.Count - 1;
        }

        private void OpenGuestInfoForRow(DataGridViewRow row)
        {
            if (row.IsNewRow)
                return;

            string guestId = GetCellString(row, "Guest ID", "guest_id", "GuestId");
            string fullName = GetCellString(row, "Guest Name", "FullName");
            string contact = GetCellString(row, "Contact", "phone_number", "PhoneNumber");
            string email = GetCellString(row, "Email", "email");
            string address = GetCellString(row, "Address", "address");
            string age = GetCellString(row, "Age", "age");
            string dob = GetCellString(row, "Date of Birth", "date_of_birth", "DateOfBirth");
            string totalStays = GetCellString(row, "Total Stays");
            string room = GetCellString(row, "Room", "room_number", "RoomNumber");
            string roomType = GetCellString(row, "Room Type", "room_type", "RoomType");
            string checkIn = GetCellString(row, "Check-In", "CheckInDate");
            string checkOut = GetCellString(row, "Check-Out", "CheckOutDate");
            string total = GetCellString(row, "Total", "TotalAmount");
            string status = GetCellString(row, "Status", "status");

            string staysText = string.IsNullOrWhiteSpace(totalStays) ? "0 stays" : $"{totalStays} stay(s)";
            string paymentInfo = $"Inventory Summary • {staysText}";

            using var infoForm = new GuestInfo(
                guestId: guestId,
                fullName: fullName,
                address: address,
                email: email,
                contact: contact,
                age: age,
                dateOfBirth: dob,
                room: room,
                roomType: roomType,
                checkIn: checkIn,
                checkOut: checkOut,
                total: total,
                paidOnline: "0.00",
                balance: total,
                paymentInfo: paymentInfo,
                status: status
            );

            infoForm.ShowDialog(this);
        }

        private static string GetCellString(DataGridViewRow row, params string[] candidateNames)
        {
            foreach (string name in candidateNames)
            {
                foreach (DataGridViewColumn col in row.DataGridView!.Columns)
                {
                    if (string.Equals(col.HeaderText, name, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(col.Name, name, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(col.DataPropertyName, name, StringComparison.OrdinalIgnoreCase))
                    {
                        object? val = row.Cells[col.Index].Value;
                        if (val == null || val == DBNull.Value)
                            return string.Empty;

                        return Convert.ToString(val, CultureInfo.CurrentCulture) ?? string.Empty;
                    }
                }
            }

            return string.Empty;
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
                EnsureViewButtonColumn();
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

        private static IEnumerable<T> FindAllControlsRecursive<T>(Control root) where T : Control
        {
            foreach (Control child in root.Controls)
            {
                if (child is T match)
                    yield return match;

                foreach (var nested in FindAllControlsRecursive<T>(child))
                    yield return nested;
            }
        }
    }
}