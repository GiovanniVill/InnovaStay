using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class CheckInOutForm
    {
        private System.ComponentModel.IContainer components = null;

        private static readonly Color NavyDark = Color.FromArgb(20, 26, 40);
        private static readonly Color OliveGold = Color.FromArgb(184, 172, 102);
        private static readonly Color WarmBg = Color.FromArgb(245, 244, 238);

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSub = new Label();
            tabControl = new TabControl();
            tabCheckIn = new TabPage();
            tabCheckOut = new TabPage();

            // Check-In Tab Controls
            lblFindGuest = new Label();
            txtFindGuestName = new TextBox();
            btnSearchCheckIn = new Button();
            dgvCheckInBookings = new DataGridView();
            txtReservationSummary = new TextBox();
            lblPhysicalId = new Label();
            txtPhysicalIdNumber = new TextBox();
            chkPhysicalIdChecked = new CheckBox();
            btnVerifyId = new Button();
            chkRoomKeysHandedOver = new CheckBox();
            btnConfirmCheckIn = new Button();

            // Check-Out Tab Controls
            lblSearchCheckOut = new Label();
            txtCheckOutLookup = new TextBox();
            btnSearchCheckOut = new Button();
            dgvActiveStays = new DataGridView();
            pnlSelectedStayCard = new Panel();
            lblOutGuestCaption = new Label();
            lblOutGuestValue = new Label();
            lblOutRoomCaption = new Label();
            lblOutRoomValue = new Label();
            lblOutStayCaption = new Label();
            lblOutStayValue = new Label();
            btnExtendCheckout = new Button();
            btnConfirmCheckOut = new Button();

            pnlHeader.SuspendLayout();
            tabControl.SuspendLayout();
            tabCheckIn.SuspendLayout();
            tabCheckOut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCheckInBookings).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvActiveStays).BeginInit();
            pnlSelectedStayCard.SuspendLayout();
            SuspendLayout();

            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = NavyDark;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSub);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(960, 62);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Guest Check-In / Check-Out";

            lblSub.AutoSize = true;
            lblSub.Font = new Font("Segoe UI", 8.75F);
            lblSub.ForeColor = Color.FromArgb(215, 210, 175);
            lblSub.Location = new Point(22, 36);
            lblSub.Name = "lblSub";
            lblSub.Text = "Verify IDs, hand over room keys, and process check-ins or check-outs";

            // 
            // tabControl
            // 
            tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl.Controls.Add(tabCheckIn);
            tabControl.Controls.Add(tabCheckOut);
            tabControl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            tabControl.Location = new Point(16, 74);
            tabControl.Name = "tabControl";
            tabControl.Size = new Size(928, 544);

            // 
            // tabCheckIn
            // 
            tabCheckIn.BackColor = Color.White;
            tabCheckIn.Controls.Add(lblFindGuest);
            tabCheckIn.Controls.Add(txtFindGuestName);
            tabCheckIn.Controls.Add(btnSearchCheckIn);
            tabCheckIn.Controls.Add(dgvCheckInBookings);
            tabCheckIn.Controls.Add(txtReservationSummary);
            tabCheckIn.Controls.Add(lblPhysicalId);
            tabCheckIn.Controls.Add(txtPhysicalIdNumber);
            tabCheckIn.Controls.Add(chkPhysicalIdChecked);
            tabCheckIn.Controls.Add(btnVerifyId);
            tabCheckIn.Controls.Add(chkRoomKeysHandedOver);
            tabCheckIn.Controls.Add(btnConfirmCheckIn);
            tabCheckIn.Location = new Point(4, 28);
            tabCheckIn.Name = "tabCheckIn";
            tabCheckIn.Padding = new Padding(8);
            tabCheckIn.Size = new Size(920, 512);
            tabCheckIn.Text = "  Check-In (Arrivals)  ";

            lblFindGuest.AutoSize = true;
            lblFindGuest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFindGuest.ForeColor = NavyDark;
            lblFindGuest.Location = new Point(14, 18);
            lblFindGuest.Text = "Find Guest:";

            txtFindGuestName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFindGuestName.Font = new Font("Segoe UI", 9F);
            txtFindGuestName.Location = new Point(98, 15);
            txtFindGuestName.PlaceholderText = "Search by guest name, booking #, or room...";
            txtFindGuestName.Size = new Size(692, 25);
            txtFindGuestName.TextChanged += TxtFindGuestName_TextChanged;

            btnSearchCheckIn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearchCheckIn.BackColor = Color.FromArgb(238, 236, 203);
            btnSearchCheckIn.Cursor = Cursors.Hand;
            btnSearchCheckIn.FlatAppearance.BorderSize = 0;
            btnSearchCheckIn.FlatStyle = FlatStyle.Flat;
            btnSearchCheckIn.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnSearchCheckIn.ForeColor = NavyDark;
            btnSearchCheckIn.Location = new Point(800, 14);
            btnSearchCheckIn.Size = new Size(104, 27);
            btnSearchCheckIn.Text = "Search";
            btnSearchCheckIn.UseVisualStyleBackColor = false;
            btnSearchCheckIn.Click += BtnSearchCheckIn_Click;

            dgvCheckInBookings.AllowUserToAddRows = false;
            dgvCheckInBookings.AllowUserToDeleteRows = false;
            dgvCheckInBookings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCheckInBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCheckInBookings.BackgroundColor = Color.White;
            dgvCheckInBookings.BorderStyle = BorderStyle.FixedSingle;
            dgvCheckInBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCheckInBookings.Font = new Font("Segoe UI", 8.5F);
            dgvCheckInBookings.Location = new Point(14, 50);
            dgvCheckInBookings.MultiSelect = false;
            dgvCheckInBookings.ReadOnly = true;
            dgvCheckInBookings.RowHeadersVisible = false;
            dgvCheckInBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCheckInBookings.Size = new Size(890, 240);
            dgvCheckInBookings.SelectionChanged += DgvCheckInBookings_SelectionChanged;

            txtReservationSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtReservationSummary.BackColor = WarmBg;
            txtReservationSummary.BorderStyle = BorderStyle.FixedSingle;
            txtReservationSummary.Font = new Font("Consolas", 8.75F);
            txtReservationSummary.ForeColor = NavyDark;
            txtReservationSummary.Location = new Point(14, 300);
            txtReservationSummary.Multiline = true;
            txtReservationSummary.ReadOnly = true;
            txtReservationSummary.ScrollBars = ScrollBars.Vertical;
            txtReservationSummary.Size = new Size(890, 118);

            lblPhysicalId.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPhysicalId.AutoSize = true;
            lblPhysicalId.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblPhysicalId.ForeColor = NavyDark;
            lblPhysicalId.Location = new Point(14, 432);
            lblPhysicalId.Text = "Physical ID #:";

            txtPhysicalIdNumber.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtPhysicalIdNumber.Font = new Font("Segoe UI", 8.75F);
            txtPhysicalIdNumber.Location = new Point(106, 429);
            txtPhysicalIdNumber.Size = new Size(168, 25);

            chkPhysicalIdChecked.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkPhysicalIdChecked.AutoSize = true;
            chkPhysicalIdChecked.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            chkPhysicalIdChecked.ForeColor = NavyDark;
            chkPhysicalIdChecked.Location = new Point(284, 432);
            chkPhysicalIdChecked.Text = "Physical ID checked";

            btnVerifyId.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVerifyId.BackColor = NavyDark;
            btnVerifyId.Cursor = Cursors.Hand;
            btnVerifyId.FlatAppearance.BorderSize = 0;
            btnVerifyId.FlatStyle = FlatStyle.Flat;
            btnVerifyId.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnVerifyId.ForeColor = Color.White;
            btnVerifyId.Location = new Point(440, 428);
            btnVerifyId.Size = new Size(134, 28);
            btnVerifyId.Text = "Verify Selected ID";
            btnVerifyId.UseVisualStyleBackColor = false;
            btnVerifyId.Click += BtnVerifyId_Click;

            chkRoomKeysHandedOver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkRoomKeysHandedOver.AutoSize = true;
            chkRoomKeysHandedOver.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            chkRoomKeysHandedOver.ForeColor = NavyDark;
            chkRoomKeysHandedOver.Location = new Point(14, 470);
            chkRoomKeysHandedOver.Text = "Room key(s) handed over to guest";

            btnConfirmCheckIn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnConfirmCheckIn.BackColor = Color.FromArgb(46, 125, 50);
            btnConfirmCheckIn.Cursor = Cursors.Hand;
            btnConfirmCheckIn.FlatAppearance.BorderSize = 0;
            btnConfirmCheckIn.FlatStyle = FlatStyle.Flat;
            btnConfirmCheckIn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirmCheckIn.ForeColor = Color.White;
            btnConfirmCheckIn.Location = new Point(724, 464);
            btnConfirmCheckIn.Size = new Size(180, 34);
            btnConfirmCheckIn.Text = "Confirm Check-In";
            btnConfirmCheckIn.UseVisualStyleBackColor = false;
            btnConfirmCheckIn.Click += BtnConfirmCheckIn_Click;

            // 
            // tabCheckOut
            // 
            tabCheckOut.BackColor = Color.White;
            tabCheckOut.Controls.Add(lblSearchCheckOut);
            tabCheckOut.Controls.Add(txtCheckOutLookup);
            tabCheckOut.Controls.Add(btnSearchCheckOut);
            tabCheckOut.Controls.Add(dgvActiveStays);
            tabCheckOut.Controls.Add(pnlSelectedStayCard);
            tabCheckOut.Controls.Add(btnExtendCheckout);
            tabCheckOut.Controls.Add(btnConfirmCheckOut);
            tabCheckOut.Location = new Point(4, 28);
            tabCheckOut.Name = "tabCheckOut";
            tabCheckOut.Padding = new Padding(8);
            tabCheckOut.Size = new Size(920, 512);
            tabCheckOut.Text = "  Check-Out (Departures)  ";

            lblSearchCheckOut.AutoSize = true;
            lblSearchCheckOut.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearchCheckOut.ForeColor = NavyDark;
            lblSearchCheckOut.Location = new Point(14, 18);
            lblSearchCheckOut.Text = "Guest / Booking ID:";

            txtCheckOutLookup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCheckOutLookup.Font = new Font("Segoe UI", 9F);
            txtCheckOutLookup.Location = new Point(146, 15);
            txtCheckOutLookup.PlaceholderText = "Search active stays by guest name, booking #, or room #...";
            txtCheckOutLookup.Size = new Size(644, 25);
            txtCheckOutLookup.TextChanged += TxtCheckOutLookup_TextChanged;

            btnSearchCheckOut.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearchCheckOut.BackColor = Color.FromArgb(238, 236, 203);
            btnSearchCheckOut.Cursor = Cursors.Hand;
            btnSearchCheckOut.FlatAppearance.BorderSize = 0;
            btnSearchCheckOut.FlatStyle = FlatStyle.Flat;
            btnSearchCheckOut.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnSearchCheckOut.ForeColor = NavyDark;
            btnSearchCheckOut.Location = new Point(800, 14);
            btnSearchCheckOut.Size = new Size(104, 27);
            btnSearchCheckOut.Text = "Search";
            btnSearchCheckOut.UseVisualStyleBackColor = false;
            btnSearchCheckOut.Click += BtnSearchCheckOut_Click;

            dgvActiveStays.AllowUserToAddRows = false;
            dgvActiveStays.AllowUserToDeleteRows = false;
            dgvActiveStays.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvActiveStays.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActiveStays.BackgroundColor = Color.White;
            dgvActiveStays.BorderStyle = BorderStyle.FixedSingle;
            dgvActiveStays.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActiveStays.Font = new Font("Segoe UI", 8.5F);
            dgvActiveStays.Location = new Point(14, 50);
            dgvActiveStays.MultiSelect = false;
            dgvActiveStays.ReadOnly = true;
            dgvActiveStays.RowHeadersVisible = false;
            dgvActiveStays.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActiveStays.Size = new Size(890, 300);
            dgvActiveStays.SelectionChanged += DgvActiveStays_SelectionChanged;

            pnlSelectedStayCard.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlSelectedStayCard.BackColor = WarmBg;
            pnlSelectedStayCard.BorderStyle = BorderStyle.FixedSingle;
            pnlSelectedStayCard.Controls.Add(lblOutGuestCaption);
            pnlSelectedStayCard.Controls.Add(lblOutGuestValue);
            pnlSelectedStayCard.Controls.Add(lblOutRoomCaption);
            pnlSelectedStayCard.Controls.Add(lblOutRoomValue);
            pnlSelectedStayCard.Controls.Add(lblOutStayCaption);
            pnlSelectedStayCard.Controls.Add(lblOutStayValue);
            pnlSelectedStayCard.Location = new Point(14, 362);
            pnlSelectedStayCard.Size = new Size(890, 84);

            lblOutGuestCaption.AutoSize = true;
            lblOutGuestCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOutGuestCaption.ForeColor = NavyDark;
            lblOutGuestCaption.Location = new Point(16, 16);
            lblOutGuestCaption.Text = "Guest:";

            lblOutGuestValue.AutoSize = true;
            lblOutGuestValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOutGuestValue.ForeColor = Color.FromArgb(0, 115, 90);
            lblOutGuestValue.Location = new Point(16, 40);
            lblOutGuestValue.Text = "No active stay selected";

            lblOutRoomCaption.AutoSize = true;
            lblOutRoomCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOutRoomCaption.ForeColor = NavyDark;
            lblOutRoomCaption.Location = new Point(340, 16);
            lblOutRoomCaption.Text = "Room:";

            lblOutRoomValue.AutoSize = true;
            lblOutRoomValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOutRoomValue.ForeColor = Color.FromArgb(0, 115, 90);
            lblOutRoomValue.Location = new Point(340, 40);
            lblOutRoomValue.Text = "—";

            lblOutStayCaption.AutoSize = true;
            lblOutStayCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOutStayCaption.ForeColor = NavyDark;
            lblOutStayCaption.Location = new Point(560, 16);
            lblOutStayCaption.Text = "Stay Schedule:";

            lblOutStayValue.AutoSize = true;
            lblOutStayValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOutStayValue.ForeColor = Color.FromArgb(0, 115, 90);
            lblOutStayValue.Location = new Point(560, 40);
            lblOutStayValue.Text = "—";

            btnExtendCheckout.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExtendCheckout.BackColor = OliveGold;
            btnExtendCheckout.Cursor = Cursors.Hand;
            btnExtendCheckout.FlatAppearance.BorderSize = 0;
            btnExtendCheckout.FlatStyle = FlatStyle.Flat;
            btnExtendCheckout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExtendCheckout.ForeColor = Color.White;
            btnExtendCheckout.Location = new Point(518, 462);
            btnExtendCheckout.Size = new Size(188, 34);
            btnExtendCheckout.Text = "Extend Checkout (+1 Day)";
            btnExtendCheckout.UseVisualStyleBackColor = false;
            btnExtendCheckout.Click += BtnExtendCheckout_Click;

            btnConfirmCheckOut.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnConfirmCheckOut.BackColor = NavyDark;
            btnConfirmCheckOut.Cursor = Cursors.Hand;
            btnConfirmCheckOut.FlatAppearance.BorderSize = 0;
            btnConfirmCheckOut.FlatStyle = FlatStyle.Flat;
            btnConfirmCheckOut.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirmCheckOut.ForeColor = Color.White;
            btnConfirmCheckOut.Location = new Point(716, 462);
            btnConfirmCheckOut.Size = new Size(188, 34);
            btnConfirmCheckOut.Text = "Confirm Check-Out";
            btnConfirmCheckOut.UseVisualStyleBackColor = false;
            btnConfirmCheckOut.Click += BtnConfirmCheckOut_Click;

            // 
            // CheckInOutForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = WarmBg;
            ClientSize = new Size(960, 634);
            Controls.Add(pnlHeader);
            Controls.Add(tabControl);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CheckInOutForm";
            Text = "InnovaStay - Guest Check-In / Check-Out";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabControl.ResumeLayout(false);
            tabCheckIn.ResumeLayout(false);
            tabCheckIn.PerformLayout();
            tabCheckOut.ResumeLayout(false);
            tabCheckOut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCheckInBookings).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvActiveStays).EndInit();
            pnlSelectedStayCard.ResumeLayout(false);
            pnlSelectedStayCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSub;
        private TabControl tabControl;
        private TabPage tabCheckIn;
        private TabPage tabCheckOut;

        private Label lblFindGuest;
        private TextBox txtFindGuestName;
        private Button btnSearchCheckIn;
        private DataGridView dgvCheckInBookings;
        private TextBox txtReservationSummary;
        private Label lblPhysicalId;
        private TextBox txtPhysicalIdNumber;
        private CheckBox chkPhysicalIdChecked;
        private Button btnVerifyId;
        private CheckBox chkRoomKeysHandedOver;
        private Button btnConfirmCheckIn;

        private Label lblSearchCheckOut;
        private TextBox txtCheckOutLookup;
        private Button btnSearchCheckOut;
        private DataGridView dgvActiveStays;
        private Panel pnlSelectedStayCard;
        private Label lblOutGuestCaption;
        private Label lblOutGuestValue;
        private Label lblOutRoomCaption;
        private Label lblOutRoomValue;
        private Label lblOutStayCaption;
        private Label lblOutStayValue;
        private Button btnExtendCheckout;
        private Button btnConfirmCheckOut;
    }
}