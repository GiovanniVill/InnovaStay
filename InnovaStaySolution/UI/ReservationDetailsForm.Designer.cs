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
            ((System.ComponentModel.ISupportInitialize)pbRoom).BeginInit();
            pnlRight.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.DarkKhaki;
            pnlTop.Controls.Add(lblBrand);
            pnlTop.Controls.Add(lblStep);
            pnlTop.Controls.Add(btnBackToRooms);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(3, 4, 3, 4);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1211, 91);
            pnlTop.TabIndex = 0;
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(25, 13);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(165, 32);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "INNOVASTAY";
            // 
            // lblStep
            // 
            lblStep.AutoSize = true;
            lblStep.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStep.ForeColor = Color.FromArgb(215, 210, 175);
            lblStep.Location = new Point(27, 51);
            lblStep.Name = "lblStep";
            lblStep.Size = new Size(277, 20);
            lblStep.TabIndex = 1;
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
            btnBackToRooms.Location = new Point(1033, 21);
            btnBackToRooms.Margin = new Padding(3, 4, 3, 4);
            btnBackToRooms.Name = "btnBackToRooms";
            btnBackToRooms.Size = new Size(153, 48);
            btnBackToRooms.TabIndex = 2;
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
            pnlLeft.Location = new Point(25, 112);
            pnlLeft.Margin = new Padding(3, 4, 3, 4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(560, 562);
            pnlLeft.TabIndex = 1;
            // 
            // lblRoomHeading
            // 
            lblRoomHeading.AutoSize = true;
            lblRoomHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblRoomHeading.Location = new Point(21, 16);
            lblRoomHeading.Name = "lblRoomHeading";
            lblRoomHeading.Size = new Size(130, 30);
            lblRoomHeading.TabIndex = 0;
            lblRoomHeading.Text = "Suite Room";
            // 
            // pbRoom
            // 
            pbRoom.Location = new Point(21, 59);
            pbRoom.Margin = new Padding(3, 4, 3, 4);
            pbRoom.Name = "pbRoom";
            pbRoom.Size = new Size(517, 213);
            pbRoom.SizeMode = PictureBoxSizeMode.StretchImage;
            pbRoom.TabIndex = 1;
            pbRoom.TabStop = false;
            // 
            // lblCapacityLine
            // 
            lblCapacityLine.AutoSize = true;
            lblCapacityLine.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblCapacityLine.Location = new Point(21, 283);
            lblCapacityLine.Name = "lblCapacityLine";
            lblCapacityLine.Size = new Size(172, 20);
            lblCapacityLine.TabIndex = 2;
            lblCapacityLine.Text = "1 room(s)  •  1 guest(s)";
            // 
            // lblPerkLine
            // 
            lblPerkLine.AutoSize = true;
            lblPerkLine.Font = new Font("Segoe UI", 8.5F);
            lblPerkLine.ForeColor = Color.FromArgb(95, 102, 114);
            lblPerkLine.Location = new Point(21, 309);
            lblPerkLine.Name = "lblPerkLine";
            lblPerkLine.Size = new Size(117, 20);
            lblPerkLine.TabIndex = 3;
            lblPerkLine.Text = "Room amenities";
            // 
            // lblScheduleLine
            // 
            lblScheduleLine.AutoSize = true;
            lblScheduleLine.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblScheduleLine.Location = new Point(21, 341);
            lblScheduleLine.Name = "lblScheduleLine";
            lblScheduleLine.Size = new Size(177, 21);
            lblScheduleLine.TabIndex = 4;
            lblScheduleLine.Text = "Check-In → Check-Out";
            // 
            // lblRoomsCaption
            // 
            lblRoomsCaption.AutoSize = true;
            lblRoomsCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblRoomsCaption.Location = new Point(21, 376);
            lblRoomsCaption.Name = "lblRoomsCaption";
            lblRoomsCaption.Size = new Size(175, 20);
            lblRoomsCaption.TabIndex = 5;
            lblRoomsCaption.Text = "Selected room numbers";
            // 
            // lstSelectedRooms
            // 
            lstSelectedRooms.BorderStyle = BorderStyle.FixedSingle;
            lstSelectedRooms.Font = new Font("Segoe UI", 9F);
            lstSelectedRooms.Location = new Point(21, 403);
            lstSelectedRooms.Margin = new Padding(3, 4, 3, 4);
            lstSelectedRooms.Name = "lstSelectedRooms";
            lstSelectedRooms.SelectionMode = SelectionMode.None;
            lstSelectedRooms.Size = new Size(516, 62);
            lstSelectedRooms.TabIndex = 6;
            // 
            // lblTotalsSummary
            // 
            lblTotalsSummary.AutoSize = true;
            lblTotalsSummary.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblTotalsSummary.ForeColor = Color.FromArgb(0, 128, 105);
            lblTotalsSummary.Location = new Point(21, 491);
            lblTotalsSummary.Name = "lblTotalsSummary";
            lblTotalsSummary.Size = new Size(399, 21);
            lblTotalsSummary.TabIndex = 7;
            lblTotalsSummary.Text = "Stay Total: ₱0.00   |   Online Fee Due Now: ₱1,000.00";
            // 
            // lblRoomNote
            // 
            lblRoomNote.AutoSize = true;
            lblRoomNote.Font = new Font("Segoe UI", 8.5F);
            lblRoomNote.ForeColor = Color.FromArgb(95, 102, 114);
            lblRoomNote.Location = new Point(21, 520);
            lblRoomNote.Name = "lblRoomNote";
            lblRoomNote.Size = new Size(329, 20);
            lblRoomNote.TabIndex = 8;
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
            pnlRight.Location = new Point(599, 112);
            pnlRight.Margin = new Padding(3, 4, 3, 4);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(587, 562);
            pnlRight.TabIndex = 2;
            // 
            // lblGuestHeading
            // 
            lblGuestHeading.AutoSize = true;
            lblGuestHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblGuestHeading.Location = new Point(25, 16);
            lblGuestHeading.Name = "lblGuestHeading";
            lblGuestHeading.Size = new Size(251, 30);
            lblGuestHeading.TabIndex = 0;
            lblGuestHeading.Text = "Your guest information";
            // 
            // lblBookingAs
            // 
            lblBookingAs.AutoSize = true;
            lblBookingAs.Font = new Font("Segoe UI", 8.5F);
            lblBookingAs.ForeColor = Color.FromArgb(95, 102, 114);
            lblBookingAs.Location = new Point(25, 51);
            lblBookingAs.Name = "lblBookingAs";
            lblBookingAs.Size = new Size(392, 20);
            lblBookingAs.TabIndex = 1;
            lblBookingAs.Text = "Booking reservation  •  Your ID will be verified at check-in.";
            // 
            // txtReturningLookup
            // 
            txtReturningLookup.Font = new Font("Segoe UI", 8.75F);
            txtReturningLookup.Location = new Point(25, 80);
            txtReturningLookup.Margin = new Padding(3, 4, 3, 4);
            txtReturningLookup.Name = "txtReturningLookup";
            txtReturningLookup.PlaceholderText = "Returning guest: Enter Government ID Number...";
            txtReturningLookup.Size = new Size(370, 27);
            txtReturningLookup.TabIndex = 2;
            // 
            // btnLoadReturningGuest
            // 
            btnLoadReturningGuest.Cursor = Cursors.Hand;
            btnLoadReturningGuest.FlatAppearance.BorderSize = 0;
            btnLoadReturningGuest.FlatStyle = FlatStyle.Flat;
            btnLoadReturningGuest.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            btnLoadReturningGuest.ForeColor = Color.White;
            btnLoadReturningGuest.Location = new Point(405, 79);
            btnLoadReturningGuest.Margin = new Padding(3, 4, 3, 4);
            btnLoadReturningGuest.Name = "btnLoadReturningGuest";
            btnLoadReturningGuest.Size = new Size(155, 35);
            btnLoadReturningGuest.TabIndex = 3;
            btnLoadReturningGuest.Text = "Find by ID Number";
            btnLoadReturningGuest.UseVisualStyleBackColor = false;
            // 
            // lblFullNameCaption
            // 
            lblFullNameCaption.AutoSize = true;
            lblFullNameCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblFullNameCaption.Location = new Point(25, 125);
            lblFullNameCaption.Name = "lblFullNameCaption";
            lblFullNameCaption.Size = new Size(280, 20);
            lblFullNameCaption.TabIndex = 4;
            lblFullNameCaption.Text = "Full name (Last *, First *, M.I. optional)";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 9.5F);
            txtLastName.Location = new Point(25, 152);
            txtLastName.Margin = new Padding(3, 4, 3, 4);
            txtLastName.Name = "txtLastName";
            txtLastName.PlaceholderText = "Last name *";
            txtLastName.Size = new Size(219, 29);
            txtLastName.TabIndex = 5;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 9.5F);
            txtFirstName.Location = new Point(254, 152);
            txtFirstName.Margin = new Padding(3, 4, 3, 4);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PlaceholderText = "First name *";
            txtFirstName.Size = new Size(219, 29);
            txtFirstName.TabIndex = 6;
            // 
            // txtMiddleInitial
            // 
            txtMiddleInitial.CharacterCasing = CharacterCasing.Upper;
            txtMiddleInitial.Font = new Font("Segoe UI", 9.5F);
            txtMiddleInitial.Location = new Point(482, 152);
            txtMiddleInitial.Margin = new Padding(3, 4, 3, 4);
            txtMiddleInitial.MaxLength = 1;
            txtMiddleInitial.Name = "txtMiddleInitial";
            txtMiddleInitial.PlaceholderText = "M.I.";
            txtMiddleInitial.Size = new Size(77, 29);
            txtMiddleInitial.TabIndex = 7;
            txtMiddleInitial.TextAlign = HorizontalAlignment.Center;
            // 
            // lblContactCaption
            // 
            lblContactCaption.AutoSize = true;
            lblContactCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblContactCaption.Location = new Point(25, 205);
            lblContactCaption.Name = "lblContactCaption";
            lblContactCaption.Size = new Size(133, 20);
            lblContactCaption.TabIndex = 8;
            lblContactCaption.Text = "Contact number *";
            // 
            // txtContactNumber
            // 
            txtContactNumber.Font = new Font("Segoe UI", 9.5F);
            txtContactNumber.Location = new Point(25, 232);
            txtContactNumber.Margin = new Padding(3, 4, 3, 4);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.PlaceholderText = "e.g. 09171234567";
            txtContactNumber.Size = new Size(239, 29);
            txtContactNumber.TabIndex = 9;
            // 
            // lblEmailCaption
            // 
            lblEmailCaption.AutoSize = true;
            lblEmailCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblEmailCaption.Location = new Point(277, 205);
            lblEmailCaption.Name = "lblEmailCaption";
            lblEmailCaption.Size = new Size(116, 20);
            lblEmailCaption.TabIndex = 10;
            lblEmailCaption.Text = "Email address *";
            // 
            // txtEmailAddress
            // 
            txtEmailAddress.Font = new Font("Segoe UI", 9.5F);
            txtEmailAddress.Location = new Point(277, 232);
            txtEmailAddress.Margin = new Padding(3, 4, 3, 4);
            txtEmailAddress.Name = "txtEmailAddress";
            txtEmailAddress.PlaceholderText = "name@example.com";
            txtEmailAddress.Size = new Size(283, 29);
            txtEmailAddress.TabIndex = 11;
            txtEmailAddress.TextChanged += TxtEmailAddress_TextChanged;
            // 
            // lblAddressCaption
            // 
            lblAddressCaption.AutoSize = true;
            lblAddressCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblAddressCaption.Location = new Point(25, 285);
            lblAddressCaption.Name = "lblAddressCaption";
            lblAddressCaption.Size = new Size(343, 20);
            lblAddressCaption.TabIndex = 12;
            lblAddressCaption.Text = "Address (Barangay *, Municipality *, Province *)";
            // 
            // txtBarangay
            // 
            txtBarangay.Font = new Font("Segoe UI", 9.5F);
            txtBarangay.Location = new Point(25, 312);
            txtBarangay.Margin = new Padding(3, 4, 3, 4);
            txtBarangay.Name = "txtBarangay";
            txtBarangay.PlaceholderText = "Barangay *";
            txtBarangay.Size = new Size(171, 29);
            txtBarangay.TabIndex = 13;
            // 
            // txtMunicipality
            // 
            txtMunicipality.Font = new Font("Segoe UI", 9.5F);
            txtMunicipality.Location = new Point(206, 312);
            txtMunicipality.Margin = new Padding(3, 4, 3, 4);
            txtMunicipality.Name = "txtMunicipality";
            txtMunicipality.PlaceholderText = "Municipality *";
            txtMunicipality.Size = new Size(171, 29);
            txtMunicipality.TabIndex = 14;
            // 
            // txtProvince
            // 
            txtProvince.Font = new Font("Segoe UI", 9.5F);
            txtProvince.Location = new Point(386, 312);
            txtProvince.Margin = new Padding(3, 4, 3, 4);
            txtProvince.Name = "txtProvince";
            txtProvince.PlaceholderText = "Province *";
            txtProvince.Size = new Size(173, 29);
            txtProvince.TabIndex = 15;
            // 
            // lblDobCaption
            // 
            lblDobCaption.AutoSize = true;
            lblDobCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblDobCaption.Location = new Point(25, 365);
            lblDobCaption.Name = "lblDobCaption";
            lblDobCaption.Size = new Size(110, 20);
            lblDobCaption.TabIndex = 16;
            lblDobCaption.Text = "Date of birth *";
            // 
            // dtpDateOfBirth
            // 
            dtpDateOfBirth.Font = new Font("Segoe UI", 9.5F);
            dtpDateOfBirth.Format = DateTimePickerFormat.Short;
            dtpDateOfBirth.Location = new Point(25, 392);
            dtpDateOfBirth.Margin = new Padding(3, 4, 3, 4);
            dtpDateOfBirth.Name = "dtpDateOfBirth";
            dtpDateOfBirth.Size = new Size(239, 29);
            dtpDateOfBirth.TabIndex = 17;
            dtpDateOfBirth.ValueChanged += DtpDateOfBirth_ValueChanged;
            // 
            // lblAgeCaption
            // 
            lblAgeCaption.AutoSize = true;
            lblAgeCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblAgeCaption.Location = new Point(277, 365);
            lblAgeCaption.Name = "lblAgeCaption";
            lblAgeCaption.Size = new Size(48, 20);
            lblAgeCaption.TabIndex = 18;
            lblAgeCaption.Text = "Age *";
            // 
            // txtAge
            // 
            txtAge.BackColor = Color.FromArgb(245, 246, 248);
            txtAge.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtAge.Location = new Point(277, 392);
            txtAge.Margin = new Padding(3, 4, 3, 4);
            txtAge.Name = "txtAge";
            txtAge.ReadOnly = true;
            txtAge.Size = new Size(102, 29);
            txtAge.TabIndex = 19;
            // 
            // lblIdTypeCaption
            // 
            lblIdTypeCaption.AutoSize = true;
            lblIdTypeCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblIdTypeCaption.Location = new Point(25, 445);
            lblIdTypeCaption.Name = "lblIdTypeCaption";
            lblIdTypeCaption.Size = new Size(71, 20);
            lblIdTypeCaption.TabIndex = 20;
            lblIdTypeCaption.Text = "ID type *";
            // 
            // cmbIdType
            // 
            cmbIdType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIdType.Font = new Font("Segoe UI", 9.5F);
            cmbIdType.Items.AddRange(new object[] { "Driver's License", "Philippine National ID (PhilSys)", "Passport", "UMID", "Postal ID", "Voter's ID" });
            cmbIdType.Location = new Point(25, 472);
            cmbIdType.Margin = new Padding(3, 4, 3, 4);
            cmbIdType.Name = "cmbIdType";
            cmbIdType.Size = new Size(239, 29);
            cmbIdType.TabIndex = 21;
            // 
            // lblIdNumberCaption
            // 
            lblIdNumberCaption.AutoSize = true;
            lblIdNumberCaption.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblIdNumberCaption.Location = new Point(277, 445);
            lblIdNumberCaption.Name = "lblIdNumberCaption";
            lblIdNumberCaption.Size = new Size(95, 20);
            lblIdNumberCaption.TabIndex = 22;
            lblIdNumberCaption.Text = "ID number *";
            // 
            // txtIdNumber
            // 
            txtIdNumber.Font = new Font("Segoe UI", 9.5F);
            txtIdNumber.Location = new Point(277, 472);
            txtIdNumber.Margin = new Padding(3, 4, 3, 4);
            txtIdNumber.Name = "txtIdNumber";
            txtIdNumber.PlaceholderText = "Government ID number";
            txtIdNumber.Size = new Size(283, 29);
            txtIdNumber.TabIndex = 23;
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.White;
            pnlBottom.BorderStyle = BorderStyle.FixedSingle;
            pnlBottom.Controls.Add(lblFooterNote);
            pnlBottom.Controls.Add(btnSubmitReservation);
            pnlBottom.Location = new Point(25, 691);
            pnlBottom.Margin = new Padding(3, 4, 3, 4);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1161, 69);
            pnlBottom.TabIndex = 3;
            // 
            // lblFooterNote
            // 
            lblFooterNote.AutoSize = true;
            lblFooterNote.Font = new Font("Segoe UI", 8.75F);
            lblFooterNote.ForeColor = Color.FromArgb(95, 102, 114);
            lblFooterNote.Location = new Point(18, 21);
            lblFooterNote.Name = "lblFooterNote";
            lblFooterNote.Size = new Size(586, 20);
            lblFooterNote.TabIndex = 0;
            lblFooterNote.Text = "Online reservation payment is collected next via QR before confirming your reservation.";
            // 
            // btnSubmitReservation
            // 
            btnSubmitReservation.Cursor = Cursors.Hand;
            btnSubmitReservation.FlatAppearance.BorderSize = 0;
            btnSubmitReservation.FlatStyle = FlatStyle.Flat;
            btnSubmitReservation.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnSubmitReservation.ForeColor = Color.White;
            btnSubmitReservation.Location = new Point(935, 11);
            btnSubmitReservation.Margin = new Padding(3, 4, 3, 4);
            btnSubmitReservation.Name = "btnSubmitReservation";
            btnSubmitReservation.Size = new Size(210, 45);
            btnSubmitReservation.TabIndex = 1;
            btnSubmitReservation.Text = "Submit reservation →";
            btnSubmitReservation.UseVisualStyleBackColor = false;
            btnSubmitReservation.Click += BtnSubmitReservation_Click;
            // 
            // ReservationDetailsForm
            // 
            AcceptButton = btnSubmitReservation;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1211, 779);
            Controls.Add(pnlTop);
            Controls.Add(pnlLeft);
            Controls.Add(pnlRight);
            Controls.Add(pnlBottom);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReservationDetailsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "InnovaStay - Reservation Details";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbRoom).EndInit();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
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