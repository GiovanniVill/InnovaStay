using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class RoomMaintenanceForm : Form
    {
        private readonly RoomController _roomController;
        private readonly string _currentUserRole = "Admin";
        private int _selectedRoomId = 0;
        private List<RoomModel> _allRooms = new List<RoomModel>();
        private List<RoomModel> _displayedRooms = new List<RoomModel>();

        private const int MaxBedsStandard = 4;
        private const int MaxBedsSingleRoom = 2;

        private static readonly Dictionary<string, (string BedType, int BedCount, int Capacity)> _roomBedCache =
            new Dictionary<string, (string BedType, int BedCount, int Capacity)>(StringComparer.OrdinalIgnoreCase);

        public static (string BedSetup, int MaxGuests, string Description) ResolveRoomSpecs(RoomModel room)
        {
            string type = string.IsNullOrWhiteSpace(room.RoomType) ? "Single" : room.RoomType.Trim();
            var (area, view, _, _, _) = GetRoomTierDetails(type);

            int capacity = room.Capacity;
            string bedSetup;

            if (type.Equals("Suite", StringComparison.OrdinalIgnoreCase))
            {
                int beds = capacity > 1 ? Math.Max(1, capacity / 3) : (room.PricePerNight >= 10000m ? 2 : 1);
                if (capacity <= 1) capacity = beds * 3;
                bedSetup = beds == 1 ? "1 King Bed" : $"{beds} King Beds";
            }
            else if (type.Equals("Deluxe", StringComparison.OrdinalIgnoreCase))
            {
                int beds = capacity > 1
                    ? Math.Max(1, capacity / 2)
                    : (room.PricePerNight >= 9000m ? 4 : room.PricePerNight >= 6000m ? 2 : 1);
                if (capacity <= 1) capacity = beds * 2;
                bedSetup = beds == 1 ? "1 Queen Bed" : $"{beds} Queen Beds";
            }
            else
            {
                int beds = capacity > 1 ? capacity : (room.PricePerNight >= 3200m ? 2 : 1);
                if (capacity <= 1) capacity = beds;
                bedSetup = beds == 1 ? "1 Single Bed" : $"{beds} Single Beds";
            }

            int children = type.Equals("Single", StringComparison.OrdinalIgnoreCase) ? 0 : Math.Max(1, capacity / 2);
            string fitText = children > 0
                ? $"Fits {capacity} adult(s) and {children} child{(children > 1 ? "ren" : "")}, suitable for your stay"
                : $"Fits {capacity} adult(s), suitable for your stay";

            string description = $"{area} {type} Room ({view}, Non-smoking) • {bedSetup} • {fitText}";
            return (bedSetup, capacity, description);
        }

        public RoomMaintenanceForm()
        {
            InitializeComponent();
            _roomController = new RoomController();
        }

        private void DesignRoomMaintenanceForm_Load_1(object sender, EventArgs e)
        {
            InitializeGridDesignBehavior();
            HookEvents();
            RefreshGridAndInputs();
        }

        private void HookEvents()
        {
            dgvRooms.CellClick -= Grid_CellClick;
            dgvRooms.CellClick += Grid_CellClick;

            dgvRooms.CellMouseClick += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != 2) return;

                Rectangle cellBounds = dgvRooms.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                Rectangle viewBtnRect = GetViewButtonBounds(new Rectangle(0, 0, cellBounds.Width, cellBounds.Height));

                if (viewBtnRect.Contains(e.Location))
                {
                    var room = dgvRooms.Rows[e.RowIndex].Tag as RoomModel;
                    if (room != null)
                    {
                        OpenRoomInfoModal(room);
                    }
                }
            };

            dgvRooms.MouseDown += (s, e) =>
            {
                var hit = dgvRooms.HitTest(e.X, e.Y);
                if (hit.Type == DataGridViewHitTestType.None)
                {
                    ResetToAutomatedDefaults();
                }
            };

            pnlLeft.Click += (s, e) => ResetToAutomatedDefaults();
            txtSearchRooms.TextChanged += (s, e) => ApplySearchFilter();

            btnClearSearchRooms.Click += (s, e) =>
            {
                txtSearchRooms.Text = string.Empty;
                ApplySearchFilter();
                ResetToAutomatedDefaults();
            };

            cmbRoomType.SelectedIndexChanged += (s, e) =>
            {
                string selectedType = cmbRoomType.SelectedItem?.ToString() ?? "Single";
                EnforceRoomAndBedConstraints();

                if (_selectedRoomId == 0)
                {
                    ApplyRoomTypePresets(selectedType);
                }
            };

            cmbBedType.SelectedIndexChanged += (s, e) => UpdateCalculatedCapacity();

            nudBedCount.ValueChanged += (s, e) =>
            {
                EnforceRoomAndBedConstraints();
                UpdateCalculatedCapacity();
                UpdateCalculatedRate();
            };
        }

        private static int GetMaxBedsForRoomType(string roomType)
        {
            return string.Equals(roomType, "Single", StringComparison.OrdinalIgnoreCase)
                ? MaxBedsSingleRoom
                : MaxBedsStandard;
        }

        private static string[] GetAllowedBedTypesForRoomType(string roomType)
        {
            return roomType switch
            {
                "Deluxe" => new[] { "Single Bed", "Queen Bed" },
                "Suite" => new[] { "Single Bed", "Queen Bed", "King Bed" },
                _ => new[] { "Single Bed" }
            };
        }

        private void PopulateAllowedBedTypes(string roomType, string? preferredBedType = null)
        {
            string current = preferredBedType ?? cmbBedType.SelectedItem?.ToString() ?? "Single Bed";
            string[] allowed = GetAllowedBedTypesForRoomType(roomType);

            cmbBedType.Items.Clear();
            cmbBedType.Items.AddRange(allowed);

            if (allowed.Contains(current, StringComparer.OrdinalIgnoreCase))
            {
                cmbBedType.SelectedItem = allowed.First(b => b.Equals(current, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                cmbBedType.SelectedIndex = 0;
            }
        }

        private void EnforceRoomAndBedConstraints()
        {
            string roomType = cmbRoomType.SelectedItem?.ToString() ?? "Single";
            int maxAllowed = GetMaxBedsForRoomType(roomType);

            nudBedCount.Maximum = maxAllowed;
            lblBedCount.Text = $"Beds (Max {maxAllowed}):";

            if (nudBedCount.Value > maxAllowed)
            {
                nudBedCount.Value = maxAllowed;
            }

            PopulateAllowedBedTypes(roomType);
            cmbBedType.Enabled = cmbBedType.Items.Count > 1;
        }

        private static decimal GetBaseRateForType(string roomType)
        {
            return roomType switch
            {
                "Deluxe" => 4500.00m,
                "Suite" => 7500.00m,
                _ => 2500.00m
            };
        }

        private void UpdateCalculatedRate()
        {
            if (_selectedRoomId != 0) return;

            string roomType = cmbRoomType.SelectedItem?.ToString() ?? "Single";
            int maxBeds = GetMaxBedsForRoomType(roomType);
            int beds = Math.Clamp((int)nudBedCount.Value, 1, maxBeds);
            decimal baseRate = GetBaseRateForType(roomType);

            decimal totalRate = baseRate * (1.0m + 0.40m * (beds - 1));
            txtRoomRate.Text = totalRate.ToString("0.00");
        }

        private void ApplyRoomTypePresets(string roomType)
        {
            EnforceRoomAndBedConstraints();

            switch (roomType)
            {
                case "Deluxe":
                    PopulateAllowedBedTypes("Deluxe", "Queen Bed");
                    nudBedCount.Value = 1;
                    break;

                case "Suite":
                    PopulateAllowedBedTypes("Suite", "King Bed");
                    nudBedCount.Value = 2;
                    break;

                default:
                    PopulateAllowedBedTypes("Single", "Single Bed");
                    nudBedCount.Value = 1;
                    break;
            }

            EnforceRoomAndBedConstraints();
            UpdateCalculatedCapacity();
            UpdateCalculatedRate();
        }

        public static (string area, string view, string breakfast, string packageInc, string[] amenities) GetRoomTierDetails(string roomType)
        {
            return roomType switch
            {
                "Deluxe" => (
                    "34 m²",
                    "City & Balcony View",
                    "Plated breakfast for 2 included",
                    "Welcome Drinks & Pool Access",
                    new[] { "Rain Shower", "Hairdryer", "Mini-Fridge", "Safe Box", "Work Desk", "43\" 4K TV" }
                ),
                "Suite" => (
                    "56 m²",
                    "Panoramic View • Living Area",
                    "Buffet breakfast for 4 included",
                    "Executive Lounge & Spa Access",
                    new[] { "Bathtub", "Hairdryer", "Espresso", "Safe Box", "Dining Nook", "Dual 55\" TV" }
                ),
                _ => (
                    "22 m²",
                    "Courtyard / Mountain View",
                    "Complimentary coffee & bottled water",
                    "Free High-Speed Wi-Fi & Gym Access",
                    new[] { "Shower", "Hairdryer", "Telephone", "Safe Box", "Desk", "32\" LED TV" }
                )
            };
        }

        private static string GetOccupancyHeadline(int capacity)
        {
            if (capacity <= 1)
                return "Fits 1 adult, suitable for your stay";

            int children = Math.Max(1, capacity / 2);
            string childWord = children == 1 ? "1 child" : $"{children} children";
            return $"Fits {capacity} adult(s) and {childWord}, suitable for your stay";
        }

        private static (string autoDescription, string autoInclusions) GenerateRoomTextByType(string roomType, string bedType, int bedCount, int capacity)
        {
            var (area, view, breakfast, packageInc, amenities) = GetRoomTierDetails(roomType);
            string bedSummary = $"{bedCount} {bedType}{(bedCount > 1 && !bedType.EndsWith("s") ? "s" : "")}";

            string description = $"{area} {roomType} Room ({view}, Non-smoking) • {bedSummary} • {GetOccupancyHeadline(capacity)}";
            string inclusions = $"{breakfast} | {packageInc} | {string.Join(", ", amenities)}";

            return (description, inclusions);
        }

        private static int CalculateCapacityFor(string roomType, string bedType, int beds)
        {
            int maxBeds = GetMaxBedsForRoomType(roomType);
            int clampedBeds = Math.Clamp(beds, 1, maxBeds);

            int perBed = bedType switch
            {
                "Single Bed" => 1,
                "Queen Bed" => 2,
                "King Bed" => 2,
                _ => 1
            };

            int tierBonus = string.Equals(roomType, "Suite", StringComparison.OrdinalIgnoreCase)
                ? clampedBeds
                : 0;

            return Math.Max(1, (perBed * clampedBeds) + tierBonus);
        }

        private int CalculateCapacity()
        {
            string roomType = cmbRoomType.SelectedItem?.ToString() ?? "Single";
            int maxBeds = GetMaxBedsForRoomType(roomType);
            int beds = Math.Clamp((int)nudBedCount.Value, 1, maxBeds);

            string[] allowed = GetAllowedBedTypesForRoomType(roomType);
            string selected = cmbBedType.SelectedItem?.ToString() ?? allowed[0];
            string bedType = allowed.Contains(selected, StringComparer.OrdinalIgnoreCase) ? selected : allowed[0];

            return CalculateCapacityFor(roomType, bedType, beds);
        }

        private void UpdateCalculatedCapacity()
        {
            int cap = CalculateCapacity();
            txtCapacity.Text = cap == 1 ? "1 Guest" : $"{cap} Guests";
        }

        private void ApplyResolvedSpecs(RoomModel room)
        {
            string type = string.IsNullOrWhiteSpace(room.RoomType) ? "Single" : room.RoomType;
            int maxBeds = GetMaxBedsForRoomType(type);
            string[] allowed = GetAllowedBedTypesForRoomType(type);
            room.BedCount = Math.Clamp(Math.Max(1, room.BedCount), 1, maxBeds);

            if (!string.IsNullOrWhiteSpace(room.RoomNumber) && _roomBedCache.TryGetValue(room.RoomNumber, out var cached))
            {
                room.BedCount = Math.Clamp(cached.BedCount, 1, maxBeds);
                room.BedType = allowed.Contains(cached.BedType, StringComparer.OrdinalIgnoreCase)
                    ? cached.BedType
                    : allowed[0];
                room.Capacity = CalculateCapacityFor(type, room.BedType, room.BedCount);
                return;
            }

            bool isInvalidOrDefaultSingle = string.IsNullOrWhiteSpace(room.BedType) ||
                !allowed.Contains(room.BedType, StringComparer.OrdinalIgnoreCase) ||
                (room.BedType.Equals("Single Bed", StringComparison.OrdinalIgnoreCase) &&
                 !type.Equals("Single", StringComparison.OrdinalIgnoreCase) &&
                 room.Capacity <= 1);

            if (isInvalidOrDefaultSingle)
            {
                room.BedType = type switch
                {
                    "Deluxe" => "Queen Bed",
                    "Suite" => "King Bed",
                    _ => "Single Bed"
                };
            }

            room.Capacity = CalculateCapacityFor(type, room.BedType, room.BedCount);
        }

        private void ApplySearchFilter()
        {
            string query = txtSearchRooms.Text.Trim().ToLower();

            _displayedRooms = string.IsNullOrEmpty(query)
                ? _allRooms.ToList()
                : _allRooms.Where(r =>
                    (r.RoomNumber != null && r.RoomNumber.ToLower().Contains(query)) ||
                    (r.RoomType != null && r.RoomType.ToLower().Contains(query)) ||
                    (r.BedType != null && r.BedType.ToLower().Contains(query)) ||
                    (r.Status != null && r.Status.ToLower().Contains(query))
                ).ToList();

            dgvRooms.SuspendLayout();
            dgvRooms.Rows.Clear();
            foreach (var room in _displayedRooms)
            {
                ApplyResolvedSpecs(room);
                int rowIndex = dgvRooms.Rows.Add(room.RoomType, room.BedType, room.PricePerNight);
                dgvRooms.Rows[rowIndex].Tag = room;
            }
            dgvRooms.ResumeLayout();
        }

        private void OpenRoomInfoModal(RoomModel room)
        {
            ApplyResolvedSpecs(room);
            var (autoDescription, autoInclusions) = GenerateRoomTextByType(
                room.RoomType,
                room.BedType,
                room.BedCount,
                room.Capacity);

            if (string.IsNullOrWhiteSpace(room.Description)) room.Description = autoDescription;
            if (string.IsNullOrWhiteSpace(room.Inclusions)) room.Inclusions = autoInclusions;

            using var infoForm = new RoomInfo(room);
            infoForm.StartPosition = FormStartPosition.CenterParent;
            infoForm.ShowDialog(this);
        }

        private void ResetToAutomatedDefaults()
        {
            _selectedRoomId = 0;

            if (cmbRoomType.Items.Count > 0)
                cmbRoomType.SelectedIndex = 0;

            ApplyRoomTypePresets("Single");

            btnAddRoom.Enabled = true;
            dgvRooms.ClearSelection();
        }

        private void RefreshGridAndInputs()
        {
            _allRooms = _roomController.GetAllRooms() ?? new List<RoomModel>();
            ApplySearchFilter();
            ResetToAutomatedDefaults();
        }

        private void btnAddRoom_Click_1(object sender, EventArgs e)
        {
            if (cmbRoomType.SelectedItem == null)
            {
                MessageBox.Show("Please select a room type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtRoomRate.Text.Trim(), out decimal rate) || rate <= 0)
            {
                MessageBox.Show("Please enter a valid price per night greater than 0.00.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string roomType = cmbRoomType.SelectedItem.ToString()!;
            int maxBeds = GetMaxBedsForRoomType(roomType);
            int bedCount = (int)nudBedCount.Value;

            if (bedCount < 1 || bedCount > maxBeds)
            {
                MessageBox.Show($"{roomType} rooms can only have between 1 and {maxBeds} beds.", "Bed Limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudBedCount.Value = Math.Clamp(bedCount, 1, maxBeds);
                return;
            }

            EnforceRoomAndBedConstraints();

            string nextRoomNumber = _roomController.GetNextRoomNumber();
            string[] allowed = GetAllowedBedTypesForRoomType(roomType);
            string selectedBed = cmbBedType.SelectedItem?.ToString() ?? allowed[0];
            string bedType = allowed.Contains(selectedBed, StringComparer.OrdinalIgnoreCase) ? selectedBed : allowed[0];
            int capacity = CalculateCapacity();

            var (autoDescription, autoInclusions) = GenerateRoomTextByType(roomType, bedType, bedCount, capacity);

            var room = new RoomModel
            {
                RoomNumber = nextRoomNumber,
                RoomType = roomType,
                PricePerNight = rate,
                Status = "Available",
                BedType = bedType,
                BedCount = bedCount,
                Capacity = capacity,
                Description = autoDescription,
                Inclusions = autoInclusions
            };

            var (success, message) = _roomController.AddRoom(room, _currentUserRole);
            if (success)
            {
                _roomBedCache[nextRoomNumber] = (bedType, bedCount, capacity);
            }

            MessageBox.Show(message, success ? "Success" : "Error", MessageBoxButtons.OK,
                success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (success)
            {
                RefreshGridAndInputs();
            }
        }

        private void btnEditRoom_Click_1(object sender, EventArgs e)
        {
            if (dgvRooms.SelectedRows.Count == 0 || _selectedRoomId <= 0)
            {
                MessageBox.Show("Please select a room card from the list to edit.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var room = dgvRooms.SelectedRows[0].Tag as RoomModel;
            if (room == null) return;

            using var editModal = new EditRoomForm(room.RoomId, room.RoomNumber, room.RoomType, room.PricePerNight, room.Status);
            if (editModal.ShowDialog(this) == DialogResult.OK)
            {
                RefreshGridAndInputs();
            }
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var room = dgvRooms.Rows[e.RowIndex].Tag as RoomModel;
            if (room == null) return;

            ApplyResolvedSpecs(room);
            _selectedRoomId = room.RoomId;
            cmbRoomType.SelectedItem = room.RoomType;
            txtRoomRate.Text = room.PricePerNight.ToString("0.00");

            int maxBeds = GetMaxBedsForRoomType(room.RoomType);
            nudBedCount.Maximum = maxBeds;
            nudBedCount.Value = Math.Clamp(room.BedCount, 1, maxBeds);

            PopulateAllowedBedTypes(room.RoomType, room.BedType);
            cmbBedType.Enabled = cmbBedType.Items.Count > 1;
            UpdateCalculatedCapacity();
            btnAddRoom.Enabled = false;
        }
    }
}