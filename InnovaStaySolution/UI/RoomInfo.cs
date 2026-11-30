using System;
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
            ApplyStatusBadgeStyle(status);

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

            RenderAmenityChips(amenities);
            ApplyBannerPhotoByRoomType(type);
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}