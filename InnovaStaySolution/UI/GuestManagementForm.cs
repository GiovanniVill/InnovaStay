using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Microsoft.Data.SqlClient;
using Model;

namespace UI
{
    public partial class GuestManagementForm : Form
    {
        private const decimal DefaultReservationFee = 1000.00m;
        private const string FallbackConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=InnovaStayDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly GuestController _guestController;
        private readonly RoomController _roomController;
        private readonly ReservationController _reservationController;
        private List<ReservedGuestRow> _reservedRows = new List<ReservedGuestRow>();

        private readonly Color OliveGold = Color.FromArgb(184, 172, 102);
        private readonly Color OliveHover = Color.FromArgb(160, 150, 85);

        private sealed class PaymentSummary
        {
            public decimal PaidAmount { get; set; }
            public string PaymentMethod { get; set; } = "";
            public string ReferenceNumber { get; set; } = "";
        }

        private sealed class ReservedGuestRow
        {
            public string GuestId { get; set; } = "";
            public string FullName { get; set; } = "";
            public string Contact { get; set; } = "";
            public string Email { get; set; } = "";
            public string Address { get; set; } = "";
            public string Age { get; set; } = "";
            public string DateOfBirth { get; set; } = "";
            public string Room { get; set; } = "";
            public string RoomType { get; set; } = "";
            public string CheckIn { get; set; } = "";
            public string CheckOut { get; set; } = "";
            public string Total { get; set; } = "";
            public string PaidOnline { get; set; } = "";
            public string Balance { get; set; } = "";
            public string PaymentInfo { get; set; } = "";
            public string Status { get; set; } = "Reserved";
        }

        public GuestManagementForm()
        {
            InitializeComponent();
            _guestController = new GuestController();
            _roomController = new RoomController();
            _reservationController = new ReservationController();

            btnClearSearch.MouseEnter += (s, e) => btnClearSearch.BackColor = OliveHover;
            btnClearSearch.MouseLeave += (s, e) => btnClearSearch.BackColor = OliveGold;

            dgvGuests.CellContentClick += DgvGuests_CellContentClick;
        }

        private void GuestManagementForm_Load(object? sender, EventArgs e)
        {
            LoadReservedGuestsOnly();
        }

        private static bool IsReservedStatus(string? status)
        {
            if (string.IsNullOrWhiteSpace(status)) return true;
            string s = status.Trim();
            if (s.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("Canceled", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("Checked-Out", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("CheckedOut", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("Checked-In", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("CheckedIn", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("Available", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("Maintenance", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return s.Contains("Reserv", StringComparison.OrdinalIgnoreCase) ||
                   s.Equals("Confirmed", StringComparison.OrdinalIgnoreCase) ||
                   s.Equals("Pending", StringComparison.OrdinalIgnoreCase);
        }

        private static string FormatReservationDateTime(DateTime dt)
        {
            if (dt == DateTime.MinValue) return "—";
            return dt.TimeOfDay == TimeSpan.Zero
                ? dt.ToString("MM/dd/yyyy")
                : dt.ToString("MM/dd/yyyy hh:mm tt");
        }

        private static string FormatDob(DateTime? dob)
        {
            return dob.HasValue && dob.Value != DateTime.MinValue
                ? dob.Value.ToString("MM/dd/yyyy")
                : "—";
        }

        private static string ResolveGuestFullName(GuestModel guest)
        {
            if (!string.IsNullOrWhiteSpace(guest.FullName))
                return guest.FullName.Trim();

            string baseName = string.Join(" ", new[] { guest.FirstName, guest.MiddleName, guest.LastName }
                .Where(s => !string.IsNullOrWhiteSpace(s)));

            return string.IsNullOrWhiteSpace(baseName)
                ? string.Join(" ", new[] { guest.FirstName, guest.LastName }.Where(s => !string.IsNullOrWhiteSpace(s)))
                : baseName;
        }

        private List<ReservationModel> FetchAllReservedBookings()
        {
            var combined = new Dictionary<string, ReservationModel>(StringComparer.OrdinalIgnoreCase);

            void AddItems(IEnumerable<ReservationModel>? list)
            {
                if (list == null) return;
                foreach (var r in list)
                {
                    if (r == null || !IsReservedStatus(r.Status)) continue;

                    string key = r.ReservationId > 0
                        ? $"res:{r.ReservationId}"
                        : $"g:{r.GuestId}|rm:{r.RoomId}|in:{r.CheckInDate:yyyyMMddHHmm}|out:{r.CheckOutDate:yyyyMMddHHmm}";

                    if (!combined.ContainsKey(key))
                        combined[key] = r;
                }
            }

            AddItems(_reservationController.GetRecentReservations(500));
            AddItems(_reservationController.GetPendingCheckIns());
            AddItems(_reservationController.GetActiveStays());

            return combined.Values
                .OrderByDescending(r => r.ReservationId)
                .ToList();
        }

        private Dictionary<string, PaymentSummary> FetchPaymentLookup()
        {
            var map = new Dictionary<string, PaymentSummary>(StringComparer.OrdinalIgnoreCase);

            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();

                var cols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var colCmd = new SqlCommand(
                    "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'tbl_Payments'",
                    conn))
                using (var rdr = colCmd.ExecuteReader())
                {
                    while (rdr.Read())
                        cols.Add(rdr.GetString(0));
                }

                if (cols.Count == 0) return map;

                string? resIdCol = new[] { "reservation_id", "ReservationId" }.FirstOrDefault(cols.Contains);
                string? guestIdCol = new[] { "guest_id", "GuestId" }.FirstOrDefault(cols.Contains);
                string? amtCol = new[] { "amount", "Amount", "amount_paid", "AmountPaid" }.FirstOrDefault(cols.Contains);
                string? methodCol = new[] { "payment_method", "PaymentMethod" }.FirstOrDefault(cols.Contains);
                string? refCol = new[] { "reference_number", "ReferenceNumber" }.FirstOrDefault(cols.Contains);

                if (amtCol == null) return map;

                var selectParts = new List<string> { $"{amtCol} AS Amt" };
                selectParts.Add(resIdCol != null ? $"{resIdCol} AS ResId" : "CAST(0 AS INT) AS ResId");
                selectParts.Add(guestIdCol != null ? $"{guestIdCol} AS GuestId" : "CAST(0 AS INT) AS GuestId");
                selectParts.Add(methodCol != null ? $"CAST({methodCol} AS NVARCHAR(200)) AS PayMethod" : "CAST('' AS NVARCHAR(200)) AS PayMethod");
                selectParts.Add(refCol != null ? $"CAST({refCol} AS NVARCHAR(100)) AS RefNo" : "CAST('' AS NVARCHAR(100)) AS RefNo");

                using var cmd = new SqlCommand($"SELECT {string.Join(", ", selectParts)} FROM dbo.tbl_Payments", conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    decimal amt = reader.IsDBNull(0) ? 0m : Convert.ToDecimal(reader.GetValue(0));
                    int resId = reader.IsDBNull(1) ? 0 : Convert.ToInt32(reader.GetValue(1));
                    int guestId = reader.IsDBNull(2) ? 0 : Convert.ToInt32(reader.GetValue(2));
                    string method = reader.IsDBNull(3) ? "" : reader.GetString(3).Trim();
                    string refNo = reader.IsDBNull(4) ? "" : reader.GetString(4).Trim();

                    string key = resId > 0 ? $"res:{resId}" : (guestId > 0 ? $"g:{guestId}" : "");
                    if (string.IsNullOrEmpty(key)) continue;

                    if (!map.TryGetValue(key, out var summary))
                    {
                        summary = new PaymentSummary();
                        map[key] = summary;
                    }

                    summary.PaidAmount += amt;
                    if (!string.IsNullOrWhiteSpace(method)) summary.PaymentMethod = method;
                    if (!string.IsNullOrWhiteSpace(refNo)) summary.ReferenceNumber = refNo;
                }
            }
            catch
            {
                // Ignore if tbl_Payments isn't present yet
            }

            return map;
        }

        private void LoadReservedGuestsOnly()
        {
            var guests = _guestController.GetAllGuests() ?? new List<GuestModel>();
            var rooms = _roomController.GetAllRooms() ?? new List<RoomModel>();
            var roomLookup = rooms.ToDictionary(r => r.RoomId, r => r);
            var reservationsList = FetchAllReservedBookings();
            var paymentLookup = FetchPaymentLookup();

            var rows = new List<ReservedGuestRow>();

            foreach (var res in reservationsList)
            {
                GuestModel? guest = res.GuestId > 0
                    ? guests.FirstOrDefault(g => g.GuestId == res.GuestId)
                    : null;

                if (guest == null && !string.IsNullOrWhiteSpace(res.GuestName))
                {
                    guest = guests.FirstOrDefault(g =>
                        string.Equals(ResolveGuestFullName(g), res.GuestName.Trim(), StringComparison.OrdinalIgnoreCase));
                }

                if (guest == null)
                    continue;

                roomLookup.TryGetValue(res.RoomId, out RoomModel? roomObj);
                string roomNum = !string.IsNullOrWhiteSpace(res.RoomNumber)
                    ? res.RoomNumber.Trim()
                    : (roomObj?.RoomNumber?.Trim() ?? (res.RoomId > 0 ? res.RoomId.ToString() : ""));

                string fullName = ResolveGuestFullName(guest);
                decimal totalAmount = res.TotalAmount > 0 ? res.TotalAmount : (roomObj?.PricePerNight ?? 0m);
                string roomType = !string.IsNullOrWhiteSpace(res.RoomType) ? res.RoomType : (roomObj?.RoomType ?? "");

                paymentLookup.TryGetValue($"res:{res.ReservationId}", out var pay);
                pay ??= paymentLookup.TryGetValue($"g:{guest.GuestId}", out var gPay) ? gPay : null;

                decimal paidOnline = pay != null && pay.PaidAmount > 0 ? pay.PaidAmount : DefaultReservationFee;
                decimal balance = Math.Max(0m, totalAmount - paidOnline);

                string paymentInfo = pay != null && !string.IsNullOrWhiteSpace(pay.PaymentMethod)
                    ? (string.IsNullOrWhiteSpace(pay.ReferenceNumber)
                        ? pay.PaymentMethod
                        : $"{pay.PaymentMethod} | Ref: {pay.ReferenceNumber}")
                    : "Online Payment";

                rows.Add(new ReservedGuestRow
                {
                    GuestId = guest.GuestId > 0 ? guest.GuestId.ToString() : "—",
                    FullName = string.IsNullOrWhiteSpace(fullName) ? "—" : fullName,
                    Contact = !string.IsNullOrWhiteSpace(guest.PhoneNumber) ? guest.PhoneNumber.Trim() : "—",
                    Email = !string.IsNullOrWhiteSpace(guest.Email) ? guest.Email.Trim() : "—",
                    Address = !string.IsNullOrWhiteSpace(guest.Address) ? guest.Address.Trim() : "—",
                    Age = guest.Age > 0 ? guest.Age.ToString() : "—",
                    DateOfBirth = FormatDob(guest.DateOfBirth),
                    Room = string.IsNullOrWhiteSpace(roomNum) ? "—" : $"#{roomNum}",
                    RoomType = roomType,
                    CheckIn = FormatReservationDateTime(res.CheckInDate),
                    CheckOut = FormatReservationDateTime(res.CheckOutDate),
                    Total = totalAmount > 0 ? $"PHP {totalAmount:N2}" : "—",
                    PaidOnline = $"PHP {paidOnline:N2}",
                    Balance = totalAmount > 0 ? $"PHP {balance:N2}" : "—",
                    PaymentInfo = paymentInfo,
                    Status = string.IsNullOrWhiteSpace(res.Status) ? "Reserved" : res.Status
                });
            }

            _reservedRows = rows;
            ApplySearchFilter();
        }

        private void EnsureViewButtonColumn()
        {
            if (dgvGuests.Columns.Contains("colView"))
                return;

            var btnCol = new DataGridViewButtonColumn
            {
                Name = "colView",
                HeaderText = "Action",
                Text = "View",
                UseColumnTextForButtonValue = true,
                Width = 76,
                FlatStyle = FlatStyle.Flat
            };
            btnCol.DefaultCellStyle.BackColor = OliveGold;
            btnCol.DefaultCellStyle.ForeColor = Color.White;
            btnCol.DefaultCellStyle.SelectionBackColor = OliveHover;
            btnCol.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvGuests.Columns.Add(btnCol);
        }

        private void DgvGuests_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvGuests.Columns[e.ColumnIndex].Name != "colView")
                return;

            if (dgvGuests.Rows[e.RowIndex].DataBoundItem is not ReservedGuestRow row)
                return;

            using var infoForm = new GuestInfo(
                row.GuestId,
                row.FullName,
                row.Address,
                row.Email,
                row.Contact,
                row.Age,
                row.DateOfBirth,
                row.Room,
                row.RoomType,
                row.CheckIn,
                row.CheckOut,
                row.Total,
                row.PaidOnline,
                row.Balance,
                row.PaymentInfo,
                row.Status);

            infoForm.ShowDialog(this);
        }

        private void ApplySearchFilter()
        {
            string query = txtSearch.Text.Trim().ToLower();

            var filtered = string.IsNullOrEmpty(query)
                ? _reservedRows
                : _reservedRows.Where(r =>
                    r.GuestId.ToLower().Contains(query) ||
                    r.FullName.ToLower().Contains(query) ||
                    r.Contact.ToLower().Contains(query) ||
                    r.Email.ToLower().Contains(query) ||
                    r.Address.ToLower().Contains(query) ||
                    r.Age.ToLower().Contains(query) ||
                    r.DateOfBirth.ToLower().Contains(query) ||
                    r.Room.ToLower().Contains(query) ||
                    r.RoomType.ToLower().Contains(query) ||
                    r.CheckIn.ToLower().Contains(query) ||
                    r.CheckOut.ToLower().Contains(query) ||
                    r.PaidOnline.ToLower().Contains(query) ||
                    r.Balance.ToLower().Contains(query) ||
                    r.PaymentInfo.ToLower().Contains(query) ||
                    r.Status.ToLower().Contains(query)).ToList();

            dgvGuests.DataSource = null;
            dgvGuests.DataSource = filtered;

            if (dgvGuests.Columns.Contains("GuestId"))
                dgvGuests.Columns["GuestId"].HeaderText = "Guest ID";
            if (dgvGuests.Columns.Contains("FullName"))
                dgvGuests.Columns["FullName"].HeaderText = "Guest Name";
            if (dgvGuests.Columns.Contains("DateOfBirth"))
                dgvGuests.Columns["DateOfBirth"].HeaderText = "Date of Birth";
            if (dgvGuests.Columns.Contains("RoomType"))
                dgvGuests.Columns["RoomType"].HeaderText = "Room Type";
            if (dgvGuests.Columns.Contains("CheckIn"))
                dgvGuests.Columns["CheckIn"].HeaderText = "Check-In";
            if (dgvGuests.Columns.Contains("CheckOut"))
                dgvGuests.Columns["CheckOut"].HeaderText = "Check-Out";
            if (dgvGuests.Columns.Contains("PaidOnline"))
                dgvGuests.Columns["PaidOnline"].HeaderText = "Paid Online";
            if (dgvGuests.Columns.Contains("PaymentInfo"))
                dgvGuests.Columns["PaymentInfo"].HeaderText = "Payment / Ref";

            EnsureViewButtonColumn();
            dgvGuests.ClearSelection();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            ApplySearchFilter();
        }

        private void btnClearSearch_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadReservedGuestsOnly();
        }
    }
}