using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Microsoft.Data.SqlClient;
using Model;

namespace UI
{
    public sealed partial class ReservationDetailsForm : Form
    {
        private const decimal ReservationDownPaymentPerRoom = 1000.00m;
        private const string FallbackConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=InnovaStayDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly GuestController _guestController;
        private readonly ReservationController _reservationController;
        private readonly List<RoomModel> _selectedRooms;
        private readonly DateTime _checkIn;
        private readonly DateTime _checkOut;
        private readonly int _guestCount;

        public ReservationDetailsForm(
            IEnumerable<RoomModel> selectedRooms,
            DateTime checkIn,
            DateTime checkOut,
            int guestCount = 1)
        {
            InitializeComponent();

            _guestController = new GuestController();
            _reservationController = new ReservationController();
            _selectedRooms = selectedRooms?.Where(r => r != null).ToList() ?? new List<RoomModel>();
            if (_selectedRooms.Count == 0)
            {
                _selectedRooms.Add(new RoomModel
                {
                    RoomId = 1,
                    RoomNumber = "101",
                    RoomType = "Single",
                    PricePerNight = 2500m
                });
            }

            _checkIn = checkIn;
            _checkOut = checkOut;
            _guestCount = Math.Max(1, guestCount);

            dtpDateOfBirth.MaxDate = DateTime.Today;
            dtpDateOfBirth.Value = DateTime.Today.AddYears(-25);
            UpdateAge();

            PopulateRoomAndStaySummary();
        }

        private void DtpDateOfBirth_ValueChanged(object? sender, EventArgs e)
        {
            UpdateAge();
        }

        private void UpdateAge()
        {
            DateTime today = DateTime.Today;
            DateTime dob = dtpDateOfBirth.Value.Date;
            int age = today.Year - dob.Year;
            if (dob > today.AddYears(-age)) age--;
            txtAge.Text = Math.Max(0, age).ToString();
        }

        private void PopulateRoomAndStaySummary()
        {
            RoomModel primaryRoom = _selectedRooms[0];
            string primaryType = string.IsNullOrWhiteSpace(primaryRoom.RoomType) ? "Single" : primaryRoom.RoomType.Trim();
            var (area, _, breakfast, _, _) = RoomMaintenanceForm.GetRoomTierDetails(primaryType);
            var (_, maxGuestsPerRoom, _) = RoomMaintenanceForm.ResolveRoomSpecs(primaryRoom);
            int totalCapacity = _selectedRooms.Sum(r => RoomMaintenanceForm.ResolveRoomSpecs(r).MaxGuests);

            lblRoomHeading.Text = _selectedRooms.Count > 1
                ? $"{primaryType} Room + {_selectedRooms.Count - 1} More"
                : $"{primaryType} Room";

            pbRoom.Image = LoadRoomPhoto(primaryType, pbRoom.Width, pbRoom.Height);
            lblCapacityLine.Text = $"{_selectedRooms.Count} room(s)  •  {Math.Max(maxGuestsPerRoom, totalCapacity)} guest capacity  •  {_guestCount} guest(s)";
            lblPerkLine.Text = $"{area}  •  {breakfast}";

            double totalHours = Math.Max(1, (_checkOut - _checkIn).TotalHours);
            int nights = Math.Max(1, (int)Math.Ceiling(totalHours / 24.0));
            decimal totalRoomAmount = nights * _selectedRooms.Sum(r => r.PricePerNight);
            decimal totalOnlineFee = ReservationDownPaymentPerRoom * _selectedRooms.Count;

            lblScheduleLine.Text = $"{_checkIn:MMM dd, yyyy hh:mm tt}  →  {_checkOut:MMM dd, yyyy hh:mm tt}  •  {nights} night(s)";

            lstSelectedRooms.Items.Clear();
            foreach (var r in _selectedRooms)
            {
                string rType = string.IsNullOrWhiteSpace(r.RoomType) ? "Single" : r.RoomType.Trim();
                lstSelectedRooms.Items.Add($"Room {r.RoomNumber}  •  {rType}  •  ₱{r.PricePerNight:N2}/night");
            }

            lblTotalsSummary.Text = $"Stay Total: ₱{totalRoomAmount:N2}   |   Online Fee Due Now: ₱{totalOnlineFee:N2}";
            lblFooterNote.Text = $"Online reservation payment of ₱{totalOnlineFee:N2} is collected next via QR before confirming your reservation.";
        }

        private void BtnBackToRooms_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void TxtEmailAddress_TextChanged(object? sender, EventArgs e)
        {
            string em = txtEmailAddress.Text.Trim();
            lblBookingAs.Text = string.IsNullOrWhiteSpace(em)
                ? "Booking reservation  •  Your ID will be verified at check-in."
                : $"Booking as {em}  •  Your ID will be verified at check-in.";
        }

        private static Image? LoadRoomPhoto(string roomType, int width, int height)
        {
            string baseName = roomType.Trim().ToLower() switch
            {
                "deluxe" => "deluxe",
                "suite" => "suite",
                _ => "single"
            };

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RoomImages");
            foreach (string ext in new[] { ".png", ".jpg", ".jpeg" })
            {
                string fullPath = Path.Combine(folder, baseName + ext);
                if (File.Exists(fullPath))
                {
                    byte[] bytes = File.ReadAllBytes(fullPath);
                    using var ms = new MemoryStream(bytes);
                    using var raw = Image.FromStream(ms);
                    return new Bitmap(raw, width, height);
                }
            }

            return null;
        }

        private static void PersistGuestAndReservationId(int guestId, int reservationId, string idType, string idNumber)
        {
            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();

                using (var alterGuestsCmd = new SqlCommand(@"
                    IF COL_LENGTH('dbo.tbl_Guests', 'id_type') IS NULL
                        ALTER TABLE dbo.tbl_Guests ADD [id_type] NVARCHAR(80) NULL;
                    IF COL_LENGTH('dbo.tbl_Guests', 'id_number') IS NULL
                        ALTER TABLE dbo.tbl_Guests ADD [id_number] NVARCHAR(100) NULL;", conn))
                {
                    alterGuestsCmd.ExecuteNonQuery();
                }

                if (guestId > 0)
                {
                    using var updateGuestCmd = new SqlCommand(@"
                        UPDATE dbo.tbl_Guests
                        SET [id_type] = @IdType,
                            [id_number] = @IdNumber,
                            [updated_at] = GETDATE()
                        WHERE [guest_id] = @GuestId;", conn);
                    updateGuestCmd.Parameters.Add("@IdType", SqlDbType.NVarChar, 80).Value = idType.Trim();
                    updateGuestCmd.Parameters.Add("@IdNumber", SqlDbType.NVarChar, 100).Value = idNumber.Trim();
                    updateGuestCmd.Parameters.Add("@GuestId", SqlDbType.Int).Value = guestId;
                    updateGuestCmd.ExecuteNonQuery();
                }

                using (var alterResCmd = new SqlCommand(@"
                    IF COL_LENGTH('dbo.Reservations', 'id_type') IS NULL
                        ALTER TABLE dbo.Reservations ADD [id_type] NVARCHAR(80) NULL;
                    IF COL_LENGTH('dbo.Reservations', 'id_number') IS NULL
                        ALTER TABLE dbo.Reservations ADD [id_number] NVARCHAR(100) NULL;", conn))
                {
                    alterResCmd.ExecuteNonQuery();
                }

                if (reservationId > 0)
                {
                    using var updateResCmd = new SqlCommand(@"
                        UPDATE dbo.Reservations
                        SET [id_type] = @IdType,
                            [id_number] = @IdNumber
                        WHERE [ReservationId] = @ReservationId;", conn);
                    updateResCmd.Parameters.Add("@IdType", SqlDbType.NVarChar, 80).Value = idType.Trim();
                    updateResCmd.Parameters.Add("@IdNumber", SqlDbType.NVarChar, 100).Value = idNumber.Trim();
                    updateResCmd.Parameters.Add("@ReservationId", SqlDbType.Int).Value = reservationId;
                    if (updateResCmd.ExecuteNonQuery() == 0)
                    {
                        using var altResCmd = new SqlCommand(@"
                            UPDATE dbo.Reservations
                            SET [id_type] = @IdType,
                                [id_number] = @IdNumber
                            WHERE [reservation_id] = @ReservationId;", conn);
                        altResCmd.Parameters.Add("@IdType", SqlDbType.NVarChar, 80).Value = idType.Trim();
                        altResCmd.Parameters.Add("@IdNumber", SqlDbType.NVarChar, 100).Value = idNumber.Trim();
                        altResCmd.Parameters.Add("@ReservationId", SqlDbType.Int).Value = reservationId;
                        altResCmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Ignore if optional columns cannot be altered
            }
        }

        private int SaveOrResolveRealGuestId(
            string firstName,
            string middleInitial,
            string lastName,
            string contact,
            string email,
            string address,
            int age,
            DateTime dob,
            string idType,
            string idNumber,
            out string guestErrorMessage)
        {
            guestErrorMessage = string.Empty;

            var existingGuests = _guestController.GetAllGuests() ?? new List<GuestModel>();

            GuestModel? existingMatch = existingGuests.FirstOrDefault(g =>
                (!string.IsNullOrWhiteSpace(email) &&
                 string.Equals(g.Email?.Trim(), email, StringComparison.OrdinalIgnoreCase)) ||
                (string.Equals(g.FirstName?.Trim(), firstName, StringComparison.OrdinalIgnoreCase) &&
                 string.Equals(g.LastName?.Trim(), lastName, StringComparison.OrdinalIgnoreCase) &&
                 string.Equals(g.PhoneNumber?.Trim(), contact, StringComparison.OrdinalIgnoreCase)));

            if (existingMatch != null && existingMatch.GuestId > 0)
            {
                existingMatch.IdType = idType;
                existingMatch.IdNumber = idNumber;
                _guestController.UpdateGuest(existingMatch);
                PersistGuestAndReservationId(existingMatch.GuestId, 0, idType, idNumber);
                return existingMatch.GuestId;
            }

            var newGuest = new GuestModel
            {
                FirstName = firstName,
                MiddleName = middleInitial,
                LastName = lastName,
                PhoneNumber = contact,
                Email = email,
                Address = address,
                Age = age,
                DateOfBirth = dob,
                IdType = idType,
                IdNumber = idNumber
            };

            var (added, message) = _guestController.AddGuest(newGuest);
            if (!added)
            {
                var refreshedOnConflict = _guestController.GetAllGuests() ?? new List<GuestModel>();
                var emailOwner = !string.IsNullOrWhiteSpace(email)
                    ? refreshedOnConflict.FirstOrDefault(g =>
                        string.Equals(g.Email?.Trim(), email, StringComparison.OrdinalIgnoreCase))
                    : null;

                if (emailOwner != null && emailOwner.GuestId > 0)
                {
                    emailOwner.IdType = idType;
                    emailOwner.IdNumber = idNumber;
                    _guestController.UpdateGuest(emailOwner);
                    PersistGuestAndReservationId(emailOwner.GuestId, 0, idType, idNumber);
                    return emailOwner.GuestId;
                }

                guestErrorMessage = message;
                return 0;
            }

            if (newGuest.GuestId > 0)
            {
                PersistGuestAndReservationId(newGuest.GuestId, 0, idType, idNumber);
                return newGuest.GuestId;
            }

            var refreshedGuests = _guestController.GetAllGuests() ?? new List<GuestModel>();
            var createdGuest = refreshedGuests
                .OrderByDescending(g => g.GuestId)
                .FirstOrDefault(g =>
                    (!string.IsNullOrWhiteSpace(email) &&
                     string.Equals(g.Email?.Trim(), email, StringComparison.OrdinalIgnoreCase)) ||
                    (string.Equals(g.FirstName?.Trim(), firstName, StringComparison.OrdinalIgnoreCase) &&
                     string.Equals(g.LastName?.Trim(), lastName, StringComparison.OrdinalIgnoreCase) &&
                     string.Equals(g.PhoneNumber?.Trim(), contact, StringComparison.OrdinalIgnoreCase)));

            if (createdGuest != null && createdGuest.GuestId > 0)
            {
                PersistGuestAndReservationId(createdGuest.GuestId, 0, idType, idNumber);
                return createdGuest.GuestId;
            }

            return 0;
        }

        private (bool Success, string Message) SaveReservationForRoom(
            RoomModel room,
            int realGuestId,
            string fullName,
            string contact,
            string email,
            string address,
            string idType,
            string idNumber,
            decimal roomTotal)
        {
            var reservation = new ReservationModel
            {
                GuestId = realGuestId,
                RoomId = room.RoomId,
                CheckInDate = _checkIn,
                CheckOutDate = _checkOut,
                TotalAmount = roomTotal,
                Status = "Reserved",
                CreatedAt = DateTime.Now,
                IdType = idType,
                IdNumber = idNumber,
                GuestName = fullName,
                RoomNumber = room.RoomNumber ?? string.Empty,
                RoomType = room.RoomType ?? string.Empty
            };

            return _reservationController.AddReservation(reservation);
        }

        private int ResolveCreatedReservationId(int guestId, int roomId)
        {
            var recent = _reservationController.GetRecentReservations(25) ?? new List<ReservationModel>();
            var match = recent
                .OrderByDescending(r => r.ReservationId)
                .FirstOrDefault(r => r.GuestId == guestId && r.RoomId == roomId);

            return match?.ReservationId ?? 0;
        }

        private void RecordOnlineReservationPayment(int reservationId, int guestId, decimal paidAmount, string paymentChannel, string referenceNumber)
        {
            string methodLabel = $"{paymentChannel} (Ref: {referenceNumber})";

            var paymentControllerType = Type.GetType("BusinessLogic.Controller.PaymentController, BusinessLogic");
            if (paymentControllerType != null)
            {
                try
                {
                    object? controller = Activator.CreateInstance(paymentControllerType);
                    var addMethod = paymentControllerType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                        .FirstOrDefault(m => m.Name.Contains("Add", StringComparison.OrdinalIgnoreCase) &&
                                             m.Name.Contains("Payment", StringComparison.OrdinalIgnoreCase));

                    if (controller != null && addMethod != null)
                    {
                        var parameters = addMethod.GetParameters();
                        if (parameters.Length == 1)
                        {
                            object? model = Activator.CreateInstance(parameters[0].ParameterType);
                            if (model != null)
                            {
                                void SetProp(string name, object val)
                                {
                                    var p = model.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                                    if (p != null && p.CanWrite)
                                    {
                                        Type t = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
                                        p.SetValue(model, Convert.ChangeType(val, t));
                                    }
                                }

                                SetProp("ReservationId", reservationId);
                                SetProp("GuestId", guestId);
                                SetProp("Amount", paidAmount);
                                SetProp("AmountPaid", paidAmount);
                                SetProp("PaymentMethod", methodLabel);
                                SetProp("ReferenceNumber", referenceNumber);
                                SetProp("PaymentDate", DateTime.Now);
                                SetProp("Status", "Paid");

                                addMethod.Invoke(controller, new[] { model });
                                return;
                            }
                        }
                    }
                }
                catch
                {
                    // Fall back to direct SQL insert into dbo.tbl_Payments
                }
            }

            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();

                var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var colCmd = new SqlCommand(
                    "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'tbl_Payments'",
                    conn))
                using (var reader = colCmd.ExecuteReader())
                {
                    while (reader.Read())
                        columns.Add(reader.GetString(0));
                }

                if (columns.Count == 0) return;

                var insertCols = new List<string>();
                var insertVals = new List<string>();
                using var cmd = new SqlCommand { Connection = conn };

                void TryAddCol(string colName, object val, SqlDbType dbType)
                {
                    if (!columns.Contains(colName)) return;
                    insertCols.Add(colName);
                    string param = "@" + colName;
                    insertVals.Add(param);
                    cmd.Parameters.Add(param, dbType).Value = val;
                }

                if (reservationId > 0)
                {
                    TryAddCol("reservation_id", reservationId, SqlDbType.Int);
                    TryAddCol("ReservationId", reservationId, SqlDbType.Int);
                }

                if (guestId > 0)
                {
                    TryAddCol("guest_id", guestId, SqlDbType.Int);
                    TryAddCol("GuestId", guestId, SqlDbType.Int);
                }

                TryAddCol("amount", paidAmount, SqlDbType.Decimal);
                TryAddCol("Amount", paidAmount, SqlDbType.Decimal);
                TryAddCol("amount_paid", paidAmount, SqlDbType.Decimal);
                TryAddCol("AmountPaid", paidAmount, SqlDbType.Decimal);

                TryAddCol("payment_method", methodLabel, SqlDbType.NVarChar);
                TryAddCol("PaymentMethod", methodLabel, SqlDbType.NVarChar);

                TryAddCol("reference_number", referenceNumber, SqlDbType.NVarChar);
                TryAddCol("ReferenceNumber", referenceNumber, SqlDbType.NVarChar);

                TryAddCol("payment_date", DateTime.Now, SqlDbType.DateTime);
                TryAddCol("PaymentDate", DateTime.Now, SqlDbType.DateTime);
                TryAddCol("created_at", DateTime.Now, SqlDbType.DateTime);

                TryAddCol("status", "Paid", SqlDbType.NVarChar);
                TryAddCol("Status", "Paid", SqlDbType.NVarChar);

                if (insertCols.Count > 0)
                {
                    cmd.CommandText = $"INSERT INTO dbo.tbl_Payments ({string.Join(", ", insertCols)}) VALUES ({string.Join(", ", insertVals)});";
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Ignore if optional payment columns differ
            }
        }

        private void BtnSubmitReservation_Click(object? sender, EventArgs e)
        {
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string rawMiddle = txtMiddleInitial.Text.Trim();
            string middleInitial = string.IsNullOrWhiteSpace(rawMiddle)
                ? string.Empty
                : $"{char.ToUpperInvariant(rawMiddle[0])}.";

            string contact = txtContactNumber.Text.Trim();
            string email = txtEmailAddress.Text.Trim();

            string barangay = txtBarangay.Text.Trim();
            string municipality = txtMunicipality.Text.Trim();
            string province = txtProvince.Text.Trim();

            string idType = cmbIdType.SelectedItem?.ToString() ?? string.Empty;
            string idNumber = txtIdNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("Last name (*) is required.", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(firstName))
            {
                MessageBox.Show("First name (*) is required.", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(contact))
            {
                MessageBox.Show("Contact number (*) is required.", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContactNumber.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Email address (*) is required.", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmailAddress.Focus();
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address (*).", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmailAddress.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(barangay) ||
                string.IsNullOrWhiteSpace(municipality) ||
                string.IsNullOrWhiteSpace(province))
            {
                MessageBox.Show("Complete address (*) is required (Barangay, Municipality, and Province).", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (string.IsNullOrWhiteSpace(barangay)) txtBarangay.Focus();
                else if (string.IsNullOrWhiteSpace(municipality)) txtMunicipality.Focus();
                else txtProvince.Focus();
                return;
            }

            int age = int.TryParse(txtAge.Text.Trim(), out int parsedAge) ? parsedAge : 0;
            if (dtpDateOfBirth.Value.Date >= DateTime.Today || age <= 0)
            {
                MessageBox.Show("Please select a valid Date of birth (*).", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDateOfBirth.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(idType))
            {
                MessageBox.Show("ID type (*) is required.", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbIdType.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(idNumber))
            {
                MessageBox.Show("ID number (*) is required.", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdNumber.Focus();
                return;
            }

            string fullName = string.IsNullOrWhiteSpace(middleInitial)
                ? $"{firstName} {lastName}"
                : $"{firstName} {middleInitial} {lastName}";
            string fullAddress = $"{barangay}, {municipality}, {province}";

            double totalHours = Math.Max(1, (_checkOut - _checkIn).TotalHours);
            int nights = Math.Max(1, (int)Math.Ceiling(totalHours / 24.0));
            decimal total = nights * _selectedRooms.Sum(r => r.PricePerNight);
            decimal totalOnlineFee = ReservationDownPaymentPerRoom * _selectedRooms.Count;
            decimal remainingBalance = Math.Max(0m, total - totalOnlineFee);

            string roomLabel = _selectedRooms.Count > 1
                ? $"{_selectedRooms.Count} Rooms ({string.Join(", ", _selectedRooms.Select(r => $"#{r.RoomNumber}"))})"
                : $"#{_selectedRooms[0].RoomNumber} - {_selectedRooms[0].RoomType}";

            using var paymentForm = new ReservationPaymentForm(fullName, roomLabel, totalOnlineFee);
            if (paymentForm.ShowDialog(this) != DialogResult.OK)
                return;

            string paymentChannel = paymentForm.SelectedPaymentMethod;
            string referenceNumber = paymentForm.ReferenceNumber;

            int realGuestId = SaveOrResolveRealGuestId(
                firstName,
                middleInitial,
                lastName,
                contact,
                email,
                fullAddress,
                age,
                dtpDateOfBirth.Value.Date,
                idType,
                idNumber,
                out string guestError);

            if (realGuestId <= 0)
            {
                MessageBox.Show(
                    string.IsNullOrWhiteSpace(guestError)
                        ? "Failed to save guest profile before creating the reservation."
                        : $"Failed to save guest profile: {guestError}",
                    "Save Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            foreach (var room in _selectedRooms)
            {
                decimal roomTotal = nights * room.PricePerNight;
                var (resSuccess, resMessage) = SaveReservationForRoom(
                    room,
                    realGuestId,
                    fullName,
                    contact,
                    email,
                    fullAddress,
                    idType,
                    idNumber,
                    roomTotal);

                if (!resSuccess)
                {
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(resMessage)
                            ? $"Failed to save reservation for Room #{room.RoomNumber}."
                            : resMessage,
                        "Reservation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                int createdReservationId = ResolveCreatedReservationId(realGuestId, room.RoomId);
                PersistGuestAndReservationId(realGuestId, createdReservationId, idType, idNumber);

                RecordOnlineReservationPayment(
                    createdReservationId,
                    realGuestId,
                    ReservationDownPaymentPerRoom,
                    paymentChannel,
                    referenceNumber);
            }

            MessageBox.Show(
                $"Status: Reserved\n" +
                $"Guest ID: {realGuestId}\n" +
                $"Guest: {fullName} (Age {age})\n" +
                $"Contact: {contact} | Email: {email}\n" +
                $"Address: {fullAddress}\n" +
                $"ID: {idType} ({idNumber})\n" +
                $"Room(s): {roomLabel}\n" +
                $"Check-In: {_checkIn:MMM dd, yyyy hh:mm tt}\n" +
                $"Check-Out: {_checkOut:MMM dd, yyyy hh:mm tt}\n" +
                $"Total: PHP {total:N2} ({nights} {(nights == 1 ? "night" : "nights")})\n" +
                $"Online Payment Paid: PHP {totalOnlineFee:N2} ({paymentChannel} | Ref: {referenceNumber})\n" +
                $"Remaining Balance: PHP {remainingBalance:N2}",
                "Reservation & Online Payment Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}