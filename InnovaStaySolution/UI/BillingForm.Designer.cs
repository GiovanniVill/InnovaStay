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
            pnlTopBar = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();

            pnlLeftCol = new System.Windows.Forms.Panel();
            lblSearchSection = new System.Windows.Forms.Label();
            txtGuestSearch = new System.Windows.Forms.TextBox();
            btnSearchGuest = new System.Windows.Forms.Button();
            cmbActiveStays = new System.Windows.Forms.ComboBox();
            pnlStayMeta = new System.Windows.Forms.Panel();
            lblResIdValue = new System.Windows.Forms.Label();
            lblStatusValue = new System.Windows.Forms.Label();
            lblGuestValue = new System.Windows.Forms.Label();
            lblRoomValue = new System.Windows.Forms.Label();
            lblStayValue = new System.Windows.Forms.Label();
            lblCheckInValue = new System.Windows.Forms.Label();
            lblCheckOutValue = new System.Windows.Forms.Label();

            lblPaySection = new System.Windows.Forms.Label();
            lblPMethod = new System.Windows.Forms.Label();
            cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            lblAmountDueCaption = new System.Windows.Forms.Label();
            lblAmountDueValue = new System.Windows.Forms.Label();
            lblAmountReceivedCaption = new System.Windows.Forms.Label();
            txtPaymentAmount = new System.Windows.Forms.TextBox();
            lblChangeCaption = new System.Windows.Forms.Label();
            lblChangeValue = new System.Windows.Forms.Label();
            btnPay = new System.Windows.Forms.Button();

            pnlRightCol = new System.Windows.Forms.Panel();
            lblFolioSection = new System.Windows.Forms.Label();
            btnAddFoodLaundry = new System.Windows.Forms.Button();
            btnViewAddOns = new System.Windows.Forms.Button();

            lblColDesc = new System.Windows.Forms.Label();
            lblColRate = new System.Windows.Forms.Label();
            lblColQty = new System.Windows.Forms.Label();
            lblColAmount = new System.Windows.Forms.Label();
            pnlHeaderLine = new System.Windows.Forms.Panel();

            lblRoomChargesDesc = new System.Windows.Forms.Label();
            lblRoomRateVal = new System.Windows.Forms.Label();
            lblRoomQtyVal = new System.Windows.Forms.Label();
            lblRoomAmountVal = new System.Windows.Forms.Label();

            lblOtherChargesDesc = new System.Windows.Forms.Label();
            lblOtherChargesHint = new System.Windows.Forms.Label();
            lblOtherRateVal = new System.Windows.Forms.Label();
            lblOtherQtyVal = new System.Windows.Forms.Label();
            lblOtherAmountVal = new System.Windows.Forms.Label();

            lblFeeCreditDesc = new System.Windows.Forms.Label();
            lblFeeCreditHint = new System.Windows.Forms.Label();
            lblFeeCreditAmountVal = new System.Windows.Forms.Label();

            pnlTotalLine = new System.Windows.Forms.Panel();
            lblBalanceDueCaption = new System.Windows.Forms.Label();
            lblBalanceDue = new System.Windows.Forms.Label();
            lblFeeNoteLine = new System.Windows.Forms.Label();

            pnlTopBar.SuspendLayout();
            pnlLeftCol.SuspendLayout();
            pnlStayMeta.SuspendLayout();
            pnlRightCol.SuspendLayout();
            SuspendLayout();

            // 
            // pnlTopBar
            // 
            pnlTopBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlTopBar.BackColor = System.Drawing.Color.FromArgb(20, 26, 40);
            pnlTopBar.Location = new System.Drawing.Point(0, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new System.Drawing.Size(1100, 62);

            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(24, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Post-Checkout Billing && Settlement";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(215, 210, 175);
            lblSubtitle.Location = new System.Drawing.Point(25, 36);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "₱1,000.00 reservation fee is automatically deducted from total stay charges";

            pnlTopBar.Controls.AddRange(new System.Windows.Forms.Control[] { lblTitle, lblSubtitle });

            // 
            // pnlLeftCol (Guest Lookup + Payment Settlement)
            // 
            pnlLeftCol.BackColor = System.Drawing.Color.FromArgb(248, 249, 252);
            pnlLeftCol.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlLeftCol.Location = new System.Drawing.Point(24, 80);
            pnlLeftCol.Name = "pnlLeftCol";
            pnlLeftCol.Size = new System.Drawing.Size(450, 536);

            lblSearchSection.AutoSize = true;
            lblSearchSection.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblSearchSection.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            lblSearchSection.Location = new System.Drawing.Point(18, 16);
            lblSearchSection.Text = "1. GUEST && CHECKED-OUT STAY";

            txtGuestSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            txtGuestSearch.Location = new System.Drawing.Point(18, 44);
            txtGuestSearch.Name = "txtGuestSearch";
            txtGuestSearch.PlaceholderText = "Search guest name or room...";
            txtGuestSearch.Size = new System.Drawing.Size(298, 26);

            btnSearchGuest.BackColor = System.Drawing.Color.FromArgb(20, 26, 40);
            btnSearchGuest.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSearchGuest.FlatAppearance.BorderSize = 0;
            btnSearchGuest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSearchGuest.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            btnSearchGuest.ForeColor = System.Drawing.Color.White;
            btnSearchGuest.Location = new System.Drawing.Point(324, 44);
            btnSearchGuest.Name = "btnSearchGuest";
            btnSearchGuest.Size = new System.Drawing.Size(106, 26);
            btnSearchGuest.Text = "Search";
            btnSearchGuest.UseVisualStyleBackColor = false;

            cmbActiveStays.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbActiveStays.Font = new System.Drawing.Font("Segoe UI", 9F);
            cmbActiveStays.Location = new System.Drawing.Point(18, 78);
            cmbActiveStays.Name = "cmbActiveStays";
            cmbActiveStays.Size = new System.Drawing.Size(412, 25);
            cmbActiveStays.SelectedIndexChanged += cmbActiveStays_SelectedIndexChanged;

            pnlStayMeta.BackColor = System.Drawing.Color.White;
            pnlStayMeta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlStayMeta.Location = new System.Drawing.Point(18, 112);
            pnlStayMeta.Name = "pnlStayMeta";
            pnlStayMeta.Size = new System.Drawing.Size(412, 136);

            lblGuestValue.AutoSize = true;
            lblGuestValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblGuestValue.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            lblGuestValue.Location = new System.Drawing.Point(12, 10);
            lblGuestValue.Text = "Guest: -";

            lblStatusValue.AutoSize = true;
            lblStatusValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblStatusValue.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            lblStatusValue.Location = new System.Drawing.Point(260, 11);
            lblStatusValue.Text = "Status: -";

            lblResIdValue.AutoSize = true;
            lblResIdValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblResIdValue.Location = new System.Drawing.Point(12, 36);
            lblResIdValue.Text = "Booking: -";

            lblRoomValue.AutoSize = true;
            lblRoomValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblRoomValue.Location = new System.Drawing.Point(12, 60);
            lblRoomValue.Text = "Room: -";

            lblStayValue.AutoSize = true;
            lblStayValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblStayValue.Location = new System.Drawing.Point(260, 60);
            lblStayValue.Text = "Stay: 0 night(s)";

            lblCheckInValue.AutoSize = true;
            lblCheckInValue.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblCheckInValue.Location = new System.Drawing.Point(12, 86);
            lblCheckInValue.Text = "Check-In: -";

            lblCheckOutValue.AutoSize = true;
            lblCheckOutValue.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblCheckOutValue.Location = new System.Drawing.Point(12, 108);
            lblCheckOutValue.Text = "Check-Out: -";

            pnlStayMeta.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblGuestValue, lblStatusValue, lblResIdValue, lblRoomValue,
                lblStayValue, lblCheckInValue, lblCheckOutValue
            });

            lblPaySection.AutoSize = true;
            lblPaySection.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblPaySection.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            lblPaySection.Location = new System.Drawing.Point(18, 268);
            lblPaySection.Text = "2. PAYMENT SETTLEMENT";

            lblPMethod.AutoSize = true;
            lblPMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblPMethod.Location = new System.Drawing.Point(18, 302);
            lblPMethod.Text = "Method:";

            cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Credit Card", "Bank Transfer" });
            cmbPaymentMethod.Location = new System.Drawing.Point(145, 298);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new System.Drawing.Size(285, 25);

            lblAmountDueCaption.AutoSize = true;
            lblAmountDueCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblAmountDueCaption.Location = new System.Drawing.Point(18, 338);
            lblAmountDueCaption.Text = "Net Amount Due:";

            lblAmountDueValue.AutoSize = true;
            lblAmountDueValue.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblAmountDueValue.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            lblAmountDueValue.Location = new System.Drawing.Point(145, 336);
            lblAmountDueValue.Text = "PHP 0.00";

            lblAmountReceivedCaption.AutoSize = true;
            lblAmountReceivedCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblAmountReceivedCaption.Location = new System.Drawing.Point(18, 374);
            lblAmountReceivedCaption.Text = "Amount Received:";

            txtPaymentAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            txtPaymentAmount.Location = new System.Drawing.Point(145, 370);
            txtPaymentAmount.Name = "txtPaymentAmount";
            txtPaymentAmount.Size = new System.Drawing.Size(285, 26);
            txtPaymentAmount.Text = "0.00";

            lblChangeCaption.AutoSize = true;
            lblChangeCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblChangeCaption.Location = new System.Drawing.Point(18, 412);
            lblChangeCaption.Text = "Change:";

            lblChangeValue.AutoSize = true;
            lblChangeValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblChangeValue.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            lblChangeValue.Location = new System.Drawing.Point(145, 410);
            lblChangeValue.Text = "PHP 0.00";

            btnPay.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            btnPay.Cursor = System.Windows.Forms.Cursors.Hand;
            btnPay.FlatAppearance.BorderSize = 0;
            btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnPay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnPay.ForeColor = System.Drawing.Color.White;
            btnPay.Location = new System.Drawing.Point(18, 456);
            btnPay.Name = "btnPay";
            btnPay.Size = new System.Drawing.Size(412, 44);
            btnPay.Text = "Confirm Payment";
            btnPay.UseVisualStyleBackColor = false;

            pnlLeftCol.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblSearchSection, txtGuestSearch, btnSearchGuest, cmbActiveStays, pnlStayMeta,
                lblPaySection, lblPMethod, cmbPaymentMethod, lblAmountDueCaption, lblAmountDueValue,
                lblAmountReceivedCaption, txtPaymentAmount, lblChangeCaption, lblChangeValue, btnPay
            });

            // 
            // pnlRightCol (Final Folio & Add-ons)
            // 
            pnlRightCol.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlRightCol.BackColor = System.Drawing.Color.White;
            pnlRightCol.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlRightCol.Location = new System.Drawing.Point(490, 80);
            pnlRightCol.Name = "pnlRightCol";
            pnlRightCol.Size = new System.Drawing.Size(586, 536);

            lblFolioSection.AutoSize = true;
            lblFolioSection.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblFolioSection.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            lblFolioSection.Location = new System.Drawing.Point(22, 18);
            lblFolioSection.Text = "FINAL FOLIO && CHARGES";

            btnAddFoodLaundry.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnAddFoodLaundry.BackColor = System.Drawing.Color.FromArgb(20, 26, 40);
            btnAddFoodLaundry.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAddFoodLaundry.FlatAppearance.BorderSize = 0;
            btnAddFoodLaundry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAddFoodLaundry.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            btnAddFoodLaundry.ForeColor = System.Drawing.Color.White;
            btnAddFoodLaundry.Location = new System.Drawing.Point(312, 14);
            btnAddFoodLaundry.Name = "btnAddFoodLaundry";
            btnAddFoodLaundry.Size = new System.Drawing.Size(132, 30);
            btnAddFoodLaundry.Text = "+ Food / Laundry";
            btnAddFoodLaundry.UseVisualStyleBackColor = false;

            btnViewAddOns.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnViewAddOns.BackColor = System.Drawing.Color.FromArgb(238, 236, 203);
            btnViewAddOns.Cursor = System.Windows.Forms.Cursors.Hand;
            btnViewAddOns.FlatAppearance.BorderSize = 0;
            btnViewAddOns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnViewAddOns.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            btnViewAddOns.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            btnViewAddOns.Location = new System.Drawing.Point(452, 14);
            btnViewAddOns.Name = "btnViewAddOns";
            btnViewAddOns.Size = new System.Drawing.Size(112, 30);
            btnViewAddOns.Text = "View Add-ons";
            btnViewAddOns.UseVisualStyleBackColor = false;

            lblColDesc.AutoSize = true;
            lblColDesc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblColDesc.Location = new System.Drawing.Point(22, 62);
            lblColDesc.Text = "Description";

            lblColRate.AutoSize = true;
            lblColRate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblColRate.Location = new System.Drawing.Point(285, 62);
            lblColRate.Text = "Rate";

            lblColQty.AutoSize = true;
            lblColQty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblColQty.Location = new System.Drawing.Point(375, 62);
            lblColQty.Text = "Qty";

            lblColAmount.AutoSize = true;
            lblColAmount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblColAmount.Location = new System.Drawing.Point(455, 62);
            lblColAmount.Text = "Amount (PHP)";

            pnlHeaderLine.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlHeaderLine.BackColor = System.Drawing.Color.FromArgb(215, 220, 228);
            pnlHeaderLine.Location = new System.Drawing.Point(22, 86);
            pnlHeaderLine.Size = new System.Drawing.Size(542, 1);

            // Room Charges row
            lblRoomChargesDesc.AutoSize = true;
            lblRoomChargesDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblRoomChargesDesc.Location = new System.Drawing.Point(22, 104);
            lblRoomChargesDesc.Text = "Room Charges";

            lblRoomRateVal.AutoSize = true;
            lblRoomRateVal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblRoomRateVal.Location = new System.Drawing.Point(285, 104);
            lblRoomRateVal.Text = "0.00";

            lblRoomQtyVal.AutoSize = true;
            lblRoomQtyVal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblRoomQtyVal.Location = new System.Drawing.Point(378, 104);
            lblRoomQtyVal.Text = "0";

            lblRoomAmountVal.AutoSize = true;
            lblRoomAmountVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblRoomAmountVal.Location = new System.Drawing.Point(465, 104);
            lblRoomAmountVal.Text = "0.00";

            // Other Charges (Add-ons) row
            lblOtherChargesDesc.AutoSize = true;
            lblOtherChargesDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblOtherChargesDesc.Location = new System.Drawing.Point(22, 142);
            lblOtherChargesDesc.Text = "Other Charges";

            lblOtherChargesHint.AutoSize = true;
            lblOtherChargesHint.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblOtherChargesHint.ForeColor = System.Drawing.Color.FromArgb(95, 102, 114);
            lblOtherChargesHint.Location = new System.Drawing.Point(22, 164);
            lblOtherChargesHint.Text = "(Food, laundry, extra bed, late check-out)";

            lblOtherRateVal.AutoSize = true;
            lblOtherRateVal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblOtherRateVal.Location = new System.Drawing.Point(285, 142);
            lblOtherRateVal.Text = "0.00";

            lblOtherQtyVal.AutoSize = true;
            lblOtherQtyVal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblOtherQtyVal.Location = new System.Drawing.Point(378, 142);
            lblOtherQtyVal.Text = "0";

            lblOtherAmountVal.AutoSize = true;
            lblOtherAmountVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblOtherAmountVal.Location = new System.Drawing.Point(465, 142);
            lblOtherAmountVal.Text = "0.00";

            // Reservation Fee Deduction row (-₱1,000.00)
            lblFeeCreditDesc.AutoSize = true;
            lblFeeCreditDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblFeeCreditDesc.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            lblFeeCreditDesc.Location = new System.Drawing.Point(22, 198);
            lblFeeCreditDesc.Text = "Reservation Fee Less";

            lblFeeCreditHint.AutoSize = true;
            lblFeeCreditHint.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblFeeCreditHint.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            lblFeeCreditHint.Location = new System.Drawing.Point(22, 220);
            lblFeeCreditHint.Text = "(₱1,000.00 reservation fee already deducted from total)";

            lblFeeCreditAmountVal.AutoSize = true;
            lblFeeCreditAmountVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblFeeCreditAmountVal.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            lblFeeCreditAmountVal.Location = new System.Drawing.Point(455, 198);
            lblFeeCreditAmountVal.Text = "-1,000.00";

            pnlTotalLine.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlTotalLine.BackColor = System.Drawing.Color.FromArgb(20, 26, 40);
            pnlTotalLine.Location = new System.Drawing.Point(22, 256);
            pnlTotalLine.Size = new System.Drawing.Size(542, 2);

            lblBalanceDueCaption.AutoSize = true;
            lblBalanceDueCaption.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblBalanceDueCaption.ForeColor = System.Drawing.Color.FromArgb(20, 26, 40);
            lblBalanceDueCaption.Location = new System.Drawing.Point(22, 274);
            lblBalanceDueCaption.Text = "Balance Due:";

            lblBalanceDue.AutoSize = true;
            lblBalanceDue.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblBalanceDue.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            lblBalanceDue.Location = new System.Drawing.Point(410, 272);
            lblBalanceDue.Text = "PHP 0.00";

            lblFeeNoteLine.AutoSize = true;
            lblFeeNoteLine.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            lblFeeNoteLine.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            lblFeeNoteLine.Location = new System.Drawing.Point(22, 314);
            lblFeeNoteLine.MaximumSize = new System.Drawing.Size(542, 0);
            lblFeeNoteLine.Text = "Note: ₱1,000.00 reservation fee is already minus from the total.";

            pnlRightCol.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblFolioSection, btnAddFoodLaundry, btnViewAddOns,
                lblColDesc, lblColRate, lblColQty, lblColAmount, pnlHeaderLine,
                lblRoomChargesDesc, lblRoomRateVal, lblRoomQtyVal, lblRoomAmountVal,
                lblOtherChargesDesc, lblOtherChargesHint, lblOtherRateVal, lblOtherQtyVal, lblOtherAmountVal,
                lblFeeCreditDesc, lblFeeCreditHint, lblFeeCreditAmountVal,
                pnlTotalLine, lblBalanceDueCaption, lblBalanceDue, lblFeeNoteLine
            });

            // 
            // BillingForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = System.Drawing.Color.FromArgb(240, 242, 246);
            ClientSize = new System.Drawing.Size(1100, 636);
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
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.Panel pnlLeftCol;
        private System.Windows.Forms.Label lblSearchSection;
        private System.Windows.Forms.TextBox txtGuestSearch;
        private System.Windows.Forms.Button btnSearchGuest;
        private System.Windows.Forms.ComboBox cmbActiveStays;
        private System.Windows.Forms.Panel pnlStayMeta;
        private System.Windows.Forms.Label lblResIdValue;
        private System.Windows.Forms.Label lblStatusValue;
        private System.Windows.Forms.Label lblGuestValue;
        private System.Windows.Forms.Label lblRoomValue;
        private System.Windows.Forms.Label lblStayValue;
        private System.Windows.Forms.Label lblCheckInValue;
        private System.Windows.Forms.Label lblCheckOutValue;

        private System.Windows.Forms.Label lblPaySection;
        private System.Windows.Forms.Label lblPMethod;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.Label lblAmountDueCaption;
        private System.Windows.Forms.Label lblAmountDueValue;
        private System.Windows.Forms.Label lblAmountReceivedCaption;
        private System.Windows.Forms.TextBox txtPaymentAmount;
        private System.Windows.Forms.Label lblChangeCaption;
        private System.Windows.Forms.Label lblChangeValue;
        private System.Windows.Forms.Button btnPay;

        private System.Windows.Forms.Panel pnlRightCol;
        private System.Windows.Forms.Label lblFolioSection;
        private System.Windows.Forms.Button btnAddFoodLaundry;
        private System.Windows.Forms.Button btnViewAddOns;
        private System.Windows.Forms.Label lblColDesc;
        private System.Windows.Forms.Label lblColRate;
        private System.Windows.Forms.Label lblColQty;
        private System.Windows.Forms.Label lblColAmount;
        private System.Windows.Forms.Panel pnlHeaderLine;
        private System.Windows.Forms.Label lblRoomChargesDesc;
        private System.Windows.Forms.Label lblRoomRateVal;
        private System.Windows.Forms.Label lblRoomQtyVal;
        private System.Windows.Forms.Label lblRoomAmountVal;
        private System.Windows.Forms.Label lblOtherChargesDesc;
        private System.Windows.Forms.Label lblOtherChargesHint;
        private System.Windows.Forms.Label lblOtherRateVal;
        private System.Windows.Forms.Label lblOtherQtyVal;
        private System.Windows.Forms.Label lblOtherAmountVal;
        private System.Windows.Forms.Label lblFeeCreditDesc;
        private System.Windows.Forms.Label lblFeeCreditHint;
        private System.Windows.Forms.Label lblFeeCreditAmountVal;
        private System.Windows.Forms.Panel pnlTotalLine;
        private System.Windows.Forms.Label lblBalanceDueCaption;
        private System.Windows.Forms.Label lblBalanceDue;
        private System.Windows.Forms.Label lblFeeNoteLine;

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

                // pnlReceiptHeader
                pnlReceiptHeader.BackColor = Color.FromArgb(20, 26, 40);
                pnlReceiptHeader.Controls.Add(lblReceiptTitle);
                pnlReceiptHeader.Controls.Add(lblReceiptSubtitle);
                pnlReceiptHeader.Dock = DockStyle.Top;
                pnlReceiptHeader.Location = new Point(0, 0);
                pnlReceiptHeader.Name = "pnlReceiptHeader";
                pnlReceiptHeader.Size = new Size(460, 62);

                // lblReceiptTitle
                lblReceiptTitle.AutoSize = true;
                lblReceiptTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
                lblReceiptTitle.ForeColor = Color.White;
                lblReceiptTitle.Location = new Point(18, 10);
                lblReceiptTitle.Name = "lblReceiptTitle";
                lblReceiptTitle.Text = "INNOVASTAY — OFFICIAL RECEIPT";

                // lblReceiptSubtitle
                lblReceiptSubtitle.AutoSize = true;
                lblReceiptSubtitle.Font = new Font("Segoe UI", 8.75F);
                lblReceiptSubtitle.ForeColor = Color.FromArgb(215, 210, 175);
                lblReceiptSubtitle.Location = new Point(18, 36);
                lblReceiptSubtitle.Name = "lblReceiptSubtitle";
                lblReceiptSubtitle.Text = "Billing & Settlement Receipt";

                // txtReceiptBody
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

                // btnPrintReceipt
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

                // btnCloseReceipt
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

                // PrintableReceiptWindow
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
    }
}