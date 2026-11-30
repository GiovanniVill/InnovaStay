using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Microsoft.Data.SqlClient;
using Model;

namespace UI
{
    public sealed partial class CheckInOutForm : Form
    {
        private const string FallbackConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=InnovaStayDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private const decimal ReservationFeeDeduction = 1000.00m;

        private readonly GuestController _guestController;
        private readonly RoomController _roomController;
        private readonly ReservationController _reservationController;

        private List<CheckInBookingRow> _allArrivals = new List<CheckInBookingRow>();
        private List<ArrivalGridDisplayRow> _displayedArrivals = new List<ArrivalGridDisplayRow>();
        private List<ActiveStayGroupRow> _activeStays = new List<ActiveStayGroupRow>();
        private readonly HashSet<string> _verifiedGroupKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private sealed class ArrivalGridDisplayRow
        {
            public string GroupKey { get; set; } = "";
            public string BookingNo { get; set; } = "";
            public string Guest { get; set; } = "";
            public string Contact { get; set; } = "";
            public bool IdChecked { get; set; }
            public string CheckIn { get; set; } = "";
            public string CheckOut { get; set; } = "";
            public int Guests { get; set; }
            public int Beds { get; set; }
            public string Status { get; set; } = "";
            public string Rooms { get; set; } = "";
        }

        private sealed class CheckInBookingRow
        {
            public string GroupKey { get; set; } = "";
            public int PrimaryReservationId { get; set; }
            public string BookingNoDisplay { get; set; } = "";
            public int GuestId { get; set; }
            public List<int> RoomIds { get; set; } = new List<int>();
            public List<ReservationModel> Reservations { get; set; } = new List<ReservationModel>();
            public string Guest { get; set; } = "";
            public string Contact { get; set; } = "";
            public bool IdChecked { get; set; }
            public string CheckIn { get; set; } = "";
            public string CheckOut { get; set; } = "";
            public int Guests { get; set; }
            public int Beds { get; set; }
            public string Status { get; set; } = "";
            public string Rooms { get; set; } = "";
            public ReservationModel SourceReservation { get; set; } = new ReservationModel();
            public GuestModel? SourceGuest { get; set; }
        }

        private sealed class ActiveStayGroupRow
        {
            public string GroupKey { get; set; } = "";
            public int PrimaryReservationId { get; set; }
            public string BookingNoDisplay { get; set; } = "";
            public int GuestId { get; set; }
            public string GuestName { get; set; } = "";
            public string RoomsDisplay { get; set; } = "";
            public string RoomTypesDisplay { get; set; } = "";
            public DateTime CheckInDate { get; set; }
            public DateTime CheckOutDate { get; set; }
            public decimal TotalAmount { get; set; }
            public decimal DisplayTotal { get; set; }
            public string Status { get; set; } = "";
            public List<ReservationModel> Reservations { get; set; } = new List<ReservationModel>();
        }

        private sealed class GuestBookingDetails
        {
            public string IdType { get; set; } = "Government ID";
            public string? IdNumber { get; set; }
            public string? BirthDateText { get; set; }
            public string? AgeText { get; set; }
            public string? Email { get; set; }
            public string? Address { get; set; }
            public string? Contact { get; set; }
        }

        private sealed class DbPaymentCheckResult
        {
            public bool IsPaidInDatabase { get; set; }
            public decimal RemainingBalance { get; set; }
            public string Reason { get; set; } = "";
        }

        public CheckInOutForm(int initialTabIndex = 0)
        {
            InitializeComponent();

            _guestController = new GuestController();
            _roomController = new RoomController();
            _reservationController = new ReservationController();

            if (initialTabIndex >= 0 && initialTabIndex < tabControl.TabPages.Count)
                tabControl.SelectedIndex = initialTabIndex;

            dgvCheckInBookings.SelectionChanged += DgvCheckInBookings_SelectionChanged;
            dgvCheckInBookings.CellClick += (s, e) => UpdateReservationSummaryFromSelection();
            dgvActiveStays.SelectionChanged += DgvActiveStays_SelectionChanged;
            dgvActiveStays.CellClick += (s, e) => UpdateSelectedStayCard();

            txtPhysicalIdNumber.TextChanged += (s, e) =>
            {
                var row = GetSelectedArrivalRow();
                if (row != null)
                {
                    _verifiedGroupKeys.Remove(row.GroupKey);
                    SyncArrivalRowIdCheckedFlag(row.GroupKey, false);
                    UpdateReservationSummaryFromSelection();
                }
            };

            chkPhysicalIdChecked.CheckedChanged += (s, e) =>
            {
                var row = GetSelectedArrivalRow();
                if (row != null)
                {
                    if (!chkPhysicalIdChecked.Checked)
                    {
                        _verifiedGroupKeys.Remove(row.GroupKey);
                        SyncArrivalRowIdCheckedFlag(row.GroupKey, false);
                    }
                    else if (_verifiedGroupKeys.Contains(row.GroupKey)
                             && IsStrictIdMatch(row, txtPhysicalIdNumber.Text, out _, out _))
                    {
                        SyncArrivalRowIdCheckedFlag(row.GroupKey, true);
                    }
                    else
                    {
                        chkPhysicalIdChecked.Checked = false;
                        SyncArrivalRowIdCheckedFlag(row.GroupKey, false);
                    }
                }
                UpdateCheckInButtonState();
            };

            chkRoomKeysHandedOver.CheckedChanged += (s, e) => UpdateCheckInButtonState();

            Load += CheckInOutForm_Load;
        }

        private void CheckInOutForm_Load(object? sender, EventArgs e)
        {
            RefreshArrivalsAndStays();
        }

        private static string BuildStayGroupKey(ReservationModel r)
        {
            string identity = r.GuestId > 0
                ? $"G{r.GuestId}"
                : $"N{(r.GuestName ?? "").Trim().ToLowerInvariant()}";
            return $"{identity}|{r.CheckInDate:yyyyMMddHHmm}|{r.CheckOutDate:yyyyMMddHHmm}";
        }

        private void SyncArrivalRowIdCheckedFlag(string groupKey, bool checkedState)
        {
            foreach (var item in _allArrivals.Where(x => string.Equals(x.GroupKey, groupKey, StringComparison.OrdinalIgnoreCase)))
            {
                item.IdChecked = checkedState;
            }

            for (int i = 0; i < _displayedArrivals.Count; i++)
            {
                if (string.Equals(_displayedArrivals[i].GroupKey, groupKey, StringComparison.OrdinalIgnoreCase))
                {
                    _displayedArrivals[i].IdChecked = checkedState;
                    if (i < dgvCheckInBookings.Rows.Count && dgvCheckInBookings.Columns.Contains("IdChecked"))
                    {
                        dgvCheckInBookings.Rows[i].Cells["IdChecked"].Value = checkedState;
                        dgvCheckInBookings.InvalidateCell(dgvCheckInBookings.Columns["IdChecked"].Index, i);
                    }
                }
            }

            dgvCheckInBookings.Refresh();
        }

        private void UpdateCheckInButtonState()
        {
            var row = GetSelectedArrivalRow();
            bool hasIdVerified = row != null
                && chkPhysicalIdChecked.Checked
                && _verifiedGroupKeys.Contains(row.GroupKey)
                && IsStrictIdMatch(row, txtPhysicalIdNumber.Text, out _, out _);
            bool hasKeyChecked = chkRoomKeysHandedOver.Checked;

            btnConfirmCheckIn.Enabled = row != null && hasIdVerified && hasKeyChecked;
        }

        private void RefreshArrivalsAndStays()
        {
            var guests = _guestController.GetAllGuests() ?? new List<GuestModel>();
            var rooms = _roomController.GetAllRooms() ?? new List<RoomModel>();
            var roomLookup = rooms.ToDictionary(r => r.RoomId, r => r);
            var guestLookup = guests.ToDictionary(g => g.GuestId, g => g);

            var recent = _reservationController.GetRecentReservations(500) ?? new List<ReservationModel>();
            var pending = _reservationController.GetPendingCheckIns() ?? new List<ReservationModel>();
            var active = _reservationController.GetActiveStays() ?? new List<ReservationModel>();

            var arrivalMap = new Dictionary<int, ReservationModel>();
            foreach (var r in pending.Concat(recent))
            {
                if (r == null || r.ReservationId <= 0) continue;
                string st = (r.Status ?? "").Trim();
                if (st.Equals("Reserved", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("Confirmed", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                {
                    if (!arrivalMap.ContainsKey(r.ReservationId))
                        arrivalMap[r.ReservationId] = r;
                }
            }

            _allArrivals = arrivalMap.Values
                .GroupBy(BuildStayGroupKey)
                .Select(grp =>
                {
                    var items = grp.OrderBy(x => x.ReservationId).ToList();
                    var first = items[0];

                    guestLookup.TryGetValue(first.GuestId, out var g);

                    string guestName = g != null
                        ? (!string.IsNullOrWhiteSpace(g.FullName)
                            ? g.FullName.Trim()
                            : string.Join(" ", new[] { g.FirstName, g.MiddleName, g.LastName }.Where(x => !string.IsNullOrWhiteSpace(x))))
                        : (!string.IsNullOrWhiteSpace(first.GuestName) ? first.GuestName.Trim() : $"Guest #{first.GuestId}");

                    string contact = GetOptionalString(first, "ContactNumber", "PhoneNumber")
                        ?? g?.PhoneNumber
                        ?? "—";

                    var roomLabels = new List<string>();
                    int totalBeds = 0;
                    int totalGuests = 0;

                    foreach (var item in items)
                    {
                        roomLookup.TryGetValue(item.RoomId, out var rm);
                        string label = !string.IsNullOrWhiteSpace(item.RoomNumber)
                            ? item.RoomNumber.Trim()
                            : (rm?.RoomNumber?.Trim() ?? item.RoomId.ToString());
                        if (!roomLabels.Contains(label, StringComparer.OrdinalIgnoreCase))
                            roomLabels.Add(label);

                        int beds = rm != null ? Math.Max(1, RoomMaintenanceForm.ResolveRoomSpecs(rm).MaxGuests) : 1;
                        int guestsCount = Math.Max(1, GetOptionalInt(item, "Guests", "GuestCount", "Adults") ?? beds);
                        totalBeds += beds;
                        totalGuests += guestsCount;
                    }

                    string bookingDisplay = items.Count == 1
                        ? first.ReservationId.ToString()
                        : string.Join(", ", items.Select(x => x.ReservationId));

                    return new CheckInBookingRow
                    {
                        GroupKey = grp.Key,
                        PrimaryReservationId = first.ReservationId,
                        BookingNoDisplay = bookingDisplay,
                        GuestId = first.GuestId,
                        RoomIds = items.Select(x => x.RoomId).Distinct().ToList(),
                        Reservations = items,
                        Guest = guestName,
                        Contact = contact,
                        IdChecked = _verifiedGroupKeys.Contains(grp.Key),
                        CheckIn = first.CheckInDate.ToString("yyyy-MM-dd HH:mm"),
                        CheckOut = first.CheckOutDate.ToString("yyyy-MM-dd HH:mm"),
                        Guests = Math.Max(1, totalGuests),
                        Beds = Math.Max(1, totalBeds),
                        Status = string.IsNullOrWhiteSpace(first.Status) ? "Reserved" : first.Status,
                        Rooms = string.Join(", ", roomLabels),
                        SourceReservation = first,
                        SourceGuest = g
                    };
                })
                .OrderByDescending(x => x.PrimaryReservationId)
                .ToList();

            FilterArrivalsGrid();

            var activeMap = new Dictionary<int, ReservationModel>();
            foreach (var r in active.Concat(recent))
            {
                if (r == null || r.ReservationId <= 0) continue;
                string st = (r.Status ?? "").Trim();
                if (st.Equals("Checked-In", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("CheckedIn", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("Occupied", StringComparison.OrdinalIgnoreCase))
                {
                    if (!activeMap.ContainsKey(r.ReservationId))
                        activeMap[r.ReservationId] = r;
                }
            }

            _activeStays = activeMap.Values
                .GroupBy(BuildStayGroupKey)
                .Select(grp =>
                {
                    var items = grp.OrderBy(x => x.ReservationId).ToList();
                    var first = items[0];

                    guestLookup.TryGetValue(first.GuestId, out var g);
                    string resolvedGuestName = g != null
                        ? (!string.IsNullOrWhiteSpace(g.FullName)
                            ? g.FullName.Trim()
                            : string.Join(" ", new[] { g.FirstName, g.MiddleName, g.LastName }.Where(x => !string.IsNullOrWhiteSpace(x))))
                        : (!string.IsNullOrWhiteSpace(first.GuestName) ? first.GuestName.Trim() : $"Guest #{first.GuestId}");

                    var roomNums = items
                        .Select(x => string.IsNullOrWhiteSpace(x.RoomNumber) ? $"#{x.RoomId}" : $"#{x.RoomNumber.Trim()}")
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    var roomTypes = items
                        .Select(x => string.IsNullOrWhiteSpace(x.RoomType) ? "Room" : x.RoomType.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    string bookingDisplay = items.Count == 1
                        ? first.ReservationId.ToString()
                        : string.Join(", ", items.Select(x => x.ReservationId));

                    decimal rawTotal = items.Sum(x => x.TotalAmount);
                    var groupCheck = CheckDatabasePaymentForStayGroup(items, bookingDisplay);
                    decimal displayTotal = groupCheck.IsPaidInDatabase ? 0m : groupCheck.RemainingBalance;

                    return new ActiveStayGroupRow
                    {
                        GroupKey = grp.Key,
                        PrimaryReservationId = first.ReservationId,
                        BookingNoDisplay = bookingDisplay,
                        GuestId = first.GuestId,
                        GuestName = resolvedGuestName,
                        RoomsDisplay = string.Join(", ", roomNums),
                        RoomTypesDisplay = string.Join(" / ", roomTypes),
                        CheckInDate = first.CheckInDate,
                        CheckOutDate = first.CheckOutDate,
                        TotalAmount = rawTotal,
                        DisplayTotal = displayTotal,
                        Status = first.Status,
                        Reservations = items
                    };
                })
                .OrderByDescending(x => x.PrimaryReservationId)
                .ToList();

            FilterActiveStaysGrid();
        }

        private void FilterArrivalsGrid()
        {
            string q = txtFindGuestName.Text.Trim().ToLower();
            var list = string.IsNullOrEmpty(q)
                ? _allArrivals
                : _allArrivals.Where(x =>
                    x.BookingNoDisplay.ToLower().Contains(q) ||
                    x.Guest.ToLower().Contains(q) ||
                    x.Contact.ToLower().Contains(q) ||
                    x.Rooms.ToLower().Contains(q) ||
                    x.Status.ToLower().Contains(q)).ToList();

            _displayedArrivals = list.Select(x => new ArrivalGridDisplayRow
            {
                GroupKey = x.GroupKey,
                BookingNo = x.BookingNoDisplay,
                Guest = x.Guest,
                Contact = x.Contact,
                IdChecked = x.IdChecked,
                CheckIn = x.CheckIn,
                CheckOut = x.CheckOut,
                Guests = x.Guests,
                Beds = x.Beds,
                Status = x.Status,
                Rooms = x.Rooms
            }).ToList();

            dgvCheckInBookings.DataSource = null;
            dgvCheckInBookings.DataSource = _displayedArrivals;

            if (dgvCheckInBookings.Columns.Contains("GroupKey"))
                dgvCheckInBookings.Columns["GroupKey"].Visible = false;
            if (dgvCheckInBookings.Columns.Contains("BookingNo"))
                dgvCheckInBookings.Columns["BookingNo"].HeaderText = "Booking #";
            if (dgvCheckInBookings.Columns.Contains("IdChecked"))
            {
                dgvCheckInBookings.Columns["IdChecked"].HeaderText = "ID Checked";
                dgvCheckInBookings.Columns["IdChecked"].ReadOnly = true;
            }
            if (dgvCheckInBookings.Columns.Contains("CheckIn"))
                dgvCheckInBookings.Columns["CheckIn"].HeaderText = "Check-In";
            if (dgvCheckInBookings.Columns.Contains("CheckOut"))
                dgvCheckInBookings.Columns["CheckOut"].HeaderText = "Check-Out";

            if (dgvCheckInBookings.Rows.Count > 0 && dgvCheckInBookings.CurrentRow == null)
            {
                dgvCheckInBookings.CurrentCell = dgvCheckInBookings.Rows[0].Cells[
                    dgvCheckInBookings.Columns.Contains("BookingNo") ? dgvCheckInBookings.Columns["BookingNo"].Index : 0];
            }

            UpdateReservationSummaryFromSelection();
        }

        private CheckInBookingRow? GetSelectedArrivalRow()
        {
            if (dgvCheckInBookings.Rows.Count == 0)
                return null;

            DataGridViewRow? targetRow = (dgvCheckInBookings.CurrentRow != null && dgvCheckInBookings.CurrentRow.Index >= 0)
                ? dgvCheckInBookings.CurrentRow
                : dgvCheckInBookings.Rows[0];

            string bookingText = targetRow?.Cells["BookingNo"]?.Value?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(bookingText))
                return null;

            return _allArrivals.FirstOrDefault(r => string.Equals(r.BookingNoDisplay, bookingText, StringComparison.OrdinalIgnoreCase));
        }

        private static GuestBookingDetails GetGuestBookingDetails(CheckInBookingRow row)
        {
            string? modelIdType = row.Reservations
                .Select(x => x.IdType)
                .FirstOrDefault(v => !string.IsNullOrWhiteSpace(v))
                ?? row.SourceGuest?.IdType;

            string? modelIdNum = row.Reservations
                .Select(x => x.IdNumber)
                .FirstOrDefault(v => !string.IsNullOrWhiteSpace(v))
                ?? row.SourceGuest?.IdNumber;

            var details = new GuestBookingDetails
            {
                IdType = !string.IsNullOrWhiteSpace(modelIdType) ? modelIdType.Trim() : "Government ID",
                IdNumber = !string.IsNullOrWhiteSpace(modelIdNum) ? modelIdNum.Trim() : null,
                Email = !string.IsNullOrWhiteSpace(row.SourceGuest?.Email) ? row.SourceGuest!.Email.Trim() : null,
                Address = !string.IsNullOrWhiteSpace(row.SourceGuest?.Address) ? row.SourceGuest!.Address.Trim() : null,
                Contact = row.Contact
            };

            if (row.SourceGuest != null)
            {
                if (row.SourceGuest.Age > 0)
                    details.AgeText = row.SourceGuest.Age.ToString();

                if (row.SourceGuest.DateOfBirth.HasValue && row.SourceGuest.DateOfBirth.Value.Year > 1900)
                    details.BirthDateText = row.SourceGuest.DateOfBirth.Value.ToString("MM/dd/yyyy");
            }

            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();

                if (row.GuestId > 0)
                {
                    using var guestCmd = new SqlCommand(
                        "SELECT TOP 1 * FROM [dbo].[tbl_Guests] WHERE [guest_id] = @GuestId;",
                        conn);
                    guestCmd.Parameters.Add("@GuestId", SqlDbType.Int).Value = row.GuestId;
                    using var reader = guestCmd.ExecuteReader();
                    if (reader.Read())
                        PopulateDetailsFromReader(reader, details);
                }

                if (string.IsNullOrWhiteSpace(details.IdNumber))
                {
                    foreach (var res in row.Reservations)
                    {
                        if (res.ReservationId <= 0) continue;
                        using var resCmd = new SqlCommand(
                            "SELECT TOP 1 * FROM [dbo].[Reservations] WHERE [ReservationId] = @ReservationId;",
                            conn);
                        resCmd.Parameters.Add("@ReservationId", SqlDbType.Int).Value = res.ReservationId;
                        using var reader = resCmd.ExecuteReader();
                        if (reader.Read())
                            PopulateDetailsFromReader(reader, details);

                        if (!string.IsNullOrWhiteSpace(details.IdNumber))
                            break;
                    }
                }
            }
            catch
            {
                // Ignore if table or column differs
            }

            return details;
        }

        private static void PopulateDetailsFromReader(SqlDataReader reader, GuestBookingDetails details)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                string col = reader.GetName(i);
                object val = reader.GetValue(i);
                if (val == null || val == DBNull.Value) continue;
                string strVal = val.ToString()!.Trim();
                if (string.IsNullOrWhiteSpace(strVal)) continue;

                if (col.Equals("id_type", StringComparison.OrdinalIgnoreCase) ||
                    col.Equals("IdType", StringComparison.OrdinalIgnoreCase))
                {
                    details.IdType = strVal;
                }
                else if (col.Equals("id_number", StringComparison.OrdinalIgnoreCase) ||
                         col.Equals("IdNumber", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(details.IdNumber))
                        details.IdNumber = strVal;
                }
                else if (col.Equals("date_of_birth", StringComparison.OrdinalIgnoreCase))
                {
                    details.BirthDateText = val is DateTime dt ? dt.ToString("MM/dd/yyyy") : strVal;
                }
                else if (col.Equals("age", StringComparison.OrdinalIgnoreCase))
                {
                    details.AgeText = strVal;
                }
                else if (col.Equals("email", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(details.Email))
                {
                    details.Email = strVal;
                }
                else if (col.Equals("address", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(details.Address))
                {
                    details.Address = strVal;
                }
                else if (col.Equals("phone_number", StringComparison.OrdinalIgnoreCase) && (string.IsNullOrWhiteSpace(details.Contact) || details.Contact == "—"))
                {
                    details.Contact = strVal;
                }
            }
        }

        private static bool IsStrictIdMatch(CheckInBookingRow row, string enteredId, out string idType, out string? expectedId)
        {
            var info = GetGuestBookingDetails(row);
            idType = info.IdType;
            expectedId = info.IdNumber;
            string normalizedEntered = enteredId.Trim();

            if (string.IsNullOrWhiteSpace(normalizedEntered))
                return false;

            if (string.IsNullOrWhiteSpace(expectedId))
                return false;

            return string.Equals(normalizedEntered, expectedId.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private void DgvCheckInBookings_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateReservationSummaryFromSelection();
        }

        private void UpdateReservationSummaryFromSelection()
        {
            var row = GetSelectedArrivalRow();
            if (row == null)
            {
                txtReservationSummary.Text = "Select an arrival reservation above to inspect guest, ID, and room details.";
                chkPhysicalIdChecked.Checked = false;
                chkRoomKeysHandedOver.Checked = false;
                UpdateCheckInButtonState();
                return;
            }

            var r = row.SourceReservation;
            var info = GetGuestBookingDetails(row);

            string email = string.IsNullOrWhiteSpace(info.Email) ? "—" : info.Email;
            string address = string.IsNullOrWhiteSpace(info.Address) ? "—" : info.Address;
            string contact = string.IsNullOrWhiteSpace(info.Contact) ? row.Contact : info.Contact;
            string submittedIdDisplay = string.IsNullOrWhiteSpace(info.IdNumber) ? "Not on file" : info.IdNumber;

            bool verified = _verifiedGroupKeys.Contains(row.GroupKey)
                            && IsStrictIdMatch(row, txtPhysicalIdNumber.Text, out _, out _);
            chkPhysicalIdChecked.Checked = verified;
            SyncArrivalRowIdCheckedFlag(row.GroupKey, verified);

            string roomDetails = string.Join(", ", row.Reservations.Select(item =>
            {
                string num = string.IsNullOrWhiteSpace(item.RoomNumber) ? item.RoomId.ToString() : item.RoomNumber.Trim();
                string type = string.IsNullOrWhiteSpace(item.RoomType) ? "Room" : item.RoomType.Trim();
                return $"#{num} ({type})";
            }));

            int adults = row.Reservations.Sum(x => GetOptionalInt(x, "Adults") ?? 0);
            int children = row.Reservations.Sum(x => GetOptionalInt(x, "Children") ?? 0);
            if (adults <= 0) adults = row.Guests;

            string dobPart = !string.IsNullOrWhiteSpace(info.BirthDateText)
                ? $"DOB: {info.BirthDateText}{(!string.IsNullOrWhiteSpace(info.AgeText) ? $" (Age {info.AgeText})" : "")}  |  "
                : (!string.IsNullOrWhiteSpace(info.AgeText) ? $"Age: {info.AgeText}  |  " : "");

            string bookingHeader = row.Reservations.Count > 1
                ? $"Reservations #{row.BookingNoDisplay} ({row.Reservations.Count} Rooms) - {row.Status}"
                : $"Reservation #{row.BookingNoDisplay} - {row.Status}";

            txtReservationSummary.Text =
                $"{bookingHeader}   |   Guest ID: #{row.GuestId}\r\n" +
                $"Guest: {row.Guest}  |  Contact: {contact}  |  {dobPart}Email: {email}\r\n" +
                $"Address: {address}\r\n" +
                $"ID Type: {info.IdType}  |  Submitted ID #: {submittedIdDisplay}  |  Verified: {(verified ? "YES" : "NO")}\r\n" +
                $"Rooms: {roomDetails}  |  Total Guests: {row.Guests} (Adults: {adults}, Children: {children})\r\n" +
                $"Schedule: {r.CheckInDate:MMM dd, yyyy hh:mm tt}  →  {r.CheckOutDate:MMM dd, yyyy hh:mm tt}";

            UpdateCheckInButtonState();
        }

        private void TxtFindGuestName_TextChanged(object? sender, EventArgs e) => FilterArrivalsGrid();
        private void BtnSearchCheckIn_Click(object? sender, EventArgs e) => FilterArrivalsGrid();

        private void BtnVerifyId_Click(object? sender, EventArgs e)
        {
            var row = GetSelectedArrivalRow();
            if (row == null)
            {
                MessageBox.Show("Select a reservation first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string enteredId = txtPhysicalIdNumber.Text.Trim();
            if (string.IsNullOrWhiteSpace(enteredId))
            {
                _verifiedGroupKeys.Remove(row.GroupKey);
                chkPhysicalIdChecked.Checked = false;
                SyncArrivalRowIdCheckedFlag(row.GroupKey, false);
                UpdateReservationSummaryFromSelection();
                MessageBox.Show("Enter the guest's Physical ID number before verifying.", "Physical ID Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhysicalIdNumber.Focus();
                return;
            }

            if (!IsStrictIdMatch(row, enteredId, out string idType, out string? expectedId))
            {
                _verifiedGroupKeys.Remove(row.GroupKey);
                chkPhysicalIdChecked.Checked = false;
                SyncArrivalRowIdCheckedFlag(row.GroupKey, false);
                UpdateReservationSummaryFromSelection();

                string reason = string.IsNullOrWhiteSpace(expectedId)
                    ? $"No {idType} ID number is recorded on Reservation #{row.BookingNoDisplay}."
                    : $"Entered ID #{enteredId} does not match the recorded {idType} ID #{expectedId}.";

                MessageBox.Show(reason, "ID Does Not Match", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPhysicalIdNumber.Focus();
                return;
            }

            _verifiedGroupKeys.Add(row.GroupKey);
            chkPhysicalIdChecked.Checked = true;
            SyncArrivalRowIdCheckedFlag(row.GroupKey, true);
            UpdateReservationSummaryFromSelection();

            MessageBox.Show(
                $"Verified: {idType} ID #{enteredId} matches Booking #{row.BookingNoDisplay} (Room(s): {row.Rooms}).",
                "ID Verified",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void BtnConfirmCheckIn_Click(object? sender, EventArgs e)
        {
            var row = GetSelectedArrivalRow();
            if (row == null)
            {
                MessageBox.Show("Select a reservation to check in.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string enteredId = txtPhysicalIdNumber.Text.Trim();
            if (string.IsNullOrWhiteSpace(enteredId))
            {
                MessageBox.Show("Enter the guest's Physical ID number before confirming check-in.", "Physical ID Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhysicalIdNumber.Focus();
                return;
            }

            if (!IsStrictIdMatch(row, enteredId, out string idType, out string? expectedId))
            {
                _verifiedGroupKeys.Remove(row.GroupKey);
                chkPhysicalIdChecked.Checked = false;
                SyncArrivalRowIdCheckedFlag(row.GroupKey, false);
                UpdateReservationSummaryFromSelection();

                string reason = string.IsNullOrWhiteSpace(expectedId)
                    ? $"Check-in blocked: no {idType} ID number is recorded on Booking #{row.BookingNoDisplay}."
                    : $"Check-in blocked: entered ID #{enteredId} does not match the recorded {idType} ID #{expectedId}.";

                MessageBox.Show(reason, "ID Mismatch — Cannot Check In", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPhysicalIdNumber.Focus();
                return;
            }

            if (!chkPhysicalIdChecked.Checked || !_verifiedGroupKeys.Contains(row.GroupKey))
            {
                MessageBox.Show(
                    "Check-in blocked: check 'Physical ID checked' and click 'Verify Selected ID' first.",
                    "ID Checked Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!chkRoomKeysHandedOver.Checked)
            {
                MessageBox.Show(
                    "Check-in blocked: check 'Room key(s) handed over to guest' before confirming check-in.",
                    "Room Key Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            foreach (var res in row.Reservations)
            {
                var (ok, _) = _reservationController.CheckInGuest(res.ReservationId, res.RoomId);
                if (!ok)
                {
                    UpdateReservationStatusDirect(res.ReservationId, "Checked-In");
                }
                UpdateRoomStatusDirect(res.RoomId, res.RoomNumber, "Occupied");
            }

            _verifiedGroupKeys.Remove(row.GroupKey);
            txtPhysicalIdNumber.Clear();
            chkPhysicalIdChecked.Checked = false;
            chkRoomKeysHandedOver.Checked = false;
            RefreshArrivalsAndStays();

            MessageBox.Show(
                $"Guest {row.Guest} has been checked into Room(s) {row.Rooms} after {idType} ID #{enteredId} verification.",
                "Check-In Confirmed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // --- Check-Out Tab Mechanics ---

        private void FilterActiveStaysGrid()
        {
            string query = txtCheckOutLookup.Text.Trim().ToLower();
            var filtered = string.IsNullOrEmpty(query)
                ? _activeStays
                : _activeStays.Where(r =>
                    r.BookingNoDisplay.ToLower().Contains(query) ||
                    r.GuestId.ToString().Contains(query) ||
                    r.GuestName.ToLower().Contains(query) ||
                    r.RoomsDisplay.ToLower().Contains(query)).ToList();

            dgvActiveStays.DataSource = null;
            dgvActiveStays.DataSource = filtered.Select(r => new
            {
                BookingNo = r.BookingNoDisplay,
                GuestId = r.GuestId,
                Guest = r.GuestName,
                Room = r.RoomsDisplay,
                RoomType = r.RoomTypesDisplay,
                CheckIn = r.CheckInDate.ToString("MMM dd, yyyy hh:mm tt"),
                CheckOut = r.CheckOutDate.ToString("MMM dd, yyyy hh:mm tt"),
                Total = $"PHP {r.DisplayTotal:N2}",
                Status = r.Status
            }).ToList();

            if (dgvActiveStays.Columns.Contains("BookingNo"))
                dgvActiveStays.Columns["BookingNo"].HeaderText = "Booking #";
            if (dgvActiveStays.Columns.Contains("GuestId"))
                dgvActiveStays.Columns["GuestId"].HeaderText = "Guest ID";
            if (dgvActiveStays.Columns.Contains("RoomType"))
                dgvActiveStays.Columns["RoomType"].HeaderText = "Room Type";
            if (dgvActiveStays.Columns.Contains("CheckIn"))
                dgvActiveStays.Columns["CheckIn"].HeaderText = "Check-In";
            if (dgvActiveStays.Columns.Contains("CheckOut"))
                dgvActiveStays.Columns["CheckOut"].HeaderText = "Check-Out";

            UpdateSelectedStayCard();
        }

        private ActiveStayGroupRow? GetSelectedActiveStay()
        {
            if (dgvActiveStays.Rows.Count == 0)
                return null;

            DataGridViewRow? targetRow = (dgvActiveStays.CurrentRow != null && dgvActiveStays.CurrentRow.Index >= 0)
                ? dgvActiveStays.CurrentRow
                : dgvActiveStays.Rows[0];

            string bookingText = targetRow?.Cells["BookingNo"]?.Value?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(bookingText))
                return null;

            return _activeStays.FirstOrDefault(r => string.Equals(r.BookingNoDisplay, bookingText, StringComparison.OrdinalIgnoreCase));
        }

        private void DgvActiveStays_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateSelectedStayCard();
        }

        private void UpdateSelectedStayCard()
        {
            var stay = GetSelectedActiveStay();
            if (stay == null)
            {
                lblOutGuestValue.Text = "No active stay selected";
                lblOutRoomValue.Text = "—";
                lblOutStayValue.Text = "—";
                return;
            }

            lblOutGuestValue.Text = stay.GuestName;
            lblOutRoomValue.Text = $"{stay.RoomsDisplay} ({stay.RoomTypesDisplay})";
            lblOutStayValue.Text = $"{stay.CheckInDate:MMM dd, hh:mm tt}  →  {stay.CheckOutDate:MMM dd, hh:mm tt}  |  Total: PHP {stay.DisplayTotal:N2}";
        }

        private void TxtCheckOutLookup_TextChanged(object? sender, EventArgs e) => FilterActiveStaysGrid();
        private void BtnSearchCheckOut_Click(object? sender, EventArgs e) => FilterActiveStaysGrid();

        private static DbPaymentCheckResult CheckDatabasePaymentForStayGroup(List<ReservationModel> reservations, string bookingDisplay)
        {
            var resIds = reservations.Select(r => r.ReservationId).Where(id => id > 0).Distinct().ToList();
            decimal roomCharges = reservations.Sum(r => Math.Max(0m, r.TotalAmount));
            decimal otherCharges = 0m;
            decimal settlementPaid = 0m;
            bool hasSettlementRow = false;
            bool skippedInitialReservationFee = false;

            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();

                if (resIds.Count > 0)
                {
                    var pNames = resIds.Select((_, i) => $"@r{i}").ToList();

                    using (var resCmd = new SqlCommand(
                        $"SELECT COALESCE(SUM([TotalAmount]), 0) FROM [dbo].[Reservations] WHERE [ReservationId] IN ({string.Join(", ", pNames)});",
                        conn))
                    {
                        for (int i = 0; i < resIds.Count; i++)
                            resCmd.Parameters.Add(pNames[i], SqlDbType.Int).Value = resIds[i];
                        decimal dbSum = Convert.ToDecimal(resCmd.ExecuteScalar() ?? 0m);
                        if (dbSum > 0m) roomCharges = dbSum;
                    }

                    using (var chgCmd = new SqlCommand(
                        $"SELECT COALESCE(SUM([Amount]), 0) FROM [dbo].[tbl_RoomCharges] WHERE [ReservationId] IN ({string.Join(", ", pNames)});",
                        conn))
                    {
                        for (int i = 0; i < resIds.Count; i++)
                            chgCmd.Parameters.Add(pNames[i], SqlDbType.Int).Value = resIds[i];
                        otherCharges = Convert.ToDecimal(chgCmd.ExecuteScalar() ?? 0m);
                    }

                    using (var payCmd = new SqlCommand($@"
                        SELECT [PaymentMethod], [AmountPaid], [PaymentStatus]
                        FROM [dbo].[tbl_Payments]
                        WHERE [ReservationId] IN ({string.Join(", ", pNames)})
                        ORDER BY [PaymentId] ASC;",
                        conn))
                    {
                        for (int i = 0; i < resIds.Count; i++)
                            payCmd.Parameters.Add(pNames[i], SqlDbType.Int).Value = resIds[i];

                        using var reader = payCmd.ExecuteReader();
                        while (reader.Read())
                        {
                            string method = reader.IsDBNull(0) ? "" : reader.GetString(0).Trim();
                            decimal amt = reader.IsDBNull(1) ? 0m : Convert.ToDecimal(reader.GetValue(1));
                            string payStatus = reader.IsDBNull(2) ? "Paid" : reader.GetString(2).Trim();

                            if (amt <= 0m || payStatus.Equals("Failed", StringComparison.OrdinalIgnoreCase) || payStatus.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                                continue;

                            if (!skippedInitialReservationFee &&
                                amt == ReservationFeeDeduction &&
                                (method.Contains("Reservation Fee", StringComparison.OrdinalIgnoreCase) ||
                                 method.Contains("Online", StringComparison.OrdinalIgnoreCase)))
                            {
                                skippedInitialReservationFee = true;
                                continue;
                            }

                            settlementPaid += amt;
                            hasSettlementRow = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return new DbPaymentCheckResult
                {
                    IsPaidInDatabase = false,
                    RemainingBalance = Math.Max(0.01m, (roomCharges + otherCharges) - Math.Min(ReservationFeeDeduction, roomCharges + otherCharges)),
                    Reason = $"Database payment check failed for Booking #{bookingDisplay}: {ex.Message}"
                };
            }

            decimal gross = roomCharges + otherCharges;
            decimal feeCredit = Math.Min(ReservationFeeDeduction, gross);
            decimal netDue = Math.Max(0m, gross - feeCredit);
            decimal remaining = Math.Max(0m, netDue - settlementPaid);

            bool isPaid = remaining <= 0m && (hasSettlementRow || netDue <= 0m);
            if (!isPaid && remaining <= 0m)
                remaining = netDue > 0m ? netDue : 0.01m;

            return new DbPaymentCheckResult
            {
                IsPaidInDatabase = isPaid,
                RemainingBalance = remaining,
                Reason = isPaid
                    ? ""
                    : $"Booking #{bookingDisplay} has no confirmed settlement in [dbo].[tbl_Payments] (Balance Due: PHP {remaining:N2})."
            };
        }

        private void BtnConfirmCheckOut_Click(object? sender, EventArgs e)
        {
            var stay = GetSelectedActiveStay();
            if (stay == null)
            {
                MessageBox.Show("Select an active checked-in stay to check out.", "No Active Stay", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var groupCheck = CheckDatabasePaymentForStayGroup(stay.Reservations, stay.BookingNoDisplay);
            if (!groupCheck.IsPaidInDatabase || groupCheck.RemainingBalance > 0m)
            {
                var openBilling = MessageBox.Show(
                    $"Check-out blocked: {stay.GuestName} has no confirmed payment in the database.\n\n" +
                    $"• {groupCheck.Reason}\n\n" +
                    $"Open Billing / Payment now to record payment in [dbo].[tbl_Payments]?",
                    "Unpaid — Check-Out Blocked",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (openBilling == DialogResult.Yes)
                {
                    OpenBillingAfterCheckOut(stay.PrimaryReservationId, stay.GuestName, stay.GuestId);
                }
                return;
            }

            DateTime now = DateTime.Now;
            if (now < stay.CheckOutDate)
            {
                TimeSpan remaining = stay.CheckOutDate - now;
                string remainingText = remaining.TotalDays >= 1
                    ? $"{(int)remaining.TotalDays} day(s) and {remaining.Hours} hour(s)"
                    : $"{Math.Max(1, (int)Math.Ceiling(remaining.TotalMinutes))} minute(s)";

                var confirmEarly = MessageBox.Show(
                    $"Are you sure you want to check out? Your stay is still due until {stay.CheckOutDate:MMM dd, yyyy hh:mm tt} ({remainingText} remaining).\n\n" +
                    $"Booking #{stay.BookingNoDisplay} ({stay.GuestName})",
                    "Early Check-Out Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmEarly != DialogResult.Yes)
                    return;
            }

            string guestName = stay.GuestName;
            string roomsDisplay = stay.RoomsDisplay;

            foreach (var res in stay.Reservations)
            {
                var (ok, _) = _reservationController.CheckOutGuest(res.ReservationId, res.RoomId);
                if (!ok)
                {
                    UpdateReservationStatusDirect(res.ReservationId, "Checked-Out");
                }
                UpdateRoomStatusDirect(res.RoomId, res.RoomNumber, "Available");
            }

            txtCheckOutLookup.Clear();
            RefreshArrivalsAndStays();

            MessageBox.Show(
                $"Guest {guestName} has been checked out and Room(s) {roomsDisplay} are now Available.",
                "Check-Out Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void OpenBillingAfterCheckOut(int reservationId, string guestName, int guestId = 0)
        {
            var billingForm = new BillingForm();
            billingForm.LoadStayForCheckOut(reservationId);

            if (this.Parent is Panel hostPanel)
            {
                if (this.FindForm() is Form parentDashboard)
                {
                    foreach (Control c in parentDashboard.Controls)
                    {
                        if (c is Panel sidebar)
                        {
                            foreach (Button btn in sidebar.Controls.OfType<Button>())
                            {
                                if (btn.Text.Contains("Billing", StringComparison.OrdinalIgnoreCase))
                                {
                                    btn.BackColor = Color.FromArgb(26, 115, 72);
                                }
                                else if (btn.Text.Contains("Check-In", StringComparison.OrdinalIgnoreCase))
                                {
                                    btn.BackColor = Color.FromArgb(184, 172, 102);
                                }
                            }
                        }
                    }
                }

                hostPanel.Controls.Clear();
                billingForm.TopLevel = false;
                billingForm.FormBorderStyle = FormBorderStyle.None;
                billingForm.Dock = DockStyle.Fill;
                hostPanel.Controls.Add(billingForm);
                billingForm.Show();
                this.Close();
                return;
            }

            billingForm.Show();
        }

        private decimal ResolveNightlyRateForReservation(ReservationModel res, Dictionary<int, RoomModel> roomLookup)
        {
            if (res.RoomId > 0 && roomLookup.TryGetValue(res.RoomId, out var rm) && rm.PricePerNight > 0)
                return rm.PricePerNight;

            double totalHours = Math.Max(1, (res.CheckOutDate - res.CheckInDate).TotalHours);
            int currentNights = Math.Max(1, (int)Math.Ceiling(totalHours / 24.0));
            return res.TotalAmount > 0 ? Math.Round(res.TotalAmount / currentNights, 2) : 0m;
        }

        private void BtnExtendCheckout_Click(object? sender, EventArgs e)
        {
            var stay = GetSelectedActiveStay();
            if (stay == null)
            {
                MessageBox.Show("Select an active checked-in stay to extend.", "No Active Stay", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var rooms = _roomController.GetAllRooms() ?? new List<RoomModel>();
            var roomLookup = rooms.ToDictionary(r => r.RoomId, r => r);

            DateTime newOut = stay.CheckOutDate.AddDays(1);
            decimal addedChargeTotal = 0m;
            bool allUpdated = true;

            foreach (var res in stay.Reservations)
            {
                decimal nightlyRate = ResolveNightlyRateForReservation(res, roomLookup);
                decimal newTotal = res.TotalAmount + nightlyRate;
                addedChargeTotal += nightlyRate;

                if (!TryUpdateCheckOutAndTotal(res, newOut, newTotal))
                {
                    allUpdated = false;
                }
            }

            if (allUpdated)
            {
                decimal updatedGroupTotal = stay.TotalAmount + addedChargeTotal;
                RefreshArrivalsAndStays();
                MessageBox.Show(
                    $"Checkout extended to {newOut:MMM dd, yyyy hh:mm tt} for Room(s) {stay.RoomsDisplay}.\n" +
                    $"Added +1 Night Charge: PHP {addedChargeTotal:N2}\n" +
                    $"New Total Balance: PHP {updatedGroupTotal:N2}",
                    "Checkout Extended & Balance Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Could not extend checkout date and total balance.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static (bool Success, string Message) UpdateReservationStatusDirect(int reservationId, string newStatus)
        {
            if (reservationId <= 0)
                return (false, "Invalid reservation ID.");

            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();

                using var cmd = new SqlCommand(
                    "UPDATE [dbo].[Reservations] SET [Status] = @Status WHERE [ReservationId] = @ReservationId;",
                    conn);
                cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = newStatus;
                cmd.Parameters.Add("@ReservationId", SqlDbType.Int).Value = reservationId;

                int rows = cmd.ExecuteNonQuery();
                return rows > 0
                    ? (true, string.Empty)
                    : (false, "No reservation row was updated.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        private bool TryUpdateCheckOutAndTotal(ReservationModel res, DateTime newCheckOut, decimal newTotalAmount)
        {
            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();

                using var cmd = new SqlCommand(
                    "UPDATE [dbo].[Reservations] SET [CheckOutDate] = @CheckOutDate, [TotalAmount] = @TotalAmount WHERE [ReservationId] = @ReservationId;",
                    conn);
                cmd.Parameters.Add("@CheckOutDate", SqlDbType.DateTime).Value = newCheckOut;
                cmd.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = newTotalAmount;
                cmd.Parameters.Add("@ReservationId", SqlDbType.Int).Value = res.ReservationId;
                if (cmd.ExecuteNonQuery() > 0)
                {
                    res.CheckOutDate = newCheckOut;
                    res.TotalAmount = newTotalAmount;
                    return true;
                }
            }
            catch
            {
                // Fall through
            }

            return false;
        }

        private static void UpdateRoomStatusDirect(int roomId, string? roomNumber, string status)
        {
            string normalizedRoomNo = (roomNumber ?? "").Trim().TrimStart('#');
            if (roomId <= 0 && string.IsNullOrWhiteSpace(normalizedRoomNo)) return;

            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();

                string[] statusCols = { "status", "Status" };
                string[] roomNumCols = { "RoomNumber", "room_number", "RoomNo" };
                string[] roomIdCols = { "RoomId", "room_id", "Id" };

                foreach (string sCol in statusCols)
                {
                    foreach (string rCol in roomNumCols)
                    {
                        if (string.IsNullOrWhiteSpace(normalizedRoomNo)) break;
                        try
                        {
                            using var cmd = new SqlCommand(
                                $"UPDATE [dbo].[tbl_Rooms] SET [{sCol}] = @Status WHERE [{rCol}] = @RoomNumber;",
                                conn);
                            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = status;
                            cmd.Parameters.Add("@RoomNumber", SqlDbType.NVarChar, 50).Value = normalizedRoomNo;
                            if (cmd.ExecuteNonQuery() > 0) return;
                        }
                        catch
                        {
                            // Try next column combination
                        }
                    }

                    foreach (string idCol in roomIdCols)
                    {
                        if (roomId <= 0) break;
                        try
                        {
                            using var cmd = new SqlCommand(
                                $"UPDATE [dbo].[tbl_Rooms] SET [{sCol}] = @Status WHERE [{idCol}] = @RoomId;",
                                conn);
                            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = status;
                            cmd.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                            if (cmd.ExecuteNonQuery() > 0) return;
                        }
                        catch
                        {
                            // Try next column combination
                        }
                    }
                }
            }
            catch
            {
                // Ignore if table or column differs
            }
        }

        private static string? GetOptionalString(object obj, params string[] names)
        {
            foreach (string name in names)
            {
                var prop = obj.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                object? val = prop?.GetValue(obj);
                if (val != null && !string.IsNullOrWhiteSpace(val.ToString()))
                    return val.ToString()!.Trim();
            }
            return null;
        }

        private static int? GetOptionalInt(object obj, params string[] names)
        {
            foreach (string name in names)
            {
                var prop = obj.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                object? val = prop?.GetValue(obj);
                if (val != null && int.TryParse(val.ToString(), out int parsed))
                    return parsed;
            }
            return null;
        }
    }
}