using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class ReservationDetailsForm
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
            pnlTop = new Panel();
            lblBrand = new Label();
            lblStep = new Label();
            btnBackToRooms = new Button();

            pnlLeft = new Panel();
            lblRoomHeading = new Label();
            pbRoom = new PictureBox();
            lblCapacityLine = new Label();
            lblPerkLine = new Label();
            lblScheduleLine = new Label();
            lblRoomsCaption = new Label();
            lstSelectedRooms = new ListBox();
            lblTotalsSummary = new Label();
            lblRoomNote = new Label();

            pnlRight = new Panel();
            lblGuestHeading = new Label();
            lblBookingAs = new Label();
            txtReturningLookup = new TextBox();
            btnLoadReturningGuest = new Button();

            lblFullNameCaption = new Label();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            txtMiddleInitial = new TextBox();

            lblContactCaption = new Label();
            txtContactNumber = new TextBox();
            lblEmailCaption = new Label();
            txtEmailAddress = new TextBox();

            lblAddressCaption = new Label();
            txtBarangay = new TextBox();
            txtMunicipality = new TextBox();
            txtProvince = new TextBox();

            lblDobCaption = new Label();
            dtpDateOfBirth = new DateTimePicker();
            lblAgeCaption = new Label();
            txtAge = new TextBox();

            lblIdTypeCaption = new Label();
            cmbIdType = new ComboBox();
            lblIdNumberCaption = new Label();
            txtIdNumber = new TextBox();

            pnlBottom = new Panel();
            lblFooterNote = new Label();
            btnSubmitReservation = new Button();

            pnlTop.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbRoom).BeginInit();
            SuspendLayout();

            // 
            // pnlTop
            // 
            pnlTop.BackColor = NavyDark;
            pnlTop.Controls.Add(lblBrand);
            pnlTop.Controls.Add(lblStep);
            pnlTop.Controls.Add(btnBackToRooms);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1060, 68);

            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(22, 10);
            lblBrand.Name = "lblBrand";
            lblBrand.Text = "INNOVASTAY";

            // 
            // lblStep
            // 
            lblStep.AutoSize = true;
            lblStep.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStep.ForeColor = Color.FromArgb(215, 210, 175);
            lblStep.Location = new Point(24, 38);
            lblStep.Name = "lblStep";
            lblStep.Text = "STEP 2 OF 2  •  RESERVATION DETAILS";

            // 
            // btnBackToRooms
            // 
            btnBackToRooms.BackColor = Color.FromArgb(38, 46, 66);
            btnBackToRooms.Cursor = Cursors.Hand;
            btnBackToRooms.FlatAppearance.BorderSize = 0;
            btnBackToRooms.FlatStyle = FlatStyle.Flat;
            btnBackToRooms.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBackToRooms.ForeColor = Color.White;
            btnBackToRooms.Location = new Point(904, 16);
            btnBackToRooms.Name = "btnBackToRooms";
            btnBackToRooms.Size = new Size(134, 36);
            btnBackToRooms.Text = "← Back to rooms";
            btnBackToRooms.UseVisualStyleBackColor = false;
            btnBackToRooms.Click += BtnBackToRooms_Click;

            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.White;
            pnlLeft.BorderStyle = BorderStyle.FixedSingle;
            pnlLeft.Controls.Add(lblRoomHeading);
            pnlLeft.Controls.Add(pbRoom);
            pnlLeft.Controls.Add(lblCapacityLine);
            pnlLeft.Controls.Add(lblPerkLine);
            pnlLeft.Controls.Add(lblScheduleLine);
            pnlLeft.Controls.Add(lblRoomsCaption);
            pnlLeft.Controls.Add(lstSelectedRooms);
            pnlLeft.Controls.Add(lblTotalsSummary);
            pnlLeft.Controls.Add(lblRoomNote);
            pnlLeft.Location = new Point(22, 84);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(490, 422);

            // 
            // lblRoomHeading
            // 
            lblRoomHeading.AutoSize = true;
            lblRoomHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblRoomHeading.ForeColor = NavyDark;
            lblRoomHeading.Location = new Point(18, 12);
            lblRoomHeading.Name = "lblRoomHeading";
            lblRoomHeading.Text = "Suite Room";

            // 
            // pbRoom
            // 
            pbRoom.BackColor = NavyDark;
            pbRoom.Location = new Point(18, 44);
            pbRoom.Name = "pbRoom";
            pbRoom.Size = new Size(452, 160);
            pbRoom.SizeMode = PictureBoxSizeMode.StretchImage;
            pbRoom.TabStop = false;

            // 
            // lblCapacityLine
            // 
            lblCapacityLine.AutoSize = true;
            lblCapacityLine.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblCapacityLine.ForeColor = NavyDark;
            lblCapacityLine.Location = new Point(18, 212);
            lblCapacityLine.Name = "lblCapacityLine";
            lblCapacityLine.Text = "1 room(s)  •  1 guest(s)";

            // 
            // lblPerkLine
            // 
            lblPerkLine.AutoSize = true;
            lblPerkLine.Font = new Font("Segoe UI", 8.5F);
            lblPerkLine.ForeColor = Color.FromArgb(95, 102, 114);
            lblPerkLine.Location = new Point(18, 232);
            lblPerkLine.Name = "lblPerkLine";
            lblPerkLine.Text = "Room amenities";

            // 
            // lblScheduleLine
            // 
            lblScheduleLine.AutoSize = true;
            lblScheduleLine.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblScheduleLine.ForeColor = NavyDark;
            lblScheduleLine.Location = new Point(18, 256);
            lblScheduleLine.Name = "lblScheduleLine";
            lblScheduleLine.Text = "Check-In → Check-Out";

            // 
            // lblRoomsCaption
            // 
            lblRoomsCaption.AutoSize = true;
            lblRoomsCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblRoomsCaption.ForeColor = NavyDark;
            lblRoomsCaption.Location = new Point(18, 282);
            lblRoomsCaption.Name = "lblRoomsCaption";
            lblRoomsCaption.Text = "Selected room numbers";

            // 
            // lstSelectedRooms
            // 
            lstSelectedRooms.BorderStyle = BorderStyle.FixedSingle;
            lstSelectedRooms.Font = new Font("Segoe UI", 9F);
            lstSelectedRooms.Location = new Point(18, 302);
            lstSelectedRooms.Name = "lstSelectedRooms";
            lstSelectedRooms.SelectionMode = SelectionMode.None;
            lstSelectedRooms.Size = new Size(452, 58);

            // 
            // lblTotalsSummary
            // 
            lblTotalsSummary.AutoSize = true;
            lblTotalsSummary.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblTotalsSummary.ForeColor = Color.FromArgb(0, 128, 105);
            lblTotalsSummary.Location = new Point(18, 368);
            lblTotalsSummary.Name = "lblTotalsSummary";
            lblTotalsSummary.Text = "Stay Total: ₱0.00   |   Online Fee Due Now: ₱1,000.00";

            // 
            // lblRoomNote
            // 
            lblRoomNote.AutoSize = true;
            lblRoomNote.Font = new Font("Segoe UI", 8.5F);
            lblRoomNote.ForeColor = Color.FromArgb(95, 102, 114);
            lblRoomNote.Location = new Point(18, 390);
            lblRoomNote.Name = "lblRoomNote";
            lblRoomNote.Text = "Remaining stay balance is settled upon check-in.";

            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.BorderStyle = BorderStyle.FixedSingle;
            pnlRight.Controls.Add(lblGuestHeading);
            pnlRight.Controls.Add(lblBookingAs);
            pnlRight.Controls.Add(txtReturningLookup);
            pnlRight.Controls.Add(btnLoadReturningGuest);
            pnlRight.Controls.Add(lblFullNameCaption);
            pnlRight.Controls.Add(txtLastName);
            pnlRight.Controls.Add(txtFirstName);
            pnlRight.Controls.Add(txtMiddleInitial);
            pnlRight.Controls.Add(lblContactCaption);
            pnlRight.Controls.Add(txtContactNumber);
            pnlRight.Controls.Add(lblEmailCaption);
            pnlRight.Controls.Add(txtEmailAddress);
            pnlRight.Controls.Add(lblAddressCaption);
            pnlRight.Controls.Add(txtBarangay);
            pnlRight.Controls.Add(txtMunicipality);
            pnlRight.Controls.Add(txtProvince);
            pnlRight.Controls.Add(lblDobCaption);
            pnlRight.Controls.Add(dtpDateOfBirth);
            pnlRight.Controls.Add(lblAgeCaption);
            pnlRight.Controls.Add(txtAge);
            pnlRight.Controls.Add(lblIdTypeCaption);
            pnlRight.Controls.Add(cmbIdType);
            pnlRight.Controls.Add(lblIdNumberCaption);
            pnlRight.Controls.Add(txtIdNumber);
            pnlRight.Location = new Point(524, 84);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(514, 422);

            // 
            // lblGuestHeading
            // 
            lblGuestHeading.AutoSize = true;
            lblGuestHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblGuestHeading.ForeColor = NavyDark;
            lblGuestHeading.Location = new Point(22, 12);
            lblGuestHeading.Name = "lblGuestHeading";
            lblGuestHeading.Text = "Your guest information";

            // 
            // lblBookingAs
            // 
            lblBookingAs.AutoSize = true;
            lblBookingAs.Font = new Font("Segoe UI", 8.5F);
            lblBookingAs.ForeColor = Color.FromArgb(95, 102, 114);
            lblBookingAs.Location = new Point(22, 38);
            lblBookingAs.Name = "lblBookingAs";
            lblBookingAs.Text = "Booking reservation  •  Your ID will be verified at check-in.";

            // 
            // Returning Guest Lookup Row (ID Number Only)
            // 
            txtReturningLookup.Font = new Font("Segoe UI", 8.75F);
            txtReturningLookup.Location = new Point(22, 60);
            txtReturningLookup.Name = "txtReturningLookup";
            txtReturningLookup.PlaceholderText = "Returning guest: Enter Government ID Number...";
            txtReturningLookup.Size = new Size(324, 24);

            btnLoadReturningGuest.BackColor = NavyDark;
            btnLoadReturningGuest.Cursor = Cursors.Hand;
            btnLoadReturningGuest.FlatAppearance.BorderSize = 0;
            btnLoadReturningGuest.FlatStyle = FlatStyle.Flat;
            btnLoadReturningGuest.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            btnLoadReturningGuest.ForeColor = Color.White;
            btnLoadReturningGuest.Location = new Point(354, 59);
            btnLoadReturningGuest.Name = "btnLoadReturningGuest";
            btnLoadReturningGuest.Size = new Size(136, 26);
            btnLoadReturningGuest.Text = "Find by ID Number";
            btnLoadReturningGuest.UseVisualStyleBackColor = false;

            int y = 94;
            int gap = 60;

            // Row 1: Full Name (Last *, First *, M.I. optional)
            lblFullNameCaption.AutoSize = true;
            lblFullNameCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblFullNameCaption.ForeColor = NavyDark;
            lblFullNameCaption.Location = new Point(22, y);
            lblFullNameCaption.Name = "lblFullNameCaption";
            lblFullNameCaption.Text = "Full name (Last *, First *, M.I. optional)";

            txtLastName.Font = new Font("Segoe UI", 9.5F);
            txtLastName.Location = new Point(22, y + 20);
            txtLastName.Name = "txtLastName";
            txtLastName.PlaceholderText = "Last name *";
            txtLastName.Size = new Size(192, 28);

            txtFirstName.Font = new Font("Segoe UI", 9.5F);
            txtFirstName.Location = new Point(222, y + 20);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PlaceholderText = "First name *";
            txtFirstName.Size = new Size(192, 28);

            txtMiddleInitial.CharacterCasing = CharacterCasing.Upper;
            txtMiddleInitial.Font = new Font("Segoe UI", 9.5F);
            txtMiddleInitial.Location = new Point(422, y + 20);
            txtMiddleInitial.MaxLength = 1;
            txtMiddleInitial.Name = "txtMiddleInitial";
            txtMiddleInitial.PlaceholderText = "M.I.";
            txtMiddleInitial.Size = new Size(68, 28);
            txtMiddleInitial.TextAlign = HorizontalAlignment.Center;
            y += gap;

            // Row 2: Contact Number * & Email Address *
            lblContactCaption.AutoSize = true;
            lblContactCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblContactCaption.ForeColor = NavyDark;
            lblContactCaption.Location = new Point(22, y);
            lblContactCaption.Name = "lblContactCaption";
            lblContactCaption.Text = "Contact number *";

            txtContactNumber.Font = new Font("Segoe UI", 9.5F);
            txtContactNumber.Location = new Point(22, y + 20);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.PlaceholderText = "e.g. 09171234567";
            txtContactNumber.Size = new Size(210, 28);

            lblEmailCaption.AutoSize = true;
            lblEmailCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblEmailCaption.ForeColor = NavyDark;
            lblEmailCaption.Location = new Point(242, y);
            lblEmailCaption.Name = "lblEmailCaption";
            lblEmailCaption.Text = "Email address *";

            txtEmailAddress.Font = new Font("Segoe UI", 9.5F);
            txtEmailAddress.Location = new Point(242, y + 20);
            txtEmailAddress.Name = "txtEmailAddress";
            txtEmailAddress.PlaceholderText = "name@example.com";
            txtEmailAddress.Size = new Size(248, 28);
            txtEmailAddress.TextChanged += TxtEmailAddress_TextChanged;
            y += gap;

            // Row 3: Address (Barangay *, Municipality *, Province *)
            lblAddressCaption.AutoSize = true;
            lblAddressCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblAddressCaption.ForeColor = NavyDark;
            lblAddressCaption.Location = new Point(22, y);
            lblAddressCaption.Name = "lblAddressCaption";
            lblAddressCaption.Text = "Address (Barangay *, Municipality *, Province *)";

            txtBarangay.Font = new Font("Segoe UI", 9.5F);
            txtBarangay.Location = new Point(22, y + 20);
            txtBarangay.Name = "txtBarangay";
            txtBarangay.PlaceholderText = "Barangay *";
            txtBarangay.Size = new Size(150, 28);

            txtMunicipality.Font = new Font("Segoe UI", 9.5F);
            txtMunicipality.Location = new Point(180, y + 20);
            txtMunicipality.Name = "txtMunicipality";
            txtMunicipality.PlaceholderText = "Municipality *";
            txtMunicipality.Size = new Size(150, 28);

            txtProvince.Font = new Font("Segoe UI", 9.5F);
            txtProvince.Location = new Point(338, y + 20);
            txtProvince.Name = "txtProvince";
            txtProvince.PlaceholderText = "Province *";
            txtProvince.Size = new Size(152, 28);
            y += gap;

            // Row 4: Date of Birth * & Age *
            lblDobCaption.AutoSize = true;
            lblDobCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblDobCaption.ForeColor = NavyDark;
            lblDobCaption.Location = new Point(22, y);
            lblDobCaption.Name = "lblDobCaption";
            lblDobCaption.Text = "Date of birth *";

            dtpDateOfBirth.Font = new Font("Segoe UI", 9.5F);
            dtpDateOfBirth.Format = DateTimePickerFormat.Short;
            dtpDateOfBirth.Location = new Point(22, y + 20);
            dtpDateOfBirth.Name = "dtpDateOfBirth";
            dtpDateOfBirth.Size = new Size(210, 28);
            dtpDateOfBirth.ValueChanged += DtpDateOfBirth_ValueChanged;

            lblAgeCaption.AutoSize = true;
            lblAgeCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblAgeCaption.ForeColor = NavyDark;
            lblAgeCaption.Location = new Point(242, y);
            lblAgeCaption.Name = "lblAgeCaption";
            lblAgeCaption.Text = "Age *";

            txtAge.BackColor = Color.FromArgb(245, 246, 248);
            txtAge.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtAge.Location = new Point(242, y + 20);
            txtAge.Name = "txtAge";
            txtAge.ReadOnly = true;
            txtAge.Size = new Size(90, 28);
            y += gap;

            // Row 5: ID Type * & ID Number *
            lblIdTypeCaption.AutoSize = true;
            lblIdTypeCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblIdTypeCaption.ForeColor = NavyDark;
            lblIdTypeCaption.Location = new Point(22, y);
            lblIdTypeCaption.Name = "lblIdTypeCaption";
            lblIdTypeCaption.Text = "ID type *";

            cmbIdType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIdType.Font = new Font("Segoe UI", 9.5F);
            cmbIdType.Items.AddRange(new object[]
            {
                "Driver's License",
                "Philippine National ID (PhilSys)",
                "Passport",
                "UMID",
                "Postal ID",
                "Voter's ID"
            });
            cmbIdType.Location = new Point(22, y + 20);
            cmbIdType.Name = "cmbIdType";
            cmbIdType.SelectedIndex = 0;
            cmbIdType.Size = new Size(210, 28);

            lblIdNumberCaption.AutoSize = true;
            lblIdNumberCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblIdNumberCaption.ForeColor = NavyDark;
            lblIdNumberCaption.Location = new Point(242, y);
            lblIdNumberCaption.Name = "lblIdNumberCaption";
            lblIdNumberCaption.Text = "ID number *";

            txtIdNumber.Font = new Font("Segoe UI", 9.5F);
            txtIdNumber.Location = new Point(242, y + 20);
            txtIdNumber.Name = "txtIdNumber";
            txtIdNumber.PlaceholderText = "Government ID number";
            txtIdNumber.Size = new Size(248, 28);

            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.White;
            pnlBottom.BorderStyle = BorderStyle.FixedSingle;
            pnlBottom.Controls.Add(lblFooterNote);
            pnlBottom.Controls.Add(btnSubmitReservation);
            pnlBottom.Location = new Point(22, 518);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1016, 52);

            // 
            // lblFooterNote
            // 
            lblFooterNote.AutoSize = true;
            lblFooterNote.Font = new Font("Segoe UI", 8.75F);
            lblFooterNote.ForeColor = Color.FromArgb(95, 102, 114);
            lblFooterNote.Location = new Point(16, 16);
            lblFooterNote.Name = "lblFooterNote";
            lblFooterNote.Text = "Online reservation payment is collected next via QR before confirming your reservation.";

            // 
            // btnSubmitReservation
            // 
            btnSubmitReservation.BackColor = OliveGold;
            btnSubmitReservation.Cursor = Cursors.Hand;
            btnSubmitReservation.FlatAppearance.BorderSize = 0;
            btnSubmitReservation.FlatStyle = FlatStyle.Flat;
            btnSubmitReservation.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnSubmitReservation.ForeColor = Color.White;
            btnSubmitReservation.Location = new Point(818, 8);
            btnSubmitReservation.Name = "btnSubmitReservation";
            btnSubmitReservation.Size = new Size(184, 34);
            btnSubmitReservation.Text = "Submit reservation →";
            btnSubmitReservation.UseVisualStyleBackColor = false;
            btnSubmitReservation.Click += BtnSubmitReservation_Click;

            // 
            // ReservationDetailsForm
            // 
            AcceptButton = btnSubmitReservation;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = WarmBg;
            ClientSize = new Size(1060, 584);
            Controls.Add(pnlTop);
            Controls.Add(pnlLeft);
            Controls.Add(pnlRight);
            Controls.Add(pnlBottom);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReservationDetailsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "InnovaStay - Reservation Details";

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbRoom).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblBrand;
        private Label lblStep;
        private Button btnBackToRooms;
        private Panel pnlLeft;
        private Label lblRoomHeading;
        private PictureBox pbRoom;
        private Label lblCapacityLine;
        private Label lblPerkLine;
        private Label lblScheduleLine;
        private Label lblRoomsCaption;
        private ListBox lstSelectedRooms;
        private Label lblTotalsSummary;
        private Label lblRoomNote;
        private Panel pnlRight;
        private Label lblGuestHeading;
        private Label lblBookingAs;
        private TextBox txtReturningLookup;
        private Button btnLoadReturningGuest;
        private Label lblFullNameCaption;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private TextBox txtMiddleInitial;
        private Label lblContactCaption;
        private TextBox txtContactNumber;
        private Label lblEmailCaption;
        private TextBox txtEmailAddress;
        private Label lblAddressCaption;
        private TextBox txtBarangay;
        private TextBox txtMunicipality;
        private TextBox txtProvince;
        private Label lblDobCaption;
        private DateTimePicker dtpDateOfBirth;
        private Label lblAgeCaption;
        private TextBox txtAge;
        private Label lblIdTypeCaption;
        private ComboBox cmbIdType;
        private Label lblIdNumberCaption;
        private TextBox txtIdNumber;
        private Panel pnlBottom;
        private Label lblFooterNote;
        private Button btnSubmitReservation;
    }
}