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
            pnlCard = new Panel();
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
            pnlHeader.BackColor = Color.FromArgb(20, 26, 40);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblHeaderSub);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(600, 68);
            pnlHeader.TabIndex = 0;

            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.UseMnemonic = false;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(22, 12);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Text = "Guest Information";

            // 
            // lblHeaderSub
            // 
            lblHeaderSub.AutoSize = true;
            lblHeaderSub.UseMnemonic = false;
            lblHeaderSub.Font = new Font("Segoe UI", 9F);
            lblHeaderSub.ForeColor = Color.FromArgb(215, 210, 175);
            lblHeaderSub.Location = new Point(24, 40);
            lblHeaderSub.Name = "lblHeaderSub";
            lblHeaderSub.Text = "Reserved Guest Profile, Stay & Payment Summary";

            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Location = new Point(22, 84);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(556, 386);
            pnlCard.TabIndex = 1;

            int rowY = 18;
            int stepY = 36;
            int labelX = 18;
            int valueX = 165;
            int maxValueWidth = 372;

            void StyleCaption(Label lbl, string text, int y)
            {
                lbl.AutoSize = true;
                lbl.UseMnemonic = false;
                lbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                lbl.ForeColor = Color.FromArgb(20, 26, 40);
                lbl.Location = new Point(labelX, y);
                lbl.Text = text;
                pnlCard.Controls.Add(lbl);
            }

            void StyleValue(Label lbl, string text, int y, Color? color = null)
            {
                lbl.AutoSize = true;
                lbl.UseMnemonic = false;
                lbl.MaximumSize = new Size(maxValueWidth, 0);
                lbl.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                lbl.ForeColor = color ?? Color.FromArgb(55, 62, 74);
                lbl.Location = new Point(valueX, y);
                lbl.Text = text;
                pnlCard.Controls.Add(lbl);
            }

            StyleCaption(label1, "Full Name:", rowY);
            StyleValue(lblFullName, "---", rowY);
            rowY += stepY;

            StyleCaption(label5, "Address:", rowY);
            StyleValue(lblAddress, "---", rowY);
            rowY += stepY;

            StyleCaption(label9, "Email:", rowY);
            StyleValue(lblEmail, "---", rowY);
            rowY += stepY;

            StyleCaption(label10, "Contact:", rowY);
            StyleValue(lblContact, "---", rowY);
            rowY += stepY;

            StyleCaption(label2, "Age:", rowY);
            StyleValue(lblAge, "---", rowY);
            rowY += stepY;

            StyleCaption(label3, "Date of Birth:", rowY);
            StyleValue(lblDOB, "---", rowY);
            rowY += stepY;

            StyleCaption(lblRoomCaption, "Room:", rowY);
            StyleValue(lblRoomValue, "---", rowY);
            rowY += stepY;

            StyleCaption(lblStayCaption, "Stay Schedule:", rowY);
            StyleValue(lblStayValue, "---", rowY);
            rowY += stepY;

            StyleCaption(lblPaymentCaption, "Payment / Total:", rowY);
            StyleValue(lblPaymentValue, "---", rowY, Color.FromArgb(0, 115, 90));

            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(184, 172, 102);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(478, 484);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 34);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += (s, e) => Close();

            // 
            // GuestInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 244, 238);
            ClientSize = new Size(600, 532);
            Controls.Add(pnlHeader);
            Controls.Add(pnlCard);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "GuestInfo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Front Desk - Guest Information";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblHeaderSub;
        private Panel pnlCard;
        private Label label1;
        private Label label5;
        private Label label9;
        private Label label10;
        private Label lblFullName;
        private Label lblAddress;
        private Label lblEmail;
        private Label lblContact;
        private Label label2;
        private Label lblAge;
        private Label label3;
        private Label lblDOB;
        private Label lblRoomCaption;
        private Label lblRoomValue;
        private Label lblStayCaption;
        private Label lblStayValue;
        private Label lblPaymentCaption;
        private Label lblPaymentValue;
        private Button btnClose;
    }
}