using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using Model;

namespace UI
{
    public partial class RoomInfo : Form
    {
        private readonly RoomModel _room;

        public RoomInfo(RoomModel room)
        {
            InitializeComponent();
            _room = room ?? new RoomModel();
            PopulateFullRoomDetails();
        }

        private void PopulateFullRoomDetails()
        {
            string type = string.IsNullOrWhiteSpace(_room.RoomType) ? "Single" : _room.RoomType;
            var (area, view, breakfast, packageInc, amenities) = RoomMaintenanceForm.GetRoomTierDetails(type);
            var (resolvedBedSetup, resolvedMaxGuests, resolvedDescription) = RoomMaintenanceForm.ResolveRoomSpecs(_room);

            int beds = _room.BedCount > 1
                ? _room.BedCount
                : (resolvedBedSetup.Length > 0 && char.IsDigit(resolvedBedSetup[0]) ? resolvedBedSetup[0] - '0' : 1);

            string bedType = !string.IsNullOrWhiteSpace(_room.BedType)
                ? _room.BedType
                : resolvedBedSetup.Contains("King", StringComparison.OrdinalIgnoreCase)
                    ? "King Bed"
                    : resolvedBedSetup.Contains("Queen", StringComparison.OrdinalIgnoreCase)
                        ? "Queen Bed"
                        : "Single Bed";

            int cap = _room.Capacity > 1 ? _room.Capacity : resolvedMaxGuests;

            Text = $"{type} Room #{_room.RoomNumber} — Full Details";
            lblRoomTitle.Text = $"{type} Room  •  #{_room.RoomNumber}";

            string status = string.IsNullOrWhiteSpace(_room.Status) ? "Available" : _room.Status;
            bool isAvail = string.Equals(status, "Available", StringComparison.OrdinalIgnoreCase);
            lblStatusBadge.Text = status;
            lblStatusBadge.BackColor = isAvail ? Color.FromArgb(228, 246, 236) : Color.FromArgb(253, 234, 236);
            lblStatusBadge.ForeColor = isAvail ? Color.FromArgb(0, 128, 85) : Color.FromArgb(190, 45, 55);

            lblPriceTag.Text = $"PHP {_room.PricePerNight:N2}";
            lblPriceTag.Left = pnlHeaderBar.Width - lblPriceTag.Width - 22;

            string plural = (beds > 1 && !bedType.EndsWith("s")) ? "s" : "";
            lblRoomNumberVal.Text = $"Room Number: #{_room.RoomNumber}";
            lblRoomTypeVal.Text = $"Room Tier: {type} Room";
            lblRoomSizeVal.Text = $"Room Size: {area}";
            lblBedConfigVal.Text = $"Bed Setup: {beds} {bedType}{plural}";
            lblCapacityVal.Text = $"Max Capacity: {cap} {(cap == 1 ? "Guest" : "Guests")}";
            lblViewPolicyVal.Text = $"View: {view} (Non-smoking)";

            lblDescriptionVal.Text = !string.IsNullOrWhiteSpace(_room.Description)
                ? _room.Description
                : resolvedDescription;

            lblInclusionsVal.Text = $"☕ {breakfast}     •     ♥ {packageInc}";

            flpAmenities.Controls.Clear();
            foreach (string item in amenities)
            {
                var chip = new Label
                {
                    Text = $"✓  {item}",
                    AutoSize = false,
                    Size = new Size(225, 28),
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                    ForeColor = Color.FromArgb(40, 45, 55),
                    BackColor = Color.FromArgb(249, 248, 236),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(10, 0, 0, 0),
                    Margin = new Padding(0, 0, 10, 6)
                };
                flpAmenities.Controls.Add(chip);
            }

            LoadBannerPhoto(type);
        }

        private void LoadBannerPhoto(string roomType)
        {
            string baseName = roomType.Trim().ToLower() switch
            {
                "deluxe" => "deluxe",
                "suite" => "suite",
                _ => "single"
            };

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RoomImages");
            string[] extensions = { ".png", ".jpg", ".jpeg" };

            foreach (string ext in extensions)
            {
                string fullPath = Path.Combine(folder, baseName + ext);
                if (File.Exists(fullPath))
                {
                    byte[] bytes = File.ReadAllBytes(fullPath);
                    using var ms = new MemoryStream(bytes);
                    using var raw = Image.FromStream(ms);

                    var bannerBmp = new Bitmap(760, 230);
                    using (var g = Graphics.FromImage(bannerBmp))
                    {
                        float srcRatio = (float)raw.Width / raw.Height;
                        float destRatio = 760f / 230f;

                        Rectangle srcRect;
                        if (srcRatio > destRatio)
                        {
                            int newW = (int)(raw.Height * destRatio);
                            srcRect = new Rectangle((raw.Width - newW) / 2, 0, newW, raw.Height);
                        }
                        else
                        {
                            int newH = (int)(raw.Width / destRatio);
                            srcRect = new Rectangle(0, (raw.Height - newH) / 2, raw.Width, newH);
                        }

                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.DrawImage(raw, new Rectangle(0, 0, 760, 230), srcRect, GraphicsUnit.Pixel);
                    }

                    pbRoomPhoto.SizeMode = PictureBoxSizeMode.Normal;
                    pbRoomPhoto.Image = bannerBmp;
                    return;
                }
            }
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}   