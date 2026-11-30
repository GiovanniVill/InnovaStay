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
            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            lblHeaderSub = new Label();
            lblStatusBadge = new Label();
            pnlCard = new Panel();
            lblSectionProfile = new Label();
            label1 = new Label();
            lblFullName = new Label();
            label5 = new Label();
            lblAddress = new Label();
            label9 = new Label();
            lblEmail = new Label();
            label10 = new Label();
            lblContact = new Label();
            label2 = new Label();
            lblAge = new Label();
            label3 = new Label();
            lblDOB = new Label();
            pnlDivider = new Panel();
            lblSectionStay = new Label();
            lblRoomCaption = new Label();
            lblRoomValue = new Label();
            lblStayCaption = new Label();
            lblStayValue = new Label();
            lblPaymentCaption = new Label();
            lblPaymentValue = new Label();
            btnClose = new Button();
            pnlHeader.SuspendLayout();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.DarkKhaki;
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblHeaderSub);
            pnlHeader.Controls.Add(lblStatusBadge);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(709, 99);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(25, 17);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(224, 32);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Guest Information";
            lblHeaderTitle.UseMnemonic = false;
            // 
            // lblHeaderSub
            // 
            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Font = new Font("Segoe UI", 9F);
            lblHeaderSub.ForeColor = Color.FromArgb(215, 210, 175);
            lblHeaderSub.Location = new Point(27, 57);
            lblHeaderSub.Name = "lblHeaderSub";
            lblHeaderSub.Size = new Size(256, 20);
            lblHeaderSub.TabIndex = 1;
            lblHeaderSub.Text = "Guest Profile, Stay & Billing Summary";
            lblHeaderSub.UseMnemonic = false;
            // 
            // lblStatusBadge
            // 
            lblStatusBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatusBadge.AutoSize = true;
            lblStatusBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStatusBadge.Location = new Point(539, 32);
            lblStatusBadge.Name = "lblStatusBadge";
            lblStatusBadge.Padding = new Padding(11, 7, 11, 7);
            lblStatusBadge.Size = new Size(119, 34);
            lblStatusBadge.TabIndex = 2;
            lblStatusBadge.Text = "REGISTERED";
            lblStatusBadge.UseMnemonic = false;
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(lblSectionProfile);
            pnlCard.Controls.Add(label1);
            pnlCard.Controls.Add(lblFullName);
            pnlCard.Controls.Add(label5);
            pnlCard.Controls.Add(lblAddress);
            pnlCard.Controls.Add(label9);
            pnlCard.Controls.Add(lblEmail);
            pnlCard.Controls.Add(label10);
            pnlCard.Controls.Add(lblContact);
            pnlCard.Controls.Add(label2);
            pnlCard.Controls.Add(lblAge);
            pnlCard.Controls.Add(label3);
            pnlCard.Controls.Add(lblDOB);
            pnlCard.Controls.Add(pnlDivider);
            pnlCard.Controls.Add(lblSectionStay);
            pnlCard.Controls.Add(lblRoomCaption);
            pnlCard.Controls.Add(lblRoomValue);
            pnlCard.Controls.Add(lblStayCaption);
            pnlCard.Controls.Add(lblStayValue);
            pnlCard.Controls.Add(lblPaymentCaption);
            pnlCard.Controls.Add(lblPaymentValue);
            pnlCard.Location = new Point(25, 120);
            pnlCard.Margin = new Padding(3, 4, 3, 4);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(658, 565);
            pnlCard.TabIndex = 1;
            // 
            // lblSectionProfile
            // 
            lblSectionProfile.AutoSize = true;
            lblSectionProfile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSectionProfile.ForeColor = Color.FromArgb(145, 134, 75);
            lblSectionProfile.Location = new Point(23, 21);
            lblSectionProfile.Name = "lblSectionProfile";
            lblSectionProfile.Size = new Size(119, 20);
            lblSectionProfile.TabIndex = 0;
            lblSectionProfile.Text = "GUEST PROFILE";
            lblSectionProfile.UseMnemonic = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(30, 36, 48);
            label1.Location = new Point(23, 56);
            label1.Name = "label1";
            label1.Size = new Size(92, 21);
            label1.TabIndex = 1;
            label1.Text = "Full Name:";
            label1.UseMnemonic = false;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFullName.ForeColor = Color.FromArgb(18, 22, 33);
            lblFullName.Location = new Point(177, 56);
            lblFullName.MaximumSize = new Size(455, 0);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(28, 21);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "---";
            lblFullName.UseMnemonic = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(30, 36, 48);
            label5.Location = new Point(23, 93);
            label5.Name = "label5";
            label5.Size = new Size(74, 21);
            label5.TabIndex = 3;
            label5.Text = "Address:";
            label5.UseMnemonic = false;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 9.5F);
            lblAddress.ForeColor = Color.FromArgb(65, 72, 84);
            lblAddress.Location = new Point(177, 93);
            lblAddress.MaximumSize = new Size(455, 0);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(28, 21);
            lblAddress.TabIndex = 4;
            lblAddress.Text = "---";
            lblAddress.UseMnemonic = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(30, 36, 48);
            label9.Location = new Point(23, 131);
            label9.Name = "label9";
            label9.Size = new Size(57, 21);
            label9.TabIndex = 5;
            label9.Text = "Email:";
            label9.UseMnemonic = false;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.5F);
            lblEmail.ForeColor = Color.FromArgb(65, 72, 84);
            lblEmail.Location = new Point(177, 131);
            lblEmail.MaximumSize = new Size(455, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(28, 21);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "---";
            lblEmail.UseMnemonic = false;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(30, 36, 48);
            label10.Location = new Point(23, 168);
            label10.Name = "label10";
            label10.Size = new Size(73, 21);
            label10.TabIndex = 7;
            label10.Text = "Contact:";
            label10.UseMnemonic = false;
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.Font = new Font("Segoe UI", 9.5F);
            lblContact.ForeColor = Color.FromArgb(65, 72, 84);
            lblContact.Location = new Point(177, 168);
            lblContact.MaximumSize = new Size(455, 0);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(28, 21);
            lblContact.TabIndex = 8;
            lblContact.Text = "---";
            lblContact.UseMnemonic = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(30, 36, 48);
            label2.Location = new Point(23, 205);
            label2.Name = "label2";
            label2.Size = new Size(44, 21);
            label2.TabIndex = 9;
            label2.Text = "Age:";
            label2.UseMnemonic = false;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 9.5F);
            lblAge.ForeColor = Color.FromArgb(65, 72, 84);
            lblAge.Location = new Point(177, 205);
            lblAge.MaximumSize = new Size(455, 0);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(28, 21);
            lblAge.TabIndex = 10;
            lblAge.Text = "---";
            lblAge.UseMnemonic = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(30, 36, 48);
            label3.Location = new Point(23, 243);
            label3.Name = "label3";
            label3.Size = new Size(111, 21);
            label3.TabIndex = 11;
            label3.Text = "Date of Birth:";
            label3.UseMnemonic = false;
            // 
            // lblDOB
            // 
            lblDOB.AutoSize = true;
            lblDOB.Font = new Font("Segoe UI", 9.5F);
            lblDOB.ForeColor = Color.FromArgb(65, 72, 84);
            lblDOB.Location = new Point(177, 243);
            lblDOB.MaximumSize = new Size(455, 0);
            lblDOB.Name = "lblDOB";
            lblDOB.Size = new Size(28, 21);
            lblDOB.TabIndex = 12;
            lblDOB.Text = "---";
            lblDOB.UseMnemonic = false;
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(228, 226, 214);
            pnlDivider.Location = new Point(23, 288);
            pnlDivider.Margin = new Padding(3, 4, 3, 4);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(613, 1);
            pnlDivider.TabIndex = 13;
            // 
            // lblSectionStay
            // 
            lblSectionStay.AutoSize = true;
            lblSectionStay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSectionStay.ForeColor = Color.FromArgb(145, 134, 75);
            lblSectionStay.Location = new Point(23, 304);
            lblSectionStay.Name = "lblSectionStay";
            lblSectionStay.Size = new Size(124, 20);
            lblSectionStay.TabIndex = 14;
            lblSectionStay.Text = "STAY & BILLING";
            lblSectionStay.UseMnemonic = false;
            // 
            // lblRoomCaption
            // 
            lblRoomCaption.AutoSize = true;
            lblRoomCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomCaption.ForeColor = Color.FromArgb(30, 36, 48);
            lblRoomCaption.Location = new Point(23, 339);
            lblRoomCaption.Name = "lblRoomCaption";
            lblRoomCaption.Size = new Size(59, 21);
            lblRoomCaption.TabIndex = 15;
            lblRoomCaption.Text = "Room:";
            lblRoomCaption.UseMnemonic = false;
            // 
            // lblRoomValue
            // 
            lblRoomValue.AutoSize = true;
            lblRoomValue.Font = new Font("Segoe UI", 9.5F);
            lblRoomValue.ForeColor = Color.FromArgb(65, 72, 84);
            lblRoomValue.Location = new Point(177, 339);
            lblRoomValue.MaximumSize = new Size(455, 0);
            lblRoomValue.Name = "lblRoomValue";
            lblRoomValue.Size = new Size(28, 21);
            lblRoomValue.TabIndex = 16;
            lblRoomValue.Text = "---";
            lblRoomValue.UseMnemonic = false;
            // 
            // lblStayCaption
            // 
            lblStayCaption.AutoSize = true;
            lblStayCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStayCaption.ForeColor = Color.FromArgb(30, 36, 48);
            lblStayCaption.Location = new Point(23, 376);
            lblStayCaption.Name = "lblStayCaption";
            lblStayCaption.Size = new Size(121, 21);
            lblStayCaption.TabIndex = 17;
            lblStayCaption.Text = "Stay Schedule:";
            lblStayCaption.UseMnemonic = false;
            // 
            // lblStayValue
            // 
            lblStayValue.AutoSize = true;
            lblStayValue.Font = new Font("Segoe UI", 9.5F);
            lblStayValue.ForeColor = Color.FromArgb(65, 72, 84);
            lblStayValue.Location = new Point(177, 376);
            lblStayValue.MaximumSize = new Size(455, 0);
            lblStayValue.Name = "lblStayValue";
            lblStayValue.Size = new Size(28, 21);
            lblStayValue.TabIndex = 18;
            lblStayValue.Text = "---";
            lblStayValue.UseMnemonic = false;
            // 
            // lblPaymentCaption
            // 
            lblPaymentCaption.AutoSize = true;
            lblPaymentCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPaymentCaption.ForeColor = Color.FromArgb(30, 36, 48);
            lblPaymentCaption.Location = new Point(23, 413);
            lblPaymentCaption.Name = "lblPaymentCaption";
            lblPaymentCaption.Size = new Size(135, 21);
            lblPaymentCaption.TabIndex = 19;
            lblPaymentCaption.Text = "Payment / Total:";
            lblPaymentCaption.UseMnemonic = false;
            // 
            // lblPaymentValue
            // 
            lblPaymentValue.AutoSize = true;
            lblPaymentValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPaymentValue.ForeColor = Color.FromArgb(0, 115, 90);
            lblPaymentValue.Location = new Point(177, 413);
            lblPaymentValue.MaximumSize = new Size(455, 0);
            lblPaymentValue.Name = "lblPaymentValue";
            lblPaymentValue.Size = new Size(28, 21);
            lblPaymentValue.TabIndex = 20;
            lblPaymentValue.Text = "---";
            lblPaymentValue.UseMnemonic = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(184, 172, 102);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(569, 704);
            btnClose.Margin = new Padding(3, 4, 3, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(114, 45);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // GuestInfo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 243, 232);
            CancelButton = btnClose;
            ClientSize = new Size(709, 768);
            Controls.Add(pnlHeader);
            Controls.Add(pnlCard);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "GuestInfo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "InnovaStay - Guest Information";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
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