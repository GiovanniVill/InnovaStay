using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    public sealed partial class ReservationPaymentForm : Form
    {
        private readonly decimal _amount;
        private readonly string _guestName;
        private readonly string _roomLabel;

        public string SelectedPaymentMethod => cmbChannel.SelectedItem?.ToString() ?? "Online - GCash";
        public string ReferenceNumber => txtReferenceNumber.Text.Trim();
        public decimal AmountPaid => _amount;

        public ReservationPaymentForm(string guestName, string roomLabel, decimal amount = 1000.00m)
        {
            InitializeComponent();

            _guestName = guestName;
            _roomLabel = roomLabel;
            _amount = amount;

            lblInfo.Text = $"Guest: {_guestName}\nRoom: {_roomLabel}\nReservation Fee: PHP {_amount:N2}";
            cmbChannel.SelectedIndex = 0;

            RefreshQrCode();
        }

        private void CmbChannel_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RefreshQrCode();
        }

        private void BtnConfirmPayment_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ReferenceNumber))
            {
                MessageBox.Show(
                    "Please enter the Reference Number from your online payment after scanning and paying.",
                    "Reference Number Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtReferenceNumber.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void RefreshQrCode()
        {
            string payload = $"INNOVASTAY|AMT={_amount:F2}|METHOD={SelectedPaymentMethod}|GUEST={_guestName}|ROOM={_roomLabel}";
            pbQrCode.Image?.Dispose();
            pbQrCode.Image = BuildSimpleMatrixBitmap(payload, pbQrCode.Width, pbQrCode.Height);
            lblQrCaption.Text = $"Scan for {SelectedPaymentMethod} (PHP {_amount:N2}), then enter Reference No.";
        }

        private static Bitmap BuildSimpleMatrixBitmap(string payload, int width, int height)
        {
            const int grid = 21;
            var bmp = new Bitmap(width, height);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.White);

            int cell = Math.Max(4, Math.Min(width, height) / (grid + 4));
            int offsetX = (width - (cell * grid)) / 2;
            int offsetY = (height - (cell * grid)) / 2;

            using var brush = new SolidBrush(Color.FromArgb(20, 26, 40));

            bool IsFinder(int r, int c) =>
                (r < 7 && c < 7) ||
                (r < 7 && c >= grid - 7) ||
                (r >= grid - 7 && c < 7);

            bool FinderOn(int r, int c)
            {
                int lr = r < 7 ? r : r - (grid - 7);
                int lc = c < 7 ? c : c - (grid - 7);
                if (r >= grid - 7 && c < 7) lr = r - (grid - 7);
                if (r < 7 && c >= grid - 7) lc = c - (grid - 7);

                if (lr == 0 || lr == 6 || lc == 0 || lc == 6) return true;
                if (lr >= 2 && lr <= 4 && lc >= 2 && lc <= 4) return true;
                return false;
            }

            int hash = 17;
            foreach (char ch in payload)
                hash = unchecked(hash * 31 + ch);

            for (int r = 0; r < grid; r++)
            {
                for (int c = 0; c < grid; c++)
                {
                    bool dark = IsFinder(r, c)
                        ? FinderOn(r, c)
                        : (((hash ^ (r * 73856093) ^ (c * 19349663)) & 1) == 0);

                    if (dark)
                        g.FillRectangle(brush, offsetX + c * cell, offsetY + r * cell, cell, cell);
                }
            }

            return bmp;
        }
    }
}