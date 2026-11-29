using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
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
        private Image? _heroBannerBg;

        private NumericUpDown? _nudAdults;
        private NumericUpDown? _nudChildren;
        private NumericUpDown? _nudRoomsWanted;
        private Label? _lblAdults;
        private Label? _lblChildren;
        private Label? _lblRoomsWanted;

        private Panel? _pnlRoomCart;
        private Label? _lblCartSummary;
        private Button? _btnClearCart;
        private Button? _btnCheckoutCart;

        private static readonly Color NavyDark = Color.FromArgb(20, 26, 40);
        private static readonly Color OliveGold = Color.FromArgb(184, 172, 102);
        private static readonly Color InCartTeal = Color.FromArgb(0, 128, 105);
        private static readonly Color ReservedBadgeRed = Color.FromArgb(180, 55, 45);
        private static readonly Color ReservedButtonGray = Color.FromArgb(145, 148, 154);
        private static readonly Color BorderLight = Color.FromArgb(222, 226, 232);

        public LandingForm()
        {
            InitializeComponent();
            _roomController = new RoomController();
            _reservationController = new ReservationController();
        }

        private void LandingForm_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            cmbSearchRoomType.SelectedIndex = 0;

            ConfigureStaySearchControls();
            EnsureRoomCartBarExists();

            dtpCheckInDate.MinDate = DateTime.Today;
            dtpCheckInDate.Value = DateTime.Today;
            dtpCheckInTime.Value = DateTime.Today.AddHours(14);

            dtpCheckOutDate.MinDate = DateTime.Today;
            dtpCheckOutDate.Value = DateTime.Today.AddDays(1);
            dtpCheckOutTime.Value = DateTime.Today.AddHours(12);

            dtpCheckInDate.ValueChanged += (s, ev) =>
            {
                if (dtpCheckOutDate.Value.Date < dtpCheckInDate.Value.Date)
                    dtpCheckOutDate.Value = dtpCheckInDate.Value.Date.AddDays(1);
            };

            this.Resize += (s, ev) => CenterLandingSections();
            pnlMainScroll.Resize += (s, ev) => CenterLandingSections();

            this.VisibleChanged += (s, ev) =>
            {
                if (this.Visible)
                    LoadAvailableRoomCards();
            };
            this.Activated += (s, ev) => LoadAvailableRoomCards();

            LoadHeroBannerImage();
            LoadAvailableRoomCards();
            CenterLandingSections();
        }

        private void ConfigureStaySearchControls()
        {
            if (_nudAdults != null) return;

            try
            {
                nudSearchGuests.Visible = false;
                nudSearchGuests.Enabled = false;
            }
            catch
            {
                // Ignore if designer control name differs
            }

            foreach (Control ctrl in pnlSearchBox.Controls)
            {
                if (ctrl is Label lbl &&
                    string.Equals(lbl.Text?.Trim(), "Guests", StringComparison.OrdinalIgnoreCase))
                {
                    lbl.Visible = false;
                }
            }

            int rowTopLabel = cmbSearchRoomType.Top - 18;
            int rowTopInput = cmbSearchRoomType.Top;
            int inputHeight = cmbSearchRoomType.Height;
            int baseLeft = cmbSearchRoomType.Right + 18;
            int boxWidth = 88;
            int gap = 14;

            Label MakeLabel(string text, int x) => new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = NavyDark,
                Location = new Point(x, rowTopLabel),
                AutoSize = true
            };

            NumericUpDown MakeCounter(string name, int x, int min, int max, int initial) => new NumericUpDown
            {
                Name = name,
                Minimum = min,
                Maximum = max,
                Value = initial,
                Font = new Font("Segoe UI", 9F),
                Size = new Size(boxWidth, inputHeight),
                Location = new Point(x, rowTopInput)
            };

            int xAdults = baseLeft;
            int xChildren = xAdults + boxWidth + gap;
            int xRooms = xChildren + boxWidth + gap;

            _lblAdults = MakeLabel("Adults", xAdults);
            _nudAdults = MakeCounter("nudAdults", xAdults, 1, 20, 1);

            _lblChildren = MakeLabel("Children", xChildren);
            _nudChildren = MakeCounter("nudChildren", xChildren, 0, 20, 0);

            _lblRoomsWanted = MakeLabel("Rooms wanted", xRooms);
            _nudRoomsWanted = MakeCounter("nudRoomsWanted", xRooms, 1, 10, 1);
            _nudRoomsWanted.ValueChanged += (s, e) =>
            {
                int wanted = GetRoomsWanted();
                while (_selectedRoomCart.Count > wanted)
                    _selectedRoomCart.RemoveAt(_selectedRoomCart.Count - 1);

                RefreshRoomCartBar();
                LoadAvailableRoomCards();
            };

            pnlSearchBox.Controls.AddRange(new Control[]
            {
                _lblAdults, _nudAdults,
                _lblChildren, _nudChildren,
                _lblRoomsWanted, _nudRoomsWanted
            });
        }

        private void EnsureRoomCartBarExists()
        {
            if (_pnlRoomCart != null) return;

            Control parent = flpFeaturedRooms.Parent ?? pnlMainScroll;

            _pnlRoomCart = new Panel
            {
                Name = "pnlRoomCart",
                Size = new Size(1094, 52),
                BackColor = NavyDark,
                Visible = false
            };

            _lblCartSummary = new Label
            {
                Text = "Room Cart: 0 / 1 rooms selected",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(16, 16),
                AutoSize = true
            };

            _btnClearCart = new Button
            {
                Text = "Clear Cart",
                Size = new Size(92, 32),
                BackColor = Color.FromArgb(62, 70, 88),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnClearCart.FlatAppearance.BorderSize = 0;
            _btnClearCart.Click += (s, e) =>
            {
                _selectedRoomCart.Clear();
                RefreshRoomCartBar();
                LoadAvailableRoomCards();
            };

            _btnCheckoutCart = new Button
            {
                Text = "Reserve Selected Rooms",
                Size = new Size(188, 32),
                BackColor = OliveGold,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnCheckoutCart.FlatAppearance.BorderSize = 0;
            _btnCheckoutCart.Click += (s, e) => OpenCartReservationModal();

            _pnlRoomCart.Controls.AddRange(new Control[] { _lblCartSummary, _btnClearCart, _btnCheckoutCart });
            parent.Controls.Add(_pnlRoomCart);
            _pnlRoomCart.BringToFront();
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

        private void RefreshRoomCartBar()
        {
            if (_pnlRoomCart == null || _lblCartSummary == null || _btnClearCart == null || _btnCheckoutCart == null)
                return;

            int wanted = GetRoomsWanted();
            bool showCart = wanted > 1 || _selectedRoomCart.Count > 0;
            _pnlRoomCart.Visible = showCart;

            if (!showCart)
            {
                CenterLandingSections();
                return;
            }

            decimal nightlySum = _selectedRoomCart.Sum(r => r.PricePerNight);
            string roomTags = _selectedRoomCart.Count == 0
                ? "Click '+ Add Room' on any available room card below"
                : string.Join(", ", _selectedRoomCart.Select(r => $"#{r.RoomNumber} ({r.RoomType})"));

            _lblCartSummary.Text =
                $"Room Cart ({_selectedRoomCart.Count}/{wanted} selected):  {roomTags}   |   PHP {nightlySum:N2}/night";

            _btnCheckoutCart.Enabled = _selectedRoomCart.Count > 0;
            _btnCheckoutCart.Text = _selectedRoomCart.Count == wanted
                ? $"Proceed to Reserve ({_selectedRoomCart.Count} Rooms)"
                : $"Reserve ({_selectedRoomCart.Count}/{wanted} Rooms)";

            _btnCheckoutCart.Left = _pnlRoomCart.Width - _btnCheckoutCart.Width - 14;
            _btnCheckoutCart.Top = 10;
            _btnClearCart.Left = _btnCheckoutCart.Left - _btnClearCart.Width - 10;
            _btnClearCart.Top = 10;

            CenterLandingSections();
        }

        private void OpenCartReservationModal()
        {
            if (_selectedRoomCart.Count == 0)
            {
                MessageBox.Show("Please add at least one room to your cart first.", "Room Cart Empty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime checkIn = GetSelectedCheckIn();
            DateTime checkOut = GetSelectedCheckOut();

            using var detailsForm = new ReservationDetailsForm(
                _selectedRoomCart.ToList(),
                checkIn,
                checkOut,
                GetTotalGuestsRequested());

            if (detailsForm.ShowDialog(this) == DialogResult.OK)
            {
                _selectedRoomCart.Clear();
                RefreshRoomCartBar();
                LoadAvailableRoomCards();
            }
        }

        private void CenterLandingSections()
        {
            int viewportWidth = Math.Max(1000, pnlMainScroll.ClientSize.Width);
            int contentWidth = 1102;
            int leftMargin = Math.Max(24, (viewportWidth - contentWidth) / 2);

            lblHeroTitle.Left = leftMargin;
            lblHeroSub.Left = leftMargin + 4;
            pnlSearchBox.Left = leftMargin + 4;
            pnlSearchBox.Width = contentWidth - 8;
            btnHeroSearch.Left = pnlSearchBox.Width - btnHeroSearch.Width - 18;

            lblFeaturedTitle.Left = leftMargin;

            int cardsTop = lblFeaturedTitle.Bottom + 12;
            if (_pnlRoomCart != null && _pnlRoomCart.Visible)
            {
                _pnlRoomCart.Left = leftMargin;
                _pnlRoomCart.Top = lblFeaturedTitle.Bottom + 10;
                _pnlRoomCart.Width = contentWidth - 8;

                if (_btnCheckoutCart != null && _btnClearCart != null)
                {
                    _btnCheckoutCart.Left = _pnlRoomCart.Width - _btnCheckoutCart.Width - 14;
                    _btnClearCart.Left = _btnCheckoutCart.Left - _btnClearCart.Width - 10;
                }

                cardsTop = _pnlRoomCart.Bottom + 14;
            }

            flpFeaturedRooms.Left = leftMargin;
            flpFeaturedRooms.Top = cardsTop;
            flpFeaturedRooms.MaximumSize = new Size(contentWidth + 20, 0);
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

        private (HashSet<int> ReservedRoomIds, HashSet<int> CheckedInRoomIds) GetRoomStatusSetsForWindow(DateTime checkIn, DateTime checkOut)
        {
            var reservedRoomIds = new HashSet<int>();
            var checkedInRoomIds = new HashSet<int>();

            var recent = _reservationController.GetRecentReservations(500) ?? new List<ReservationModel>();
            var pending = _reservationController.GetPendingCheckIns() ?? new List<ReservationModel>();
            var active = _reservationController.GetActiveStays() ?? new List<ReservationModel>();

            // Deduplicate by ReservationId so the latest status wins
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

                // Checked-Out and Cancelled bookings release the room completely
                if (status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("Canceled", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("Checked-Out", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("CheckedOut", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // Active Checked-In rooms must be hidden from the landing page until Check-Out
                if (status.Equals("Checked-In", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("CheckedIn", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("Occupied", StringComparison.OrdinalIgnoreCase))
                {
                    checkedInRoomIds.Add(res.RoomId);
                    continue;
                }

                // Reserved / Confirmed / Pending bookings show the RESERVED badge for overlapping dates
                if (status.Equals("Reserved", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("Confirmed", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                {
                    if (res.CheckInDate < checkOut && res.CheckOutDate > checkIn)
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

        private void LoadHeroBannerImage()
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RoomImages");
            string[] candidates = { "suite.png", "suite.jpg", "deluxe.png", "deluxe.jpg" };

            foreach (string file in candidates)
            {
                string fullPath = Path.Combine(folder, file);
                if (File.Exists(fullPath))
                {
                    byte[] bytes = File.ReadAllBytes(fullPath);
                    using var ms = new MemoryStream(bytes);
                    _heroBannerBg = Image.FromStream(ms);
                    break;
                }
            }

            pnlHero.Paint += (s, e) =>
            {
                if (_heroBannerBg == null) return;

                Graphics g = e.Graphics;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                float srcRatio = (float)_heroBannerBg.Width / _heroBannerBg.Height;
                float destRatio = (float)pnlHero.Width / pnlHero.Height;

                Rectangle srcRect = srcRatio > destRatio
                    ? new Rectangle((_heroBannerBg.Width - (int)(_heroBannerBg.Height * destRatio)) / 2, 0, (int)(_heroBannerBg.Height * destRatio), _heroBannerBg.Height)
                    : new Rectangle(0, (_heroBannerBg.Height - (int)(_heroBannerBg.Width / destRatio)) / 2, _heroBannerBg.Width, (int)(_heroBannerBg.Width / destRatio));

                g.DrawImage(_heroBannerBg, pnlHero.ClientRectangle, srcRect, GraphicsUnit.Pixel);

                using var overlay = new LinearGradientBrush(
                    pnlHero.ClientRectangle,
                    Color.FromArgb(215, 20, 26, 40),
                    Color.FromArgb(115, 20, 26, 40),
                    LinearGradientMode.Horizontal);
                g.FillRectangle(overlay, pnlHero.ClientRectangle);
            };
        }

        private static Image? LoadCardPhoto(string roomType, int width, int height)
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

                    var bmp = new Bitmap(width, height);
                    using (var g = Graphics.FromImage(bmp))
                    {
                        float srcRatio = (float)raw.Width / raw.Height;
                        float destRatio = (float)width / height;
                        Rectangle srcRect = srcRatio > destRatio
                            ? new Rectangle((raw.Width - (int)(raw.Height * destRatio)) / 2, 0, (int)(raw.Height * destRatio), raw.Height)
                            : new Rectangle(0, (raw.Height - (int)(raw.Width / destRatio)) / 2, raw.Width, (int)(raw.Width / destRatio));

                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.DrawImage(raw, new Rectangle(0, 0, width, height), srcRect, GraphicsUnit.Pixel);
                    }
                    return bmp;
                }
            }
            return null;
        }

        private void LoadAvailableRoomCards()
        {
            DateTime checkIn = GetSelectedCheckIn();
            DateTime checkOut = GetSelectedCheckOut();

            if (checkOut <= checkIn)
            {
                MessageBox.Show(
                    "Check-out date and time must be later than check-in date and time.",
                    "Invalid Stay Window",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _allRooms = _roomController.GetAllRooms() ?? new List<RoomModel>();
            var (reservedRoomIds, checkedInRoomIds) = GetRoomStatusSetsForWindow(checkIn, checkOut);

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
            int minGuestsPerRoom = (int)Math.Ceiling((double)totalGuests / roomsWanted);

            var filtered = _allRooms
                .Where(r => !string.Equals(r.Status, "Maintenance", StringComparison.OrdinalIgnoreCase)
                          && !string.Equals(r.Status, "Out of Service", StringComparison.OrdinalIgnoreCase))
                // Hide rooms that are currently Checked-In / Occupied; show again only after Check-Out
                .Where(r => !IsRoomCheckedInOrOccupied(r, checkedInRoomIds))
                .Where(r => typeFilter == "All Room Types" || string.Equals(r.RoomType, typeFilter, StringComparison.OrdinalIgnoreCase))
                .Where(r => RoomMaintenanceForm.ResolveRoomSpecs(r).MaxGuests >= minGuestsPerRoom)
                .ToList();

            lblFeaturedTitle.Text = $"Available Rooms ({checkIn:MMM dd, hh:mm tt} → {checkOut:MMM dd, hh:mm tt})";
            flpFeaturedRooms.Controls.Clear();
            RefreshRoomCartBar();

            if (filtered.Count == 0)
            {
                var emptyLbl = new Label
                {
                    Text = "No rooms match your selected date, time, room tier, and guest count.",
                    Font = new Font("Segoe UI", 10.5F),
                    ForeColor = Color.FromArgb(95, 102, 114),
                    AutoSize = true,
                    Margin = new Padding(0, 12, 0, 20)
                };
                flpFeaturedRooms.Controls.Add(emptyLbl);
                CenterLandingSections();
                return;
            }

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
                            checkIn,
                            checkOut,
                            totalGuests);

                        if (detailsForm.ShowDialog(this) == DialogResult.OK)
                        {
                            LoadAvailableRoomCards();
                        }
                        return;
                    }

                    var existingIndex = _selectedRoomCart.FindIndex(c => c.RoomId == room.RoomId);
                    if (existingIndex >= 0)
                    {
                        _selectedRoomCart.RemoveAt(existingIndex);
                        RefreshRoomCartBar();
                        LoadAvailableRoomCards();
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
                    LoadAvailableRoomCards();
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
                    LoadAvailableRoomCards();
                }
            };
            this.Hide();
            login.Show();
        }
    }
}