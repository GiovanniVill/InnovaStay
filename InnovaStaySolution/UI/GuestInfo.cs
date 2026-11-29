using System.Windows.Forms;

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
            string status) : this()
        {
            lblHeaderTitle.Text = string.IsNullOrWhiteSpace(guestId) || guestId == "—"
                ? "Guest Information"
                : $"Guest Information  •  ID #{guestId}";

            lblFullName.Text = string.IsNullOrWhiteSpace(fullName) ? "---" : fullName;
            lblAddress.Text = string.IsNullOrWhiteSpace(address) ? "---" : address;
            lblEmail.Text = string.IsNullOrWhiteSpace(email) ? "---" : email;
            lblContact.Text = string.IsNullOrWhiteSpace(contact) ? "---" : contact;
            lblAge.Text = string.IsNullOrWhiteSpace(age) ? "---" : age;
            lblDOB.Text = string.IsNullOrWhiteSpace(dateOfBirth) ? "---" : dateOfBirth;

            string roomDisplay = string.IsNullOrWhiteSpace(roomType) ? room : $"{room} ({roomType})";
            lblRoomValue.Text = string.IsNullOrWhiteSpace(roomDisplay) ? "---" : roomDisplay;

            string statusSuffix = string.IsNullOrWhiteSpace(status) ? "" : $"  [{status}]";
            lblStayValue.Text = $"{checkIn}  →  {checkOut}{statusSuffix}";

            lblPaymentValue.Text =
                $"Total: {total}  |  Paid: {paidOnline}\n" +
                $"Balance: {balance}  ({paymentInfo})";
        }
    }
}