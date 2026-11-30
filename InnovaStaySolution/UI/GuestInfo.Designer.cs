using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class GuestInfo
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
            pnlBanner = new Panel();
            lblHeaderTitle = new Label();
            lblHeaderSubtitle = new Label();
            lblStatusBadge = new Label();
            pnlCard = new Panel();
            lblProfileSection = new Label();
            lblFullNameCaption = new Label();
            lblFullNameValue = new Label();
            lblAddressCaption = new Label();
            lblAddressValue = new Label();
            lblEmailCaption = new Label();
            lblEmailValue = new Label();
            lblContactCaption = new Label();
            lblContactValue = new Label();
            lblAgeCaption = new Label();
            lblAgeValue = new Label();
            lblDobCaption = new Label();
            lblDobValue = new Label();
            lblIdTypeCaption = new Label();
            lblIdTypeValue = new Label();
            lblIdNumberCaption = new Label();
            lblIdNumberValue = new Label();
            pnlDivider = new Panel();
            lblStaySection = new Label();
            lblRoomCaption = new Label();
            lblRoomValue = new Label();
            lblScheduleCaption = new Label();
            lblScheduleValue = new Label();
            lblPaymentCaption = new Label();
            lblPaymentValue = new Label();
            btnClose = new Button();

            pnlBanner.SuspendLayout();
            pnlCard.SuspendLayout();
            SuspendLayout();

            // 
            // pnlBanner
            // 
            pnlBanner.BackColor = NavyDark;
            pnlBanner.Controls.Add(lblHeaderTitle);
            pnlBanner.Controls.Add(lblHeaderSubtitle);
            pnlBanner.Controls.Add(lblStatusBadge);
            pnlBanner.Dock = DockStyle.Top;
            pnlBanner.Location = new Point(0, 0);
            pnlBanner.Name = "pnlBanner";
            pnlBanner.Size = new Size(640, 74);

            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(26, 14);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Text = "Guest Information";

            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Font = new Font("Segoe UI", 9F);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(215, 210, 175);
            lblHeaderSubtitle.Location = new Point(28, 43);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Text = "Guest Profile, Stay & Billing Summary";

            // 
            // lblStatusBadge
            // 
            lblStatusBadge.AutoSize = true;
            lblStatusBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatusBadge.ForeColor = Color.FromArgb(238, 236, 203);
            lblStatusBadge.Location = new Point(490, 26);
            lblStatusBadge.Name = "lblStatusBadge";
            lblStatusBadge.Text = "ACTIVE";

            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(lblProfileSection);
            pnlCard.Controls.Add(lblFullNameCaption);
            pnlCard.Controls.Add(lblFullNameValue);
            pnlCard.Controls.Add(lblAddressCaption);
            pnlCard.Controls.Add(lblAddressValue);
            pnlCard.Controls.Add(lblEmailCaption);
            pnlCard.Controls.Add(lblEmailValue);
            pnlCard.Controls.Add(lblContactCaption);
            pnlCard.Controls.Add(lblContactValue);
            pnlCard.Controls.Add(lblAgeCaption);
            pnlCard.Controls.Add(lblAgeValue);
            pnlCard.Controls.Add(lblDobCaption);
            pnlCard.Controls.Add(lblDobValue);
            pnlCard.Controls.Add(lblIdTypeCaption);
            pnlCard.Controls.Add(lblIdTypeValue);
            pnlCard.Controls.Add(lblIdNumberCaption);
            pnlCard.Controls.Add(lblIdNumberValue);
            pnlCard.Controls.Add(pnlDivider);
            pnlCard.Controls.Add(lblStaySection);
            pnlCard.Controls.Add(lblRoomCaption);
            pnlCard.Controls.Add(lblRoomValue);
            pnlCard.Controls.Add(lblScheduleCaption);
            pnlCard.Controls.Add(lblScheduleValue);
            pnlCard.Controls.Add(lblPaymentCaption);
            pnlCard.Controls.Add(lblPaymentValue);
            pnlCard.Location = new Point(22, 90);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(594, 480);

            // 
            // lblProfileSection
            // 
            lblProfileSection.AutoSize = true;
            lblProfileSection.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblProfileSection.ForeColor = Color.FromArgb(145, 134, 75);
            lblProfileSection.Location = new Point(22, 16);
            lblProfileSection.Name = "lblProfileSection";
            lblProfileSection.Text = "GUEST PROFILE";

            // Row 1: Full Name
            lblFullNameCaption.AutoSize = true;
            lblFullNameCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFullNameCaption.ForeColor = NavyDark;
            lblFullNameCaption.Location = new Point(22, 46);
            lblFullNameCaption.Name = "lblFullNameCaption";
            lblFullNameCaption.Text = "Full Name:";

            lblFullNameValue.AutoSize = true;
            lblFullNameValue.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblFullNameValue.ForeColor = NavyDark;
            lblFullNameValue.Location = new Point(158, 46);
            lblFullNameValue.Name = "lblFullNameValue";
            lblFullNameValue.Text = "-";

            // Row 2: Address
            lblAddressCaption.AutoSize = true;
            lblAddressCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAddressCaption.ForeColor = NavyDark;
            lblAddressCaption.Location = new Point(22, 74);
            lblAddressCaption.Name = "lblAddressCaption";
            lblAddressCaption.Text = "Address:";

            lblAddressValue.AutoSize = true;
            lblAddressValue.Font = new Font("Segoe UI", 9.5F);
            lblAddressValue.ForeColor = Color.FromArgb(45, 52, 64);
            lblAddressValue.Location = new Point(158, 74);
            lblAddressValue.Name = "lblAddressValue";
            lblAddressValue.Text = "-";

            // Row 3: Email
            lblEmailCaption.AutoSize = true;
            lblEmailCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEmailCaption.ForeColor = NavyDark;
            lblEmailCaption.Location = new Point(22, 102);
            lblEmailCaption.Name = "lblEmailCaption";
            lblEmailCaption.Text = "Email:";

            lblEmailValue.AutoSize = true;
            lblEmailValue.Font = new Font("Segoe UI", 9.5F);
            lblEmailValue.ForeColor = Color.FromArgb(45, 52, 64);
            lblEmailValue.Location = new Point(158, 102);
            lblEmailValue.Name = "lblEmailValue";
            lblEmailValue.Text = "-";

            // Row 4: Contact
            lblContactCaption.AutoSize = true;
            lblContactCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblContactCaption.ForeColor = NavyDark;
            lblContactCaption.Location = new Point(22, 130);
            lblContactCaption.Name = "lblContactCaption";
            lblContactCaption.Text = "Contact:";

            lblContactValue.AutoSize = true;
            lblContactValue.Font = new Font("Segoe UI", 9.5F);
            lblContactValue.ForeColor = Color.FromArgb(45, 52, 64);
            lblContactValue.Location = new Point(158, 130);
            lblContactValue.Name = "lblContactValue";
            lblContactValue.Text = "-";

            // Row 5: Age
            lblAgeCaption.AutoSize = true;
            lblAgeCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAgeCaption.ForeColor = NavyDark;
            lblAgeCaption.Location = new Point(22, 158);
            lblAgeCaption.Name = "lblAgeCaption";
            lblAgeCaption.Text = "Age:";

            lblAgeValue.AutoSize = true;
            lblAgeValue.Font = new Font("Segoe UI", 9.5F);
            lblAgeValue.ForeColor = Color.FromArgb(45, 52, 64);
            lblAgeValue.Location = new Point(158, 158);
            lblAgeValue.Name = "lblAgeValue";
            lblAgeValue.Text = "-";

            // Row 6: Date of Birth
            lblDobCaption.AutoSize = true;
            lblDobCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDobCaption.ForeColor = NavyDark;
            lblDobCaption.Location = new Point(22, 186);
            lblDobCaption.Name = "lblDobCaption";
            lblDobCaption.Text = "Date of Birth:";

            lblDobValue.AutoSize = true;
            lblDobValue.Font = new Font("Segoe UI", 9.5F);
            lblDobValue.ForeColor = Color.FromArgb(45, 52, 64);
            lblDobValue.Location = new Point(158, 186);
            lblDobValue.Name = "lblDobValue";
            lblDobValue.Text = "-";

            // Row 7: ID Type
            lblIdTypeCaption.AutoSize = true;
            lblIdTypeCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblIdTypeCaption.ForeColor = NavyDark;
            lblIdTypeCaption.Location = new Point(22, 214);
            lblIdTypeCaption.Name = "lblIdTypeCaption";
            lblIdTypeCaption.Text = "ID Type:";

            lblIdTypeValue.AutoSize = true;
            lblIdTypeValue.Font = new Font("Segoe UI", 9.5F);
            lblIdTypeValue.ForeColor = Color.FromArgb(45, 52, 64);
            lblIdTypeValue.Location = new Point(158, 214);
            lblIdTypeValue.Name = "lblIdTypeValue";
            lblIdTypeValue.Text = "-";

            // Row 8: ID Number
            lblIdNumberCaption.AutoSize = true;
            lblIdNumberCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblIdNumberCaption.ForeColor = NavyDark;
            lblIdNumberCaption.Location = new Point(22, 242);
            lblIdNumberCaption.Name = "lblIdNumberCaption";
            lblIdNumberCaption.Text = "ID Number:";

            lblIdNumberValue.AutoSize = true;
            lblIdNumberValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblIdNumberValue.ForeColor = NavyDark;
            lblIdNumberValue.Location = new Point(158, 242);
            lblIdNumberValue.Name = "lblIdNumberValue";
            lblIdNumberValue.Text = "-";

            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(228, 231, 236);
            pnlDivider.Location = new Point(22, 276);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(548, 1);

            // 
            // lblStaySection
            // 
            lblStaySection.AutoSize = true;
            lblStaySection.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblStaySection.ForeColor = Color.FromArgb(145, 134, 75);
            lblStaySection.Location = new Point(22, 290);
            lblStaySection.Name = "lblStaySection";
            lblStaySection.Text = "STAY & BILLING";

            // Row 9: Room
            lblRoomCaption.AutoSize = true;
            lblRoomCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomCaption.ForeColor = NavyDark;
            lblRoomCaption.Location = new Point(22, 320);
            lblRoomCaption.Name = "lblRoomCaption";
            lblRoomCaption.Text = "Room:";

            lblRoomValue.AutoSize = true;
            lblRoomValue.Font = new Font("Segoe UI", 9.5F);
            lblRoomValue.ForeColor = Color.FromArgb(45, 52, 64);
            lblRoomValue.Location = new Point(158, 320);
            lblRoomValue.Name = "lblRoomValue";
            lblRoomValue.Text = "-";

            // Row 10: Stay Schedule
            lblScheduleCaption.AutoSize = true;
            lblScheduleCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblScheduleCaption.ForeColor = NavyDark;
            lblScheduleCaption.Location = new Point(22, 348);
            lblScheduleCaption.Name = "lblScheduleCaption";
            lblScheduleCaption.Text = "Stay Schedule:";

            lblScheduleValue.AutoSize = true;
            lblScheduleValue.Font = new Font("Segoe UI", 9.5F);
            lblScheduleValue.ForeColor = Color.FromArgb(45, 52, 64);
            lblScheduleValue.Location = new Point(158, 348);
            lblScheduleValue.Name = "lblScheduleValue";
            lblScheduleValue.Text = "-";

            // Row 11: Payment / Total
            lblPaymentCaption.AutoSize = true;
            lblPaymentCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPaymentCaption.ForeColor = NavyDark;
            lblPaymentCaption.Location = new Point(22, 376);
            lblPaymentCaption.Name = "lblPaymentCaption";
            lblPaymentCaption.Text = "Payment / Total:";

            lblPaymentValue.AutoSize = true;
            lblPaymentValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPaymentValue.ForeColor = Color.FromArgb(0, 128, 105);
            lblPaymentValue.Location = new Point(158, 376);
            lblPaymentValue.MaximumSize = new Size(412, 0);
            lblPaymentValue.Name = "lblPaymentValue";
            lblPaymentValue.Text = "-";

            // 
            // btnClose
            // 
            btnClose.BackColor = OliveGold;
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(512, 582);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(104, 36);
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += BtnClose_Click;

            // 
            // GuestInfo
            // 
            AcceptButton = btnClose;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = WarmBg;
            CancelButton = btnClose;
            ClientSize = new Size(640, 632);
            Controls.Add(pnlBanner);
            Controls.Add(pnlCard);
            Controls.Add(btnClose);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "GuestInfo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "InnovaStay - Guest Information";

            pnlBanner.ResumeLayout(false);
            pnlBanner.PerformLayout();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBanner;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private Label lblStatusBadge;
        private Panel pnlCard;
        private Label lblProfileSection;
        private Label lblFullNameCaption;
        private Label lblFullNameValue;
        private Label lblAddressCaption;
        private Label lblAddressValue;
        private Label lblEmailCaption;
        private Label lblEmailValue;
        private Label lblContactCaption;
        private Label lblContactValue;
        private Label lblAgeCaption;
        private Label lblAgeValue;
        private Label lblDobCaption;
        private Label lblDobValue;
        private Label lblIdTypeCaption;
        private Label lblIdTypeValue;
        private Label lblIdNumberCaption;
        private Label lblIdNumberValue;
        private Panel pnlDivider;
        private Label lblStaySection;
        private Label lblRoomCaption;
        private Label lblRoomValue;
        private Label lblScheduleCaption;
        private Label lblScheduleValue;
        private Label lblPaymentCaption;
        private Label lblPaymentValue;
        private Button btnClose;
    }
}