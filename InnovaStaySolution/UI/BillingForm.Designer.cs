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
            lblTitle = new System.Windows.Forms.Label();
            grpSelectGuest = new System.Windows.Forms.GroupBox();
            txtGuestSearch = new System.Windows.Forms.TextBox();
            btnSearchGuest = new System.Windows.Forms.Button();
            lblSearchHint = new System.Windows.Forms.Label();
            cmbActiveStays = new System.Windows.Forms.ComboBox();
            lblResIdCaption = new System.Windows.Forms.Label();
            lblResIdValue = new System.Windows.Forms.Label();
            lblGuestCaption = new System.Windows.Forms.Label();
            lblGuestValue = new System.Windows.Forms.Label();
            lblRoomCaption = new System.Windows.Forms.Label();
            lblRoomValue = new System.Windows.Forms.Label();
            lblStayCaption = new System.Windows.Forms.Label();
            lblStayValue = new System.Windows.Forms.Label();
            lblCheckInCaption = new System.Windows.Forms.Label();
            lblCheckInValue = new System.Windows.Forms.Label();
            lblCheckOutCaption = new System.Windows.Forms.Label();
            lblCheckOutValue = new System.Windows.Forms.Label();
            lblStatusCaption = new System.Windows.Forms.Label();
            lblStatusValue = new System.Windows.Forms.Label();

            grpCharges = new System.Windows.Forms.GroupBox();
            grpFinalBill = new System.Windows.Forms.GroupBox();
            lblColDesc = new System.Windows.Forms.Label();
            lblColRate = new System.Windows.Forms.Label();
            lblColQty = new System.Windows.Forms.Label();
            lblColAmount = new System.Windows.Forms.Label();
            lblRoomChargesDesc = new System.Windows.Forms.Label();
            lblRoomRateVal = new System.Windows.Forms.Label();
            lblRoomQtyVal = new System.Windows.Forms.Label();
            lblRoomAmountVal = new System.Windows.Forms.Label();
            lblOtherChargesDesc = new System.Windows.Forms.Label();
            lblOtherChargesHint = new System.Windows.Forms.Label();
            lblOtherRateVal = new System.Windows.Forms.Label();
            lblOtherQtyVal = new System.Windows.Forms.Label();
            lblOtherAmountVal = new System.Windows.Forms.Label();
            pnlBillDivider = new System.Windows.Forms.Panel();
            lblBalanceDueCaption = new System.Windows.Forms.Label();
            lblBalanceDue = new System.Windows.Forms.Label();
            btnAddFoodLaundry = new System.Windows.Forms.Button();
            btnViewAddOns = new System.Windows.Forms.Button();
            lblFeeStatusLine = new System.Windows.Forms.Label();

            grpPayment = new System.Windows.Forms.GroupBox();
            lblPMethod = new System.Windows.Forms.Label();
            cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            lblAmountDueCaption = new System.Windows.Forms.Label();
            lblAmountDueValue = new System.Windows.Forms.Label();
            lblAmountReceivedCaption = new System.Windows.Forms.Label();
            txtPaymentAmount = new System.Windows.Forms.TextBox();
            lblChangeCaption = new System.Windows.Forms.Label();
            lblChangeValue = new System.Windows.Forms.Label();

            btnVerifyFee = new System.Windows.Forms.Button();
            btnPay = new System.Windows.Forms.Button();
            btnClose = new System.Windows.Forms.Button();

            grpSelectGuest.SuspendLayout();
            grpCharges.SuspendLayout();
            grpFinalBill.SuspendLayout();
            grpPayment.SuspendLayout();
            SuspendLayout();

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            lblTitle.Location = new System.Drawing.Point(24, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(210, 30);
            lblTitle.Text = "Billing and Payment";

            // 
            // grpSelectGuest
            // 
            grpSelectGuest.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            grpSelectGuest.BackColor = System.Drawing.Color.FromArgb(247, 248, 251);
            grpSelectGuest.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            grpSelectGuest.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            grpSelectGuest.Location = new System.Drawing.Point(24, 54);
            grpSelectGuest.Name = "grpSelectGuest";
            grpSelectGuest.Size = new System.Drawing.Size(1052, 148);
            grpSelectGuest.TabStop = false;
            grpSelectGuest.Text = "Select Guest";

            txtGuestSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            txtGuestSearch.Location = new System.Drawing.Point(150, 26);
            txtGuestSearch.Name = "txtGuestSearch";
            txtGuestSearch.Size = new System.Drawing.Size(370, 24);

            btnSearchGuest.BackColor = System.Drawing.Color.FromArgb(20, 26, 40);
            btnSearchGuest.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSearchGuest.FlatAppearance.BorderSize = 0;
            btnSearchGuest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSearchGuest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSearchGuest.ForeColor = System.Drawing.Color.White;
            btnSearchGuest.Location = new System.Drawing.Point(528, 25);
            btnSearchGuest.Name = "btnSearchGuest";
            btnSearchGuest.Size = new System.Drawing.Size(105, 26);
            btnSearchGuest.Text = "Search Guest";
            btnSearchGuest.UseVisualStyleBackColor = false;

            lblSearchHint.AutoSize = true;
            lblSearchHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblSearchHint.ForeColor = System.Drawing.Color.FromArgb(95, 102, 114);
            lblSearchHint.Location = new System.Drawing.Point(642, 30);
            lblSearchHint.Text = "Search guest name or booking ID (e.g. #4004)";

            cmbActiveStays.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbActiveStays.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            cmbActiveStays.Location = new System.Drawing.Point(150, 56);
            cmbActiveStays.Name = "cmbActiveStays";
            cmbActiveStays.Size = new System.Drawing.Size(483, 23);
            cmbActiveStays.SelectedIndexChanged += cmbActiveStays_SelectedIndexChanged;

            // Row 1: Reservation ID | Guest name | Room | Stay
            lblResIdCaption.AutoSize = true;
            lblResIdCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblResIdCaption.Location = new System.Drawing.Point(24, 92);
            lblResIdCaption.Text = "Reservation ID:";

            lblResIdValue.AutoSize = true;
            lblResIdValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblResIdValue.Location = new System.Drawing.Point(130, 92);
            lblResIdValue.Text = "-";

            lblGuestCaption.AutoSize = true;
            lblGuestCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblGuestCaption.Location = new System.Drawing.Point(260, 92);
            lblGuestCaption.Text = "Guest name:";

            lblGuestValue.AutoSize = true;
            lblGuestValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblGuestValue.Location = new System.Drawing.Point(350, 92);
            lblGuestValue.Text = "-";

            lblRoomCaption.AutoSize = true;
            lblRoomCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblRoomCaption.Location = new System.Drawing.Point(610, 92);
            lblRoomCaption.Text = "Room:";

            lblRoomValue.AutoSize = true;
            lblRoomValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblRoomValue.Location = new System.Drawing.Point(665, 92);
            lblRoomValue.Text = "-";

            lblStayCaption.AutoSize = true;
            lblStayCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblStayCaption.Location = new System.Drawing.Point(835, 92);
            lblStayCaption.Text = "Stay:";

            lblStayValue.AutoSize = true;
            lblStayValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblStayValue.Location = new System.Drawing.Point(880, 92);
            lblStayValue.Text = "0 night(s)";

            // Row 2: Check-In | Check-Out | Status
            lblCheckInCaption.AutoSize = true;
            lblCheckInCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblCheckInCaption.Location = new System.Drawing.Point(24, 120);
            lblCheckInCaption.Text = "Check-In:";

            lblCheckInValue.AutoSize = true;
            lblCheckInValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblCheckInValue.Location = new System.Drawing.Point(130, 120);
            lblCheckInValue.Text = "-";

            lblCheckOutCaption.AutoSize = true;
            lblCheckOutCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblCheckOutCaption.Location = new System.Drawing.Point(350, 120);
            lblCheckOutCaption.Text = "Check-Out:";

            lblCheckOutValue.AutoSize = true;
            lblCheckOutValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblCheckOutValue.Location = new System.Drawing.Point(435, 120);
            lblCheckOutValue.Text = "-";

            lblStatusCaption.AutoSize = true;
            lblStatusCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblStatusCaption.Location = new System.Drawing.Point(665, 120);
            lblStatusCaption.Text = "Status:";

            lblStatusValue.AutoSize = true;
            lblStatusValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblStatusValue.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            lblStatusValue.Location = new System.Drawing.Point(720, 120);
            lblStatusValue.Text = "-";

            grpSelectGuest.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                txtGuestSearch, btnSearchGuest, lblSearchHint, cmbActiveStays,
                lblResIdCaption, lblResIdValue, lblGuestCaption, lblGuestValue,
                lblRoomCaption, lblRoomValue, lblStayCaption, lblStayValue,
                lblCheckInCaption, lblCheckInValue, lblCheckOutCaption, lblCheckOutValue,
                lblStatusCaption, lblStatusValue
            });

            // 
            // grpCharges
            // 
            grpCharges.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            grpCharges.BackColor = System.Drawing.Color.FromArgb(247, 248, 251);
            grpCharges.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            grpCharges.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            grpCharges.Location = new System.Drawing.Point(24, 212);
            grpCharges.Name = "grpCharges";
            grpCharges.Size = new System.Drawing.Size(1052, 245);
            grpCharges.TabStop = false;
            grpCharges.Text = "Charges";

            // 
            // grpFinalBill
            // 
            grpFinalBill.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            grpFinalBill.BackColor = System.Drawing.Color.White;
            grpFinalBill.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            grpFinalBill.Location = new System.Drawing.Point(16, 22);
            grpFinalBill.Name = "grpFinalBill";
            grpFinalBill.Size = new System.Drawing.Size(1020, 172);
            grpFinalBill.TabStop = false;
            grpFinalBill.Text = "Final Bill";

            lblColDesc.AutoSize = true;
            lblColDesc.Location = new System.Drawing.Point(24, 26);
            lblColDesc.Text = "Description";

            lblColRate.AutoSize = true;
            lblColRate.Location = new System.Drawing.Point(560, 26);
            lblColRate.Text = "Rate (PHP)";

            lblColQty.AutoSize = true;
            lblColQty.Location = new System.Drawing.Point(730, 26);
            lblColQty.Text = "Qty";

            lblColAmount.AutoSize = true;
            lblColAmount.Location = new System.Drawing.Point(890, 26);
            lblColAmount.Text = "Amount (PHP)";

            lblRoomChargesDesc.AutoSize = true;
            lblRoomChargesDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblRoomChargesDesc.Location = new System.Drawing.Point(24, 58);
            lblRoomChargesDesc.Text = "Room Charges";

            lblRoomRateVal.AutoSize = true;
            lblRoomRateVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblRoomRateVal.Location = new System.Drawing.Point(565, 58);
            lblRoomRateVal.Text = "0.00";

            lblRoomQtyVal.AutoSize = true;
            lblRoomQtyVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblRoomQtyVal.Location = new System.Drawing.Point(738, 58);
            lblRoomQtyVal.Text = "0";

            lblRoomAmountVal.AutoSize = true;
            lblRoomAmountVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblRoomAmountVal.Location = new System.Drawing.Point(905, 58);
            lblRoomAmountVal.Text = "0.00";

            lblOtherChargesDesc.AutoSize = true;
            lblOtherChargesDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblOtherChargesDesc.Location = new System.Drawing.Point(24, 90);
            lblOtherChargesDesc.Text = "Other Charges";

            lblOtherChargesHint.AutoSize = true;
            lblOtherChargesHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            lblOtherChargesHint.ForeColor = System.Drawing.Color.FromArgb(95, 102, 114);
            lblOtherChargesHint.Location = new System.Drawing.Point(145, 91);
            lblOtherChargesHint.Text = "(Extra bed, food, laundry, late check-out, etc.)";

            lblOtherRateVal.AutoSize = true;
            lblOtherRateVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblOtherRateVal.Location = new System.Drawing.Point(565, 90);
            lblOtherRateVal.Text = "0.00";

            lblOtherQtyVal.AutoSize = true;
            lblOtherQtyVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblOtherQtyVal.Location = new System.Drawing.Point(738, 90);
            lblOtherQtyVal.Text = "0";

            lblOtherAmountVal.AutoSize = true;
            lblOtherAmountVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblOtherAmountVal.Location = new System.Drawing.Point(905, 90);
            lblOtherAmountVal.Text = "0.00";

            pnlBillDivider.BackColor = System.Drawing.Color.FromArgb(215, 220, 228);
            pnlBillDivider.Location = new System.Drawing.Point(24, 122);
            pnlBillDivider.Size = new System.Drawing.Size(965, 1);

            lblBalanceDueCaption.AutoSize = true;
            lblBalanceDueCaption.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblBalanceDueCaption.Location = new System.Drawing.Point(24, 134);
            lblBalanceDueCaption.Text = "Balance Due:";

            lblBalanceDue.AutoSize = true;
            lblBalanceDue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblBalanceDue.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            lblBalanceDue.Location = new System.Drawing.Point(870, 132);
            lblBalanceDue.Text = "PHP 0.00";

            grpFinalBill.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblColDesc, lblColRate, lblColQty, lblColAmount,
                lblRoomChargesDesc, lblRoomRateVal, lblRoomQtyVal, lblRoomAmountVal,
                lblOtherChargesDesc, lblOtherChargesHint, lblOtherRateVal, lblOtherQtyVal, lblOtherAmountVal,
                pnlBillDivider, lblBalanceDueCaption, lblBalanceDue
            });

            btnAddFoodLaundry.BackColor = System.Drawing.Color.FromArgb(20, 26, 40);
            btnAddFoodLaundry.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAddFoodLaundry.FlatAppearance.BorderSize = 0;
            btnAddFoodLaundry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAddFoodLaundry.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            btnAddFoodLaundry.ForeColor = System.Drawing.Color.White;
            btnAddFoodLaundry.Location = new System.Drawing.Point(16, 202);
            btnAddFoodLaundry.Name = "btnAddFoodLaundry";
            btnAddFoodLaundry.Size = new System.Drawing.Size(130, 30);
            btnAddFoodLaundry.Text = "+ Food / Laundry";
            btnAddFoodLaundry.UseVisualStyleBackColor = false;

            btnViewAddOns.BackColor = System.Drawing.Color.FromArgb(238, 236, 203);
            btnViewAddOns.Cursor = System.Windows.Forms.Cursors.Hand;
            btnViewAddOns.FlatAppearance.BorderSize = 0;
            btnViewAddOns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnViewAddOns.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            btnViewAddOns.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            btnViewAddOns.Location = new System.Drawing.Point(156, 202);
            btnViewAddOns.Name = "btnViewAddOns";
            btnViewAddOns.Size = new System.Drawing.Size(110, 30);
            btnViewAddOns.Text = "View Add-ons";
            btnViewAddOns.UseVisualStyleBackColor = false;

            lblFeeStatusLine.AutoSize = true;
            lblFeeStatusLine.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            lblFeeStatusLine.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            lblFeeStatusLine.Location = new System.Drawing.Point(282, 209);
            lblFeeStatusLine.Text = "Fee: PHP 1,000.00  |  Paid: PHP 0.00  |  Awaiting Verification";

            grpCharges.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                grpFinalBill, btnAddFoodLaundry, btnViewAddOns, lblFeeStatusLine
            });

            // 
            // grpPayment
            // 
            grpPayment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            grpPayment.BackColor = System.Drawing.Color.FromArgb(247, 248, 251);
            grpPayment.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            grpPayment.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            grpPayment.Location = new System.Drawing.Point(24, 468);
            grpPayment.Name = "grpPayment";
            grpPayment.Size = new System.Drawing.Size(1052, 82);
            grpPayment.TabStop = false;
            grpPayment.Text = "Payment";

            lblPMethod.AutoSize = true;
            lblPMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblPMethod.Location = new System.Drawing.Point(24, 38);
            lblPMethod.Text = "Payment Method:";

            cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Credit Card", "Bank Transfer" });
            cmbPaymentMethod.Location = new System.Drawing.Point(135, 35);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new System.Drawing.Size(175, 23);

            lblAmountDueCaption.AutoSize = true;
            lblAmountDueCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblAmountDueCaption.Location = new System.Drawing.Point(345, 38);
            lblAmountDueCaption.Text = "Amount Due:";

            lblAmountDueValue.AutoSize = true;
            lblAmountDueValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblAmountDueValue.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            lblAmountDueValue.Location = new System.Drawing.Point(435, 36);
            lblAmountDueValue.Text = "PHP 0.00";

            lblAmountReceivedCaption.AutoSize = true;
            lblAmountReceivedCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblAmountReceivedCaption.Location = new System.Drawing.Point(585, 38);
            lblAmountReceivedCaption.Text = "Amount Received:";

            txtPaymentAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            txtPaymentAmount.Location = new System.Drawing.Point(700, 35);
            txtPaymentAmount.Name = "txtPaymentAmount";
            txtPaymentAmount.Size = new System.Drawing.Size(130, 24);
            txtPaymentAmount.Text = "0.00";

            lblChangeCaption.AutoSize = true;
            lblChangeCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblChangeCaption.Location = new System.Drawing.Point(855, 38);
            lblChangeCaption.Text = "Change:";

            lblChangeValue.AutoSize = true;
            lblChangeValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblChangeValue.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            lblChangeValue.Location = new System.Drawing.Point(915, 36);
            lblChangeValue.Text = "PHP 0.00";

            grpPayment.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblPMethod, cmbPaymentMethod, lblAmountDueCaption, lblAmountDueValue,
                lblAmountReceivedCaption, txtPaymentAmount, lblChangeCaption, lblChangeValue
            });

            // 
            // Bottom Action Buttons
            // 
            btnVerifyFee.BackColor = System.Drawing.Color.FromArgb(184, 172, 102);
            btnVerifyFee.Cursor = System.Windows.Forms.Cursors.Hand;
            btnVerifyFee.FlatAppearance.BorderSize = 0;
            btnVerifyFee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnVerifyFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnVerifyFee.ForeColor = System.Drawing.Color.White;
            btnVerifyFee.Location = new System.Drawing.Point(24, 572);
            btnVerifyFee.Name = "btnVerifyFee";
            btnVerifyFee.Size = new System.Drawing.Size(210, 38);
            btnVerifyFee.Text = "Verify / Record Reservation Fee";
            btnVerifyFee.UseVisualStyleBackColor = false;

            btnPay.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnPay.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            btnPay.Cursor = System.Windows.Forms.Cursors.Hand;
            btnPay.FlatAppearance.BorderSize = 0;
            btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnPay.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnPay.ForeColor = System.Drawing.Color.White;
            btnPay.Location = new System.Drawing.Point(796, 572);
            btnPay.Name = "btnPay";
            btnPay.Size = new System.Drawing.Size(155, 38);
            btnPay.Text = "Confirm Payment";
            btnPay.UseVisualStyleBackColor = false;

            btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnClose.BackColor = System.Drawing.Color.White;
            btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            btnClose.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            btnClose.Location = new System.Drawing.Point(962, 572);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(114, 38);
            btnClose.Text = "Cancel";
            btnClose.UseVisualStyleBackColor = false;

            // 
            // BillingForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(1100, 640);
            Controls.Add(btnClose);
            Controls.Add(btnPay);
            Controls.Add(btnVerifyFee);
            Controls.Add(grpPayment);
            Controls.Add(grpCharges);
            Controls.Add(grpSelectGuest);
            Controls.Add(lblTitle);
            Name = "BillingForm";
            Text = "Billing and Payment";
            grpSelectGuest.ResumeLayout(false);
            grpSelectGuest.PerformLayout();
            grpCharges.ResumeLayout(false);
            grpCharges.PerformLayout();
            grpFinalBill.ResumeLayout(false);
            grpFinalBill.PerformLayout();
            grpPayment.ResumeLayout(false);
            grpPayment.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpSelectGuest;
        private System.Windows.Forms.TextBox txtGuestSearch;
        private System.Windows.Forms.Button btnSearchGuest;
        private System.Windows.Forms.Label lblSearchHint;
        private System.Windows.Forms.ComboBox cmbActiveStays;
        private System.Windows.Forms.Label lblResIdCaption;
        private System.Windows.Forms.Label lblResIdValue;
        private System.Windows.Forms.Label lblGuestCaption;
        private System.Windows.Forms.Label lblGuestValue;
        private System.Windows.Forms.Label lblRoomCaption;
        private System.Windows.Forms.Label lblRoomValue;
        private System.Windows.Forms.Label lblStayCaption;
        private System.Windows.Forms.Label lblStayValue;
        private System.Windows.Forms.Label lblCheckInCaption;
        private System.Windows.Forms.Label lblCheckInValue;
        private System.Windows.Forms.Label lblCheckOutCaption;
        private System.Windows.Forms.Label lblCheckOutValue;
        private System.Windows.Forms.Label lblStatusCaption;
        private System.Windows.Forms.Label lblStatusValue;
        private System.Windows.Forms.GroupBox grpCharges;
        private System.Windows.Forms.GroupBox grpFinalBill;
        private System.Windows.Forms.Label lblColDesc;
        private System.Windows.Forms.Label lblColRate;
        private System.Windows.Forms.Label lblColQty;
        private System.Windows.Forms.Label lblColAmount;
        private System.Windows.Forms.Label lblRoomChargesDesc;
        private System.Windows.Forms.Label lblRoomRateVal;
        private System.Windows.Forms.Label lblRoomQtyVal;
        private System.Windows.Forms.Label lblRoomAmountVal;
        private System.Windows.Forms.Label lblOtherChargesDesc;
        private System.Windows.Forms.Label lblOtherChargesHint;
        private System.Windows.Forms.Label lblOtherRateVal;
        private System.Windows.Forms.Label lblOtherQtyVal;
        private System.Windows.Forms.Label lblOtherAmountVal;
        private System.Windows.Forms.Panel pnlBillDivider;
        private System.Windows.Forms.Label lblBalanceDueCaption;
        private System.Windows.Forms.Label lblBalanceDue;
        private System.Windows.Forms.Button btnAddFoodLaundry;
        private System.Windows.Forms.Button btnViewAddOns;
        private System.Windows.Forms.Label lblFeeStatusLine;
        private System.Windows.Forms.GroupBox grpPayment;
        private System.Windows.Forms.Label lblPMethod;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.Label lblAmountDueCaption;
        private System.Windows.Forms.Label lblAmountDueValue;
        private System.Windows.Forms.Label lblAmountReceivedCaption;
        private System.Windows.Forms.TextBox txtPaymentAmount;
        private System.Windows.Forms.Label lblChangeCaption;
        private System.Windows.Forms.Label lblChangeValue;
        private System.Windows.Forms.Button btnVerifyFee;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Button btnClose;
    }
}