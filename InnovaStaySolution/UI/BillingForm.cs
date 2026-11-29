using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Microsoft.Data.SqlClient;
using Model;

namespace UI
{
    public sealed partial class BillingForm : Form
    {
        private const string FallbackConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=InnovaStayDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private const decimal StandardReservationFee = 1000.00m;

        private readonly ReservationController _reservationController;
        private readonly List<FolioStayItem> _allStays = new List<FolioStayItem>();
        private List<FolioStayItem> _filteredStays = new List<FolioStayItem>();
        private int? _pendingReservationIdToSelect;
        private bool _isLoadingStays;
        private decimal _currentBalanceDue;

        private sealed class FolioStayItem
        {
            public int ReservationId { get; set; }
            public int GuestId { get; set; }
            public string GuestName { get; set; } = "";
            public string RoomNumber { get; set; } = "";
            public string RoomType { get; set; } = "";
            public string Status { get; set; } = "";
            public DateTime CheckInDate { get; set; }
            public DateTime CheckOutDate { get; set; }
            public decimal RoomCharges { get; set; }

            public string DisplayText =>
                $"#{ReservationId}  •  {GuestName}  •  Room {RoomNumber} ({Status})";
        }

        private sealed class AddOnRow
        {
            public string Description { get; set; } = "";
            public decimal Amount { get; set; }
            public DateTime DateCharged { get; set; }
        }

        public BillingForm()
        {
            InitializeComponent();
            _reservationController = new ReservationController();

            btnSearchGuest.Click += (s, e) => FilterStays();
            txtGuestSearch.TextChanged += (s, e) => FilterStays();
            btnAddFoodLaundry.Click += BtnAddFoodLaundry_Click;
            btnViewAddOns.Click += BtnViewAddOns_Click;
            btnVerifyFee.Click += BtnVerifyFee_Click;
            btnPay.Click += BtnPay_Click;
            btnClose.Click += BtnClose_Click;
            txtPaymentAmount.TextChanged += (s, e) => UpdateChange();
            Load += BillingForm_Load;
        }

        public BillingForm(int reservationId) : this()
        {
            _pendingReservationIdToSelect = reservationId;
        }

        public void LoadStayForCheckOut(int reservationId)
        {
            _pendingReservationIdToSelect = reservationId;
            LoadFolioStays();
            SelectReservationById(reservationId);
        }

        public void LoadReservation(int reservationId) => LoadStayForCheckOut(reservationId);
        public void SelectReservation(int reservationId) => LoadStayForCheckOut(reservationId);

        private void BillingForm_Load(object? sender, EventArgs e)
        {
            if (cmbPaymentMethod.Items.Count > 0 && cmbPaymentMethod.SelectedIndex < 0)
                cmbPaymentMethod.SelectedIndex = 0;

            LoadFolioStays();

            if (_pendingReservationIdToSelect.HasValue && _pendingReservationIdToSelect.Value > 0)
            {
                SelectReservationById(_pendingReservationIdToSelect.Value);
            }
        }

        private void cmbActiveStays_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoadingStays) return;
            RefreshSelectedFolio();
        }

        private void LoadFolioStays()
        {
            _allStays.Clear();
            var recent = _reservationController.GetRecentReservations(500) ?? new List<ReservationModel>();

            foreach (var r in recent.OrderByDescending(x => x.ReservationId))
            {
                if (r == null || r.ReservationId <= 0) continue;

                string st = (r.Status ?? "").Trim();
                if (st.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("Canceled", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("Reserved", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                _allStays.Add(new FolioStayItem
                {
                    ReservationId = r.ReservationId,
                    GuestId = r.GuestId,
                    GuestName = string.IsNullOrWhiteSpace(r.GuestName) ? $"Guest #{r.GuestId}" : r.GuestName.Trim(),
                    RoomNumber = string.IsNullOrWhiteSpace(r.RoomNumber) ? r.RoomId.ToString() : r.RoomNumber.Trim(),
                    RoomType = string.IsNullOrWhiteSpace(r.RoomType) ? "Room" : r.RoomType.Trim(),
                    Status = string.IsNullOrWhiteSpace(st) ? "Checked-Out" : st,
                    CheckInDate = r.CheckInDate,
                    CheckOutDate = r.CheckOutDate,
                    RoomCharges = r.TotalAmount
                });
            }

            FilterStays();
        }

        private void FilterStays()
        {
            _isLoadingStays = true;
            try
            {
                string q = txtGuestSearch.Text.Trim().TrimStart('#').ToLowerInvariant();
                _filteredStays = string.IsNullOrWhiteSpace(q)
                    ? _allStays.ToList()
                    : _allStays.Where(s =>
                        s.ReservationId.ToString().Contains(q) ||
                        s.GuestName.ToLowerInvariant().Contains(q) ||
                        s.RoomNumber.ToLowerInvariant().Contains(q)).ToList();

                cmbActiveStays.DataSource = null;
                cmbActiveStays.DisplayMember = nameof(FolioStayItem.DisplayText);
                cmbActiveStays.ValueMember = nameof(FolioStayItem.ReservationId);
                cmbActiveStays.DataSource = _filteredStays;
            }
            finally
            {
                _isLoadingStays = false;
            }

            RefreshSelectedFolio();
        }

        private void SelectReservationById(int reservationId)
        {
            if (reservationId <= 0) return;

            for (int i = 0; i < _filteredStays.Count; i++)
            {
                if (_filteredStays[i].ReservationId == reservationId)
                {
                    cmbActiveStays.SelectedIndex = i;
                    RefreshSelectedFolio();
                    return;
                }
            }
        }

        private FolioStayItem? GetCurrentStay()
        {
            if (cmbActiveStays.SelectedItem is FolioStayItem item)
                return item;

            if (_pendingReservationIdToSelect.HasValue)
                return _filteredStays.FirstOrDefault(s => s.ReservationId == _pendingReservationIdToSelect.Value);

            return _filteredStays.FirstOrDefault();
        }

        private List<AddOnRow> LoadAddOns(int reservationId)
        {
            var rows = new List<AddOnRow>();
            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();
                using var cmd = new SqlCommand(
                    "SELECT * FROM dbo.tbl_RoomCharges WHERE ReservationId = @ResId OR reservation_id = @ResId;",
                    conn);
                cmd.Parameters.Add("@ResId", SqlDbType.Int).Value = reservationId;
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    rows.Add(new AddOnRow
                    {
                        Description = ReadFirstString(reader, "Description", "description", "ChargeDescription", "charge_description") ?? "Add-on Charge",
                        Amount = ReadFirstDecimal(reader, "Amount", "amount", "Price", "price"),
                        DateCharged = ReadFirstDate(reader, "DateCharged", "date_charged", "CreatedAt", "created_at") ?? DateTime.Now
                    });
                }
            }
            catch
            {
                // Ignore if tbl_RoomCharges schema differs
            }
            return rows;
        }

        private decimal LoadTotalPaid(int reservationId)
        {
            decimal paid = 0m;
            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();
                using var cmd = new SqlCommand(
                    "SELECT * FROM dbo.tbl_Payments WHERE ReservationId = @ResId OR reservation_id = @ResId;",
                    conn);
                cmd.Parameters.Add("@ResId", SqlDbType.Int).Value = reservationId;
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    paid += ReadFirstDecimal(reader, "Amount", "amount", "AmountPaid", "amount_paid");
                }
            }
            catch
            {
                // Ignore if tbl_Payments schema differs
            }
            return paid;
        }

        private void RefreshSelectedFolio()
        {
            var stay = GetCurrentStay();
            if (stay == null)
            {
                _currentBalanceDue = 0m;
                lblResIdValue.Text = "-";
                lblGuestValue.Text = "-";
                lblRoomValue.Text = "-";
                lblStayValue.Text = "0 night(s)";
                lblCheckInValue.Text = "-";
                lblCheckOutValue.Text = "-";
                lblStatusValue.Text = "-";
                lblRoomRateVal.Text = "0.00";
                lblRoomQtyVal.Text = "0";
                lblRoomAmountVal.Text = "0.00";
                lblOtherRateVal.Text = "0.00";
                lblOtherQtyVal.Text = "0";
                lblOtherAmountVal.Text = "0.00";
                lblBalanceDue.Text = "PHP 0.00";
                lblAmountDueValue.Text = "PHP 0.00";
                lblFeeStatusLine.Text = $"Fee: PHP {StandardReservationFee:N2}  |  Paid: PHP 0.00  |  Awaiting Verification";
                txtPaymentAmount.Text = "0.00";
                UpdateChange();
                return;
            }

            double totalHours = Math.Max(1, (stay.CheckOutDate - stay.CheckInDate).TotalHours);
            int nights = Math.Max(1, (int)Math.Ceiling(totalHours / 24.0));
            decimal nightlyRate = nights > 0 ? Math.Round(stay.RoomCharges / nights, 2) : stay.RoomCharges;

            var addOns = LoadAddOns(stay.ReservationId);
            decimal otherTotal = addOns.Sum(a => a.Amount);
            int otherQty = addOns.Count;

            decimal totalPaid = LoadTotalPaid(stay.ReservationId);
            _currentBalanceDue = Math.Max(0m, (stay.RoomCharges + otherTotal) - totalPaid);

            lblResIdValue.Text = stay.ReservationId.ToString();
            lblGuestValue.Text = stay.GuestName;
            lblRoomValue.Text = stay.RoomNumber;
            lblStayValue.Text = $"{nights} night(s)";
            lblCheckInValue.Text = stay.CheckInDate.ToString("MMM dd, yyyy h:mm tt");
            lblCheckOutValue.Text = stay.CheckOutDate.ToString("MMM dd, yyyy h:mm tt");
            lblStatusValue.Text = stay.Status;

            lblRoomRateVal.Text = nightlyRate.ToString("N2");
            lblRoomQtyVal.Text = nights.ToString();
            lblRoomAmountVal.Text = stay.RoomCharges.ToString("N2");

            lblOtherRateVal.Text = otherTotal.ToString("N2");
            lblOtherQtyVal.Text = otherQty.ToString();
            lblOtherAmountVal.Text = otherTotal.ToString("N2");

            lblBalanceDue.Text = $"PHP {_currentBalanceDue:N2}";
            lblAmountDueValue.Text = $"PHP {_currentBalanceDue:N2}";

            bool feeVerified = totalPaid >= StandardReservationFee;
            lblFeeStatusLine.Text = feeVerified
                ? $"Fee: PHP {StandardReservationFee:N2}  |  Paid: PHP {totalPaid:N2}  |  Verified"
                : $"Fee: PHP {StandardReservationFee:N2}  |  Paid: PHP {totalPaid:N2}  |  Awaiting Verification";
            lblFeeStatusLine.ForeColor = feeVerified
                ? Color.FromArgb(46, 125, 50)
                : Color.FromArgb(180, 83, 9);

            txtPaymentAmount.Text = _currentBalanceDue.ToString("0.00", CultureInfo.InvariantCulture);
            UpdateChange();
        }

        private void UpdateChange()
        {
            if (decimal.TryParse(txtPaymentAmount.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal received) && received > _currentBalanceDue)
            {
                decimal change = received - _currentBalanceDue;
                lblChangeValue.Text = $"PHP {change:N2}";
            }
            else
            {
                lblChangeValue.Text = "PHP 0.00";
            }
        }

        private void BtnAddFoodLaundry_Click(object? sender, EventArgs e)
        {
            var stay = GetCurrentStay();
            if (stay == null)
            {
                MessageBox.Show("Select a guest booking first.", "No Booking Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dlg = new Form
            {
                Text = "Add Food / Laundry / Extra Charge",
                Size = new Size(380, 210),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            var lblD = new Label { Text = "Description:", Location = new Point(20, 24), AutoSize = true };
            var txtD = new TextBox { Location = new Point(110, 21), Width = 230, Text = "Food / Room Service" };
            var lblA = new Label { Text = "Amount (PHP):", Location = new Point(20, 64), AutoSize = true };
            var txtA = new TextBox { Location = new Point(110, 61), Width = 140, Text = "250.00" };
            var btnSave = new Button
            {
                Text = "Add Charge",
                Location = new Point(110, 110),
                Size = new Size(115, 34),
                BackColor = Color.FromArgb(20, 26, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtD.Text) ||
                    !decimal.TryParse(txtA.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amt) ||
                    amt <= 0)
                {
                    MessageBox.Show("Enter a valid description and amount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                InsertExtraCharge(stay.ReservationId, stay.GuestId, txtD.Text.Trim(), amt);
                dlg.DialogResult = DialogResult.OK;
                dlg.Close();
            };

            dlg.Controls.AddRange(new Control[] { lblD, txtD, lblA, txtA, btnSave });
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                RefreshSelectedFolio();
            }
        }

        private void BtnViewAddOns_Click(object? sender, EventArgs e)
        {
            var stay = GetCurrentStay();
            if (stay == null) return;

            var addOns = LoadAddOns(stay.ReservationId);
            if (addOns.Count == 0)
            {
                MessageBox.Show("No add-on charges recorded for this booking.", "View Add-ons", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string lines = string.Join("\n", addOns.Select(a => $"• {a.Description} — PHP {a.Amount:N2} ({a.DateCharged:MMM dd, h:mm tt})"));
            MessageBox.Show(lines, $"Add-ons for Booking #{stay.ReservationId}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnVerifyFee_Click(object? sender, EventArgs e)
        {
            var stay = GetCurrentStay();
            if (stay == null) return;

            decimal totalPaid = LoadTotalPaid(stay.ReservationId);
            if (totalPaid >= StandardReservationFee)
            {
                MessageBox.Show($"Reservation fee of PHP {StandardReservationFee:N2} is already verified (Total Paid: PHP {totalPaid:N2}).", "Fee Verified", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Record and verify the PHP {StandardReservationFee:N2} online reservation fee for Booking #{stay.ReservationId} ({stay.GuestName})?",
                "Verify / Record Reservation Fee",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                InsertPayment(stay.ReservationId, stay.GuestId, StandardReservationFee, "Online Reservation Fee");
                RefreshSelectedFolio();
            }
        }

        private void BtnPay_Click(object? sender, EventArgs e)
        {
            var stay = GetCurrentStay();
            if (stay == null)
            {
                MessageBox.Show("Select a booking first.", "No Booking Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPaymentAmount.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal received) || received <= 0)
            {
                MessageBox.Show("Enter a valid Amount Received greater than 0.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPaymentAmount.Focus();
                return;
            }

            decimal settledAmount = _currentBalanceDue > 0m ? Math.Min(received, _currentBalanceDue) : received;
            decimal change = Math.Max(0m, received - settledAmount);
            string method = cmbPaymentMethod.SelectedItem?.ToString() ?? "Cash";

            InsertPayment(stay.ReservationId, stay.GuestId, settledAmount, method);
            RefreshSelectedFolio();

            MessageBox.Show(
                $"Payment Confirmed for {stay.GuestName} (Booking #{stay.ReservationId})\n" +
                $"Method: {method}\n" +
                $"Amount Settled: PHP {settledAmount:N2}\n" +
                $"Change: PHP {change:N2}\n" +
                $"Remaining Balance Due: PHP {_currentBalanceDue:N2}",
                "Payment Confirmed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            if (Parent is Panel hostPanel)
            {
                hostPanel.Controls.Clear();
                Close();
                return;
            }
            Close();
        }

        private static void InsertExtraCharge(int reservationId, int guestId, string description, decimal amount)
        {
            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();
                var cols = GetTableColumns(conn, "tbl_RoomCharges");
                var insertCols = new List<string>();
                var insertVals = new List<string>();
                using var cmd = new SqlCommand { Connection = conn };
                int idx = 0;

                void AddCol(string[] candidates, object val, SqlDbType type)
                {
                    foreach (string c in candidates)
                    {
                        if (cols.TryGetValue(c, out string? realCol))
                        {
                            string p = $"@p{idx++}";
                            insertCols.Add($"[{realCol}]");
                            insertVals.Add(p);
                            cmd.Parameters.Add(p, type).Value = val;
                            return;
                        }
                    }
                }

                AddCol(new[] { "ReservationId", "reservation_id" }, reservationId, SqlDbType.Int);
                AddCol(new[] { "GuestId", "guest_id" }, guestId, SqlDbType.Int);
                AddCol(new[] { "Description", "description", "ChargeDescription", "charge_description" }, description, SqlDbType.NVarChar);
                AddCol(new[] { "Amount", "amount", "Price", "price" }, amount, SqlDbType.Decimal);
                AddCol(new[] { "DateCharged", "date_charged", "CreatedAt", "created_at" }, DateTime.Now, SqlDbType.DateTime);

                cmd.CommandText = $"INSERT INTO dbo.tbl_RoomCharges ({string.Join(", ", insertCols)}) VALUES ({string.Join(", ", insertVals)});";
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not add charge: {ex.Message}", "Charge Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static void InsertPayment(int reservationId, int guestId, decimal amount, string method)
        {
            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();
                var cols = GetTableColumns(conn, "tbl_Payments");
                var insertCols = new List<string>();
                var insertVals = new List<string>();
                using var cmd = new SqlCommand { Connection = conn };
                int idx = 0;

                void AddCol(string[] candidates, object val, SqlDbType type)
                {
                    foreach (string c in candidates)
                    {
                        if (cols.TryGetValue(c, out string? realCol))
                        {
                            string p = $"@p{idx++}";
                            insertCols.Add($"[{realCol}]");
                            insertVals.Add(p);
                            cmd.Parameters.Add(p, type).Value = val;
                            return;
                        }
                    }
                }

                AddCol(new[] { "ReservationId", "reservation_id" }, reservationId, SqlDbType.Int);
                AddCol(new[] { "GuestId", "guest_id" }, guestId, SqlDbType.Int);
                AddCol(new[] { "Amount", "amount", "AmountPaid", "amount_paid" }, amount, SqlDbType.Decimal);
                AddCol(new[] { "PaymentMethod", "payment_method" }, method, SqlDbType.NVarChar);
                AddCol(new[] { "PaymentDate", "payment_date", "CreatedAt", "created_at" }, DateTime.Now, SqlDbType.DateTime);
                AddCol(new[] { "Status", "status" }, "Paid", SqlDbType.NVarChar);

                cmd.CommandText = $"INSERT INTO dbo.tbl_Payments ({string.Join(", ", insertCols)}) VALUES ({string.Join(", ", insertVals)});";
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not record payment: {ex.Message}", "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static Dictionary<string, string> GetTableColumns(SqlConnection conn, string tableName)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using var cmd = new SqlCommand(
                "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = @TableName;",
                conn);
            cmd.Parameters.Add("@TableName", SqlDbType.NVarChar, 128).Value = tableName;
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string col = reader.GetString(0);
                dict[col] = col;
            }
            return dict;
        }

        private static string? ReadFirstString(SqlDataReader reader, params string[] names)
        {
            foreach (string name in names)
            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    if (string.Equals(reader.GetName(i), name, StringComparison.OrdinalIgnoreCase) && reader.GetValue(i) != DBNull.Value)
                        return Convert.ToString(reader.GetValue(i), CultureInfo.CurrentCulture);
                }
            }
            return null;
        }

        private static decimal ReadFirstDecimal(SqlDataReader reader, params string[] names)
        {
            foreach (string name in names)
            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    if (string.Equals(reader.GetName(i), name, StringComparison.OrdinalIgnoreCase) && reader.GetValue(i) != DBNull.Value)
                        return Convert.ToDecimal(reader.GetValue(i), CultureInfo.InvariantCulture);
                }
            }
            return 0m;
        }

        private static DateTime? ReadFirstDate(SqlDataReader reader, params string[] names)
        {
            foreach (string name in names)
            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    if (string.Equals(reader.GetName(i), name, StringComparison.OrdinalIgnoreCase) && reader.GetValue(i) != DBNull.Value)
                        return Convert.ToDateTime(reader.GetValue(i), CultureInfo.InvariantCulture);
                }
            }
            return null;
        }
    }
}