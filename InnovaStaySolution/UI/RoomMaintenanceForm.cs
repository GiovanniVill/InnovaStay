using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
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
        private int _hoveredViewRowIndex = -1;
        private List<RoomModel> _allRooms = new List<RoomModel>();
        private List<RoomModel> _displayedRooms = new List<RoomModel>();

        private const int MaxBedsStandard = 4;
        private const int MaxBedsSingleRoom = 2;

        private static readonly Dictionary<string, (string BedType, int BedCount, int Capacity)> _roomBedCache =
            new Dictionary<string, (string BedType, int BedCount, int Capacity)>(StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<string, Image?> _roomImageCache =
            new Dictionary<string, Image?>(StringComparer.OrdinalIgnoreCase);

        private static readonly Font TitleFont = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        private static readonly Font SubBoldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        private static readonly Font OccBoldFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        private static readonly Font BodyFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        private static readonly Font SmallFont = new Font("Segoe UI", 8F, FontStyle.Regular);
        private static readonly Font PriceFont = new Font("Segoe UI", 14F, FontStyle.Bold);
        private static readonly Font BtnFont = new Font("Segoe UI", 9F, FontStyle.Bold);

        private static readonly SolidBrush NavyBrush = new SolidBrush(Color.FromArgb(20, 26, 40));
        private static readonly SolidBrush TealBrush = new SolidBrush(Color.FromArgb(0, 128, 105));
        private static readonly SolidBrush MutedBrush = new SolidBrush(Color.FromArgb(95, 102, 114));
        private static readonly SolidBrush DarkBrush = new SolidBrush(Color.FromArgb(45, 50, 60));
        private static readonly SolidBrush CreamBrush = new SolidBrush(Color.FromArgb(249, 248, 236));
        private static readonly SolidBrush SelectionBrush = new SolidBrush(Color.FromArgb(238, 236, 203));
        private static readonly SolidBrush OliveBtnBrush = new SolidBrush(Color.FromArgb(184, 172, 102));
        private static readonly SolidBrush OliveHoverBrush = new SolidBrush(Color.FromArgb(156, 144, 78));
        private static readonly SolidBrush AvailBgBrush = new SolidBrush(Color.FromArgb(228, 246, 236));
        private static readonly SolidBrush AvailFgBrush = new SolidBrush(Color.FromArgb(0, 128, 85));
        private static readonly SolidBrush ResBgBrush = new SolidBrush(Color.FromArgb(254, 243, 199));
        private static readonly SolidBrush ResFgBrush = new SolidBrush(Color.FromArgb(180, 83, 9));
        private static readonly SolidBrush OccBgBrush = new SolidBrush(Color.FromArgb(253, 234, 236));
        private static readonly SolidBrush OccFgBrush = new SolidBrush(Color.FromArgb(190, 45, 55));
        private static readonly Pen BorderPen = new Pen(Color.FromArgb(222, 226, 232), 1f);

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
            InitializeGridRuntimeBehavior();
            HookEvents();
            RefreshGridAndInputs();
        }

        private void InitializeGridRuntimeBehavior()
        {
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                dgvRooms,
                new object[] { true });

            dgvRooms.CellPainting -= DgvRooms_CellPainting;
            dgvRooms.CellPainting += DgvRooms_CellPainting;
        }

        private static Rectangle GetViewButtonBounds(Rectangle cellBounds)
        {
            int btnWidth = 108;
            int btnHeight = 32;
            int rightEdge = cellBounds.Right - 14;
            return new Rectangle(rightEdge - btnWidth, cellBounds.Top + 106, btnWidth, btnHeight);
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

            dgvRooms.CellMouseMove += (s, e) =>
            {
                int newHover = -1;
                if (e.RowIndex >= 0 && e.ColumnIndex == 2)
                {
                    Rectangle cellBounds = dgvRooms.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                    Rectangle viewBtnRect = GetViewButtonBounds(new Rectangle(0, 0, cellBounds.Width, cellBounds.Height));
                    if (viewBtnRect.Contains(e.Location))
                    {
                        newHover = e.RowIndex;
                    }
                }

                if (_hoveredViewRowIndex != newHover)
                {
                    int oldHover = _hoveredViewRowIndex;
                    _hoveredViewRowIndex = newHover;
                    dgvRooms.Cursor = newHover >= 0 ? Cursors.Hand : Cursors.Default;

                    if (oldHover >= 0 && oldHover < dgvRooms.Rows.Count)
                        dgvRooms.InvalidateCell(2, oldHover);
                    if (newHover >= 0 && newHover < dgvRooms.Rows.Count)
                        dgvRooms.InvalidateCell(2, newHover);
                }
            };

            dgvRooms.MouseLeave += (s, e) =>
            {
                if (_hoveredViewRowIndex >= 0)
                {
                    int old = _hoveredViewRowIndex;
                    _hoveredViewRowIndex = -1;
                    dgvRooms.Cursor = Cursors.Default;
                    if (old < dgvRooms.Rows.Count)
                        dgvRooms.InvalidateCell(2, old);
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

        private static Image? GetRoomThumbnail(string roomType)
        {
            string key = string.IsNullOrWhiteSpace(roomType) ? "Single" : roomType.Trim();
            if (_roomImageCache.TryGetValue(key, out var cached))
                return cached;

            string baseName = key.ToLower() switch
            {
                "deluxe" => "deluxe",
                "suite" => "suite",
                _ => "single"
            };

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RoomImages");
            string[] extensions = { ".png", ".jpg", ".jpeg" };

            Image? loaded = null;
            foreach (string ext in extensions)
            {
                string fullPath = Path.Combine(folder, baseName + ext);
                if (File.Exists(fullPath))
                {
                    byte[] bytes = File.ReadAllBytes(fullPath);
                    using var ms = new MemoryStream(bytes);
                    using var raw = Image.FromStream(ms);

                    var scaled = new Bitmap(155, 157);
                    using (var g = Graphics.FromImage(scaled))
                    {
                        DrawImageCover(g, raw, new Rectangle(0, 0, 155, 157));
                    }
                    loaded = scaled;
                    break;
                }
            }

            _roomImageCache[key] = loaded;
            return loaded;
        }

        private static void DrawImageCover(Graphics g, Image img, Rectangle destRect)
        {
            float srcRatio = (float)img.Width / img.Height;
            float destRatio = (float)destRect.Width / destRect.Height;

            Rectangle srcRect;
            if (srcRatio > destRatio)
            {
                int newWidth = (int)(img.Height * destRatio);
                int xOffset = (img.Width - newWidth) / 2;
                srcRect = new Rectangle(xOffset, 0, newWidth, img.Height);
            }
            else
            {
                int newHeight = (int)(img.Width / destRatio);
                int yOffset = (img.Height - newHeight) / 2;
                srcRect = new Rectangle(0, yOffset, img.Width, newHeight);
            }

            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(img, destRect, srcRect, GraphicsUnit.Pixel);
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

        private void DgvRooms_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var room = dgvRooms.Rows[e.RowIndex].Tag as RoomModel;
            if (room == null) return;

            e.Handled = true;
            Graphics g = e.Graphics!;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            bool isSelected = dgvRooms.Rows[e.RowIndex].Selected;
            Brush bgBrush = isSelected ? SelectionBrush : (e.ColumnIndex == 0 ? CreamBrush : Brushes.White);
            g.FillRectangle(bgBrush, e.CellBounds);

            g.DrawLine(BorderPen, e.CellBounds.Right - 1, e.CellBounds.Top, e.CellBounds.Right - 1, e.CellBounds.Bottom);
            g.DrawLine(BorderPen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);

            string type = string.IsNullOrWhiteSpace(room.RoomType) ? "Single" : room.RoomType;
            int maxBeds = GetMaxBedsForRoomType(type);
            int beds = Math.Clamp(Math.Max(1, room.BedCount), 1, maxBeds);
            string bedType = string.IsNullOrWhiteSpace(room.BedType) ? "Single Bed" : room.BedType;
            int cap = Math.Max(1, room.Capacity);
            var (area, view, breakfast, packageInc, amenities) = GetRoomTierDetails(type);

            int x = e.CellBounds.Left + 14;
            int y = e.CellBounds.Top + 14;

            if (e.ColumnIndex == 0)
            {
                var imgRect = new Rectangle(
                    e.CellBounds.Left + 12,
                    e.CellBounds.Top + 14,
                    155,
                    e.CellBounds.Height - 28);

                Image? thumb = GetRoomThumbnail(type);
                if (thumb != null)
                {
                    g.DrawImageUnscaled(thumb, imgRect.Left, imgRect.Top);
                }
                else
                {
                    g.FillRectangle(NavyBrush, imgRect);
                    g.DrawString(type.ToUpper(), SubBoldFont, Brushes.White, imgRect.Left + 24, imgRect.Top + 68);
                }

                g.DrawRectangle(BorderPen, imgRect);

                int textX = imgRect.Right + 14;
                int textY = e.CellBounds.Top + 14;

                g.DrawString($"{type} Room  •  #{room.RoomNumber}", TitleFont, NavyBrush, textX, textY);
                textY += 26;

                g.DrawString($"▣ {area}   |   Max {cap} {(cap == 1 ? "Guest" : "Guests")}", BodyFont, DarkBrush, textX, textY);
                textY += 18;
                g.DrawString($"🚭 Non-smoking   •   ⛰ {view}", BodyFont, MutedBrush, textX, textY);
                textY += 26;

                int col2X = textX + 115;
                for (int i = 0; i < amenities.Length; i++)
                {
                    int drawX = (i % 2 == 0) ? textX : col2X;
                    int drawY = textY + (i / 2) * 21;
                    g.DrawString($"✓ {amenities[i]}", SmallFont, DarkBrush, drawX, drawY);
                }
            }
            else if (e.ColumnIndex == 1)
            {
                string plural = (beds > 1 && !bedType.EndsWith("s")) ? "s" : "";
                g.DrawString($"{beds} {bedType}{plural}  ›", SubBoldFont, NavyBrush, x, y);
                y += 24;

                string occHeadline = GetOccupancyHeadline(cap);
                g.DrawString($"👥 {occHeadline}", OccBoldFont, NavyBrush, x, y);
                y += 24;

                g.DrawString($"☕ {breakfast}", BodyFont, TealBrush, x, y);
                y += 26;

                g.DrawString("Package inclusions", SubBoldFont, NavyBrush, x, y);
                y += 20;

                g.DrawString($"♥ {packageInc}", BodyFont, DarkBrush, x, y);
            }
            else if (e.ColumnIndex == 2)
            {
                int rightEdge = e.CellBounds.Right - 14;
                string statusText = string.IsNullOrWhiteSpace(room.Status) ? "Available" : room.Status.Trim();
                bool isAvail = statusText.Equals("Available", StringComparison.OrdinalIgnoreCase);
                bool isReserved = statusText.Equals("Reserved", StringComparison.OrdinalIgnoreCase);

                SizeF statusSize = g.MeasureString(statusText, SmallFont);
                var statusRect = new Rectangle(
                    rightEdge - (int)statusSize.Width - 16,
                    y,
                    (int)statusSize.Width + 16,
                    22);

                Brush badgeBg = isAvail ? AvailBgBrush : (isReserved ? ResBgBrush : OccBgBrush);
                Brush badgeFg = isAvail ? AvailFgBrush : (isReserved ? ResFgBrush : OccFgBrush);

                g.FillRectangle(badgeBg, statusRect);
                g.DrawString(statusText, SmallFont, badgeFg, statusRect.Left + 8, statusRect.Top + 4);

                y += 48;
                string priceText = $"PHP {room.PricePerNight:N2}";
                SizeF priceSize = g.MeasureString(priceText, PriceFont);
                g.DrawString(priceText, PriceFont, NavyBrush, rightEdge - priceSize.Width, y);

                Rectangle btnRect = GetViewButtonBounds(e.CellBounds);
                bool isHovered = (_hoveredViewRowIndex == e.RowIndex);
                g.FillRectangle(isHovered ? OliveHoverBrush : OliveBtnBrush, btnRect);

                string btnLabel = "View Room";
                SizeF lblSize = g.MeasureString(btnLabel, BtnFont);
                float textX = btnRect.Left + (btnRect.Width - lblSize.Width) / 2f;
                float textY = btnRect.Top + (btnRect.Height - lblSize.Height) / 2f;
                g.DrawString(btnLabel, BtnFont, Brushes.White, textX, textY);
            }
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