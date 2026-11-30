using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class GuestInfo : Form
    {
        public GuestInfo()
        {
            InitializeComponent();
        }

        public GuestInfo(
            string guestId,
            string fullName,
            string address,
            string email,
            string contact,
            string age,
            string dateOfBirth,
            string room,
            string roomType,
            string checkIn,
            string checkOut,
            string total,
            string paidOnline,
            string balance,
            string paymentInfo,
            string status,
            string idType = "",
            string idNumber = "")
        {
            InitializeComponent();

            if ((string.IsNullOrWhiteSpace(idType) || string.IsNullOrWhiteSpace(idNumber)) &&
                int.TryParse(guestId?.Trim(), out int parsedGuestId) && parsedGuestId > 0)
            {
                var controller = new GuestController();
                GuestModel? dbGuest = controller.GetAllGuests().FirstOrDefault(g => g.GuestId == parsedGuestId);
                if (dbGuest != null)
                {
                    if (string.IsNullOrWhiteSpace(idType)) idType = dbGuest.IdType;
                    if (string.IsNullOrWhiteSpace(idNumber)) idNumber = dbGuest.IdNumber;
                }
            }

            if (!string.IsNullOrWhiteSpace(guestId))
            {
                lblHeaderTitle.Text = $"Guest Information  •  ID #{guestId.Trim()}";
                Text = $"InnovaStay - Guest Information (#{guestId.Trim()})";
            }

            lblStatusBadge.Text = string.IsNullOrWhiteSpace(status)
                ? "REGISTERED"
                : status.Trim().ToUpperInvariant();

            lblFullNameValue.Text = string.IsNullOrWhiteSpace(fullName) ? "-" : fullName.Trim();
            lblAddressValue.Text = string.IsNullOrWhiteSpace(address) ? "-" : address.Trim();
            lblEmailValue.Text = string.IsNullOrWhiteSpace(email) ? "-" : email.Trim();
            lblContactValue.Text = string.IsNullOrWhiteSpace(contact) ? "-" : contact.Trim();
            lblAgeValue.Text = string.IsNullOrWhiteSpace(age) ? "-" : age.Trim();
            lblDobValue.Text = string.IsNullOrWhiteSpace(dateOfBirth) ? "-" : dateOfBirth.Trim();
            lblIdTypeValue.Text = string.IsNullOrWhiteSpace(idType) ? "-" : idType.Trim();
            lblIdNumberValue.Text = string.IsNullOrWhiteSpace(idNumber) ? "-" : idNumber.Trim();

            string cleanRoom = string.IsNullOrWhiteSpace(room) ? "None" : room.Trim();
            string cleanType = string.IsNullOrWhiteSpace(roomType) ? string.Empty : $" ({roomType.Trim()})";
            lblRoomValue.Text = cleanRoom.Equals("None", StringComparison.OrdinalIgnoreCase)
                ? "None"
                : $"Room #{cleanRoom}{cleanType}";

            if (!string.IsNullOrWhiteSpace(checkIn) && !string.IsNullOrWhiteSpace(checkOut))
            {
                lblScheduleValue.Text = $"{checkIn.Trim()}  →  {checkOut.Trim()}";
            }
            else
            {
                lblScheduleValue.Text = "-";
            }

            decimal totalVal = ParseAmount(total);
            decimal paidVal = ParseAmount(paidOnline);
            decimal balanceVal = ParseAmount(balance);
            string note = string.IsNullOrWhiteSpace(paymentInfo) ? string.Empty : $"  ({paymentInfo.Trim()})";

            lblPaymentValue.Text =
                $"Total: ₱{totalVal:N2}  |  Paid: ₱{paidVal:N2}  |  Balance: ₱{balanceVal:N2}{note}";
        }

        public GuestInfo(GuestModel guest)
            : this(
                guestId: guest.GuestId.ToString(),
                fullName: guest.FullName,
                address: guest.Address,
                email: guest.Email,
                contact: guest.PhoneNumber,
                age: guest.Age > 0 ? guest.Age.ToString() : "-",
                dateOfBirth: guest.DateOfBirth.HasValue ? guest.DateOfBirth.Value.ToString("M/d/yyyy") : "-",
                room: "None",
                roomType: string.Empty,
                checkIn: string.Empty,
                checkOut: string.Empty,
                total: "0.00",
                paidOnline: "0.00",
                balance: "0.00",
                paymentInfo: "Guest Profile",
                status: "Registered",
                idType: guest.IdType,
                idNumber: guest.IdNumber)
        {
        }

        private static decimal ParseAmount(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return 0m;

            string cleaned = raw.Replace("PHP", "", StringComparison.OrdinalIgnoreCase)
                                .Replace("₱", "")
                                .Trim();

            return decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal val)
                ? val
                : (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal invVal) ? invVal : 0m);
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}