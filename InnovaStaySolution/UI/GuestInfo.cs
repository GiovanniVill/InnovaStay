using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace UI
{
    public partial class GuestInfo : Form
    {
        public GuestInfo()
        {
            InitializeComponent();
            btnClose.Click += (_, _) => Close();
            Resize += (_, _) => AdjustDockedLayout();
            ApplyStatusBadgeStyle("Registered");
        }

        private void AdjustDockedLayout()
        {
            int margin = 14;
            int cardWidth = Math.Max(320, ClientSize.Width - (margin * 2));
            pnlCard.Location = new Point(margin, 84);
            pnlCard.Size = new Size(cardWidth, 434);
            pnlDivider.Size = new Size(Math.Max(200, cardWidth - 36), 1);

            int valueMaxWidth = Math.Max(160, cardWidth - 150);
            lblFullName.MaximumSize = new Size(valueMaxWidth, 0);
            lblAddress.MaximumSize = new Size(valueMaxWidth, 0);
            lblEmail.MaximumSize = new Size(valueMaxWidth, 0);
            lblContact.MaximumSize = new Size(valueMaxWidth, 0);
            lblAge.MaximumSize = new Size(valueMaxWidth, 0);
            lblDOB.MaximumSize = new Size(valueMaxWidth, 0);
            lblRoomValue.MaximumSize = new Size(valueMaxWidth, 0);
            lblStayValue.MaximumSize = new Size(valueMaxWidth, 0);
            lblPaymentValue.MaximumSize = new Size(valueMaxWidth, 0);

            lblStatusBadge.Left = Math.Max(220, pnlHeader.ClientSize.Width - lblStatusBadge.Width - margin);
            btnClose.Location = new Point(pnlCard.Right - btnClose.Width, pnlCard.Bottom + 12);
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
            string status) : this()
        {
            string cleanId = string.IsNullOrWhiteSpace(guestId) || guestId == "—" ? "" : guestId.Trim();
            lblHeaderTitle.Text = string.IsNullOrWhiteSpace(cleanId)
                ? "Guest Information"
                : $"Guest Information  •  ID #{cleanId}";

            lblFullName.Text = OrDash(fullName);
            lblAddress.Text = OrDash(address);
            lblEmail.Text = OrDash(email);
            lblContact.Text = OrDash(contact);
            lblAge.Text = OrDash(age);
            lblDOB.Text = FormatDate(dateOfBirth);

            string cleanRoom = string.IsNullOrWhiteSpace(room) || room == "None" ? "" : room.Trim();
            string cleanType = string.IsNullOrWhiteSpace(roomType) || roomType == "None" ? "" : roomType.Trim();
            string roomDisplay = !string.IsNullOrWhiteSpace(cleanRoom) && !string.IsNullOrWhiteSpace(cleanType)
                ? $"{cleanRoom} ({cleanType})"
                : (!string.IsNullOrWhiteSpace(cleanRoom) ? cleanRoom : cleanType);
            lblRoomValue.Text = OrDash(roomDisplay);

            string cleanIn = FormatDate(checkIn, includeTime: true);
            string cleanOut = FormatDate(checkOut, includeTime: true);
            lblStayValue.Text = cleanIn == "---" && cleanOut == "---"
                ? "No stay recorded"
                : $"{cleanIn}  →  {cleanOut}";

            string cleanTotal = FormatCurrency(total);
            string cleanPaid = FormatCurrency(paidOnline);
            string cleanBalance = FormatCurrency(balance);
            string cleanInfo = string.IsNullOrWhiteSpace(paymentInfo) ? "Guest Inventory" : paymentInfo.Trim();

            lblPaymentValue.Text =
                $"Total: {cleanTotal}   |   Paid: {cleanPaid}\n" +
                $"Balance: {cleanBalance}   ({cleanInfo})";

            ApplyStatusBadgeStyle(status);
        }

        private void ApplyStatusBadgeStyle(string? status)
        {
            string text = string.IsNullOrWhiteSpace(status) ? "Registered" : status.Trim();
            lblStatusBadge.Text = text.ToUpperInvariant();

            if (text.Contains("Checked-In", StringComparison.OrdinalIgnoreCase) ||
                text.Contains("CheckedIn", StringComparison.OrdinalIgnoreCase))
            {
                lblStatusBadge.BackColor = Color.FromArgb(209, 250, 229);
                lblStatusBadge.ForeColor = Color.FromArgb(6, 95, 70);
            }
            else if (text.Contains("Checked-Out", StringComparison.OrdinalIgnoreCase) ||
                     text.Contains("CheckedOut", StringComparison.OrdinalIgnoreCase))
            {
                lblStatusBadge.BackColor = Color.FromArgb(226, 232, 240);
                lblStatusBadge.ForeColor = Color.FromArgb(51, 65, 85);
            }
            else
            {
                lblStatusBadge.BackColor = Color.FromArgb(254, 243, 199);
                lblStatusBadge.ForeColor = Color.FromArgb(146, 64, 14);
            }
        }

        private static string OrDash(string? value)
            => string.IsNullOrWhiteSpace(value) ? "---" : value.Trim();

        private static string FormatDate(string? raw, bool includeTime = false)
        {
            if (string.IsNullOrWhiteSpace(raw) || raw == "---")
                return "---";

            if (DateTime.TryParse(raw, CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime dt))
            {
                return includeTime
                    ? (dt.TimeOfDay == TimeSpan.Zero ? dt.ToString("MM/dd/yyyy") : dt.ToString("MM/dd/yyyy hh:mm tt"))
                    : dt.ToString("MM/dd/yyyy");
            }

            return raw.Trim();
        }

        private static string FormatCurrency(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw) || raw == "---")
                return "₱0.00";

            string cleaned = raw.Replace("₱", "").Replace("$", "").Trim();
            if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal amount))
                return $"₱{amount:N2}";

            return raw.Trim();
        }

    }
}