using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class CreateReservationForm : Form
    {
        private readonly GuestController _guestController;
        private readonly ReservationController _reservationController;

        // Runtime controls
        private TextBox _txtSearchRoom = null!;
        private NumericUpDown _numAdults = null!;
        private NumericUpDown _numChildren = null!;
        private Label _lblTotalGuests = null!;
        private NumericUpDown _numQuantity = null!;
        private Button _btnAddRoom = null!;
        private Button _btnRemoveRoom = null!;
        private ListView _lvSelectedRooms = null!;
        private ListView _lvRoomStatusOverview = null!;
        private Label _lblStatusSummary = null!;
        private TextBox _txtSpecialRequests = null!;
        private ComboBox _cmbPaymentMethod = null!;

        private List<RoomAvailabilityRow> _roomsForDates = new List<RoomAvailabilityRow>();
        private List<RoomAvailabilityRow> _filteredAvailableRooms = new List<RoomAvailabilityRow>();
        private readonly List<SelectedRoomEntry> _selectedRooms = new List<SelectedRoomEntry>();

        // InnovaStay Theme Colors
        private readonly Color OliveGold = Color.FromArgb(184, 172, 102);
        private readonly Color DarkNavy = Color.FromArgb(20, 26, 40);
        private readonly Color BorderGray = Color.FromArgb(220, 224, 230);
        private readonly Color CardBg = Color.White;
        private readonly Color FormBg = Color.FromArgb(248, 249, 250);

        public CreateReservationForm()
        {
            InitializeComponent();
            _guestController = new GuestController();
            _reservationController = new ReservationController();

            BuildEnhancedUI();
            WireEvents();
        }

        private void BuildEnhancedUI()
        {
            this.Text = "Front Desk - Create Reservation";
            this.BackColor = FormBg;
            this.MinimumSize = new Size(1080, 720);
            this.Size = new Size(1160, 760);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);

            this.Controls.Clear();

            var leftCard = new Panel
            {
                BackColor = CardBg,
                Location = new Point(20, 20),
                Size = new Size(660, 680),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };
            leftCard.Paint += DrawCardBorder;

            var rightCard = new Panel
            {
                BackColor = CardBg,
                Location = new Point(700, 20),
                Size = new Size(420, 680),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            rightCard.Paint += DrawCardBorder;

            var lblTitle = new Label
            {
                Text = "NEW RESERVATION",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = OliveGold,
                Location = new Point(25, 18),
                AutoSize = true
            };

            var lblSubtitle = new Label
            {
                Text = "Search available rooms by date, enter adults/children, and add multiple rooms.",
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = Color.FromArgb(115, 120, 130),
                Location = new Point(26, 44),
                AutoSize = true
            };

            int lx = 25;
            int ix = 165;
            int iw = 465;
            int y = 78;

            // Guest
            label3.Text = "Guest:";
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = DarkNavy;
            label3.Location = new Point(lx, y + 3);
            label3.AutoSize = true;

            cmbGuest.Location = new Point(ix, y);
            cmbGuest.Size = new Size(iw, 28);
            cmbGuest.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGuest.FlatStyle = FlatStyle.Flat;

            // Check-In & Check-Out
            y += 40;
            label5.Text = "Check-In Date:";
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.ForeColor = DarkNavy;
            label5.Location = new Point(lx, y + 3);
            label5.AutoSize = true;

            dtpCheckIn.Location = new Point(ix, y);
            dtpCheckIn.Size = new Size(185, 28);

            label6.Text = "Check-Out Date:";
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.ForeColor = DarkNavy;
            label6.Location = new Point(365, y + 3);
            label6.AutoSize = true;

            dtpCheckOut.Location = new Point(475, y);
            dtpCheckOut.Size = new Size(155, 28);

            // Adults, Children & Total Guests
            y += 40;
            var lblAdults = new Label
            {
                Text = "Adults:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = DarkNavy,
                Location = new Point(lx, y + 3),
                AutoSize = true
            };

            _numAdults = new NumericUpDown
            {
                Location = new Point(ix, y),
                Size = new Size(80, 28),
                Minimum = 1,
                Maximum = 50,
                Value = 1
            };

            var lblChildren = new Label
            {
                Text = "Children:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = DarkNavy,
                Location = new Point(265, y + 3),
                AutoSize = true
            };

            _numChildren = new NumericUpDown
            {
                Location = new Point(335, y),
                Size = new Size(80, 28),
                Minimum = 0,
                Maximum = 50,
                Value = 0
            };

            _lblTotalGuests = new Label
            {
                Text = "Total Guests: 1",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = OliveGold,
                Location = new Point(435, y + 3),
                AutoSize = true
            };

            // Search Room
            y += 40;
            var lblSearchRoom = new Label
            {
                Text = "Search Room:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = DarkNavy,
                Location = new Point(lx, y + 3),
                AutoSize = true
            };

            _txtSearchRoom = new TextBox
            {
                Location = new Point(ix, y),
                Size = new Size(iw, 28),
                PlaceholderText = "Search by room number, room type, or capacity..."
            };

            // Room Selection, Quantity & Add
            y += 40;
            label4.Text = "Available Room:";
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = DarkNavy;
            label4.Location = new Point(lx, y + 3);
            label4.AutoSize = true;

            cmbRoom.Location = new Point(ix, y);
            cmbRoom.Size = new Size(295, 28);
            cmbRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoom.FlatStyle = FlatStyle.Flat;

            var lblQty = new Label
            {
                Text = "Qty:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = DarkNavy,
                Location = new Point(468, y + 3),
                AutoSize = true
            };

            _numQuantity = new NumericUpDown
            {
                Location = new Point(500, y),
                Size = new Size(52, 28),
                Minimum = 1,
                Maximum = 20,
                Value = 1
            };

            _btnAddRoom = new Button
            {
                Text = "+ Add",
                Location = new Point(558, y - 1),
                Size = new Size(72, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = DarkNavy,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnAddRoom.FlatAppearance.BorderSize = 0;

            // Selected Rooms List
            y += 38;
            var lblSelectedRooms = new Label
            {
                Text = "Selected Rooms for Reservation:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = DarkNavy,
                Location = new Point(lx, y),
                AutoSize = true
            };

            _btnRemoveRoom = new Button
            {
                Text = "Remove Selected",
                Location = new Point(500, y - 4),
                Size = new Size(130, 26),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(180, 45, 45),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnRemoveRoom.FlatAppearance.BorderColor = BorderGray;

            y += 24;
            _lvSelectedRooms = new ListView
            {
                Location = new Point(lx, y),
                Size = new Size(iw, 115),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                MultiSelect = false
            };
            _lvSelectedRooms.Columns.Add("Room #", 80);
            _lvSelectedRooms.Columns.Add("Type", 120);
            _lvSelectedRooms.Columns.Add("Capacity", 70);
            _lvSelectedRooms.Columns.Add("Qty", 50);
            _lvSelectedRooms.Columns.Add("Rate/Night", 140);

            // Payment Method & Special Requests
            y += 126;
            var lblPayment = new Label
            {
                Text = "Payment Method:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = DarkNavy,
                Location = new Point(lx, y + 3),
                AutoSize = true
            };

            _cmbPaymentMethod = new ComboBox
            {
                Location = new Point(ix, y),
                Size = new Size(200, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash / E-Wallet", "Credit / Debit Card", "Bank Transfer" });
            _cmbPaymentMethod.SelectedIndex = 0;

            y += 38;
            var lblNotes = new Label
            {
                Text = "Special Requests:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = DarkNavy,
                Location = new Point(lx, y + 3),
                AutoSize = true
            };

            _txtSpecialRequests = new TextBox
            {
                Location = new Point(ix, y),
                Size = new Size(iw, 52),
                Multiline = true,
                PlaceholderText = "Extra bed/pillow, arrival notes, preferences..."
            };

            // Calculated Total
            y += 64;
            label1.Text = "Calculated Total:";
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label1.ForeColor = DarkNavy;
            label1.Location = new Point(lx, y + 2);
            label1.AutoSize = true;

            lblTotalAmount.Text = "PHP 0.00";
            lblTotalAmount.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalAmount.ForeColor = OliveGold;
            lblTotalAmount.Location = new Point(ix, y);
            lblTotalAmount.AutoSize = true;

            // Buttons
            y += 38;
            btnConfirmReservation.Text = "Confirm Reservation";
            btnConfirmReservation.Location = new Point(450, y);
            btnConfirmReservation.Size = new Size(180, 40);
            btnConfirmReservation.FlatStyle = FlatStyle.Flat;
            btnConfirmReservation.FlatAppearance.BorderSize = 0;
            btnConfirmReservation.BackColor = OliveGold;
            btnConfirmReservation.ForeColor = Color.White;
            btnConfirmReservation.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnConfirmReservation.Cursor = Cursors.Hand;

            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(330, y);
            btnCancel.Size = new Size(110, 40);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderColor = BorderGray;
            btnCancel.BackColor = Color.White;
            btnCancel.ForeColor = Color.FromArgb(90, 95, 105);
            btnCancel.Font = new Font("Segoe UI", 9.5F);
            btnCancel.Cursor = Cursors.Hand;

            leftCard.Controls.AddRange(new Control[]
            {
                lblTitle, lblSubtitle,
                label3, cmbGuest,
                label5, dtpCheckIn, label6, dtpCheckOut,
                lblAdults, _numAdults, lblChildren, _numChildren, _lblTotalGuests,
                lblSearchRoom, _txtSearchRoom,
                label4, cmbRoom, lblQty, _numQuantity, _btnAddRoom,
                lblSelectedRooms, _btnRemoveRoom, _lvSelectedRooms,
                lblPayment, _cmbPaymentMethod,
                lblNotes, _txtSpecialRequests,
                label1, lblTotalAmount,
                btnCancel, btnConfirmReservation
            });

            // Right Card: Live Available & Occupied Rooms
            var lblRightTitle = new Label
            {
                Text = "ROOM AVAILABILITY OVERVIEW",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = DarkNavy,
                Location = new Point(20, 20),
                AutoSize = true
            };

            _lblStatusSummary = new Label
            {
                Text = "Available: 0  |  Occupied: 0",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = OliveGold,
                Location = new Point(20, 48),
                AutoSize = true
            };

            _lvRoomStatusOverview = new ListView
            {
                Location = new Point(20, 78),
                Size = new Size(380, 580),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            _lvRoomStatusOverview.Columns.Add("Room #", 75);
            _lvRoomStatusOverview.Columns.Add("Type", 95);
            _lvRoomStatusOverview.Columns.Add("Cap", 45);
            _lvRoomStatusOverview.Columns.Add("Rate", 80);
            _lvRoomStatusOverview.Columns.Add("Status", 80);

            rightCard.Controls.AddRange(new Control[] { lblRightTitle, _lblStatusSummary, _lvRoomStatusOverview });

            this.Controls.Add(leftCard);
            this.Controls.Add(rightCard);
        }

        private void DrawCardBorder(object? sender, PaintEventArgs e)
        {
            if (sender is Panel pnl)
            {
                using (var pen = new Pen(BorderGray, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
                }
            }
        }

        private void WireEvents()
        {
            this.Load += CreateReservationForm_Load_1;
            dtpCheckIn.ValueChanged += dtpCheckIn_ValueChanged;
            dtpCheckOut.ValueChanged += dtpCheckOut_ValueChanged;
            _numAdults.ValueChanged += (s, e) => UpdateGuestSummary();
            _numChildren.ValueChanged += (s, e) => UpdateGuestSummary();
            _txtSearchRoom.TextChanged += (s, e) => ApplyRoomSearchFilter();
            _numQuantity.ValueChanged += (s, e) => CalculateTotal();
            cmbRoom.SelectedIndexChanged += (s, e) => CalculateTotal();
            _btnAddRoom.Click += BtnAddRoom_Click;
            _btnRemoveRoom.Click += BtnRemoveRoom_Click;
            _lvRoomStatusOverview.DoubleClick += LvRoomStatusOverview_DoubleClick;
            btnConfirmReservation.Click += btnConfirmReservation_Click;
            btnCancel.Click += btnCancel_Click_1;
        }

        private void CreateReservationForm_Load_1(object? sender, EventArgs e)
        {
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);

            UpdateGuestSummary();
            LoadGuests();
            RefreshRoomsForDates();
            CalculateTotal();
        }

        private void UpdateGuestSummary()
        {
            int total = (int)(_numAdults.Value + _numChildren.Value);
            _lblTotalGuests.Text = $"Total Guests: {total}";
        }

        private void LoadGuests()
        {
            try
            {
                var guests = _guestController.GetAllGuests();
                cmbGuest.DataSource = null;
                cmbGuest.DataSource = guests;

                string displayProp = GetFirstExistingProperty(typeof(GuestModel), "FullName", "Name", "FirstName") ?? "GuestId";
                cmbGuest.DisplayMember = displayProp;
                cmbGuest.ValueMember = "GuestId";
                cmbGuest.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading guests: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<RoomModel> LoadAllRoomsFromBusinessLogic()
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                var targetType = asm.GetTypes().FirstOrDefault(t =>
                    t.IsClass && !t.IsAbstract &&
                    (t.Name == "RoomRepository" || t.Name == "RoomController"));

                if (targetType == null) continue;

                var instance = Activator.CreateInstance(targetType);
                if (instance == null) continue;

                var method = targetType.GetMethod("GetAllRooms", BindingFlags.Public | BindingFlags.Instance, Type.EmptyTypes)
                             ?? targetType.GetMethod("GetRooms", BindingFlags.Public | BindingFlags.Instance, Type.EmptyTypes);

                if (method?.Invoke(instance, null) is IEnumerable<RoomModel> rooms)
                    return rooms.ToList();
            }

            return new List<RoomModel>();
        }

        private void RefreshRoomsForDates()
        {
            try
            {
                DateTime checkIn = dtpCheckIn.Value.Date;
                DateTime checkOut = dtpCheckOut.Value.Date;

                if (checkOut <= checkIn)
                {
                    checkOut = checkIn.AddDays(1);
                    dtpCheckOut.Value = checkOut;
                }

                var rooms = LoadAllRoomsFromBusinessLogic();
                var reservations = _reservationController.GetAllReservations();

                _roomsForDates = rooms.Select(r =>
                {
                    bool hasConflict = reservations.Any(res =>
                        res.RoomId == r.RoomId &&
                        !string.Equals(res.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(res.Status, "CheckedOut", StringComparison.OrdinalIgnoreCase) &&
                        res.CheckInDate.Date < checkOut &&
                        res.CheckOutDate.Date > checkIn);

                    bool isOccupied = hasConflict ||
                                      string.Equals(r.Status, "Occupied", StringComparison.OrdinalIgnoreCase) ||
                                      string.Equals(r.Status, "Maintenance", StringComparison.OrdinalIgnoreCase);

                    return new RoomAvailabilityRow
                    {
                        Room = r,
                        IsOccupied = isOccupied,
                        DisplayStatus = isOccupied ? "Occupied" : "Available",
                        DisplayText = $"Room {r.RoomNumber} — {r.RoomType} (Cap {r.Capacity}) - PHP {r.PricePerNight:N2}/night"
                    };
                }).ToList();

                var availableIds = new HashSet<int>(_roomsForDates.Where(x => !x.IsOccupied).Select(x => x.Room.RoomId));
                _selectedRooms.RemoveAll(sr => !availableIds.Contains(sr.RoomRow.Room.RoomId));
                RenderSelectedRooms();

                PopulateRoomStatusOverview();
                ApplyRoomSearchFilter();
                CalculateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading room availability: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateRoomStatusOverview()
        {
            _lvRoomStatusOverview.BeginUpdate();
            _lvRoomStatusOverview.Items.Clear();

            int availableCount = 0;
            int occupiedCount = 0;

            foreach (var item in _roomsForDates.OrderBy(x => x.Room.RoomNumber))
            {
                if (item.IsOccupied) occupiedCount++;
                else availableCount++;

                var lvi = new ListViewItem(item.Room.RoomNumber);
                lvi.SubItems.Add(item.Room.RoomType);
                lvi.SubItems.Add(item.Room.Capacity.ToString());
                lvi.SubItems.Add($"₱{item.Room.PricePerNight:N0}");
                lvi.SubItems.Add(item.DisplayStatus);
                lvi.Tag = item;

                if (item.IsOccupied)
                {
                    lvi.ForeColor = Color.FromArgb(185, 45, 45);
                    lvi.BackColor = Color.FromArgb(255, 244, 244);
                }
                else
                {
                    lvi.ForeColor = Color.FromArgb(25, 125, 65);
                    lvi.BackColor = Color.FromArgb(244, 252, 247);
                }

                _lvRoomStatusOverview.Items.Add(lvi);
            }

            _lvRoomStatusOverview.EndUpdate();
            _lblStatusSummary.Text = $"Available: {availableCount}  |  Occupied: {occupiedCount}";
        }

        private void ApplyRoomSearchFilter()
        {
            string query = _txtSearchRoom.Text.Trim().ToLowerInvariant();

            _filteredAvailableRooms = _roomsForDates
                .Where(x => !x.IsOccupied)
                .Where(x => string.IsNullOrEmpty(query) ||
                            (x.Room.RoomNumber ?? "").ToLowerInvariant().Contains(query) ||
                            (x.Room.RoomType ?? "").ToLowerInvariant().Contains(query) ||
                            x.Room.Capacity.ToString().Contains(query) ||
                            x.DisplayText.ToLowerInvariant().Contains(query))
                .OrderBy(x => x.Room.RoomNumber)
                .ToList();

            cmbRoom.BeginUpdate();
            cmbRoom.DataSource = null;
            cmbRoom.DisplayMember = nameof(RoomAvailabilityRow.DisplayText);
            cmbRoom.ValueMember = nameof(RoomAvailabilityRow.RoomId);
            cmbRoom.DataSource = _filteredAvailableRooms;
            cmbRoom.SelectedIndex = cmbRoom.Items.Count > 0 ? 0 : -1;
            cmbRoom.EndUpdate();
        }

        private void LvRoomStatusOverview_DoubleClick(object? sender, EventArgs e)
        {
            if (_lvRoomStatusOverview.SelectedItems.Count == 0) return;
            if (_lvRoomStatusOverview.SelectedItems[0].Tag is RoomAvailabilityRow row)
            {
                if (row.IsOccupied)
                {
                    MessageBox.Show($"Room {row.Room.RoomNumber} is OCCUPIED for the selected dates.",
                        "Room Occupied", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int idx = _filteredAvailableRooms.FindIndex(r => r.Room.RoomId == row.Room.RoomId);
                if (idx >= 0 && idx < cmbRoom.Items.Count)
                {
                    cmbRoom.SelectedIndex = idx;
                }
            }
        }

        private void BtnAddRoom_Click(object? sender, EventArgs e)
        {
            if (!(cmbRoom.SelectedItem is RoomAvailabilityRow row))
            {
                MessageBox.Show("Please select an available room first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (row.IsOccupied)
            {
                MessageBox.Show($"Room {row.Room.RoomNumber} is occupied and cannot be reserved.", "Occupied Room", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedRooms.Any(x => x.RoomRow.Room.RoomId == row.Room.RoomId))
            {
                MessageBox.Show($"Room {row.Room.RoomNumber} is already added. Select another room to add more rooms.",
                    "Duplicate Room", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _selectedRooms.Add(new SelectedRoomEntry
            {
                RoomRow = row,
                Quantity = (int)_numQuantity.Value
            });

            _numQuantity.Value = 1;
            RenderSelectedRooms();
            CalculateTotal();
        }

        private void BtnRemoveRoom_Click(object? sender, EventArgs e)
        {
            if (_lvSelectedRooms.SelectedItems.Count == 0) return;
            if (_lvSelectedRooms.SelectedItems[0].Tag is int roomId)
            {
                _selectedRooms.RemoveAll(x => x.RoomRow.Room.RoomId == roomId);
                RenderSelectedRooms();
                CalculateTotal();
            }
        }

        private void RenderSelectedRooms()
        {
            _lvSelectedRooms.BeginUpdate();
            _lvSelectedRooms.Items.Clear();
            foreach (var entry in _selectedRooms)
            {
                var lvi = new ListViewItem(entry.RoomRow.Room.RoomNumber);
                lvi.SubItems.Add(entry.RoomRow.Room.RoomType);
                lvi.SubItems.Add((entry.RoomRow.Room.Capacity * entry.Quantity).ToString());
                lvi.SubItems.Add(entry.Quantity.ToString());
                lvi.SubItems.Add($"₱{entry.RoomRow.Room.PricePerNight:N2}");
                lvi.Tag = entry.RoomRow.Room.RoomId;
                _lvSelectedRooms.Items.Add(lvi);
            }
            _lvSelectedRooms.EndUpdate();
        }

        private void dtpCheckIn_ValueChanged(object? sender, EventArgs e)
        {
            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
                dtpCheckOut.Value = dtpCheckIn.Value.Date.AddDays(1);

            RefreshRoomsForDates();
        }

        private void dtpCheckOut_ValueChanged(object? sender, EventArgs e)
        {
            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
                dtpCheckOut.Value = dtpCheckIn.Value.Date.AddDays(1);

            RefreshRoomsForDates();
        }

        private void CalculateTotal()
        {
            int nights = Math.Max(1, (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days);

            decimal nightlyTotal = _selectedRooms.Count > 0
                ? _selectedRooms.Sum(x => x.RoomRow.Room.PricePerNight * x.Quantity)
                : (cmbRoom.SelectedItem is RoomAvailabilityRow current ? current.Room.PricePerNight * _numQuantity.Value : 0m);

            decimal total = nights * nightlyTotal;
            lblTotalAmount.Text = $"PHP {total:N2}  ({nights} {(nights == 1 ? "night" : "nights")})";
        }

        private void btnConfirmReservation_Click(object? sender, EventArgs e)
        {
            if (cmbGuest.SelectedValue == null)
            {
                MessageBox.Show("Please select a guest.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedRooms.Count == 0 && cmbRoom.SelectedItem is RoomAvailabilityRow currentRow && !currentRow.IsOccupied)
            {
                _selectedRooms.Add(new SelectedRoomEntry { RoomRow = currentRow, Quantity = (int)_numQuantity.Value });
            }

            if (_selectedRooms.Count == 0)
            {
                MessageBox.Show("Please select or add at least one available room.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int nights = (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days;
            if (nights <= 0)
            {
                MessageBox.Show("Check-out date must be after check-in date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int adults = (int)_numAdults.Value;
            int children = (int)_numChildren.Value;
            int totalGuests = adults + children;
            int totalCapacity = _selectedRooms.Sum(x => x.RoomRow.Room.Capacity * x.Quantity);

            if (totalGuests > totalCapacity)
            {
                var result = MessageBox.Show(
                    $"Total guests ({totalGuests}: {adults} adult(s), {children} child/children) exceeds selected room capacity ({totalCapacity}).\n\nContinue anyway?",
                    "Guest Capacity Check",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes) return;
            }

            RefreshRoomsForDates();
            var occupiedIds = new HashSet<int>(_roomsForDates.Where(x => x.IsOccupied).Select(x => x.Room.RoomId));
            var conflicting = _selectedRooms.Where(x => occupiedIds.Contains(x.RoomRow.Room.RoomId)).Select(x => x.RoomRow.Room.RoomNumber).ToList();

            if (conflicting.Count > 0)
            {
                MessageBox.Show($"Cannot save: {string.Join(", ", conflicting)} became occupied for these dates.",
                    "Duplicate / Occupied Room", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int guestId = Convert.ToInt32(cmbGuest.SelectedValue);
            DateTime checkIn = dtpCheckIn.Value.Date;
            DateTime checkOut = dtpCheckOut.Value.Date;
            string paymentMethod = _cmbPaymentMethod.SelectedItem?.ToString() ?? "Cash";
            string specialRequests = _txtSpecialRequests.Text.Trim();

            bool allSaved = true;
            string errorMsg = "";

            foreach (var entry in _selectedRooms)
            {
                var room = entry.RoomRow.Room;
                var reservation = new ReservationModel
                {
                    GuestId = guestId,
                    RoomId = room.RoomId,
                    RoomNumber = room.RoomNumber,
                    RoomType = room.RoomType,
                    CheckInDate = checkIn,
                    CheckOutDate = checkOut,
                    Adults = adults,
                    Children = children,
                    TotalGuests = totalGuests,
                    PaymentMethod = paymentMethod,
                    SpecialRequests = specialRequests,
                    TotalAmount = nights * room.PricePerNight * entry.Quantity,
                    Status = "Confirmed",
                    CreatedAt = DateTime.Now
                };

                var (success, message) = _reservationController.AddReservation(reservation);
                if (!success)
                {
                    allSaved = false;
                    errorMsg = message;
                    break;
                }
            }

            if (allSaved)
            {
                MessageBox.Show($"Reservation saved ({totalGuests} guest(s): {adults} adults, {children} children).",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(errorMsg, "Reservation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshRoomsForDates();
            }
        }

        private void btnCancel_Click_1(object? sender, EventArgs e)
        {
            this.Close();
        }

        private static string? GetFirstExistingProperty(Type type, params string[] names)
        {
            foreach (var name in names)
            {
                if (type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase) != null)
                    return name;
            }
            return null;
        }

        private class RoomAvailabilityRow
        {
            public RoomModel Room { get; set; } = null!;
            public int RoomId => Room?.RoomId ?? 0;
            public bool IsOccupied { get; set; }
            public string DisplayStatus { get; set; } = string.Empty;
            public string DisplayText { get; set; } = string.Empty;
        }

        private class SelectedRoomEntry
        {
            public RoomAvailabilityRow RoomRow { get; set; } = null!;
            public int Quantity { get; set; }
        }
    }
}