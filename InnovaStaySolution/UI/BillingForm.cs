using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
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
        private const decimal ReservationFeeDeduction = 1000.00m;

        private readonly ReservationController _reservationController;
        private readonly GuestController _guestController;
        private readonly RoomController _roomController;
        private readonly List<FolioStayGroup> _allStays = new List<FolioStayGroup>();
        private List<FolioStayGroup> _filteredStays = new List<FolioStayGroup>();
        private readonly HashSet<string> _settledGroupKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private int? _pendingReservationIdToSelect;
        private bool _isLoadingStays;
        private decimal _currentBalanceDue;
        private decimal _currentGrossTotal;
        private decimal _currentFeeCreditApplied;

        private sealed class FolioRoomLine
        {
            public int ReservationId { get; set; }
            public int RoomId { get; set; }
            public string RoomNumber { get; set; } = "";
            public string RoomType { get; set; } = "";
            public decimal RoomCharges { get; set; }
        }

        private sealed class FolioStayGroup
        {
            public string GroupKey { get; set; } = "";
            public int PrimaryReservationId { get; set; }
            public int GuestId { get; set; }
            public string GuestName { get; set; } = "";
            public string Status { get; set; } = "";
            public DateTime CheckInDate { get; set; }
            public DateTime CheckOutDate { get; set; }
            public List<FolioRoomLine> Rooms { get; set; } = new List<FolioRoomLine>();

            public decimal TotalRoomCharges => Rooms.Sum(r => r.RoomCharges);

            public string RoomsSummary => Rooms.Count == 1
                ? $"Room {Rooms[0].RoomNumber}"
                : $"Rooms {string.Join(", ", Rooms.Select(r => r.RoomNumber))}";

            public string RoomsWithTypeSummary => string.Join(", ", Rooms.Select(r => $"Room {r.RoomNumber} ({r.RoomType})"));

            public string BookingIdsSummary => Rooms.Count == 1
                ? $"#{PrimaryReservationId}"
                : $"#{string.Join(", #", Rooms.Select(r => r.ReservationId))}";

            public string DisplayText =>
                $"{GuestName}  •  {RoomsSummary} ({Status})";
        }

        private sealed class AddOnRow
        {
            public string Description { get; set; } = "";
            public decimal Amount { get; set; }
            public DateTime DateCharged { get; set; }
        }

        private sealed partial class PrintableReceiptWindow : Form
        {
            public PrintableReceiptWindow(string guestName, string bookingSummary, string receiptText)
            {
                InitializeComponent();

                lblReceiptSubtitle.Text = $"{guestName}  •  Booking {bookingSummary}  •  {DateTime.Now:MMM dd, yyyy hh:mm tt}";
                txtReceiptBody.Text = receiptText;

                btnPrintReceipt.Click += BtnPrintReceipt_Click;
                btnCloseReceipt.Click += (s, e) => Close();
            }

            private void BtnPrintReceipt_Click(object? sender, EventArgs e)
            {
                try
                {
                    using var doc = new PrintDocument();
                    doc.DocumentName = $"InnovaStay_Receipt_{DateTime.Now:yyyyMMdd_HHmmss}";

                    string textToPrint = txtReceiptBody.Text;
                    int charIndex = 0;

                    doc.PrintPage += (s, ev) =>
                    {
                        if (ev.Graphics == null) return;
                        using var printFont = new Font("Consolas", 10F);
                        RectangleF bounds = ev.MarginBounds;

                        ev.Graphics.MeasureString(
                            textToPrint.Substring(charIndex),
                            printFont,
                            bounds.Size,
                            StringFormat.GenericTypographic,
                            out int charsFitted,
                            out int linesFilled);

                        charsFitted = Math.Max(1, Math.Min(charsFitted, textToPrint.Length - charIndex));
                        ev.Graphics.DrawString(
                            textToPrint.Substring(charIndex, charsFitted),
                            printFont,
                            Brushes.Black,
                            bounds);

                        charIndex += charsFitted;
                        ev.HasMorePages = charIndex < textToPrint.Length;
                    };

                    using var printDlg = new PrintDialog
                    {
                        Document = doc,
                        UseEXDialog = true
                    };

                    if (printDlg.ShowDialog(this) == DialogResult.OK)
                    {
                        doc.Print();
                        MessageBox.Show("Receipt sent to printer.", "Printed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Unable to print receipt: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private sealed class CashlessPaymentWindow : Form
        {
            public string ReferenceId { get; private set; } = "";

            public CashlessPaymentWindow(string method, string bookingSummary, string guestName, decimal amountToPay)
            {
                Text = $"InnovaStay - {method} Payment";
                Size = new Size(420, 430);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = Color.White;

                var pnlTop = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 62,
                    BackColor = Color.FromArgb(20, 26, 40)
                };
                var lblHead = new Label
                {
                    Text = $"{method} QR Payment",
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(18, 10),
                    AutoSize = true
                };
                var lblSub = new Label
                {
                    Text = $"{guestName}  •  Booking {bookingSummary}",
                    Font = new Font("Segoe UI", 8.75F),
                    ForeColor = Color.FromArgb(215, 210, 175),
                    Location = new Point(18, 36),
                    AutoSize = true
                };
                pnlTop.Controls.AddRange(new Control[] { lblHead, lblSub });

                var lblAmt = new Label
                {
                    Text = $"Amount to Pay: PHP {amountToPay:N2}",
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(46, 125, 50),
                    Location = new Point(22, 74),
                    AutoSize = true
                };

                var pbQr = new PictureBox
                {
                    Location = new Point(125, 104),
                    Size = new Size(150, 150),
                    BorderStyle = BorderStyle.FixedSingle,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = BuildQrMatrixBitmap($"INNOVASTAY|{method.ToUpperInvariant()}|RES:{bookingSummary}|AMT:{amountToPay:0.00}", 150, 150)
                };

                var lblRef = new Label
                {
                    Text = "Reference ID *:",
                    Font = new Font("Segoe UI", 9.25F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(20, 26, 40),
                    Location = new Point(22, 270),
                    AutoSize = true
                };

                var txtRef = new TextBox
                {
                    Location = new Point(22, 294),
                    Size = new Size(360, 28),
                    Font = new Font("Segoe UI", 9.5F),
                    PlaceholderText = $"Enter {method} Reference ID..."
                };

                var btnConfirm = new Button
                {
                    Text = "Confirm Payment",
                    Location = new Point(150, 340),
                    Size = new Size(145, 36),
                    BackColor = Color.FromArgb(46, 125, 50),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.25F, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(302, 340),
                    Size = new Size(80, 36),
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(20, 26, 40),
                    Font = new Font("Segoe UI", 9.25F),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };

                btnConfirm.Click += (s, e) =>
                {
                    string val = txtRef.Text.Trim();
                    if (string.IsNullOrWhiteSpace(val))
                    {
                        MessageBox.Show($"Please enter the {method} Reference ID.", "Reference ID Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtRef.Focus();
                        return;
                    }
                    ReferenceId = val;
                    DialogResult = DialogResult.OK;
                    Close();
                };

                btnCancel.Click += (s, e) =>
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                };

                AcceptButton = btnConfirm;
                CancelButton = btnCancel;
                Controls.AddRange(new Control[] { pnlTop, lblAmt, pbQr, lblRef, txtRef, btnConfirm, btnCancel });
            }
        }

        public BillingForm()
        {
            InitializeComponent();
            _reservationController = new ReservationController();
            _guestController = new GuestController();
            _roomController = new RoomController();

            btnSearchGuest.Click += (s, e) => FilterStays();
            txtGuestSearch.TextChanged += (s, e) => FilterStays();
            btnAddFoodLaundry.Click += BtnAddFoodLaundry_Click;
            btnViewAddOns.Click += BtnViewAddOns_Click;
            btnPay.Click += BtnPay_Click;
            cmbPaymentMethod.SelectedIndexChanged += (s, e) => UpdateAmountReceivedState();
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

        public static decimal GetRemainingBalance(int reservationId)
        {
            if (reservationId <= 0) return 0m;

            decimal roomCharges = 0m;
            decimal otherCharges = 0m;
            decimal additionalSettlementPaid = 0m;

            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();

                using (var resCmd = new SqlCommand(
                    "SELECT TOP 1 [TotalAmount], [Status] FROM [dbo].[Reservations] WHERE [ReservationId] = @ReservationId;",
                    conn))
                {
                    resCmd.Parameters.Add("@ReservationId", SqlDbType.Int).Value = reservationId;
                    using var r = resCmd.ExecuteReader();
                    if (r.Read())
                    {
                        if (!r.IsDBNull(0))
                            roomCharges = Convert.ToDecimal(r.GetValue(0));
                        string st = r.IsDBNull(1) ? "" : r.GetString(1).Trim();
                        if (st.Equals("Paid", StringComparison.OrdinalIgnoreCase) ||
                            st.Equals("Settled", StringComparison.OrdinalIgnoreCase))
                        {
                            return 0m;
                        }
                    }
                }

                using (var chgCmd = new SqlCommand(
                    "SELECT COALESCE(SUM([Amount]), 0) FROM [dbo].[tbl_RoomCharges] WHERE [ReservationId] = @ReservationId;",
                    conn))
                {
                    chgCmd.Parameters.Add("@ReservationId", SqlDbType.Int).Value = reservationId;
                    otherCharges = Convert.ToDecimal(chgCmd.ExecuteScalar() ?? 0m);
                }

                additionalSettlementPaid = ReadAdditionalSettlementPayments(conn, new[] { reservationId });
            }
            catch
            {
                return 0m;
            }

            decimal gross = roomCharges + otherCharges;
            decimal feeCredit = Math.Min(ReservationFeeDeduction, gross);
            decimal netAfterFee = Math.Max(0m, gross - feeCredit);
            return Math.Max(0m, netAfterFee - additionalSettlementPaid);
        }

        private static decimal ReadAdditionalSettlementPayments(SqlConnection conn, IEnumerable<int> reservationIds)
        {
            var idList = reservationIds.Where(id => id > 0).Distinct().ToList();
            if (idList.Count == 0) return 0m;

            decimal total = 0m;
            bool skippedInitialReservationFee = false;

            var paramNames = idList.Select((_, idx) => $"@id{idx}").ToList();
            using var payCmd = new SqlCommand($@"
                SELECT [PaymentMethod], [AmountPaid]
                FROM [dbo].[tbl_Payments]
                WHERE [ReservationId] IN ({string.Join(", ", paramNames)})
                  AND COALESCE([PaymentStatus], 'Paid') NOT IN ('Failed', 'Cancelled', 'Canceled')
                ORDER BY [PaymentId] ASC;",
                conn);

            for (int i = 0; i < idList.Count; i++)
                payCmd.Parameters.Add(paramNames[i], SqlDbType.Int).Value = idList[i];

            using var r = payCmd.ExecuteReader();
            while (r.Read())
            {
                string method = r.IsDBNull(0) ? "" : r.GetString(0).Trim();
                decimal amt = r.IsDBNull(1) ? 0m : Convert.ToDecimal(r.GetValue(1));
                if (amt <= 0m) continue;

                if (!skippedInitialReservationFee &&
                    amt == ReservationFeeDeduction &&
                    (method.Contains("Reservation Fee", StringComparison.OrdinalIgnoreCase) ||
                     method.Contains("Online", StringComparison.OrdinalIgnoreCase)))
                {
                    skippedInitialReservationFee = true;
                    continue;
                }

                total += amt;
            }

            return total;
        }

        private void BillingForm_Load(object? sender, EventArgs e)
        {
            if (cmbPaymentMethod.Items.Count > 0 && cmbPaymentMethod.SelectedIndex < 0)
                cmbPaymentMethod.SelectedIndex = 0;

            LoadFolioStays();
            UpdateAmountReceivedState();

            if (_pendingReservationIdToSelect.HasValue && _pendingReservationIdToSelect.Value > 0)
            {
                SelectReservationById(_pendingReservationIdToSelect.Value);
            }
        }

        private bool IsCashPaymentSelected()
        {
            string method = cmbPaymentMethod.SelectedItem?.ToString() ?? cmbPaymentMethod.Text ?? "Cash";
            return string.Equals(method.Trim(), "Cash", StringComparison.OrdinalIgnoreCase);
        }

        private void UpdateAmountReceivedState()
        {
            bool isCash = IsCashPaymentSelected();
            txtPaymentAmount.Enabled = isCash;
            txtPaymentAmount.BackColor = isCash
                ? Color.White
                : Color.FromArgb(228, 231, 236);
            txtPaymentAmount.ForeColor = isCash
                ? Color.FromArgb(20, 26, 40)
                : Color.FromArgb(120, 126, 136);

            if (!isCash)
            {
                txtPaymentAmount.Text = _currentBalanceDue.ToString("0.00", CultureInfo.InvariantCulture);
            }

            UpdateChange();
        }

        private static Bitmap BuildQrMatrixBitmap(string text, int width, int height)
        {
            int modules = 21;
            var matrix = new bool[modules, modules];

            void DrawFinder(int top, int left)
            {
                for (int r = -1; r <= 7; r++)
                {
                    for (int c = -1; c <= 7; c++)
                    {
                        int rr = top + r;
                        int cc = left + c;
                        if (rr < 0 || cc < 0 || rr >= modules || cc >= modules) continue;
                        bool border = r == 0 || r == 6 || c == 0 || c == 6;
                        bool center = r >= 2 && r <= 4 && c >= 2 && c <= 4;
                        matrix[rr, cc] = border || center;
                    }
                }
            }

            DrawFinder(0, 0);
            DrawFinder(0, modules - 7);
            DrawFinder(modules - 7, 0);

            int hash = 17;
            foreach (char ch in text)
                hash = unchecked(hash * 31 + ch);

            for (int r = 0; r < modules; r++)
            {
                for (int c = 0; c < modules; c++)
                {
                    bool inFinder = (r < 8 && c < 8) || (r < 8 && c >= modules - 8) || (r >= modules - 8 && c < 8);
                    if (inFinder) continue;
                    int mix = unchecked(hash ^ (r * 73856093) ^ (c * 19349663));
                    matrix[r, c] = (mix & 1) == 0;
                }
            }

            var bmp = new Bitmap(Math.Max(1, width), Math.Max(1, height));
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.White);

            int pad = 4;
            float cellW = (bmp.Width - pad * 2f) / modules;
            float cellH = (bmp.Height - pad * 2f) / modules;
            using var brush = new SolidBrush(Color.FromArgb(20, 26, 40));

            for (int r = 0; r < modules; r++)
            {
                for (int c = 0; c < modules; c++)
                {
                    if (matrix[r, c])
                    {
                        g.FillRectangle(brush, pad + c * cellW, pad + r * cellH, cellW + 0.5f, cellH + 0.5f);
                    }
                }
            }

            return bmp;
        }

        private Dictionary<int, string> BuildGuestNameLookup()
        {
            var lookup = new Dictionary<int, string>();

            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();
                using var cmd = new SqlCommand("SELECT [guest_id], [first_name], [middle_name], [last_name] FROM [dbo].[tbl_Guests];", conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int gid = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                    if (gid <= 0) continue;

                    string fn = reader.IsDBNull(1) ? "" : reader.GetString(1).Trim();
                    string mn = reader.IsDBNull(2) ? "" : reader.GetString(2).Trim();
                    string ln = reader.IsDBNull(3) ? "" : reader.GetString(3).Trim();
                    string full = string.Join(" ", new[] { fn, mn, ln }.Where(x => !string.IsNullOrWhiteSpace(x))).Trim();
                    if (!string.IsNullOrWhiteSpace(full))
                        lookup[gid] = full;
                }
            }
            catch
            {
                // Fall back to GuestController below
            }

            try
            {
                var guests = _guestController.GetAllGuests() ?? new List<GuestModel>();
                foreach (var g in guests)
                {
                    if (g == null || g.GuestId <= 0 || lookup.ContainsKey(g.GuestId)) continue;
                    string full = string.IsNullOrWhiteSpace(g.FullName)
                        ? string.Join(" ", new[] { g.FirstName, g.MiddleName, g.LastName }.Where(x => !string.IsNullOrWhiteSpace(x))).Trim()
                        : g.FullName.Trim();

                    if (!string.IsNullOrWhiteSpace(full))
                        lookup[g.GuestId] = full;
                }
            }
            catch
            {
                // Ignore if GuestController fails
            }

            return lookup;
        }

        private static string BuildStayGroupKey(ReservationModel r)
        {
            string identity = r.GuestId > 0
                ? $"G{r.GuestId}"
                : $"N{(r.GuestName ?? "").Trim().ToLowerInvariant()}";
            return $"{identity}|{r.CheckInDate:yyyyMMddHHmm}|{r.CheckOutDate:yyyyMMddHHmm}";
        }

        private void cmbActiveStays_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoadingStays) return;
            RefreshSelectedFolio();
        }

        private void LoadFolioStays()
        {
            _allStays.Clear();
            var guestNames = BuildGuestNameLookup();
            var rooms = _roomController.GetAllRooms() ?? new List<RoomModel>();
            var roomLookup = rooms.ToDictionary(r => r.RoomId, r => r);
            var recent = _reservationController.GetRecentReservations(500) ?? new List<ReservationModel>();

            var eligibleRows = new List<ReservationModel>();
            foreach (var r in recent.OrderByDescending(x => x.ReservationId))
            {
                if (r == null || r.ReservationId <= 0) continue;

                string st = (r.Status ?? "").Trim();
                if (st.Equals("Checked-Out", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("CheckedOut", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("Checked Out", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("Canceled", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("Reserved", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("Confirmed", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("Pending", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("Paid", StringComparison.OrdinalIgnoreCase) ||
                    st.Equals("Settled", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                eligibleRows.Add(r);
            }

            foreach (var grp in eligibleRows.GroupBy(BuildStayGroupKey))
            {
                string groupKey = grp.Key;
                if (_settledGroupKeys.Contains(groupKey))
                    continue;

                var ordered = grp.OrderBy(x => x.ReservationId).ToList();
                var first = ordered[0];

                string resolvedGuestName = guestNames.TryGetValue(first.GuestId, out string? dbName) && !string.IsNullOrWhiteSpace(dbName)
                    ? dbName
                    : (!string.IsNullOrWhiteSpace(first.GuestName) ? first.GuestName.Trim() : $"Guest #{first.GuestId}");

                var roomLines = ordered.Select(item =>
                {
                    roomLookup.TryGetValue(item.RoomId, out var rm);
                    string rNum = !string.IsNullOrWhiteSpace(item.RoomNumber)
                        ? item.RoomNumber.Trim()
                        : (rm?.RoomNumber?.Trim() ?? item.RoomId.ToString());
                    string rType = !string.IsNullOrWhiteSpace(item.RoomType)
                        ? item.RoomType.Trim()
                        : (rm?.RoomType?.Trim() ?? "Room");

                    return new FolioRoomLine
                    {
                        ReservationId = item.ReservationId,
                        RoomId = item.RoomId,
                        RoomNumber = rNum,
                        RoomType = rType,
                        RoomCharges = item.TotalAmount
                    };
                }).ToList();

                var stayGroup = new FolioStayGroup
                {
                    GroupKey = groupKey,
                    PrimaryReservationId = first.ReservationId,
                    GuestId = first.GuestId,
                    GuestName = resolvedGuestName,
                    Status = string.IsNullOrWhiteSpace(first.Status) ? "Checked-In" : first.Status.Trim(),
                    CheckInDate = first.CheckInDate,
                    CheckOutDate = first.CheckOutDate,
                    Rooms = roomLines
                };

                if (ComputeRemainingBalance(stayGroup) <= 0m)
                    continue;

                _allStays.Add(stayGroup);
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
                    ? _allStays.Where(s => !_settledGroupKeys.Contains(s.GroupKey)).ToList()
                    : _allStays.Where(s =>
                        !_settledGroupKeys.Contains(s.GroupKey) &&
                        (s.GuestName.ToLowerInvariant().Contains(q) ||
                         s.RoomsSummary.ToLowerInvariant().Contains(q) ||
                         s.Rooms.Any(rm => rm.ReservationId.ToString().Contains(q)))).ToList();

                cmbActiveStays.DataSource = null;
                cmbActiveStays.DisplayMember = nameof(FolioStayGroup.DisplayText);
                cmbActiveStays.ValueMember = nameof(FolioStayGroup.PrimaryReservationId);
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
                if (_filteredStays[i].Rooms.Any(rm => rm.ReservationId == reservationId))
                {
                    cmbActiveStays.SelectedIndex = i;
                    RefreshSelectedFolio();
                    return;
                }
            }
        }

        private FolioStayGroup? GetCurrentStay()
        {
            if (cmbActiveStays.SelectedItem is FolioStayGroup item && !_settledGroupKeys.Contains(item.GroupKey))
                return item;

            if (_pendingReservationIdToSelect.HasValue)
                return _filteredStays.FirstOrDefault(s =>
                    !_settledGroupKeys.Contains(s.GroupKey) &&
                    s.Rooms.Any(rm => rm.ReservationId == _pendingReservationIdToSelect.Value));

            return _filteredStays.FirstOrDefault(s => !_settledGroupKeys.Contains(s.GroupKey));
        }

        private List<AddOnRow> LoadAddOns(IEnumerable<int> reservationIds)
        {
            var idList = reservationIds.Where(id => id > 0).Distinct().ToList();
            var rows = new List<AddOnRow>();
            if (idList.Count == 0) return rows;

            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();
                var paramNames = idList.Select((_, idx) => $"@r{idx}").ToList();
                using var cmd = new SqlCommand(
                    $"SELECT [Description], [Amount], [ChargedAt] FROM [dbo].[tbl_RoomCharges] WHERE [ReservationId] IN ({string.Join(", ", paramNames)}) ORDER BY [ChargeId] ASC;",
                    conn);
                for (int i = 0; i < idList.Count; i++)
                    cmd.Parameters.Add(paramNames[i], SqlDbType.Int).Value = idList[i];

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    rows.Add(new AddOnRow
                    {
                        Description = reader.IsDBNull(0) ? "Add-on Charge" : reader.GetString(0),
                        Amount = reader.IsDBNull(1) ? 0m : Convert.ToDecimal(reader.GetValue(1)),
                        DateCharged = reader.IsDBNull(2) ? DateTime.Now : Convert.ToDateTime(reader.GetValue(2))
                    });
                }
            }
            catch
            {
                // Ignore if tbl_RoomCharges cannot be queried
            }
            return rows;
        }

        private decimal LoadAdditionalSettlementPaidFromDb(IEnumerable<int> reservationIds)
        {
            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();
                return ReadAdditionalSettlementPayments(conn, reservationIds);
            }
            catch
            {
                return 0m;
            }
        }

        private decimal ComputeRemainingBalance(FolioStayGroup stay)
        {
            if (_settledGroupKeys.Contains(stay.GroupKey))
                return 0m;

            var resIds = stay.Rooms.Select(r => r.ReservationId).ToList();
            decimal otherTotal = LoadAddOns(resIds).Sum(a => a.Amount);
            decimal gross = stay.TotalRoomCharges + otherTotal;
            decimal feeCredit = Math.Min(ReservationFeeDeduction, gross);
            decimal netAfterFee = Math.Max(0m, gross - feeCredit);
            decimal additionalPaid = LoadAdditionalSettlementPaidFromDb(resIds);
            return Math.Max(0m, netAfterFee - additionalPaid);
        }

        private void RefreshSelectedFolio()
        {
            var stay = GetCurrentStay();
            if (stay == null)
            {
                _currentGrossTotal = 0m;
                _currentFeeCreditApplied = 0m;
                _currentBalanceDue = 0m;

                lblGuestValue.Text = "Guest: No unpaid active stays";
                lblStatusValue.Text = "Status: None";
                lblResIdValue.Text = "Booking: -";
                lblRoomValue.Text = "Room: -";
                lblStayValue.Text = "Stay: 0 night(s)";
                lblCheckInValue.Text = "Check-In: -";
                lblCheckOutValue.Text = "Check-Out: -";

                lblRoomChargesDesc.Text = "Room Charges";
                lblRoomRateVal.Text = "0.00";
                lblRoomQtyVal.Text = "0";
                lblRoomAmountVal.Text = "0.00";
                lblOtherRateVal.Text = "0.00";
                lblOtherQtyVal.Text = "0";
                lblOtherAmountVal.Text = "0.00";
                lblFeeCreditAmountVal.Text = "-0.00";
                lblBalanceDue.Text = "PHP 0.00";
                lblAmountDueValue.Text = "PHP 0.00";
                lblFeeNoteLine.Text = "Note: ₱1,000.00 reservation fee is already minus from the total.";
                txtPaymentAmount.Text = "0.00";
                UpdateAmountReceivedState();
                return;
            }

            var resIds = stay.Rooms.Select(r => r.ReservationId).ToList();
            double totalHours = Math.Max(1, (stay.CheckOutDate - stay.CheckInDate).TotalHours);
            int nights = Math.Max(1, (int)Math.Ceiling(totalHours / 24.0));
            decimal totalRoomCharges = stay.TotalRoomCharges;
            decimal nightlyCombinedRate = nights > 0 ? Math.Round(totalRoomCharges / nights, 2) : totalRoomCharges;

            var addOns = LoadAddOns(resIds);
            decimal otherTotal = addOns.Sum(a => a.Amount);
            int otherQty = addOns.Count;
            decimal avgOtherRate = otherQty > 0 ? Math.Round(otherTotal / otherQty, 2) : 0m;

            _currentGrossTotal = totalRoomCharges + otherTotal;
            _currentFeeCreditApplied = Math.Min(ReservationFeeDeduction, _currentGrossTotal);
            decimal netAfterFee = Math.Max(0m, _currentGrossTotal - _currentFeeCreditApplied);
            decimal additionalPaid = LoadAdditionalSettlementPaidFromDb(resIds);
            _currentBalanceDue = _settledGroupKeys.Contains(stay.GroupKey)
                ? 0m
                : Math.Max(0m, netAfterFee - additionalPaid);

            lblGuestValue.Text = stay.GuestName;
            lblStatusValue.Text = $"Status: {stay.Status}";
            lblResIdValue.Text = $"Booking {stay.BookingIdsSummary}";
            lblRoomValue.Text = stay.RoomsWithTypeSummary;
            lblStayValue.Text = $"Stay: {nights} night(s)";
            lblCheckInValue.Text = $"Check-In: {stay.CheckInDate:MMM dd, yyyy h:mm tt}";
            lblCheckOutValue.Text = $"Check-Out: {stay.CheckOutDate:MMM dd, yyyy h:mm tt}";

            lblRoomChargesDesc.Text = $"Room Charges ({stay.RoomsSummary})";
            lblRoomRateVal.Text = nightlyCombinedRate.ToString("N2");
            lblRoomQtyVal.Text = nights.ToString();
            lblRoomAmountVal.Text = totalRoomCharges.ToString("N2");

            lblOtherRateVal.Text = avgOtherRate.ToString("N2");
            lblOtherQtyVal.Text = otherQty.ToString();
            lblOtherAmountVal.Text = otherTotal.ToString("N2");

            lblFeeCreditAmountVal.Text = $"-{_currentFeeCreditApplied:N2}";
            lblBalanceDue.Text = $"PHP {_currentBalanceDue:N2}";
            lblAmountDueValue.Text = $"PHP {_currentBalanceDue:N2}";
            lblFeeNoteLine.Text = $"Note: ₱{_currentFeeCreditApplied:N2} reservation fee is already minus from the total (Gross: ₱{_currentGrossTotal:N2} | Additional Paid: ₱{additionalPaid:N2}).";

            txtPaymentAmount.Text = _currentBalanceDue.ToString("0.00", CultureInfo.InvariantCulture);
            UpdateAmountReceivedState();
        }

        private void UpdateChange()
        {
            if (!IsCashPaymentSelected())
            {
                lblChangeValue.Text = "PHP 0.00";
                return;
            }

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
                Text = $"Add Food / Laundry — {stay.GuestName}",
                Size = new Size(420, 240),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            var lblD = new Label { Text = "Item / Service:", Location = new Point(20, 26), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            var cmbPreset = new ComboBox
            {
                Location = new Point(130, 23),
                Width = 250,
                Font = new Font("Segoe UI", 9.5F),
                Text = "Food / Room Service"
            };
            cmbPreset.Items.AddRange(new object[]
            {
                "Food / Room Service",
                "Laundry Service",
                "Extra Bed / Pillow",
                "Mini-Bar Consumption",
                "Late Check-Out Fee"
            });

            var lblA = new Label { Text = "Amount (PHP):", Location = new Point(20, 68), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            var txtA = new TextBox { Location = new Point(130, 65), Width = 150, Text = "250.00", Font = new Font("Segoe UI", 9.5F) };

            var btnSave = new Button
            {
                Text = "Add to Balance",
                Location = new Point(130, 118),
                Size = new Size(145, 36),
                BackColor = Color.FromArgb(20, 26, 40),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(285, 118),
                Size = new Size(95, 36),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(20, 26, 40),
                Font = new Font("Segoe UI", 9F),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnSave.Click += (s, ev) =>
            {
                string desc = cmbPreset.Text.Trim();
                if (string.IsNullOrWhiteSpace(desc) ||
                    !decimal.TryParse(txtA.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amt) ||
                    amt <= 0)
                {
                    MessageBox.Show("Enter a valid description and amount greater than 0.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!InsertExtraCharge(stay.PrimaryReservationId, desc, amt))
                    return;

                dlg.DialogResult = DialogResult.OK;
                dlg.Close();
            };

            btnCancel.Click += (s, ev) =>
            {
                dlg.DialogResult = DialogResult.Cancel;
                dlg.Close();
            };

            dlg.AcceptButton = btnSave;
            dlg.CancelButton = btnCancel;
            dlg.Controls.AddRange(new Control[] { lblD, cmbPreset, lblA, txtA, btnSave, btnCancel });

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                RefreshSelectedFolio();
            }
        }

        private void BtnViewAddOns_Click(object? sender, EventArgs e)
        {
            var stay = GetCurrentStay();
            if (stay == null) return;

            var addOns = LoadAddOns(stay.Rooms.Select(r => r.ReservationId));
            using var dlg = new Form
            {
                Text = $"Add-ons — {stay.GuestName}",
                Size = new Size(540, 320),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            var dgv = new DataGridView
            {
                Location = new Point(16, 16),
                Size = new Size(492, 210),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            dgv.DataSource = addOns.Select(a => new
            {
                a.Description,
                AmountPhp = $"PHP {a.Amount:N2}",
                Date = a.DateCharged.ToString("MMM dd, yyyy h:mm tt")
            }).ToList();

            var lblSum = new Label
            {
                Text = $"Total Add-ons: PHP {addOns.Sum(a => a.Amount):N2} ({addOns.Count} item(s))",
                Location = new Point(16, 238),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            var btnOk = new Button
            {
                Text = "Close",
                Location = new Point(418, 232),
                Size = new Size(90, 32),
                BackColor = Color.FromArgb(20, 26, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += (s, ev) => dlg.Close();

            dlg.Controls.AddRange(new Control[] { dgv, lblSum, btnOk });
            dlg.ShowDialog(this);
        }

        private void BtnPay_Click(object? sender, EventArgs e)
        {
            var stay = GetCurrentStay();
            if (stay == null)
            {
                MessageBox.Show("No unpaid active guest booking selected.", "No Unpaid Booking", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string method = cmbPaymentMethod.SelectedItem?.ToString() ?? "Cash";
            bool isCash = IsCashPaymentSelected();
            decimal received;

            if (isCash)
            {
                if (!decimal.TryParse(txtPaymentAmount.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out received) || received <= 0)
                {
                    MessageBox.Show("Enter a valid Amount Received greater than 0.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPaymentAmount.Focus();
                    return;
                }
            }
            else
            {
                received = _currentBalanceDue;
            }

            string refId = "";
            decimal settledAmount = _currentBalanceDue > 0m ? Math.Min(received, _currentBalanceDue) : received;
            decimal change = isCash ? Math.Max(0m, received - settledAmount) : 0m;

            if (!isCash)
            {
                using var qrWin = new CashlessPaymentWindow(method, stay.BookingIdsSummary, stay.GuestName, settledAmount);
                if (qrWin.ShowDialog(this) != DialogResult.OK)
                    return;
                refId = qrWin.ReferenceId;
            }

            string storedMethod = isCash ? method : $"{method} (Ref: {refId})";
            if (storedMethod.Length > 50)
                storedMethod = storedMethod.Substring(0, 50);

            if (!InsertGroupPayment(stay, settledAmount, storedMethod))
                return;

            decimal grossBeforeFee = _currentGrossTotal;
            decimal feeDeducted = _currentFeeCreditApplied;
            decimal remainingAfterSettlement = Math.Max(0m, _currentBalanceDue - settledAmount);

            if (remainingAfterSettlement <= 0m)
            {
                _settledGroupKeys.Add(stay.GroupKey);
                _allStays.RemoveAll(s => string.Equals(s.GroupKey, stay.GroupKey, StringComparison.OrdinalIgnoreCase));
                if (_pendingReservationIdToSelect.HasValue && stay.Rooms.Any(r => r.ReservationId == _pendingReservationIdToSelect.Value))
                    _pendingReservationIdToSelect = null;
            }

            FilterStays();

            string refLine = isCash ? "" : $"Reference ID:   {refId}\r\n";
            string receiptText =
                $"INNOVASTAY HOTEL — OFFICIAL RECEIPT\r\n" +
                $"========================================\r\n" +
                $"Date / Time:    {DateTime.Now:MMM dd, yyyy hh:mm tt}\r\n" +
                $"Booking(s):     {stay.BookingIdsSummary}\r\n" +
                $"Guest:          {stay.GuestName}\r\n" +
                $"Booked Room(s): {stay.RoomsWithTypeSummary}\r\n" +
                $"Check-In:       {stay.CheckInDate:MMM dd, yyyy hh:mm tt}\r\n" +
                $"Check-Out:      {stay.CheckOutDate:MMM dd, yyyy hh:mm tt}\r\n" +
                $"----------------------------------------\r\n" +
                $"Gross Charges:  PHP {grossBeforeFee:N2}\r\n" +
                $"Reservation Fee: -PHP {feeDeducted:N2} (Flat)\r\n" +
                $"----------------------------------------\r\n" +
                $"Method:         {method}\r\n" +
                refLine +
                $"Amount Settled: PHP {settledAmount:N2}\r\n" +
                $"Change:         PHP {change:N2}\r\n" +
                $"Balance Due:    PHP {remainingAfterSettlement:N2}\r\n" +
                $"========================================\r\n" +
                $"Thank you for staying with InnovaStay!";

            using var receiptWin = new PrintableReceiptWindow(stay.GuestName, stay.BookingIdsSummary, receiptText);
            receiptWin.ShowDialog(this);
        }

        private static bool InsertExtraCharge(int reservationId, string description, decimal amount)
        {
            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();
                using var cmd = new SqlCommand(@"
                    INSERT INTO [dbo].[tbl_RoomCharges] ([ReservationId], [Description], [Amount], [ChargedAt])
                    VALUES (@ReservationId, @Description, @Amount, GETDATE());", conn);
                cmd.Parameters.Add("@ReservationId", SqlDbType.Int).Value = reservationId;
                cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 150).Value = description;
                cmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = amount;
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save add-on charge: {ex.Message}", "Charge Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private static bool InsertGroupPayment(FolioStayGroup stay, decimal totalAmountPaid, string paymentMethod)
        {
            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();

                if (stay.Rooms.Count <= 1)
                {
                    using var cmd = new SqlCommand(@"
                        INSERT INTO [dbo].[tbl_Payments] ([ReservationId], [PaymentMethod], [AmountPaid], [PaymentDate], [PaymentStatus])
                        VALUES (@ReservationId, @PaymentMethod, @AmountPaid, GETDATE(), 'Paid');", conn);
                    cmd.Parameters.Add("@ReservationId", SqlDbType.Int).Value = stay.PrimaryReservationId;
                    cmd.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 50).Value = paymentMethod;
                    cmd.Parameters.Add("@AmountPaid", SqlDbType.Decimal).Value = totalAmountPaid;
                    return cmd.ExecuteNonQuery() > 0;
                }

                decimal remainingToAllocate = totalAmountPaid;
                for (int i = 0; i < stay.Rooms.Count; i++)
                {
                    var room = stay.Rooms[i];
                    decimal roomShare = (i == stay.Rooms.Count - 1)
                        ? remainingToAllocate
                        : Math.Min(remainingToAllocate, Math.Max(0m, room.RoomCharges - (i == 0 ? ReservationFeeDeduction : 0m)));

                    remainingToAllocate = Math.Max(0m, remainingToAllocate - roomShare);

                    using var cmd = new SqlCommand(@"
                        INSERT INTO [dbo].[tbl_Payments] ([ReservationId], [PaymentMethod], [AmountPaid], [PaymentDate], [PaymentStatus])
                        VALUES (@ReservationId, @PaymentMethod, @AmountPaid, GETDATE(), 'Paid');", conn);
                    cmd.Parameters.Add("@ReservationId", SqlDbType.Int).Value = room.ReservationId;
                    cmd.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 50).Value = paymentMethod;
                    cmd.Parameters.Add("@AmountPaid", SqlDbType.Decimal).Value = roomShare;
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not record payment: {ex.Message}", "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
    }
}