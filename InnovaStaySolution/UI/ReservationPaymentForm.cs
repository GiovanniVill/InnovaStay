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

        private readonly ComboBox _cmbChannel;
        private readonly PictureBox _pbQrCode;
        private readonly Label _lblQrCaption;
        private readonly TextBox _txtReferenceNumber;
        private readonly Button _btnConfirmPayment;
        private readonly Button _btnCancel;

        public string SelectedPaymentMethod => _cmbChannel.SelectedItem?.ToString() ?? "Online - GCash";
        public string ReferenceNumber => _txtReferenceNumber.Text.Trim();
        public decimal AmountPaid => _amount;

        public ReservationPaymentForm(string guestName, string roomLabel, decimal amount = 1000.00m)
        {
            _guestName = guestName;
            _roomLabel = roomLabel;
            _amount = amount;

            Text = "Reservation Payment - Online QR";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(410, 445);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);

            var lblTitle = new Label
            {
                Text = "Online Reservation Payment",
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 26, 40),
                Location = new Point(20, 16),
                AutoSize = true
            };

            var lblInfo = new Label
            {
                Text = $"Guest: {_guestName}\nRoom: {_roomLabel}\nReservation Fee: PHP {_amount:N2}",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(70, 78, 90),
                Location = new Point(20, 46),
                Size = new Size(370, 54)
            };

            var lblChannel = new Label
            {
                Text = "Online Payment Method *:",
                Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
                Location = new Point(20, 108),
                AutoSize = true
            };

            _cmbChannel = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(20, 130),
                Size = new Size(370, 26)
            };
            _cmbChannel.Items.AddRange(new object[]
            {
                "Online - GCash",
                "Online - Maya",
                "Online - QR Ph / Bank Transfer"
            });
            _cmbChannel.SelectedIndex = 0;
            _cmbChannel.SelectedIndexChanged += (s, e) => RefreshQrCode();

            _pbQrCode = new PictureBox
            {
                Location = new Point(135, 166),
                Size = new Size(140, 140),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };

            _lblQrCaption = new Label
            {
                Text = "Scan QR with your e-wallet/bank app, then enter Reference No.",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(95, 102, 114),
                Location = new Point(20, 310),
                Size = new Size(370, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblRef = new Label
            {
                Text = "Payment Reference Number *:",
                Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
                Location = new Point(20, 334),
                AutoSize = true
            };

            _txtReferenceNumber = new TextBox
            {
                Location = new Point(20, 356),
                Size = new Size(370, 26),
                PlaceholderText = "Enter reference number after scanning & paying"
            };

            _btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(196, 396),
                Size = new Size(92, 34),
                BackColor = Color.FromArgb(238, 236, 203),
                ForeColor = Color.FromArgb(20, 26, 40),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                DialogResult = DialogResult.Cancel
            };
            _btnCancel.FlatAppearance.BorderSize = 0;

            _btnConfirmPayment = new Button
            {
                Text = "Confirm Paid",
                Location = new Point(298, 396),
                Size = new Size(92, 34),
                BackColor = Color.FromArgb(184, 172, 102),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            _btnConfirmPayment.FlatAppearance.BorderSize = 0;
            _btnConfirmPayment.Click += BtnConfirmPayment_Click;

            Controls.AddRange(new Control[]
            {
                lblTitle,
                lblInfo,
                lblChannel,
                _cmbChannel,
                _pbQrCode,
                _lblQrCaption,
                lblRef,
                _txtReferenceNumber,
                _btnCancel,
                _btnConfirmPayment
            });

            AcceptButton = _btnConfirmPayment;
            CancelButton = _btnCancel;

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
                _txtReferenceNumber.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void RefreshQrCode()
        {
            string payload = $"INNOVASTAY|AMT={_amount:F2}|METHOD={SelectedPaymentMethod}|GUEST={_guestName}|ROOM={_roomLabel}";
            _pbQrCode.Image?.Dispose();
            _pbQrCode.Image = BuildSimpleMatrixBitmap(payload, _pbQrCode.Width, _pbQrCode.Height);
            _lblQrCaption.Text = $"Scan for {SelectedPaymentMethod} (PHP {_amount:N2}), then enter Reference No.";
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