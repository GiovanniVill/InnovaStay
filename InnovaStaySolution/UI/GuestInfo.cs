using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Model;

namespace UI
{
    public sealed partial class GuestInfo : Form
    {
        private const string FallbackConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=InnovaStayDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly int _guestId;
        private readonly string? _gridFullName;
        private readonly string? _gridContact;
        private readonly string? _gridEmail;
        private readonly string? _gridAddress;
        private readonly string? _gridAge;
        private readonly string? _gridDob;
        private readonly string? _gridStatus;
        private readonly string? _gridRoom;
        private readonly string? _gridRoomType;
        private readonly string? _gridCheckIn;
        private readonly string? _gridCheckOut;
        private readonly string? _gridTotal;
        private readonly string? _gridPaidOnline;
        private readonly string? _gridBalance;
        private readonly string? _gridPaymentInfo;

        private sealed class GuestStayRecord
        {
            public int ReservationId { get; set; }
            public int RoomId { get; set; }
            public string RoomNumber { get; set; } = "";
            public string RoomType { get; set; } = "";
            public string Status { get; set; } = "";
            public DateTime? CheckInDate { get; set; }
            public DateTime? CheckOutDate { get; set; }
            public decimal TotalAmount { get; set; }
        }

        public GuestInfo(
            object? guestId,
            string? fullName = null,
            string? contact = null,
            string? email = null,
            string? address = null,
            string? age = null,
            string? dateOfBirth = null,
            string? status = null,
            string? room = null,
            string? roomType = null,
            string? checkIn = null,
            string? checkOut = null,
            string? total = null,
            string? paidOnline = null,
            string? balance = null,
            string? paymentInfo = null)
        {
            InitializeComponent();

            _guestId = ParseGuestId(guestId);
            _gridFullName = fullName;
            _gridContact = contact;
            _gridEmail = email;
            _gridAddress = address;
            _gridAge = age;
            _gridDob = dateOfBirth;
            _gridStatus = status;
            _gridRoom = room;
            _gridRoomType = roomType;
            _gridCheckIn = checkIn;
            _gridCheckOut = checkOut;
            _gridTotal = total;
            _gridPaidOnline = paidOnline;
            _gridBalance = balance;
            _gridPaymentInfo = paymentInfo;

            btnClose.Click += (s, e) => Close();
            Load += GuestInfo_Load;
        }

        public GuestInfo(GuestModel guest)
            : this(
                guest?.GuestId ?? 0,
                guest?.FullName,
                guest?.PhoneNumber,
                guest?.Email,
                guest?.Address,
                guest?.Age > 0 ? guest.Age.ToString() : null,
                guest?.DateOfBirth?.ToString("MM/dd/yyyy"),
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null)
        {
        }

        private static int ParseGuestId(object? raw)
        {
            if (raw == null || raw == DBNull.Value) return 0;
            if (raw is int i) return i;
            if (raw is long l) return (int)l;
            string cleaned = (Convert.ToString(raw, CultureInfo.InvariantCulture) ?? "").Trim().TrimStart('#');
            return int.TryParse(cleaned, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : 0;
        }

        private void GuestInfo_Load(object? sender, EventArgs e)
        {
            PopulateCompleteGuestDetails();
        }

        private static int GetStatusPriority(string? rawStatus)
        {
            string st = (rawStatus ?? "").Trim();
            if (st.Equals("Checked-In", StringComparison.OrdinalIgnoreCase) ||
                st.Equals("CheckedIn", StringComparison.OrdinalIgnoreCase) ||
                st.Equals("Occupied", StringComparison.OrdinalIgnoreCase))
                return 1;

            if (st.Equals("Reserved", StringComparison.OrdinalIgnoreCase) ||
                st.Equals("Confirmed", StringComparison.OrdinalIgnoreCase) ||
                st.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                return 2;

            return 3;
        }

        private void PopulateCompleteGuestDetails()
        {
            lblHeaderTitle.Text = $"Guest Information  •  ID #{_guestId}";

            string fullName = (_gridFullName ?? "").Trim();
            string contact = (_gridContact ?? "").Trim();
            string email = (_gridEmail ?? "").Trim();
            string address = (_gridAddress ?? "").Trim();
            string ageText = (_gridAge ?? "").Trim();
            string dobText = (_gridDob ?? "").Trim();
            string idType = "";
            string idNumber = "";
            string status = (_gridStatus ?? "").Trim();
            string roomText = (_gridRoom ?? "").Trim();
            string roomTypeText = (_gridRoomType ?? "").Trim();
            string checkInText = (_gridCheckIn ?? "").Trim();
            string checkOutText = (_gridCheckOut ?? "").Trim();

            var stays = new List<GuestStayRecord>();
            decimal totalChargesFromDb = 0m;
            decimal extraChargesFromDb = 0m;
            decimal totalPaidFromDb = 0m;

            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();

                try
                {
                    using var guestCmd = new SqlCommand(
                        "SELECT TOP 1 * FROM dbo.tbl_Guests WHERE [guest_id] = @GuestId OR [GuestId] = @GuestId;",
                        conn);
                    guestCmd.Parameters.Add("@GuestId", SqlDbType.Int).Value = _guestId;
                    using var reader = guestCmd.ExecuteReader();
                    if (reader.Read())
                    {
                        string? fn = ReadFirstString(reader, "first_name", "FirstName");
                        string? mn = ReadFirstString(reader, "middle_name", "MiddleName");
                        string? ln = ReadFirstString(reader, "last_name", "LastName");
                        string composed = string.Join(" ", new[] { fn, mn, ln }.Where(x => !string.IsNullOrWhiteSpace(x))).Trim();

                        if (!string.IsNullOrWhiteSpace(composed))
                            fullName = composed;

                        string? dbContact = ReadFirstString(reader, "phone_number", "PhoneNumber", "contact_number", "ContactNumber");
                        if (!string.IsNullOrWhiteSpace(dbContact)) contact = dbContact.Trim();

                        string? dbEmail = ReadFirstString(reader, "email", "Email");
                        if (!string.IsNullOrWhiteSpace(dbEmail)) email = dbEmail.Trim();

                        string? dbAddress = ReadFirstString(reader, "address", "Address");
                        if (!string.IsNullOrWhiteSpace(dbAddress)) address = dbAddress.Trim();

                        int dbAge = ReadFirstInt(reader, "age", "Age");
                        if (dbAge > 0) ageText = dbAge.ToString();

                        DateTime? dbDob = ReadFirstDate(reader, "date_of_birth", "DateOfBirth");
                        if (dbDob.HasValue && dbDob.Value.Year > 1900)
                            dobText = dbDob.Value.ToString("MM/dd/yyyy");

                        idType = ReadFirstString(reader, "id_type", "IdType") ?? "";
                        idNumber = ReadFirstString(reader, "id_number", "IdNumber") ?? "";
                    }
                }
                catch
                {
                    // Keep grid values if query fails
                }

                try
                {
                    using var resCmd = new SqlCommand(
                        "SELECT * FROM dbo.Reservations WHERE [GuestId] = @GuestId OR [guest_id] = @GuestId;",
                        conn);
                    resCmd.Parameters.Add("@GuestId", SqlDbType.Int).Value = _guestId;
                    using var reader = resCmd.ExecuteReader();
                    while (reader.Read())
                    {
                        var rec = new GuestStayRecord
                        {
                            ReservationId = ReadFirstInt(reader, "ReservationId", "reservation_id"),
                            RoomId = ReadFirstInt(reader, "RoomId", "room_id"),
                            RoomNumber = ReadFirstString(reader, "RoomNumber", "room_number") ?? "",
                            RoomType = ReadFirstString(reader, "RoomType", "room_type") ?? "",
                            Status = ReadFirstString(reader, "status", "Status") ?? "",
                            CheckInDate = ReadFirstDate(reader, "CheckInDate", "check_in_date"),
                            CheckOutDate = ReadFirstDate(reader, "CheckOutDate", "check_out_date"),
                            TotalAmount = ReadFirstDecimal(reader, "TotalAmount", "total_amount")
                        };

                        if (string.IsNullOrWhiteSpace(idType))
                            idType = ReadFirstString(reader, "id_type", "IdType") ?? "";
                        if (string.IsNullOrWhiteSpace(idNumber))
                            idNumber = ReadFirstString(reader, "id_number", "IdNumber") ?? "";

                        stays.Add(rec);
                    }
                }
                catch
                {
                    // Ignore if Reservations columns vary
                }

                stays = stays
                    .OrderBy(s => GetStatusPriority(s.Status))
                    .ThenByDescending(s => s.ReservationId)
                    .ToList();

                totalChargesFromDb = stays.Sum(s => s.TotalAmount);

                if (stays.Count > 0)
                {
                    var resIds = stays.Where(s => s.ReservationId > 0).Select(s => s.ReservationId).Distinct().ToList();
                    if (resIds.Count > 0)
                    {
                        string inClause = string.Join(", ", resIds);
                        try
                        {
                            using var chgCmd = new SqlCommand(
                                $"SELECT * FROM dbo.tbl_RoomCharges WHERE ReservationId IN ({inClause}) OR reservation_id IN ({inClause});",
                                conn);
                            using var reader = chgCmd.ExecuteReader();
                            while (reader.Read())
                            {
                                extraChargesFromDb += ReadFirstDecimal(reader, "Amount", "amount", "Price", "price");
                            }
                        }
                        catch
                        {
                            // Ignore if tbl_RoomCharges differs
                        }

                        try
                        {
                            using var payCmd = new SqlCommand(
                                $"SELECT * FROM dbo.tbl_Payments WHERE ReservationId IN ({inClause}) OR reservation_id IN ({inClause});",
                                conn);
                            using var reader = payCmd.ExecuteReader();
                            while (reader.Read())
                            {
                                totalPaidFromDb += ReadFirstDecimal(reader, "Amount", "amount", "AmountPaid", "amount_paid");
                            }
                        }
                        catch
                        {
                            // Ignore if tbl_Payments differs
                        }
                    }
                }
            }
            catch
            {
                // Fallback to grid values if DB is unreachable
            }

            if (totalPaidFromDb == 0m && !string.IsNullOrWhiteSpace(_gridPaidOnline))
            {
                string cleanedPaid = _gridPaidOnline.Replace("PHP", "", StringComparison.OrdinalIgnoreCase)
                                                    .Replace("₱", "")
                                                    .Trim();
                decimal.TryParse(cleanedPaid, NumberStyles.Any, CultureInfo.InvariantCulture, out totalPaidFromDb);
            }

            var currentStay = stays.FirstOrDefault();
            if (currentStay != null && !string.IsNullOrWhiteSpace(currentStay.Status))
            {
                status = currentStay.Status.Trim();
            }
            else if (string.IsNullOrWhiteSpace(status))
            {
                status = "Registered";
            }

            lblStatusBadge.Text = status.ToUpperInvariant();

            lblFullName.Text = string.IsNullOrWhiteSpace(fullName) ? "---" : fullName;
            lblAddress.Text = string.IsNullOrWhiteSpace(address) ? "---" : address;
            lblEmail.Text = string.IsNullOrWhiteSpace(email) ? "---" : email;
            lblContact.Text = string.IsNullOrWhiteSpace(contact) ? "---" : contact;
            lblAge.Text = string.IsNullOrWhiteSpace(ageText) ? "---" : ageText;
            lblDOB.Text = string.IsNullOrWhiteSpace(dobText) ? "---" : dobText;

            string idDisplay = !string.IsNullOrWhiteSpace(idNumber)
                ? $"{(string.IsNullOrWhiteSpace(idType) ? "ID" : idType)}: {idNumber}"
                : (!string.IsNullOrWhiteSpace(idType) ? $"{idType}: Not recorded" : "Not recorded");

            if (currentStay != null)
            {
                string rmNum = string.IsNullOrWhiteSpace(currentStay.RoomNumber)
                    ? (currentStay.RoomId > 0 ? $"Room #{currentStay.RoomId}" : "None")
                    : $"Room #{currentStay.RoomNumber.Trim().TrimStart('#')}";
                string rmType = string.IsNullOrWhiteSpace(currentStay.RoomType) ? roomTypeText : currentStay.RoomType.Trim();
                roomText = string.IsNullOrWhiteSpace(rmType) ? rmNum : $"{rmNum} ({rmType})";

                if (currentStay.CheckInDate.HasValue && currentStay.CheckOutDate.HasValue)
                {
                    checkInText = currentStay.CheckInDate.Value.ToString("MMM dd, yyyy hh:mm tt");
                    checkOutText = currentStay.CheckOutDate.Value.ToString("MMM dd, yyyy hh:mm tt");
                }
            }
            else if (!string.IsNullOrWhiteSpace(roomText) && !roomText.Equals("None", StringComparison.OrdinalIgnoreCase))
            {
                roomText = string.IsNullOrWhiteSpace(roomTypeText) || roomTypeText.Equals("None", StringComparison.OrdinalIgnoreCase)
                    ? $"Room #{roomText.Trim().TrimStart('#')}"
                    : $"Room #{roomText.Trim().TrimStart('#')} ({roomTypeText})";
            }
            else
            {
                roomText = "---";
            }

            decimal parsedGridTotal = 0m;
            if (!string.IsNullOrWhiteSpace(_gridTotal))
            {
                string cleaned = _gridTotal.Replace("PHP", "", StringComparison.OrdinalIgnoreCase)
                                           .Replace("₱", "")
                                           .Trim();
                decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out parsedGridTotal);
            }

            decimal totalCharges = totalChargesFromDb > 0m ? totalChargesFromDb : parsedGridTotal;
            decimal grandTotal = totalCharges + extraChargesFromDb;
            decimal balanceDue = Math.Max(0m, grandTotal - totalPaidFromDb);

            if (balanceDue == 0m && !string.IsNullOrWhiteSpace(_gridBalance))
            {
                string cleanedBalance = _gridBalance.Replace("PHP", "", StringComparison.OrdinalIgnoreCase)
                                                      .Replace("₱", "")
                                                      .Trim();
                if (decimal.TryParse(cleanedBalance, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal gridBal))
                {
                    balanceDue = gridBal;
                }
            }

            string summaryNote = !string.IsNullOrWhiteSpace(_gridPaymentInfo)
                ? $"{_gridPaymentInfo} • {idDisplay}"
                : $"{idDisplay} • {stays.Count} stay(s)";

            lblRoomValue.Text = roomText;
            lblStayValue.Text = currentStay != null && currentStay.CheckInDate.HasValue && currentStay.CheckOutDate.HasValue
                ? $"#{currentStay.ReservationId}  •  {checkInText}  →  {checkOutText}  ({currentStay.Status})"
                : (!string.IsNullOrWhiteSpace(checkInText) || !string.IsNullOrWhiteSpace(checkOutText)
                    ? $"{checkInText}  →  {checkOutText}"
                    : "No stay recorded");

            lblPaymentValue.Text =
                $"Room: ₱{totalCharges:N2}  |  Extra: ₱{extraChargesFromDb:N2}  |  Total: ₱{grandTotal:N2}\n" +
                $"Paid: ₱{totalPaidFromDb:N2}  |  Balance: ₱{balanceDue:N2}  ({summaryNote})";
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

        private static int ReadFirstInt(SqlDataReader reader, params string[] names)
        {
            foreach (string name in names)
            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    if (string.Equals(reader.GetName(i), name, StringComparison.OrdinalIgnoreCase) && reader.GetValue(i) != DBNull.Value)
                        return Convert.ToInt32(reader.GetValue(i), CultureInfo.InvariantCulture);
                }
            }
            return 0;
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