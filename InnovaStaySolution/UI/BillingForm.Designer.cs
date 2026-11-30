using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class BillingForm
    {
        private System.ComponentModel.IContainer components = null;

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
            pnlTopBar = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlLeftCol = new Panel();
            lblSearchSection = new Label();
            txtGuestSearch = new TextBox();
            btnSearchGuest = new Button();
            cmbActiveStays = new ComboBox();
            pnlStayMeta = new Panel();
            lblGuestValue = new Label();
            lblStatusValue = new Label();
            lblResIdValue = new Label();
            lblRoomValue = new Label();
            lblStayValue = new Label();
            lblCheckInValue = new Label();
            lblCheckOutValue = new Label();
            lblPaySection = new Label();
            lblPMethod = new Label();
            cmbPaymentMethod = new ComboBox();
            lblAmountDueCaption = new Label();
            lblAmountDueValue = new Label();
            lblAmountReceivedCaption = new Label();
            txtPaymentAmount = new TextBox();
            lblChangeCaption = new Label();
            lblChangeValue = new Label();
            btnPay = new Button();
            pnlRightCol = new Panel();
            lblFolioSection = new Label();
            btnAddFoodLaundry = new Button();
            lblColDesc = new Label();
            lblColRate = new Label();
            lblColQty = new Label();
            lblColAmount = new Label();
            pnlHeaderLine = new Panel();
            lblRoomChargesDesc = new Label();
            lblRoomRateVal = new Label();
            lblRoomQtyVal = new Label();
            lblRoomAmountVal = new Label();
            lblOtherChargesDesc = new Label();
            lblOtherChargesHint = new Label();
            lblOtherRateVal = new Label();
            lblOtherQtyVal = new Label();
            lblOtherAmountVal = new Label();
            lblFeeCreditDesc = new Label();
            lblFeeCreditHint = new Label();
            lblFeeCreditAmountVal = new Label();
            pnlTotalLine = new Panel();
            lblBalanceDueCaption = new Label();
            lblBalanceDue = new Label();
            lblFeeNoteLine = new Label();
            pnlTopBar.SuspendLayout();
            pnlLeftCol.SuspendLayout();
            pnlStayMeta.SuspendLayout();
            pnlRightCol.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTopBar
            // 
            pnlTopBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTopBar.BackColor = Color.FromArgb(20, 26, 40);
            pnlTopBar.Controls.Add(lblTitle);
            pnlTopBar.Controls.Add(lblSubtitle);
            pnlTopBar.Location = new Point(0, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(1100, 62);
            pnlTopBar.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(347, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Post-Checkout Billing && Settlement";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblSubtitle.ForeColor = Color.FromArgb(215, 210, 175);
            lblSubtitle.Location = new Point(25, 36);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(399, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "₱1,000.00 reservation fee is automatically deducted from total stay charges";
            // 
            // pnlLeftCol
            // 
            pnlLeftCol.BackColor = Color.FromArgb(248, 249, 252);
            pnlLeftCol.BorderStyle = BorderStyle.FixedSingle;
            pnlLeftCol.Controls.Add(lblSearchSection);
            pnlLeftCol.Controls.Add(txtGuestSearch);
            pnlLeftCol.Controls.Add(btnSearchGuest);
            pnlLeftCol.Controls.Add(cmbActiveStays);
            pnlLeftCol.Controls.Add(pnlStayMeta);
            pnlLeftCol.Controls.Add(lblPaySection);
            pnlLeftCol.Controls.Add(lblPMethod);
            pnlLeftCol.Controls.Add(cmbPaymentMethod);
            pnlLeftCol.Controls.Add(lblAmountDueCaption);
            pnlLeftCol.Controls.Add(lblAmountDueValue);
            pnlLeftCol.Controls.Add(lblAmountReceivedCaption);
            pnlLeftCol.Controls.Add(txtPaymentAmount);
            pnlLeftCol.Controls.Add(lblChangeCaption);
            pnlLeftCol.Controls.Add(lblChangeValue);
            pnlLeftCol.Controls.Add(btnPay);
            pnlLeftCol.Location = new Point(24, 80);
            pnlLeftCol.Name = "pnlLeftCol";
            pnlLeftCol.Size = new Size(450, 536);
            pnlLeftCol.TabIndex = 1;
            // 
            // lblSearchSection
            // 
            lblSearchSection.AutoSize = true;
            lblSearchSection.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSearchSection.ForeColor = Color.FromArgb(20, 26, 40);
            lblSearchSection.Location = new Point(18, 16);
            lblSearchSection.Name = "lblSearchSection";
            lblSearchSection.Size = new Size(206, 17);
            lblSearchSection.TabIndex = 0;
            lblSearchSection.Text = "1. GUEST && CHECKED-OUT STAY";
            // 
            // txtGuestSearch
            // 
            txtGuestSearch.Font = new Font("Segoe UI", 9.5F);
            txtGuestSearch.Location = new Point(18, 44);
            txtGuestSearch.Name = "txtGuestSearch";
            txtGuestSearch.PlaceholderText = "Search guest name or room...";
            txtGuestSearch.Size = new Size(298, 24);
            txtGuestSearch.TabIndex = 1;
            // 
            // btnSearchGuest
            // 
            btnSearchGuest.BackColor = Color.FromArgb(20, 26, 40);
            btnSearchGuest.Cursor = Cursors.Hand;
            btnSearchGuest.FlatAppearance.BorderSize = 0;
            btnSearchGuest.FlatStyle = FlatStyle.Flat;
            btnSearchGuest.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnSearchGuest.ForeColor = Color.White;
            btnSearchGuest.Location = new Point(324, 44);
            btnSearchGuest.Name = "btnSearchGuest";
            btnSearchGuest.Size = new Size(106, 26);
            btnSearchGuest.TabIndex = 2;
            btnSearchGuest.Text = "Search";
            btnSearchGuest.UseVisualStyleBackColor = false;
            // 
            // cmbActiveStays
            // 
            cmbActiveStays.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActiveStays.Font = new Font("Segoe UI", 9F);
            cmbActiveStays.Location = new Point(18, 78);
            cmbActiveStays.Name = "cmbActiveStays";
            cmbActiveStays.Size = new Size(412, 23);
            cmbActiveStays.TabIndex = 3;
            cmbActiveStays.SelectedIndexChanged += cmbActiveStays_SelectedIndexChanged;
            // 
            // pnlStayMeta
            // 
            pnlStayMeta.BackColor = Color.White;
            pnlStayMeta.BorderStyle = BorderStyle.FixedSingle;
            pnlStayMeta.Controls.Add(lblGuestValue);
            pnlStayMeta.Controls.Add(lblStatusValue);
            pnlStayMeta.Controls.Add(lblResIdValue);
            pnlStayMeta.Controls.Add(lblRoomValue);
            pnlStayMeta.Controls.Add(lblStayValue);
            pnlStayMeta.Controls.Add(lblCheckInValue);
            pnlStayMeta.Controls.Add(lblCheckOutValue);
            pnlStayMeta.Location = new Point(18, 112);
            pnlStayMeta.Name = "pnlStayMeta";
            pnlStayMeta.Size = new Size(412, 136);
            pnlStayMeta.TabIndex = 4;
            // 
            // lblGuestValue
            // 
            lblGuestValue.AutoSize = true;
            lblGuestValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGuestValue.ForeColor = Color.FromArgb(20, 26, 40);
            lblGuestValue.Location = new Point(12, 10);
            lblGuestValue.Name = "lblGuestValue";
            lblGuestValue.Size = new Size(60, 19);
            lblGuestValue.TabIndex = 0;
            lblGuestValue.Text = "Guest: -";
            // 
            // lblStatusValue
            // 
            lblStatusValue.AutoSize = true;
            lblStatusValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatusValue.ForeColor = Color.FromArgb(46, 125, 50);
            lblStatusValue.Location = new Point(260, 11);
            lblStatusValue.Name = "lblStatusValue";
            lblStatusValue.Size = new Size(53, 15);
            lblStatusValue.TabIndex = 1;
            lblStatusValue.Text = "Status: -";
            // 
            // lblResIdValue
            // 
            lblResIdValue.AutoSize = true;
            lblResIdValue.Font = new Font("Segoe UI", 9F);
            lblResIdValue.Location = new Point(12, 36);
            lblResIdValue.Name = "lblResIdValue";
            lblResIdValue.Size = new Size(62, 15);
            lblResIdValue.TabIndex = 2;
            lblResIdValue.Text = "Booking: -";
            // 
            // lblRoomValue
            // 
            lblRoomValue.AutoSize = true;
            lblRoomValue.Font = new Font("Segoe UI", 9F);
            lblRoomValue.Location = new Point(12, 60);
            lblRoomValue.Name = "lblRoomValue";
            lblRoomValue.Size = new Size(50, 15);
            lblRoomValue.TabIndex = 3;
            lblRoomValue.Text = "Room: -";
            // 
            // lblStayValue
            // 
            lblStayValue.AutoSize = true;
            lblStayValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStayValue.Location = new Point(260, 60);
            lblStayValue.Name = "lblStayValue";
            lblStayValue.Size = new Size(89, 15);
            lblStayValue.TabIndex = 4;
            lblStayValue.Text = "Stay: 0 night(s)";
            // 
            // lblCheckInValue
            // 
            lblCheckInValue.AutoSize = true;
            lblCheckInValue.Font = new Font("Segoe UI", 8.5F);
            lblCheckInValue.Location = new Point(12, 86);
            lblCheckInValue.Name = "lblCheckInValue";
            lblCheckInValue.Size = new Size(66, 15);
            lblCheckInValue.TabIndex = 5;
            lblCheckInValue.Text = "Check-In: -";
            // 
            // lblCheckOutValue
            // 
            lblCheckOutValue.AutoSize = true;
            lblCheckOutValue.Font = new Font("Segoe UI", 8.5F);
            lblCheckOutValue.Location = new Point(12, 108);
            lblCheckOutValue.Name = "lblCheckOutValue";
            lblCheckOutValue.Size = new Size(76, 15);
            lblCheckOutValue.TabIndex = 6;
            lblCheckOutValue.Text = "Check-Out: -";
            // 
            // lblPaySection
            // 
            lblPaySection.AutoSize = true;
            lblPaySection.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPaySection.ForeColor = Color.FromArgb(20, 26, 40);
            lblPaySection.Location = new Point(18, 268);
            lblPaySection.Name = "lblPaySection";
            lblPaySection.Size = new Size(168, 17);
            lblPaySection.TabIndex = 5;
            lblPaySection.Text = "2. PAYMENT SETTLEMENT";
            // 
            // lblPMethod
            // 
            lblPMethod.AutoSize = true;
            lblPMethod.Font = new Font("Segoe UI", 9F);
            lblPMethod.Location = new Point(18, 302);
            lblPMethod.Name = "lblPMethod";
            lblPMethod.Size = new Size(52, 15);
            lblPMethod.TabIndex = 6;
            lblPMethod.Text = "Method:";
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.Font = new Font("Segoe UI", 9.5F);
            cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Credit Card", "Bank Transfer" });
            cmbPaymentMethod.Location = new Point(145, 298);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(285, 25);
            cmbPaymentMethod.TabIndex = 7;
            // 
            // lblAmountDueCaption
            // 
            lblAmountDueCaption.AutoSize = true;
            lblAmountDueCaption.Font = new Font("Segoe UI", 9F);
            lblAmountDueCaption.Location = new Point(18, 338);
            lblAmountDueCaption.Name = "lblAmountDueCaption";
            lblAmountDueCaption.Size = new Size(100, 15);
            lblAmountDueCaption.TabIndex = 8;
            lblAmountDueCaption.Text = "Net Amount Due:";
            // 
            // lblAmountDueValue
            // 
            lblAmountDueValue.AutoSize = true;
            lblAmountDueValue.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblAmountDueValue.ForeColor = Color.FromArgb(198, 40, 40);
            lblAmountDueValue.Location = new Point(145, 336);
            lblAmountDueValue.Name = "lblAmountDueValue";
            lblAmountDueValue.Size = new Size(70, 19);
            lblAmountDueValue.TabIndex = 9;
            lblAmountDueValue.Text = "PHP 0.00";
            // 
            // lblAmountReceivedCaption
            // 
            lblAmountReceivedCaption.AutoSize = true;
            lblAmountReceivedCaption.Font = new Font("Segoe UI", 9F);
            lblAmountReceivedCaption.Location = new Point(18, 374);
            lblAmountReceivedCaption.Name = "lblAmountReceivedCaption";
            lblAmountReceivedCaption.Size = new Size(104, 15);
            lblAmountReceivedCaption.TabIndex = 10;
            lblAmountReceivedCaption.Text = "Amount Received:";
            // 
            // txtPaymentAmount
            // 
            txtPaymentAmount.Font = new Font("Segoe UI", 9.5F);
            txtPaymentAmount.Location = new Point(145, 370);
            txtPaymentAmount.Name = "txtPaymentAmount";
            txtPaymentAmount.Size = new Size(285, 24);
            txtPaymentAmount.TabIndex = 11;
            txtPaymentAmount.Text = "0.00";
            // 
            // lblChangeCaption
            // 
            lblChangeCaption.AutoSize = true;
            lblChangeCaption.Font = new Font("Segoe UI", 9F);
            lblChangeCaption.Location = new Point(18, 412);
            lblChangeCaption.Name = "lblChangeCaption";
            lblChangeCaption.Size = new Size(51, 15);
            lblChangeCaption.TabIndex = 12;
            lblChangeCaption.Text = "Change:";
            // 
            // lblChangeValue
            // 
            lblChangeValue.AutoSize = true;
            lblChangeValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChangeValue.ForeColor = Color.FromArgb(46, 125, 50);
            lblChangeValue.Location = new Point(145, 410);
            lblChangeValue.Name = "lblChangeValue";
            lblChangeValue.Size = new Size(70, 19);
            lblChangeValue.TabIndex = 13;
            lblChangeValue.Text = "PHP 0.00";
            // 
            // btnPay
            // 
            btnPay.BackColor = Color.FromArgb(46, 125, 50);
            btnPay.Cursor = Cursors.Hand;
            btnPay.FlatAppearance.BorderSize = 0;
            btnPay.FlatStyle = FlatStyle.Flat;
            btnPay.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPay.ForeColor = Color.White;
            btnPay.Location = new Point(18, 456);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(412, 44);
            btnPay.TabIndex = 14;
            btnPay.Text = "Confirm Payment";
            btnPay.UseVisualStyleBackColor = false;
            // 
            // pnlRightCol
            // 
            pnlRightCol.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlRightCol.BackColor = Color.White;
            pnlRightCol.BorderStyle = BorderStyle.FixedSingle;
            pnlRightCol.Controls.Add(lblFolioSection);
            pnlRightCol.Controls.Add(btnAddFoodLaundry);
            pnlRightCol.Controls.Add(lblColDesc);
            pnlRightCol.Controls.Add(lblColRate);
            pnlRightCol.Controls.Add(lblColQty);
            pnlRightCol.Controls.Add(lblColAmount);
            pnlRightCol.Controls.Add(pnlHeaderLine);
            pnlRightCol.Controls.Add(lblRoomChargesDesc);
            pnlRightCol.Controls.Add(lblRoomRateVal);
            pnlRightCol.Controls.Add(lblRoomQtyVal);
            pnlRightCol.Controls.Add(lblRoomAmountVal);
            pnlRightCol.Controls.Add(lblOtherChargesDesc);
            pnlRightCol.Controls.Add(lblOtherChargesHint);
            pnlRightCol.Controls.Add(lblOtherRateVal);
            pnlRightCol.Controls.Add(lblOtherQtyVal);
            pnlRightCol.Controls.Add(lblOtherAmountVal);
            pnlRightCol.Controls.Add(lblFeeCreditDesc);
            pnlRightCol.Controls.Add(lblFeeCreditHint);
            pnlRightCol.Controls.Add(lblFeeCreditAmountVal);
            pnlRightCol.Controls.Add(pnlTotalLine);
            pnlRightCol.Controls.Add(lblBalanceDueCaption);
            pnlRightCol.Controls.Add(lblBalanceDue);
            pnlRightCol.Controls.Add(lblFeeNoteLine);
            pnlRightCol.Location = new Point(490, 80);
            pnlRightCol.Name = "pnlRightCol";
            pnlRightCol.Size = new Size(586, 536);
            pnlRightCol.TabIndex = 0;
            // 
            // lblFolioSection
            // 
            lblFolioSection.AutoSize = true;
            lblFolioSection.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblFolioSection.ForeColor = Color.FromArgb(20, 26, 40);
            lblFolioSection.Location = new Point(22, 18);
            lblFolioSection.Name = "lblFolioSection";
            lblFolioSection.Size = new Size(176, 19);
            lblFolioSection.TabIndex = 0;
            lblFolioSection.Text = "FINAL FOLIO && CHARGES";
            // 
            // btnAddFoodLaundry
            // 
            btnAddFoodLaundry.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddFoodLaundry.BackColor = Color.FromArgb(20, 26, 40);
            btnAddFoodLaundry.Cursor = Cursors.Hand;
            btnAddFoodLaundry.FlatAppearance.BorderSize = 0;
            btnAddFoodLaundry.FlatStyle = FlatStyle.Flat;
            btnAddFoodLaundry.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnAddFoodLaundry.ForeColor = Color.White;
            btnAddFoodLaundry.Location = new Point(432, 13);
            btnAddFoodLaundry.Name = "btnAddFoodLaundry";
            btnAddFoodLaundry.Size = new Size(132, 30);
            btnAddFoodLaundry.TabIndex = 1;
            btnAddFoodLaundry.Text = "Food / Laundry";
            btnAddFoodLaundry.UseVisualStyleBackColor = false;
            // 
            // lblColDesc
            // 
            lblColDesc.AutoSize = true;
            lblColDesc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblColDesc.Location = new Point(22, 62);
            lblColDesc.Name = "lblColDesc";
            lblColDesc.Size = new Size(71, 15);
            lblColDesc.TabIndex = 3;
            lblColDesc.Text = "Description";
            // 
            // lblColRate
            // 
            lblColRate.AutoSize = true;
            lblColRate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblColRate.Location = new Point(285, 62);
            lblColRate.Name = "lblColRate";
            lblColRate.Size = new Size(33, 15);
            lblColRate.TabIndex = 4;
            lblColRate.Text = "Rate";
            // 
            // lblColQty
            // 
            lblColQty.AutoSize = true;
            lblColQty.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblColQty.Location = new Point(375, 62);
            lblColQty.Name = "lblColQty";
            lblColQty.Size = new Size(27, 15);
            lblColQty.TabIndex = 5;
            lblColQty.Text = "Qty";
            // 
            // lblColAmount
            // 
            lblColAmount.AutoSize = true;
            lblColAmount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblColAmount.Location = new Point(455, 62);
            lblColAmount.Name = "lblColAmount";
            lblColAmount.Size = new Size(86, 15);
            lblColAmount.TabIndex = 6;
            lblColAmount.Text = "Amount (PHP)";
            // 
            // pnlHeaderLine
            // 
            pnlHeaderLine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeaderLine.BackColor = Color.FromArgb(215, 220, 228);
            pnlHeaderLine.Location = new Point(22, 86);
            pnlHeaderLine.Name = "pnlHeaderLine";
            pnlHeaderLine.Size = new Size(542, 1);
            pnlHeaderLine.TabIndex = 7;
            // 
            // lblRoomChargesDesc
            // 
            lblRoomChargesDesc.AutoSize = true;
            lblRoomChargesDesc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomChargesDesc.Location = new Point(22, 104);
            lblRoomChargesDesc.Name = "lblRoomChargesDesc";
            lblRoomChargesDesc.Size = new Size(97, 17);
            lblRoomChargesDesc.TabIndex = 8;
            lblRoomChargesDesc.Text = "Room Charges";
            // 
            // lblRoomRateVal
            // 
            lblRoomRateVal.AutoSize = true;
            lblRoomRateVal.Font = new Font("Segoe UI", 9.5F);
            lblRoomRateVal.Location = new Point(285, 104);
            lblRoomRateVal.Name = "lblRoomRateVal";
            lblRoomRateVal.Size = new Size(32, 17);
            lblRoomRateVal.TabIndex = 9;
            lblRoomRateVal.Text = "0.00";
            // 
            // lblRoomQtyVal
            // 
            lblRoomQtyVal.AutoSize = true;
            lblRoomQtyVal.Font = new Font("Segoe UI", 9.5F);
            lblRoomQtyVal.Location = new Point(378, 104);
            lblRoomQtyVal.Name = "lblRoomQtyVal";
            lblRoomQtyVal.Size = new Size(15, 17);
            lblRoomQtyVal.TabIndex = 10;
            lblRoomQtyVal.Text = "0";
            // 
            // lblRoomAmountVal
            // 
            lblRoomAmountVal.AutoSize = true;
            lblRoomAmountVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomAmountVal.Location = new Point(465, 104);
            lblRoomAmountVal.Name = "lblRoomAmountVal";
            lblRoomAmountVal.Size = new Size(33, 17);
            lblRoomAmountVal.TabIndex = 11;
            lblRoomAmountVal.Text = "0.00";
            // 
            // lblOtherChargesDesc
            // 
            lblOtherChargesDesc.AutoSize = true;
            lblOtherChargesDesc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOtherChargesDesc.Location = new Point(22, 142);
            lblOtherChargesDesc.Name = "lblOtherChargesDesc";
            lblOtherChargesDesc.Size = new Size(96, 17);
            lblOtherChargesDesc.TabIndex = 12;
            lblOtherChargesDesc.Text = "Other Charges";
            // 
            // lblOtherChargesHint
            // 
            lblOtherChargesHint.AutoSize = true;
            lblOtherChargesHint.Font = new Font("Segoe UI", 8F);
            lblOtherChargesHint.ForeColor = Color.FromArgb(95, 102, 114);
            lblOtherChargesHint.Location = new Point(22, 164);
            lblOtherChargesHint.Name = "lblOtherChargesHint";
            lblOtherChargesHint.Size = new Size(139, 13);
            lblOtherChargesHint.TabIndex = 13;
            lblOtherChargesHint.Text = "(Food, laundry, extra pillow)";
            // 
            // lblOtherRateVal
            // 
            lblOtherRateVal.AutoSize = true;
            lblOtherRateVal.Font = new Font("Segoe UI", 9.5F);
            lblOtherRateVal.Location = new Point(285, 142);
            lblOtherRateVal.Name = "lblOtherRateVal";
            lblOtherRateVal.Size = new Size(32, 17);
            lblOtherRateVal.TabIndex = 14;
            lblOtherRateVal.Text = "0.00";
            // 
            // lblOtherQtyVal
            // 
            lblOtherQtyVal.AutoSize = true;
            lblOtherQtyVal.Font = new Font("Segoe UI", 9.5F);
            lblOtherQtyVal.Location = new Point(378, 142);
            lblOtherQtyVal.Name = "lblOtherQtyVal";
            lblOtherQtyVal.Size = new Size(15, 17);
            lblOtherQtyVal.TabIndex = 15;
            lblOtherQtyVal.Text = "0";
            // 
            // lblOtherAmountVal
            // 
            lblOtherAmountVal.AutoSize = true;
            lblOtherAmountVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOtherAmountVal.Location = new Point(465, 142);
            lblOtherAmountVal.Name = "lblOtherAmountVal";
            lblOtherAmountVal.Size = new Size(33, 17);
            lblOtherAmountVal.TabIndex = 16;
            lblOtherAmountVal.Text = "0.00";
            // 
            // lblFeeCreditDesc
            // 
            lblFeeCreditDesc.AutoSize = true;
            lblFeeCreditDesc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFeeCreditDesc.ForeColor = Color.FromArgb(46, 125, 50);
            lblFeeCreditDesc.Location = new Point(22, 198);
            lblFeeCreditDesc.Name = "lblFeeCreditDesc";
            lblFeeCreditDesc.Size = new Size(136, 17);
            lblFeeCreditDesc.TabIndex = 17;
            lblFeeCreditDesc.Text = "Reservation Fee Less";
            // 
            // lblFeeCreditHint
            // 
            lblFeeCreditHint.AutoSize = true;
            lblFeeCreditHint.Font = new Font("Segoe UI", 8F);
            lblFeeCreditHint.ForeColor = Color.FromArgb(46, 125, 50);
            lblFeeCreditHint.Location = new Point(22, 220);
            lblFeeCreditHint.Name = "lblFeeCreditHint";
            lblFeeCreditHint.Size = new Size(286, 13);
            lblFeeCreditHint.TabIndex = 18;
            lblFeeCreditHint.Text = "(₱1,000.00 reservation fee already deducted from total)";
            // 
            // lblFeeCreditAmountVal
            // 
            lblFeeCreditAmountVal.AutoSize = true;
            lblFeeCreditAmountVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFeeCreditAmountVal.ForeColor = Color.FromArgb(46, 125, 50);
            lblFeeCreditAmountVal.Location = new Point(455, 198);
            lblFeeCreditAmountVal.Name = "lblFeeCreditAmountVal";
            lblFeeCreditAmountVal.Size = new Size(63, 17);
            lblFeeCreditAmountVal.TabIndex = 19;
            lblFeeCreditAmountVal.Text = "-1,000.00";
            // 
            // pnlTotalLine
            // 
            pnlTotalLine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTotalLine.BackColor = Color.FromArgb(20, 26, 40);
            pnlTotalLine.Location = new Point(22, 256);
            pnlTotalLine.Name = "pnlTotalLine";
            pnlTotalLine.Size = new Size(542, 2);
            pnlTotalLine.TabIndex = 20;
            // 
            // lblBalanceDueCaption
            // 
            lblBalanceDueCaption.AutoSize = true;
            lblBalanceDueCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBalanceDueCaption.ForeColor = Color.FromArgb(20, 26, 40);
            lblBalanceDueCaption.Location = new Point(22, 274);
            lblBalanceDueCaption.Name = "lblBalanceDueCaption";
            lblBalanceDueCaption.Size = new Size(109, 21);
            lblBalanceDueCaption.TabIndex = 21;
            lblBalanceDueCaption.Text = "Balance Due:";
            // 
            // lblBalanceDue
            // 
            lblBalanceDue.AutoSize = true;
            lblBalanceDue.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBalanceDue.ForeColor = Color.FromArgb(198, 40, 40);
            lblBalanceDue.Location = new Point(410, 272);
            lblBalanceDue.Name = "lblBalanceDue";
            lblBalanceDue.Size = new Size(88, 25);
            lblBalanceDue.TabIndex = 22;
            lblBalanceDue.Text = "PHP 0.00";
            // 
            // lblFeeNoteLine
            // 
            lblFeeNoteLine.AutoSize = true;
            lblFeeNoteLine.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblFeeNoteLine.ForeColor = Color.FromArgb(46, 125, 50);
            lblFeeNoteLine.Location = new Point(22, 314);
            lblFeeNoteLine.MaximumSize = new Size(542, 0);
            lblFeeNoteLine.Name = "lblFeeNoteLine";
            lblFeeNoteLine.Size = new Size(361, 15);
            lblFeeNoteLine.TabIndex = 23;
            lblFeeNoteLine.Text = "Note: ₱1,000.00 reservation fee is already minus from the total.";
            // 
            // BillingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(240, 242, 246);
            ClientSize = new Size(1100, 636);
            Controls.Add(pnlRightCol);
            Controls.Add(pnlLeftCol);
            Controls.Add(pnlTopBar);
            Name = "BillingForm";
            Text = "Billing and Payment";
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            pnlLeftCol.ResumeLayout(false);
            pnlLeftCol.PerformLayout();
            pnlStayMeta.ResumeLayout(false);
            pnlStayMeta.PerformLayout();
            pnlRightCol.ResumeLayout(false);
            pnlRightCol.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTopBar;
        private Label lblTitle;
        private Label lblSubtitle;

        private Panel pnlLeftCol;
        private Label lblSearchSection;
        private TextBox txtGuestSearch;
        private Button btnSearchGuest;
        private ComboBox cmbActiveStays;
        private Panel pnlStayMeta;
        private Label lblResIdValue;
        private Label lblStatusValue;
        private Label lblGuestValue;
        private Label lblRoomValue;
        private Label lblStayValue;
        private Label lblCheckInValue;
        private Label lblCheckOutValue;

        private Label lblPaySection;
        private Label lblPMethod;
        private ComboBox cmbPaymentMethod;
        private Label lblAmountDueCaption;
        private Label lblAmountDueValue;
        private Label lblAmountReceivedCaption;
        private TextBox txtPaymentAmount;
        private Label lblChangeCaption;
        private Label lblChangeValue;
        private Button btnPay;

        private Panel pnlRightCol;
        private Label lblFolioSection;
        private Button btnAddFoodLaundry;
        private Label lblColDesc;
        private Label lblColRate;
        private Label lblColQty;
        private Label lblColAmount;
        private Panel pnlHeaderLine;
        private Label lblRoomChargesDesc;
        private Label lblRoomRateVal;
        private Label lblRoomQtyVal;
        private Label lblRoomAmountVal;
        private Label lblOtherChargesDesc;
        private Label lblOtherChargesHint;
        private Label lblOtherRateVal;
        private Label lblOtherQtyVal;
        private Label lblOtherAmountVal;
        private Label lblFeeCreditDesc;
        private Label lblFeeCreditHint;
        private Label lblFeeCreditAmountVal;
        private Panel pnlTotalLine;
        private Label lblBalanceDueCaption;
        private Label lblBalanceDue;
        private Label lblFeeNoteLine;

        private sealed partial class PrintableReceiptWindow : Form
        {
            private System.ComponentModel.IContainer components = null;

            private Panel pnlReceiptHeader;
            private Label lblReceiptTitle;
            private Label lblReceiptSubtitle;
            private TextBox txtReceiptBody;
            private Button btnPrintReceipt;
            private Button btnCloseReceipt;

            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null))
                {
                    components.Dispose();
                }
                base.Dispose(disposing);
            }

            private void InitializeComponent()
            {
                pnlReceiptHeader = new Panel();
                lblReceiptTitle = new Label();
                lblReceiptSubtitle = new Label();
                txtReceiptBody = new TextBox();
                btnPrintReceipt = new Button();
                btnCloseReceipt = new Button();

                pnlReceiptHeader.SuspendLayout();
                SuspendLayout();

                pnlReceiptHeader.BackColor = Color.FromArgb(20, 26, 40);
                pnlReceiptHeader.Controls.Add(lblReceiptTitle);
                pnlReceiptHeader.Controls.Add(lblReceiptSubtitle);
                pnlReceiptHeader.Dock = DockStyle.Top;
                pnlReceiptHeader.Location = new Point(0, 0);
                pnlReceiptHeader.Name = "pnlReceiptHeader";
                pnlReceiptHeader.Size = new Size(460, 62);

                lblReceiptTitle.AutoSize = true;
                lblReceiptTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
                lblReceiptTitle.ForeColor = Color.White;
                lblReceiptTitle.Location = new Point(18, 10);
                lblReceiptTitle.Name = "lblReceiptTitle";
                lblReceiptTitle.Text = "INNOVASTAY — OFFICIAL RECEIPT";

                lblReceiptSubtitle.AutoSize = true;
                lblReceiptSubtitle.Font = new Font("Segoe UI", 8.75F);
                lblReceiptSubtitle.ForeColor = Color.FromArgb(215, 210, 175);
                lblReceiptSubtitle.Location = new Point(18, 36);
                lblReceiptSubtitle.Name = "lblReceiptSubtitle";
                lblReceiptSubtitle.Text = "Billing & Settlement Receipt";

                txtReceiptBody.BackColor = Color.FromArgb(250, 250, 246);
                txtReceiptBody.BorderStyle = BorderStyle.FixedSingle;
                txtReceiptBody.Font = new Font("Consolas", 9.5F);
                txtReceiptBody.ForeColor = Color.FromArgb(20, 26, 40);
                txtReceiptBody.Location = new Point(18, 76);
                txtReceiptBody.Multiline = true;
                txtReceiptBody.Name = "txtReceiptBody";
                txtReceiptBody.ReadOnly = true;
                txtReceiptBody.ScrollBars = ScrollBars.Vertical;
                txtReceiptBody.Size = new Size(422, 308);

                btnPrintReceipt.BackColor = Color.FromArgb(46, 125, 50);
                btnPrintReceipt.Cursor = Cursors.Hand;
                btnPrintReceipt.FlatAppearance.BorderSize = 0;
                btnPrintReceipt.FlatStyle = FlatStyle.Flat;
                btnPrintReceipt.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
                btnPrintReceipt.ForeColor = Color.White;
                btnPrintReceipt.Location = new Point(214, 396);
                btnPrintReceipt.Name = "btnPrintReceipt";
                btnPrintReceipt.Size = new Size(134, 36);
                btnPrintReceipt.Text = "Print Receipt";
                btnPrintReceipt.UseVisualStyleBackColor = false;

                btnCloseReceipt.BackColor = Color.FromArgb(238, 236, 203);
                btnCloseReceipt.Cursor = Cursors.Hand;
                btnCloseReceipt.FlatAppearance.BorderSize = 0;
                btnCloseReceipt.FlatStyle = FlatStyle.Flat;
                btnCloseReceipt.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
                btnCloseReceipt.ForeColor = Color.FromArgb(20, 26, 40);
                btnCloseReceipt.Location = new Point(356, 396);
                btnCloseReceipt.Name = "btnCloseReceipt";
                btnCloseReceipt.Size = new Size(84, 36);
                btnCloseReceipt.Text = "Close";
                btnCloseReceipt.UseVisualStyleBackColor = false;

                AcceptButton = btnPrintReceipt;
                AutoScaleDimensions = new SizeF(7F, 15F);
                AutoScaleMode = AutoScaleMode.Font;
                BackColor = Color.White;
                CancelButton = btnCloseReceipt;
                ClientSize = new Size(460, 446);
                Controls.Add(pnlReceiptHeader);
                Controls.Add(txtReceiptBody);
                Controls.Add(btnPrintReceipt);
                Controls.Add(btnCloseReceipt);
                Font = new Font("Segoe UI", 9F);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                Name = "PrintableReceiptWindow";
                StartPosition = FormStartPosition.CenterParent;
                Text = "Payment Receipt";

                pnlReceiptHeader.ResumeLayout(false);
                pnlReceiptHeader.PerformLayout();
                ResumeLayout(false);
            }
        }

        private sealed partial class CashlessPaymentWindow : Form
        {
            private System.ComponentModel.IContainer components = null;

            private Panel pnlTop;
            private Label lblHead;
            private Label lblSub;
            private Label lblAmt;
            private PictureBox pbQr;
            private Label lblRef;
            private TextBox txtRef;
            private Button btnConfirm;
            private Button btnCancel;

            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null))
                {
                    components.Dispose();
                }
                base.Dispose(disposing);
            }

            private void InitializeComponent()
            {
                pnlTop = new Panel();
                lblHead = new Label();
                lblSub = new Label();
                lblAmt = new Label();
                pbQr = new PictureBox();
                lblRef = new Label();
                txtRef = new TextBox();
                btnConfirm = new Button();
                btnCancel = new Button();

                pnlTop.SuspendLayout();
                ((System.ComponentModel.ISupportInitialize)pbQr).BeginInit();
                SuspendLayout();

                pnlTop.BackColor = Color.FromArgb(20, 26, 40);
                pnlTop.Controls.Add(lblHead);
                pnlTop.Controls.Add(lblSub);
                pnlTop.Dock = DockStyle.Top;
                pnlTop.Location = new Point(0, 0);
                pnlTop.Name = "pnlTop";
                pnlTop.Size = new Size(420, 62);

                lblHead.AutoSize = true;
                lblHead.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
                lblHead.ForeColor = Color.White;
                lblHead.Location = new Point(18, 10);
                lblHead.Name = "lblHead";
                lblHead.Text = "QR Payment";

                lblSub.AutoSize = true;
                lblSub.Font = new Font("Segoe UI", 8.75F);
                lblSub.ForeColor = Color.FromArgb(215, 210, 175);
                lblSub.Location = new Point(18, 36);
                lblSub.Name = "lblSub";
                lblSub.Text = "Guest • Booking";

                lblAmt.AutoSize = true;
                lblAmt.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                lblAmt.ForeColor = Color.FromArgb(46, 125, 50);
                lblAmt.Location = new Point(22, 74);
                lblAmt.Name = "lblAmt";
                lblAmt.Text = "Amount to Pay: PHP 0.00";

                pbQr.BorderStyle = BorderStyle.FixedSingle;
                pbQr.Location = new Point(125, 104);
                pbQr.Name = "pbQr";
                pbQr.Size = new Size(150, 150);
                pbQr.SizeMode = PictureBoxSizeMode.Zoom;

                lblRef.AutoSize = true;
                lblRef.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
                lblRef.ForeColor = Color.FromArgb(20, 26, 40);
                lblRef.Location = new Point(22, 270);
                lblRef.Name = "lblRef";
                lblRef.Text = "Reference ID *:";

                txtRef.Font = new Font("Segoe UI", 9.5F);
                txtRef.Location = new Point(22, 294);
                txtRef.Name = "txtRef";
                txtRef.Size = new Size(360, 28);

                btnConfirm.BackColor = Color.FromArgb(46, 125, 50);
                btnConfirm.Cursor = Cursors.Hand;
                btnConfirm.FlatAppearance.BorderSize = 0;
                btnConfirm.FlatStyle = FlatStyle.Flat;
                btnConfirm.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
                btnConfirm.ForeColor = Color.White;
                btnConfirm.Location = new Point(150, 340);
                btnConfirm.Name = "btnConfirm";
                btnConfirm.Size = new Size(145, 36);
                btnConfirm.Text = "Confirm Payment";
                btnConfirm.UseVisualStyleBackColor = false;

                btnCancel.BackColor = Color.White;
                btnCancel.Cursor = Cursors.Hand;
                btnCancel.FlatAppearance.BorderSize = 0;
                btnCancel.FlatStyle = FlatStyle.Flat;
                btnCancel.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
                btnCancel.ForeColor = Color.FromArgb(20, 26, 40);
                btnCancel.Location = new Point(302, 340);
                btnCancel.Name = "btnCancel";
                btnCancel.Size = new Size(80, 36);
                btnCancel.Text = "Cancel";
                btnCancel.UseVisualStyleBackColor = false;

                AcceptButton = btnConfirm;
                AutoScaleDimensions = new SizeF(7F, 15F);
                AutoScaleMode = AutoScaleMode.Font;
                BackColor = Color.White;
                CancelButton = btnCancel;
                ClientSize = new Size(404, 391);
                Controls.Add(pnlTop);
                Controls.Add(lblAmt);
                Controls.Add(pbQr);
                Controls.Add(lblRef);
                Controls.Add(txtRef);
                Controls.Add(btnConfirm);
                Controls.Add(btnCancel);
                Font = new Font("Segoe UI", 9F);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                Name = "CashlessPaymentWindow";
                StartPosition = FormStartPosition.CenterParent;
                Text = "InnovaStay - QR Payment";

                pnlTop.ResumeLayout(false);
                pnlTop.PerformLayout();
                ((System.ComponentModel.ISupportInitialize)pbQr).EndInit();
                ResumeLayout(false);
                PerformLayout();
            }
        }

        private sealed partial class AddExtraChargeWindow : Form
        {
            private System.ComponentModel.IContainer components = null;

            private Label lblItem;
            private ComboBox cmbPreset;
            private Label lblAmount;
            private TextBox txtAmount;
            private Button btnSave;
            private Button btnCancel;

            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null))
                {
                    components.Dispose();
                }
                base.Dispose(disposing);
            }

            private void InitializeComponent()
            {
                lblItem = new Label();
                cmbPreset = new ComboBox();
                lblAmount = new Label();
                txtAmount = new TextBox();
                btnSave = new Button();
                btnCancel = new Button();

                SuspendLayout();

                lblItem.AutoSize = true;
                lblItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                lblItem.Location = new Point(20, 26);
                lblItem.Name = "lblItem";
                lblItem.Text = "Item / Service:";

                cmbPreset.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbPreset.Font = new Font("Segoe UI", 9.5F);
                cmbPreset.Items.AddRange(new object[]
                {
                    "Breakfast / Meal",
                    "Room Service Food",
                    "Laundry & Pressing",
                    "Express Laundry",
                    "Extra Pillow"
                });
                cmbPreset.Location = new Point(130, 23);
                cmbPreset.Name = "cmbPreset";
                cmbPreset.SelectedIndex = 0;
                cmbPreset.Size = new Size(250, 24);

                lblAmount.AutoSize = true;
                lblAmount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                lblAmount.Location = new Point(20, 68);
                lblAmount.Name = "lblAmount";
                lblAmount.Text = "Amount (PHP):";

                txtAmount.Font = new Font("Segoe UI", 9.5F);
                txtAmount.Location = new Point(130, 65);
                txtAmount.Name = "txtAmount";
                txtAmount.Size = new Size(150, 24);
                txtAmount.Text = "250.00";

                btnSave.BackColor = Color.FromArgb(20, 26, 40);
                btnSave.Cursor = Cursors.Hand;
                btnSave.FlatAppearance.BorderSize = 0;
                btnSave.FlatStyle = FlatStyle.Flat;
                btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                btnSave.ForeColor = Color.White;
                btnSave.Location = new Point(130, 118);
                btnSave.Name = "btnSave";
                btnSave.Size = new Size(145, 36);
                btnSave.Text = "Add to Balance";
                btnSave.UseVisualStyleBackColor = false;

                btnCancel.BackColor = Color.White;
                btnCancel.Cursor = Cursors.Hand;
                btnCancel.FlatAppearance.BorderSize = 0;
                btnCancel.FlatStyle = FlatStyle.Flat;
                btnCancel.Font = new Font("Segoe UI", 9F);
                btnCancel.ForeColor = Color.FromArgb(20, 26, 40);
                btnCancel.Location = new Point(285, 118);
                btnCancel.Name = "btnCancel";
                btnCancel.Size = new Size(95, 36);
                btnCancel.Text = "Cancel";
                btnCancel.UseVisualStyleBackColor = false;

                AcceptButton = btnSave;
                AutoScaleDimensions = new SizeF(7F, 15F);
                AutoScaleMode = AutoScaleMode.Font;
                BackColor = Color.White;
                CancelButton = btnCancel;
                ClientSize = new Size(404, 201);
                Controls.Add(lblItem);
                Controls.Add(cmbPreset);
                Controls.Add(lblAmount);
                Controls.Add(txtAmount);
                Controls.Add(btnSave);
                Controls.Add(btnCancel);
                Font = new Font("Segoe UI", 9F);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                Name = "AddExtraChargeWindow";
                StartPosition = FormStartPosition.CenterParent;
                Text = "Add Food / Laundry";

                ResumeLayout(false);
                PerformLayout();
            }
        }
    }
}