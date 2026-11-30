using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Microsoft.Data.SqlClient;
using Model;

namespace UI
{
    public sealed partial class ReservationDetailsForm : Form
    {
        private const decimal FlatReservationFee = 1000.00m;
        private const string FallbackConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=InnovaStayDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly GuestController _guestController;
        private readonly ReservationController _reservationController;
        private readonly List<RoomModel> _selectedRooms;
        private readonly DateTime _checkIn;
        private readonly DateTime _checkOut;
        private readonly int _guestCount;
        private readonly bool _isWalkInDirectCheckIn;
        private int _loadedReturningGuestId;

        public ReservationDetailsForm(
            IEnumerable<RoomModel> selectedRooms,
            DateTime checkIn,
            DateTime checkOut,
            int guestCount = 1,
            bool isWalkInDirectCheckIn = false)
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
            _isWalkInDirectCheckIn = isWalkInDirectCheckIn;

            if (_isWalkInDirectCheckIn)
            {
                this.Text = "Direct Check-In - Guest Details";
            }

            dtpDateOfBirth.MaxDate = DateTime.Today;
            dtpDateOfBirth.Value = DateTime.Today.AddYears(-25);
            UpdateAge();

            txtReturningLookup.KeyDown += TxtReturningLookup_KeyDown;
            btnLoadReturningGuest.Click += BtnLoadReturningGuest_Click;

            PopulateRoomAndStaySummary();
        }

        private void TxtReturningLookup_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadReturningGuestFromLookup(txtReturningLookup.Text);
            }
        }

        private void BtnLoadReturningGuest_Click(object? sender, EventArgs e)
        {
            LoadReturningGuestFromLookup(txtReturningLookup.Text);
        }

        private void LoadReturningGuestFromLookup(string rawIdNumber)
        {
            string idNumberQuery = rawIdNumber.Trim();
            if (string.IsNullOrWhiteSpace(idNumberQuery))
            {
                MessageBox.Show(
                    "Enter the returning guest's Government ID Number to load their profile.",
                    "ID Number Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                txtReturningLookup.Focus();
                return;
            }

            GuestModel? match = _guestController.FindGuestByIdNumber(idNumberQuery)
                               ?? TryFindGuestByIdNumberInSql(idNumberQuery);

            if (match == null)
            {
                _loadedReturningGuestId = 0;
                MessageBox.Show(
                    $"No existing guest record found with ID Number \"{idNumberQuery}\".",
                    "ID Number Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtReturningLookup.Focus();
                return;
            }

            _loadedReturningGuestId = match.GuestId;
            ApplyGuestProfileToForm(match);
            MessageBox.Show(
                $"Loaded returning guest #{match.GuestId} ({txtFirstName.Text} {txtLastName.Text}) via ID #{match.IdNumber}.",
                "Returning Guest Loaded",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static GuestModel? TryFindGuestByIdNumberInSql(string idNumberQuery)
        {
            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    SELECT TOP 1 *
                    FROM [dbo].[tbl_Guests]
                    WHERE LTRIM(RTRIM(ISNULL([id_number], ''))) <> ''
                      AND LOWER(LTRIM(RTRIM([id_number]))) = LOWER(@IdNumber);", conn);
                cmd.Parameters.Add("@IdNumber", SqlDbType.NVarChar, 100).Value = idNumberQuery.Trim();

                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return null;

                var guest = new GuestModel();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    string col = reader.GetName(i);
                    object val = reader.GetValue(i);
                    if (val == null || val == DBNull.Value) continue;

                    if (col.Equals("guest_id", StringComparison.OrdinalIgnoreCase))
                        guest.GuestId = Convert.ToInt32(val);
                    else if (col.Equals("first_name", StringComparison.OrdinalIgnoreCase))
                        guest.FirstName = val.ToString()!.Trim();
                    else if (col.Equals("middle_name", StringComparison.OrdinalIgnoreCase))
                        guest.MiddleName = val.ToString()!.Trim();
                    else if (col.Equals("last_name", StringComparison.OrdinalIgnoreCase))
                        guest.LastName = val.ToString()!.Trim();
                    else if (col.Equals("phone_number", StringComparison.OrdinalIgnoreCase))
                        guest.PhoneNumber = val.ToString()!.Trim();
                    else if (col.Equals("email", StringComparison.OrdinalIgnoreCase))
                        guest.Email = val.ToString()!.Trim();
                    else if (col.Equals("address", StringComparison.OrdinalIgnoreCase))
                        guest.Address = val.ToString()!.Trim();
                    else if (col.Equals("age", StringComparison.OrdinalIgnoreCase))
                        guest.Age = Convert.ToInt32(val);
                    else if (col.Equals("date_of_birth", StringComparison.OrdinalIgnoreCase))
                        guest.DateOfBirth = Convert.ToDateTime(val);
                    else if (col.Equals("id_type", StringComparison.OrdinalIgnoreCase))
                        guest.IdType = val.ToString()!.Trim();
                    else if (col.Equals("id_number", StringComparison.OrdinalIgnoreCase))
                        guest.IdNumber = val.ToString()!.Trim();
                }

                return guest;
            }
            catch
            {
                return null;
            }
        }

        private void ApplyGuestProfileToForm(GuestModel guest)
        {
            string firstName = (guest.FirstName ?? string.Empty).Trim();
            string lastName = (guest.LastName ?? string.Empty).Trim();
            string middle = (guest.MiddleName ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(lastName) && !string.IsNullOrWhiteSpace(guest.FullName))
            {
                var parts = guest.FullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1)
                {
                    firstName = parts[0];
                }
                else if (parts.Length == 2)
                {
                    firstName = parts[0];
                    lastName = parts[1];
                }
                else if (parts.Length >= 3)
                {
                    firstName = parts[0];
                    middle = parts[1].TrimEnd('.');
                    lastName = string.Join(" ", parts.Skip(2));
                }
            }

            txtFirstName.Text = firstName;
            txtLastName.Text = lastName;
            txtMiddleInitial.Text = string.IsNullOrWhiteSpace(middle)
                ? string.Empty
                : char.ToUpperInvariant(middle[0]).ToString();

            txtContactNumber.Text = (guest.PhoneNumber ?? string.Empty).Trim();
            txtEmailAddress.Text = (guest.Email ?? string.Empty).Trim();

            string addr = (guest.Address ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(addr))
            {
                var addrParts = addr.Split(',', StringSplitOptions.TrimEntries);
                if (addrParts.Length >= 3)
                {
                    txtBarangay.Text = addrParts[0];
                    txtMunicipality.Text = addrParts[1];
                    txtProvince.Text = string.Join(", ", addrParts.Skip(2));
                }
                else if (addrParts.Length == 2)
                {
                    txtBarangay.Text = addrParts[0];
                    txtMunicipality.Text = addrParts[1];
                }
                else
                {
                    txtBarangay.Text = addr;
                }
            }

            if (guest.DateOfBirth.HasValue &&
                guest.DateOfBirth.Value.Date > DateTime.Today.AddYears(-120) &&
                guest.DateOfBirth.Value.Date < DateTime.Today)
            {
                dtpDateOfBirth.Value = guest.DateOfBirth.Value.Date;
                UpdateAge();
            }
            else if (guest.Age > 0 && guest.Age < 120)
            {
                DateTime approxDob = DateTime.Today.AddYears(-guest.Age);
                if (approxDob >= dtpDateOfBirth.MinDate && approxDob <= dtpDateOfBirth.MaxDate)
                {
                    dtpDateOfBirth.Value = approxDob;
                    UpdateAge();
                }
            }

            string idType = (guest.IdType ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(idType))
            {
                int idx = cmbIdType.FindStringExact(idType);
                if (idx >= 0)
                {
                    cmbIdType.SelectedIndex = idx;
                }
                else
                {
                    cmbIdType.Text = idType;
                }
            }

            if (!string.IsNullOrWhiteSpace(guest.IdNumber))
            {
                txtIdNumber.Text = guest.IdNumber.Trim();
            }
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
            decimal totalOnlineFee = FlatReservationFee;

            lblScheduleLine.Text = $"{_checkIn:MMM dd, yyyy hh:mm tt}  →  {_checkOut:MMM dd, yyyy hh:mm tt}  •  {nights} night(s)";

            lstSelectedRooms.Items.Clear();
            foreach (var r in _selectedRooms)
            {
                string rType = string.IsNullOrWhiteSpace(r.RoomType) ? "Single" : r.RoomType.Trim();
                lstSelectedRooms.Items.Add($"Room {r.RoomNumber}  •  {rType}  •  ₱{r.PricePerNight:N2}/night");
            }

            lblTotalsSummary.Text = $"Stay Total: ₱{totalRoomAmount:N2}   |   Online Fee Due Now: ₱{totalOnlineFee:N2} (Flat)";
            lblFooterNote.Text = $"Flat online reservation fee of ₱{totalOnlineFee:N2} is collected next via QR regardless of room count.";
        }

        private void BtnBackToRooms_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void TxtEmailAddress_TextChanged(object? sender, EventArgs e)
        {
            string em = txtEmailAddress.Text.Trim();
            string modeText = _isWalkInDirectCheckIn ? "Direct walk-in check-in" : "Booking reservation";
            lblBookingAs.Text = string.IsNullOrWhiteSpace(em)
                ? $"{modeText}  •  Your ID will be verified at check-in."
                : $"{modeText} for {em}  •  Your ID will be verified at check-in.";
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

                if (guestId > 0)
                {
                    using var updateGuestCmd = new SqlCommand(@"
                        UPDATE [dbo].[tbl_Guests]
                        SET [id_type] = @IdType,
                            [id_number] = @IdNumber,
                            [updated_at] = GETDATE()
                        WHERE [guest_id] = @GuestId;", conn);
                    updateGuestCmd.Parameters.Add("@IdType", SqlDbType.NVarChar, 80).Value = idType.Trim();
                    updateGuestCmd.Parameters.Add("@IdNumber", SqlDbType.NVarChar, 100).Value = idNumber.Trim();
                    updateGuestCmd.Parameters.Add("@GuestId", SqlDbType.Int).Value = guestId;
                    updateGuestCmd.ExecuteNonQuery();
                }

                if (reservationId > 0)
                {
                    using var updateResCmd = new SqlCommand(@"
                        UPDATE [dbo].[Reservations]
                        SET [id_type] = @IdType,
                            [id_number] = @IdNumber
                        WHERE [ReservationId] = @ReservationId;", conn);
                    updateResCmd.Parameters.Add("@IdType", SqlDbType.NVarChar, 80).Value = idType.Trim();
                    updateResCmd.Parameters.Add("@IdNumber", SqlDbType.NVarChar, 100).Value = idNumber.Trim();
                    updateResCmd.Parameters.Add("@ReservationId", SqlDbType.Int).Value = reservationId;
                    updateResCmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Ignore if optional update fails
            }
        }

        private static void UpdateGuestProfileInSql(
            int guestId,
            string firstName,
            string middleInitial,
            string lastName,
            string contact,
            string email,
            string address,
            int age,
            DateTime dob,
            string idType,
            string idNumber)
        {
            if (guestId <= 0) return;

            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();
                using var cmd = new SqlCommand(@"
                    UPDATE [dbo].[tbl_Guests]
                    SET [first_name] = @FirstName,
                        [middle_name] = @MiddleName,
                        [last_name] = @LastName,
                        [phone_number] = @Phone,
                        [email] = @Email,
                        [address] = @Address,
                        [age] = @Age,
                        [date_of_birth] = @Dob,
                        [id_type] = @IdType,
                        [id_number] = @IdNumber,
                        [updated_at] = GETDATE()
                    WHERE [guest_id] = @GuestId;", conn);
                cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = firstName.Trim();
                cmd.Parameters.Add("@MiddleName", SqlDbType.NVarChar, 50).Value = middleInitial.Trim();
                cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = lastName.Trim();
                cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = contact.Trim();
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email.Trim();
                cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value = address.Trim();
                cmd.Parameters.Add("@Age", SqlDbType.Int).Value = age;
                cmd.Parameters.Add("@Dob", SqlDbType.Date).Value = dob.Date;
                cmd.Parameters.Add("@IdType", SqlDbType.NVarChar, 80).Value = idType.Trim();
                cmd.Parameters.Add("@IdNumber", SqlDbType.NVarChar, 100).Value = idNumber.Trim();
                cmd.Parameters.Add("@GuestId", SqlDbType.Int).Value = guestId;
                cmd.ExecuteNonQuery();
            }
            catch
            {
                // Ignore if optional update fails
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

            // Check if this ID number already belongs to a guest in the database
            GuestModel? idOwner = existingGuests.FirstOrDefault(g =>
                !string.IsNullOrWhiteSpace(g.IdNumber) &&
                string.Equals(g.IdNumber.Trim(), idNumber.Trim(), StringComparison.OrdinalIgnoreCase));

            // If user loaded a returning guest by ID number, allow updating that same guest record
            // unless they changed the ID number to one owned by a different guest
            if (_loadedReturningGuestId > 0)
            {
                if (idOwner != null && idOwner.GuestId != _loadedReturningGuestId)
                {
                    guestErrorMessage = $"ID number \"{idNumber.Trim()}\" is already registered to another guest ({idOwner.FirstName} {idOwner.LastName}).";
                    return 0;
                }

                GuestModel? targetGuest = existingGuests.FirstOrDefault(g => g.GuestId == _loadedReturningGuestId);
                if (targetGuest != null)
                {
                    targetGuest.FirstName = firstName;
                    targetGuest.MiddleName = middleInitial;
                    targetGuest.LastName = lastName;
                    targetGuest.PhoneNumber = contact;
                    targetGuest.Email = email;
                    targetGuest.Address = address;
                    targetGuest.Age = age;
                    targetGuest.DateOfBirth = dob;
                    targetGuest.IdType = idType;
                    targetGuest.IdNumber = idNumber;

                    var (updated, updateMsg) = _guestController.UpdateGuest(targetGuest);
                    if (!updated)
                    {
                        guestErrorMessage = updateMsg;
                        return 0;
                    }

                    UpdateGuestProfileInSql(targetGuest.GuestId, firstName, middleInitial, lastName, contact, email, address, age, dob, idType, idNumber);
                    return targetGuest.GuestId;
                }
            }

            // For a new booking without loading a returning guest, block any duplicate ID number
            if (idOwner != null && idOwner.GuestId > 0)
            {
                guestErrorMessage =
                    $"ID number \"{idNumber.Trim()}\" is already registered to {idOwner.FirstName} {idOwner.LastName} (Guest #{idOwner.GuestId}).\n" +
                    "Use \"Find by ID Number\" at the top if this is a returning guest, or enter a unique ID number.";
                return 0;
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
                guestErrorMessage = message;
                return 0;
            }

            var refreshedGuests = _guestController.GetAllGuests() ?? new List<GuestModel>();
            var createdGuest = refreshedGuests
                .OrderByDescending(g => g.GuestId)
                .FirstOrDefault(g =>
                    !string.IsNullOrWhiteSpace(g.IdNumber) &&
                    string.Equals(g.IdNumber.Trim(), idNumber.Trim(), StringComparison.OrdinalIgnoreCase));

            if (createdGuest != null && createdGuest.GuestId > 0)
            {
                UpdateGuestProfileInSql(createdGuest.GuestId, firstName, middleInitial, lastName, contact, email, address, age, dob, idType, idNumber);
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
                Status = _isWalkInDirectCheckIn ? "Checked-In" : "Reserved",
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

        private void ApplyDirectCheckInStatusIfNeeded(int reservationId, int roomId)
        {
            if (!_isWalkInDirectCheckIn) return;

            if (reservationId > 0)
            {
                _reservationController.CheckInGuest(reservationId, roomId);
            }

            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();

                if (reservationId > 0)
                {
                    using var resCmd = new SqlCommand(@"
                        UPDATE [dbo].[Reservations]
                        SET [Status] = 'Checked-In'
                        WHERE [ReservationId] = @ReservationId;", conn);
                    resCmd.Parameters.Add("@ReservationId", SqlDbType.Int).Value = reservationId;
                    resCmd.ExecuteNonQuery();
                }

                using var roomCmd = new SqlCommand(@"
                    UPDATE [dbo].[Rooms]
                    SET [Status] = 'Occupied'
                    WHERE [RoomId] = @RoomId;", conn);
                roomCmd.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                roomCmd.ExecuteNonQuery();
            }
            catch
            {
                // Ignore if direct SQL fallback fails
            }
        }

        private void RecordOnlineReservationPayment(int reservationId, int guestId, decimal paidAmount, string paymentChannel, string referenceNumber)
        {
            string methodLabel = $"Online Reservation Fee - {paymentChannel} (Ref: {referenceNumber})";
            if (methodLabel.Length > 50)
                methodLabel = methodLabel.Substring(0, 50);

            try
            {
                using var conn = new SqlConnection(FallbackConnectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    INSERT INTO [dbo].[tbl_Payments] ([ReservationId], [PaymentMethod], [AmountPaid], [PaymentDate], [PaymentStatus])
                    VALUES (@ReservationId, @PaymentMethod, @AmountPaid, GETDATE(), 'Paid');", conn);
                cmd.Parameters.Add("@ReservationId", SqlDbType.Int).Value = reservationId;
                cmd.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 50).Value = methodLabel;
                cmd.Parameters.Add("@AmountPaid", SqlDbType.Decimal).Value = paidAmount;
                cmd.ExecuteNonQuery();
            }
            catch
            {
                // Ignore if payment row cannot be written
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

            string idType = cmbIdType.SelectedItem?.ToString() ?? cmbIdType.Text.Trim();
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

            // Early duplicate ID number check before opening QR payment dialog
            int? allowedGuestId = _loadedReturningGuestId > 0 ? _loadedReturningGuestId : null;
            if (_guestController.IsIdNumberTaken(idNumber, allowedGuestId))
            {
                MessageBox.Show(
                    $"ID number \"{idNumber}\" is already registered to another guest.\n" +
                    "If this is a returning guest, enter their ID number in \"Find by ID Number\" at the top first.",
                    "Duplicate ID Number",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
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
            decimal totalOnlineFee = FlatReservationFee;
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

            bool feeRecordedOnce = false;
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
                ApplyDirectCheckInStatusIfNeeded(createdReservationId, room.RoomId);

                if (!feeRecordedOnce && createdReservationId > 0)
                {
                    RecordOnlineReservationPayment(
                        createdReservationId,
                        realGuestId,
                        FlatReservationFee,
                        paymentChannel,
                        referenceNumber);
                    feeRecordedOnce = true;
                }
            }

            string finalStatus = _isWalkInDirectCheckIn ? "Checked-In" : "Reserved";
            string dialogTitle = _isWalkInDirectCheckIn
                ? "Direct Check-In & Payment Saved"
                : "Reservation & Online Payment Saved";

            MessageBox.Show(
                $"Status: {finalStatus}\n" +
                $"Guest ID: {realGuestId}\n" +
                $"Guest: {fullName} (Age {age})\n" +
                $"Contact: {contact} | Email: {email}\n" +
                $"Address: {fullAddress}\n" +
                $"ID: {idType} ({idNumber})\n" +
                $"Room(s): {roomLabel}\n" +
                $"Check-In: {_checkIn:MMM dd, yyyy hh:mm tt}\n" +
                $"Check-Out: {_checkOut:MMM dd, yyyy hh:mm tt}\n" +
                $"Total: PHP {total:N2} ({nights} {(nights == 1 ? "night" : "nights")})\n" +
                $"Online Payment Paid: PHP {totalOnlineFee:N2} (Flat • {paymentChannel} | Ref: {referenceNumber})\n" +
                $"Remaining Balance: PHP {remainingBalance:N2}",
                dialogTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}