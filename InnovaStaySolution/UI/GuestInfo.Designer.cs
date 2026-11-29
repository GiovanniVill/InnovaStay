namespace UI
{
    partial class GuestInfo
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblHeaderSub = new System.Windows.Forms.Label();
            this.lblStatusBadge = new System.Windows.Forms.Label();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblSectionProfile = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblContact = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDOB = new System.Windows.Forms.Label();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblSectionStay = new System.Windows.Forms.Label();
            this.lblRoomCaption = new System.Windows.Forms.Label();
            this.lblRoomValue = new System.Windows.Forms.Label();
            this.lblStayCaption = new System.Windows.Forms.Label();
            this.lblStayValue = new System.Windows.Forms.Label();
            this.lblPaymentCaption = new System.Windows.Forms.Label();
            this.lblPaymentValue = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(18, 22, 33);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Controls.Add(this.lblHeaderSub);
            this.pnlHeader.Controls.Add(this.lblStatusBadge);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(620, 74);
            this.pnlHeader.TabIndex = 0;

            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(22, 13);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Text = "Guest Information";
            this.lblHeaderTitle.UseMnemonic = false;

            // 
            // lblHeaderSub
            // 
            this.lblHeaderSub.AutoSize = true;
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(215, 210, 175);
            this.lblHeaderSub.Location = new System.Drawing.Point(24, 43);
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.Text = "Guest Profile, Stay & Billing Summary";
            this.lblHeaderSub.UseMnemonic = false;

            // 
            // lblStatusBadge
            // 
            this.lblStatusBadge.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblStatusBadge.AutoSize = true;
            this.lblStatusBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStatusBadge.Location = new System.Drawing.Point(472, 24);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.lblStatusBadge.Text = "REGISTERED";
            this.lblStatusBadge.UseMnemonic = false;

            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.lblSectionProfile);
            this.pnlCard.Controls.Add(this.label1);
            this.pnlCard.Controls.Add(this.lblFullName);
            this.pnlCard.Controls.Add(this.label5);
            this.pnlCard.Controls.Add(this.lblAddress);
            this.pnlCard.Controls.Add(this.label9);
            this.pnlCard.Controls.Add(this.lblEmail);
            this.pnlCard.Controls.Add(this.label10);
            this.pnlCard.Controls.Add(this.lblContact);
            this.pnlCard.Controls.Add(this.label2);
            this.pnlCard.Controls.Add(this.lblAge);
            this.pnlCard.Controls.Add(this.label3);
            this.pnlCard.Controls.Add(this.lblDOB);
            this.pnlCard.Controls.Add(this.pnlDivider);
            this.pnlCard.Controls.Add(this.lblSectionStay);
            this.pnlCard.Controls.Add(this.lblRoomCaption);
            this.pnlCard.Controls.Add(this.lblRoomValue);
            this.pnlCard.Controls.Add(this.lblStayCaption);
            this.pnlCard.Controls.Add(this.lblStayValue);
            this.pnlCard.Controls.Add(this.lblPaymentCaption);
            this.pnlCard.Controls.Add(this.lblPaymentValue);
            this.pnlCard.Location = new System.Drawing.Point(22, 90);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(576, 424);
            this.pnlCard.TabIndex = 1;

            // 
            // lblSectionProfile
            // 
            this.lblSectionProfile.AutoSize = true;
            this.lblSectionProfile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSectionProfile.ForeColor = System.Drawing.Color.FromArgb(145, 134, 75);
            this.lblSectionProfile.Location = new System.Drawing.Point(20, 16);
            this.lblSectionProfile.Name = "lblSectionProfile";
            this.lblSectionProfile.Text = "GUEST PROFILE";
            this.lblSectionProfile.UseMnemonic = false;

            // 
            // label1 & lblFullName
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(30, 36, 48);
            this.label1.Location = new System.Drawing.Point(20, 42);
            this.label1.Name = "label1";
            this.label1.Text = "Full Name:";
            this.label1.UseMnemonic = false;

            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(18, 22, 33);
            this.lblFullName.Location = new System.Drawing.Point(155, 42);
            this.lblFullName.MaximumSize = new System.Drawing.Size(398, 0);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Text = "---";
            this.lblFullName.UseMnemonic = false;

            // 
            // label5 & lblAddress
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(30, 36, 48);
            this.label5.Location = new System.Drawing.Point(20, 70);
            this.label5.Name = "label5";
            this.label5.Text = "Address:";
            this.label5.UseMnemonic = false;

            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(65, 72, 84);
            this.lblAddress.Location = new System.Drawing.Point(155, 70);
            this.lblAddress.MaximumSize = new System.Drawing.Size(398, 0);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Text = "---";
            this.lblAddress.UseMnemonic = false;

            // 
            // label9 & lblEmail
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.FromArgb(30, 36, 48);
            this.label9.Location = new System.Drawing.Point(20, 98);
            this.label9.Name = "label9";
            this.label9.Text = "Email:";
            this.label9.UseMnemonic = false;

            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(65, 72, 84);
            this.lblEmail.Location = new System.Drawing.Point(155, 98);
            this.lblEmail.MaximumSize = new System.Drawing.Size(398, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "---";
            this.lblEmail.UseMnemonic = false;

            // 
            // label10 & lblContact
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.FromArgb(30, 36, 48);
            this.label10.Location = new System.Drawing.Point(20, 126);
            this.label10.Name = "label10";
            this.label10.Text = "Contact:";
            this.label10.UseMnemonic = false;

            this.lblContact.AutoSize = true;
            this.lblContact.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblContact.ForeColor = System.Drawing.Color.FromArgb(65, 72, 84);
            this.lblContact.Location = new System.Drawing.Point(155, 126);
            this.lblContact.MaximumSize = new System.Drawing.Size(398, 0);
            this.lblContact.Name = "lblContact";
            this.lblContact.Text = "---";
            this.lblContact.UseMnemonic = false;

            // 
            // label2 & lblAge
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(30, 36, 48);
            this.label2.Location = new System.Drawing.Point(20, 154);
            this.label2.Name = "label2";
            this.label2.Text = "Age:";
            this.label2.UseMnemonic = false;

            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblAge.ForeColor = System.Drawing.Color.FromArgb(65, 72, 84);
            this.lblAge.Location = new System.Drawing.Point(155, 154);
            this.lblAge.MaximumSize = new System.Drawing.Size(398, 0);
            this.lblAge.Name = "lblAge";
            this.lblAge.Text = "---";
            this.lblAge.UseMnemonic = false;

            // 
            // label3 & lblDOB
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(30, 36, 48);
            this.label3.Location = new System.Drawing.Point(20, 182);
            this.label3.Name = "label3";
            this.label3.Text = "Date of Birth:";
            this.label3.UseMnemonic = false;

            this.lblDOB.AutoSize = true;
            this.lblDOB.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblDOB.ForeColor = System.Drawing.Color.FromArgb(65, 72, 84);
            this.lblDOB.Location = new System.Drawing.Point(155, 182);
            this.lblDOB.MaximumSize = new System.Drawing.Size(398, 0);
            this.lblDOB.Name = "lblDOB";
            this.lblDOB.Text = "---";
            this.lblDOB.UseMnemonic = false;

            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(228, 226, 214);
            this.pnlDivider.Location = new System.Drawing.Point(20, 216);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(536, 1);

            // 
            // lblSectionStay
            // 
            this.lblSectionStay.AutoSize = true;
            this.lblSectionStay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSectionStay.ForeColor = System.Drawing.Color.FromArgb(145, 134, 75);
            this.lblSectionStay.Location = new System.Drawing.Point(20, 228);
            this.lblSectionStay.Name = "lblSectionStay";
            this.lblSectionStay.Text = "STAY & BILLING";
            this.lblSectionStay.UseMnemonic = false;

            // 
            // lblRoomCaption & lblRoomValue
            // 
            this.lblRoomCaption.AutoSize = true;
            this.lblRoomCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRoomCaption.ForeColor = System.Drawing.Color.FromArgb(30, 36, 48);
            this.lblRoomCaption.Location = new System.Drawing.Point(20, 254);
            this.lblRoomCaption.Name = "lblRoomCaption";
            this.lblRoomCaption.Text = "Room:";
            this.lblRoomCaption.UseMnemonic = false;

            this.lblRoomValue.AutoSize = true;
            this.lblRoomValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblRoomValue.ForeColor = System.Drawing.Color.FromArgb(65, 72, 84);
            this.lblRoomValue.Location = new System.Drawing.Point(155, 254);
            this.lblRoomValue.MaximumSize = new System.Drawing.Size(398, 0);
            this.lblRoomValue.Name = "lblRoomValue";
            this.lblRoomValue.Text = "---";
            this.lblRoomValue.UseMnemonic = false;

            // 
            // lblStayCaption & lblStayValue
            // 
            this.lblStayCaption.AutoSize = true;
            this.lblStayCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStayCaption.ForeColor = System.Drawing.Color.FromArgb(30, 36, 48);
            this.lblStayCaption.Location = new System.Drawing.Point(20, 282);
            this.lblStayCaption.Name = "lblStayCaption";
            this.lblStayCaption.Text = "Stay Schedule:";
            this.lblStayCaption.UseMnemonic = false;

            this.lblStayValue.AutoSize = true;
            this.lblStayValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblStayValue.ForeColor = System.Drawing.Color.FromArgb(65, 72, 84);
            this.lblStayValue.Location = new System.Drawing.Point(155, 282);
            this.lblStayValue.MaximumSize = new System.Drawing.Size(398, 0);
            this.lblStayValue.Name = "lblStayValue";
            this.lblStayValue.Text = "---";
            this.lblStayValue.UseMnemonic = false;

            // 
            // lblPaymentCaption & lblPaymentValue
            // 
            this.lblPaymentCaption.AutoSize = true;
            this.lblPaymentCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentCaption.ForeColor = System.Drawing.Color.FromArgb(30, 36, 48);
            this.lblPaymentCaption.Location = new System.Drawing.Point(20, 310);
            this.lblPaymentCaption.Name = "lblPaymentCaption";
            this.lblPaymentCaption.Text = "Payment / Total:";
            this.lblPaymentCaption.UseMnemonic = false;

            this.lblPaymentValue.AutoSize = true;
            this.lblPaymentValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentValue.ForeColor = System.Drawing.Color.FromArgb(0, 115, 90);
            this.lblPaymentValue.Location = new System.Drawing.Point(155, 310);
            this.lblPaymentValue.MaximumSize = new System.Drawing.Size(398, 0);
            this.lblPaymentValue.Name = "lblPaymentValue";
            this.lblPaymentValue.Text = "---";
            this.lblPaymentValue.UseMnemonic = false;

            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(184, 172, 102);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(498, 528);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;

            // 
            // GuestInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 243, 232);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(620, 576);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GuestInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "InnovaStay - Guest Information";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblSectionProfile;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Label lblSectionStay;
        private System.Windows.Forms.Label lblRoomCaption;
        private System.Windows.Forms.Label lblRoomValue;
        private System.Windows.Forms.Label lblStayCaption;
        private System.Windows.Forms.Label lblStayValue;
        private System.Windows.Forms.Label lblPaymentCaption;
        private System.Windows.Forms.Label lblPaymentValue;
        private System.Windows.Forms.Button btnClose;
    }
}