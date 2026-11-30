using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class LandingForm : Form
    {
        private readonly RoomController _roomController;
        private readonly ReservationController _reservationController;
        private List<RoomModel> _allRooms = new List<RoomModel>();
        private readonly List<RoomModel> _selectedRoomCart = new List<RoomModel>();
        private bool _isShowingInvalidWindowWarning = false;
        private bool _stayWindowModified = false;
        private bool _isInitializingDefaults = false;

        public LandingForm()
        {
            InitializeComponent();
            _roomController = new RoomController();
            _reservationController = new ReservationController();
        }

        private void LandingForm_Load(object sender, EventArgs e)
        {
            _isInitializingDefaults = true;
            try
            {
                cmbSearchRoomType.SelectedIndex = 0;

                if (_nudAdults != null) _nudAdults.Value = 1;
                if (_nudChildren != null) _nudChildren.Value = 0;
                if (_nudRoomsWanted != null) _nudRoomsWanted.Value = 1;

                DateTime now = DateTime.Now;
                DateTime today = now.Date;
                DateTime tomorrow = today.AddDays(1);

                dtpCheckInDate.ShowCheckBox = false;
                dtpCheckInDate.MinDate = today;
                dtpCheckInDate.Value = today;

                dtpCheckInTime.ShowCheckBox = false;
                dtpCheckInTime.Value = now;

                dtpCheckOutDate.ShowCheckBox = false;
                dtpCheckOutDate.MinDate = tomorrow;
                dtpCheckOutDate.Value = tomorrow;

                dtpCheckOutTime.ShowCheckBox = false;
                dtpCheckOutTime.Value = now;

                _stayWindowModified = false;
            }
            finally
            {
                _isInitializingDefaults = false;
            }

            dtpCheckInDate.ValueChanged += (s, ev) =>
            {
                if (_isInitializingDefaults) return;
                _stayWindowModified = true;

                DateTime minOut = dtpCheckInDate.Value.Date.AddDays(1);
                if (dtpCheckOutDate.MinDate != minOut)
                    dtpCheckOutDate.MinDate = minOut;
                if (dtpCheckOutDate.Value.Date < minOut)
                    dtpCheckOutDate.Value = minOut;
            };

            dtpCheckInTime.ValueChanged += (s, ev) =>
            {
                if (!_isInitializingDefaults)
                    _stayWindowModified = true;
            };

            dtpCheckOutDate.ValueChanged += (s, ev) =>
            {
                if (!_isInitializingDefaults)
                    _stayWindowModified = true;
            };

            dtpCheckOutTime.ValueChanged += (s, ev) =>
            {
                if (!_isInitializingDefaults)
                    _stayWindowModified = true;
            };

            this.VisibleChanged += (s, ev) =>
            {
                if (this.Visible)
                    LoadAvailableRoomCards(suppressWarning: true);
            };

            LoadAvailableRoomCards(suppressWarning: true);
            CenterLandingSections();
        }

        private bool HasStayWindowSelected()
        {
            return _stayWindowModified;
        }

        private void HandleRoomsWantedChanged()
        {
            int wanted = GetRoomsWanted();
            while (_selectedRoomCart.Count > wanted)
                _selectedRoomCart.RemoveAt(_selectedRoomCart.Count - 1);

            RefreshRoomCartBar();
            LoadAvailableRoomCards(suppressWarning: true);
        }

        private void ClearRoomCart()
        {
            _selectedRoomCart.Clear();
            RefreshRoomCartBar();
            LoadAvailableRoomCards(suppressWarning: true);
        }

        private int GetTotalGuestsRequested()
        {
            int adults = (int)(_nudAdults?.Value ?? 1);
            int children = (int)(_nudChildren?.Value ?? 0);
            return Math.Max(1, adults + children);
        }

        private int GetRoomsWanted()
        {
            return Math.Max(1, (int)(_nudRoomsWanted?.Value ?? 1));
        }

        private static int GetRoomCapacity(RoomModel room)
        {
            return RoomMaintenanceForm.ResolveRoomSpecs(room).MaxGuests;
        }

        private int GetSelectedCartCapacity()
        {
            return _selectedRoomCart.Sum(GetRoomCapacity);
        }

        private bool DoesRoomFitRequestedGuests(RoomModel room, int totalGuests, int roomsWanted)
        {
            int roomCapacity = GetRoomCapacity(room);

            if (roomsWanted <= 1 && _selectedRoomCart.Count == 0)
            {
                return roomCapacity >= totalGuests;
            }

            if (_selectedRoomCart.Any(c => c.RoomId == room.RoomId))
            {
                return true;
            }

            int remainingSlots = roomsWanted - _selectedRoomCart.Count;
            if (remainingSlots <= 0)
            {
                return false;
            }

            int currentCapacity = GetSelectedCartCapacity();
            int neededCapacity = Math.Max(0, totalGuests - currentCapacity);

            if (neededCapacity == 0)
            {
                return true;
            }

            if (remainingSlots == 1)
            {
                return roomCapacity >= neededCapacity;
            }

            return roomCapacity > 0;
        }

        private void RefreshRoomCartBar()
        {
            if (_pnlRoomCart == null || _lblCartSummary == null || _btnClearCart == null || _btnCheckoutCart == null)
                return;

            int wanted = GetRoomsWanted();
            int totalGuests = GetTotalGuestsRequested();
            bool showCart = wanted > 1 || _selectedRoomCart.Count > 0;
            _pnlRoomCart.Visible = showCart;

            if (!showCart)
            {
                CenterLandingSections();
                return;
            }

            decimal nightlySum = _selectedRoomCart.Sum(r => r.PricePerNight);
            int cartCapacity = GetSelectedCartCapacity();
            string roomTags = _selectedRoomCart.Count == 0
                ? $"Select rooms fitting {totalGuests} guest(s)"
                : string.Join(", ", _selectedRoomCart.Select(r => $"#{r.RoomNumber} ({r.RoomType})"));

            _lblCartSummary.Text =
                $"Room Cart ({_selectedRoomCart.Count}/{wanted} selected, {cartCapacity}/{totalGuests} guests):  {roomTags}   |   PHP {nightlySum:N2}/night";

            bool hasEnoughCapacity = _selectedRoomCart.Count > 0 && cartCapacity >= totalGuests;
            _btnCheckoutCart.Enabled = hasEnoughCapacity;
            _btnCheckoutCart.Text = hasEnoughCapacity
                ? $"Proceed to Reserve ({_selectedRoomCart.Count} Rooms)"
                : $"Need {Math.Max(0, totalGuests - cartCapacity)} More Capacity";

            CenterLandingSections();
        }

        private void OpenCartReservationModal()
        {
            int totalGuests = GetTotalGuestsRequested();
            int cartCapacity = GetSelectedCartCapacity();

            if (_selectedRoomCart.Count == 0)
            {
                MessageBox.Show("Please add at least one room to your cart first.", "Room Cart Empty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (cartCapacity < totalGuests)
            {
                MessageBox.Show(
                    $"Selected rooms hold up to {cartCapacity} guest(s), which is not enough for {totalGuests} guest(s). Add another room or adjust Adults/Children.",
                    "Insufficient Room Capacity",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DateTime checkIn = HasStayWindowSelected() ? GetSelectedCheckIn() : DateTime.Now;
            DateTime checkOut = HasStayWindowSelected() ? GetSelectedCheckOut() : DateTime.Today.AddDays(1).AddHours(12);

            using var detailsForm = new ReservationDetailsForm(
                _selectedRoomCart.ToList(),
                checkIn,
                checkOut,
                totalGuests);

            if (detailsForm.ShowDialog(this) == DialogResult.OK)
            {
                _selectedRoomCart.Clear();
                RefreshRoomCartBar();
                LoadAvailableRoomCards(suppressWarning: true);
            }
        }

        private DateTime GetSelectedCheckIn()
        {
            return dtpCheckInDate.Value.Date
                .AddHours(dtpCheckInTime.Value.Hour)
                .AddMinutes(dtpCheckInTime.Value.Minute);
        }

        private DateTime GetSelectedCheckOut()
        {
            return dtpCheckOutDate.Value.Date
                .AddHours(dtpCheckOutTime.Value.Hour)
                .AddMinutes(dtpCheckOutTime.Value.Minute);
        }

        private (HashSet<int> ReservedRoomIds, HashSet<int> CheckedInRoomIds) GetRoomStatusSetsForWindow(DateTime checkIn, DateTime checkOut, bool filterByWindow)
        {
            var reservedRoomIds = new HashSet<int>();
            var checkedInRoomIds = new HashSet<int>();

            var recent = _reservationController.GetRecentReservations(500) ?? new List<ReservationModel>();
            var pending = _reservationController.GetPendingCheckIns() ?? new List<ReservationModel>();
            var active = _reservationController.GetActiveStays() ?? new List<ReservationModel>();

            var latestByReservation = new Dictionary<int, ReservationModel>();
            foreach (var res in recent.Concat(pending).Concat(active))
            {
                if (res == null || res.RoomId <= 0) continue;
                if (res.ReservationId > 0)
                {
                    if (!latestByReservation.ContainsKey(res.ReservationId))
                        latestByReservation[res.ReservationId] = res;
                }
                else
                {
                    latestByReservation[latestByReservation.Count + 1000000] = res;
                }
            }

            foreach (var res in latestByReservation.Values)
            {
                string status = (res.Status ?? string.Empty).Trim();

                if (status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("Canceled", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("Checked-Out", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("CheckedOut", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (status.Equals("Checked-In", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("CheckedIn", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("Occupied", StringComparison.OrdinalIgnoreCase))
                {
                    checkedInRoomIds.Add(res.RoomId);
                    continue;
                }

                if (status.Equals("Reserved", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("Confirmed", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                {
                    if (!filterByWindow || (res.CheckInDate < checkOut && res.CheckOutDate > checkIn))
                    {
                        reservedRoomIds.Add(res.RoomId);
                    }
                }
            }

            return (reservedRoomIds, checkedInRoomIds);
        }

        private static bool IsRoomCheckedInOrOccupied(RoomModel room, HashSet<int> checkedInRoomIds)
        {
            if (checkedInRoomIds.Contains(room.RoomId))
                return true;

            string status = (room.Status ?? string.Empty).Trim();
            return status.Equals("Occupied", StringComparison.OrdinalIgnoreCase)
                || status.Equals("Checked-In", StringComparison.OrdinalIgnoreCase)
                || status.Equals("CheckedIn", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsRoomCurrentlyReserved(RoomModel room, HashSet<int> reservedRoomIds)
        {
            return reservedRoomIds.Contains(room.RoomId);
        }

        private void ShowInvalidStayWindowWarning(string message, bool suppressWarning = false)
        {
            lblFeaturedTitle.Text = "Available Rooms (No rooms shown for past or invalid stay dates)";
            flpFeaturedRooms.Controls.Clear();
            RefreshRoomCartBar();

            var emptyLbl = new Label
            {
                Text = "No rooms available. Please select a valid check-in and check-out date and time that is not in the past.",
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Color.FromArgb(95, 102, 114),
                AutoSize = true,
                Margin = new Padding(0, 12, 0, 20)
            };
            flpFeaturedRooms.Controls.Add(emptyLbl);
            CenterLandingSections();

            if (suppressWarning || _isShowingInvalidWindowWarning) return;

            _isShowingInvalidWindowWarning = true;
            try
            {
                MessageBox.Show(
                    message,
                    "Invalid Stay Window",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                _isShowingInvalidWindowWarning = false;
            }
        }

        private void LoadAvailableRoomCards(bool suppressWarning = false)
        {
            bool hasStayWindow = HasStayWindowSelected();
            DateTime checkIn = GetSelectedCheckIn();
            DateTime checkOut = GetSelectedCheckOut();

            if (hasStayWindow)
            {
                if (dtpCheckInDate.Value.Date < DateTime.Today)
                {
                    ShowInvalidStayWindowWarning("Check-in date cannot be a past date.", suppressWarning);
                    return;
                }

                if (dtpCheckOutDate.Value.Date < DateTime.Today)
                {
                    ShowInvalidStayWindowWarning("Check-out date cannot be a past date.", suppressWarning);
                    return;
                }

                if (checkOut <= checkIn)
                {
                    ShowInvalidStayWindowWarning("Check-out date and time must be later than check-in date and time.", suppressWarning);
                    return;
                }
            }

            _allRooms = _roomController.GetAllRooms() ?? new List<RoomModel>();
            var (reservedRoomIds, checkedInRoomIds) = GetRoomStatusSetsForWindow(checkIn, checkOut, hasStayWindow);

            _selectedRoomCart.RemoveAll(c =>
            {
                var live = _allRooms.FirstOrDefault(r => r.RoomId == c.RoomId);
                return live == null
                    || IsRoomCheckedInOrOccupied(live, checkedInRoomIds)
                    || IsRoomCurrentlyReserved(live, reservedRoomIds);
            });

            string typeFilter = cmbSearchRoomType.SelectedItem?.ToString() ?? "All Room Types";
            int totalGuests = GetTotalGuestsRequested();
            int roomsWanted = GetRoomsWanted();

            var filtered = _allRooms
                .Where(r => !string.Equals(r.Status, "Maintenance", StringComparison.OrdinalIgnoreCase)
                          && !string.Equals(r.Status, "Out of Service", StringComparison.OrdinalIgnoreCase))
                .Where(r => !IsRoomCheckedInOrOccupied(r, checkedInRoomIds))
                .Where(r => typeFilter == "All Room Types" || string.Equals(r.RoomType, typeFilter, StringComparison.OrdinalIgnoreCase))
                .Where(r => DoesRoomFitRequestedGuests(r, totalGuests, roomsWanted))
                .ToList();

            lblFeaturedTitle.Text = hasStayWindow
                ? $"Available Rooms for {totalGuests} Guest(s) ({checkIn:MMM dd, hh:mm tt} → {checkOut:MMM dd, hh:mm tt})"
                : $"Available Rooms & Suites ({totalGuests} Guest(s))";

            flpFeaturedRooms.Controls.Clear();
            RefreshRoomCartBar();

            if (filtered.Count == 0)
            {
                var emptyLbl = new Label
                {
                    Text = $"No rooms fit {totalGuests} guest(s) for your selected criteria. Try adjusting Adults, Children, or Rooms wanted.",
                    Font = new Font("Segoe UI", 10.5F),
                    ForeColor = Color.FromArgb(95, 102, 114),
                    AutoSize = true,
                    Margin = new Padding(0, 12, 0, 20)
                };
                flpFeaturedRooms.Controls.Add(emptyLbl);
                CenterLandingSections();
                return;
            }

            DateTime effectiveCheckIn = hasStayWindow ? checkIn : DateTime.Now;
            DateTime effectiveCheckOut = hasStayWindow ? checkOut : DateTime.Today.AddDays(1).AddHours(12);

            foreach (var room in filtered)
            {
                bool isReserved = IsRoomCurrentlyReserved(room, reservedRoomIds);
                bool isInCart = !isReserved && _selectedRoomCart.Any(c => c.RoomId == room.RoomId);

                string type = string.IsNullOrWhiteSpace(room.RoomType) ? "Single" : room.RoomType;
                var (area, _, breakfast, _, _) = RoomMaintenanceForm.GetRoomTierDetails(type);
                var (bedSetup, maxGuests, _) = RoomMaintenanceForm.ResolveRoomSpecs(room);

                var card = new Panel
                {
                    Size = new Size(354, 336),
                    BackColor = Color.White,
                    Margin = new Padding(0, 0, 20, 20)
                };

                card.Paint += (s, e) =>
                {
                    Color borderColor = isReserved
                        ? ReservedBadgeRed
                        : (isInCart ? InCartTeal : BorderLight);
                    float borderWidth = (isReserved || isInCart) ? 1.8f : 1f;
                    using var pen = new Pen(borderColor, borderWidth);
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                };

                var pb = new PictureBox
                {
                    Size = new Size(352, 165),
                    Location = new Point(1, 1),
                    BackColor = NavyDark,
                    Cursor = Cursors.Hand,
                    Image = LoadCardPhoto(type, 352, 165)
                };
                pb.Click += (s, e) =>
                {
                    using var infoModal = new RoomInfo(room);
                    infoModal.ShowDialog(this);
                };

                Label? lblStatusBadge = null;
                if (isReserved || isInCart)
                {
                    lblStatusBadge = new Label
                    {
                        Name = "lblStatusBadge",
                        Text = isReserved ? "RESERVED" : "IN CART",
                        Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                        BackColor = isReserved ? ReservedBadgeRed : InCartTeal,
                        ForeColor = Color.White,
                        Padding = new Padding(8, 4, 8, 4),
                        Location = new Point(12, 12),
                        AutoSize = true
                    };
                }

                var lblTitle = new Label
                {
                    Text = $"{type} Room  •  #{room.RoomNumber}",
                    Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                    ForeColor = NavyDark,
                    Location = new Point(14, 176),
                    AutoSize = true
                };

                var lblSpecs = new Label
                {
                    Text = $"{area}  •  {bedSetup}  •  Up to {maxGuests} Guests",
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = Color.FromArgb(95, 102, 114),
                    Location = new Point(14, 202),
                    AutoSize = true
                };

                var lblPerk = new Label
                {
                    Text = $"☕ {breakfast}",
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = InCartTeal,
                    Location = new Point(14, 226),
                    AutoSize = true
                };

                var lblPrice = new Label
                {
                    Text = $"PHP {room.PricePerNight:N2}",
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    ForeColor = NavyDark,
                    Location = new Point(14, 282),
                    AutoSize = true
                };

                var btnDetails = new Button
                {
                    Text = "Details",
                    Size = new Size(70, 34),
                    Location = new Point(158, 278),
                    BackColor = Color.FromArgb(238, 236, 203),
                    ForeColor = NavyDark,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnDetails.FlatAppearance.BorderSize = 0;
                btnDetails.Click += (s, e) =>
                {
                    using var infoModal = new RoomInfo(room);
                    infoModal.ShowDialog(this);
                };

                string actionText = isReserved
                    ? "Reserved"
                    : (roomsWanted > 1
                        ? (isInCart ? "Remove" : "+ Add Room")
                        : "Book Now");

                Color actionBack = isReserved
                    ? ReservedButtonGray
                    : (isInCart ? InCartTeal : OliveGold);

                var btnBookNow = new Button
                {
                    Text = actionText,
                    Size = new Size(106, 34),
                    Location = new Point(234, 278),
                    BackColor = actionBack,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
                    Enabled = !isReserved,
                    Cursor = isReserved ? Cursors.Default : Cursors.Hand
                };
                btnBookNow.FlatAppearance.BorderSize = 0;
                btnBookNow.Click += (s, e) =>
                {
                    if (isReserved) return;

                    if (roomsWanted <= 1 && _selectedRoomCart.Count == 0)
                    {
                        using var detailsForm = new ReservationDetailsForm(
                            new[] { room },
                            effectiveCheckIn,
                            effectiveCheckOut,
                            totalGuests);

                        if (detailsForm.ShowDialog(this) == DialogResult.OK)
                        {
                            LoadAvailableRoomCards(suppressWarning: true);
                        }
                        return;
                    }

                    var existingIndex = _selectedRoomCart.FindIndex(c => c.RoomId == room.RoomId);
                    if (existingIndex >= 0)
                    {
                        _selectedRoomCart.RemoveAt(existingIndex);
                        RefreshRoomCartBar();
                        LoadAvailableRoomCards(suppressWarning: true);
                        return;
                    }

                    if (_selectedRoomCart.Count >= roomsWanted)
                    {
                        MessageBox.Show(
                            $"You already selected {roomsWanted} {(roomsWanted == 1 ? "room" : "rooms")}. Increase 'Rooms wanted' or remove a room from your cart first.",
                            "Room Cart Full",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        return;
                    }

                    _selectedRoomCart.Add(room);
                    RefreshRoomCartBar();
                    LoadAvailableRoomCards(suppressWarning: true);
                };

                if (lblStatusBadge != null)
                {
                    card.Controls.Add(lblStatusBadge);
                    lblStatusBadge.BringToFront();
                }

                card.Controls.AddRange(new Control[] { pb, lblTitle, lblSpecs, lblPerk, lblPrice, btnDetails, btnBookNow });
                if (lblStatusBadge != null)
                {
                    lblStatusBadge.BringToFront();
                }

                flpFeaturedRooms.Controls.Add(card);
            }

            CenterLandingSections();
        }

        private void btnHeroSearch_Click(object sender, EventArgs e)
        {
            _stayWindowModified = true;
            LoadAvailableRoomCards();
            pnlMainScroll.ScrollControlIntoView(lblFeaturedTitle);
        }

        private void btnStaffLogin_Click(object sender, EventArgs e)
        {
            var login = new LoginForm();
            login.FormClosed += (s, args) =>
            {
                if (!this.IsDisposed)
                {
                    this.Show();
                    LoadAvailableRoomCards(suppressWarning: true);
                }
            };
            this.Hide();
            login.Show();
        }
    }
}