using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class ReservationPaymentForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblInfo;
        private Label lblChannel;
        private ComboBox cmbChannel;
        private PictureBox pbQrCode;
        private Label lblQrCaption;
        private Label lblRef;
        private TextBox txtReferenceNumber;
        private Button btnCancel;
        private Button btnConfirmPayment;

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
            lblTitle = new Label();
            lblInfo = new Label();
            lblChannel = new Label();
            cmbChannel = new ComboBox();
            pbQrCode = new PictureBox();
            lblQrCaption = new Label();
            lblRef = new Label();
            txtReferenceNumber = new TextBox();
            btnCancel = new Button();
            btnConfirmPayment = new Button();

            ((System.ComponentModel.ISupportInitialize)pbQrCode).BeginInit();
            SuspendLayout();

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(20, 26, 40);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Online Reservation Payment";

            // 
            // lblInfo
            // 
            lblInfo.Font = new Font("Segoe UI", 9F);
            lblInfo.ForeColor = Color.FromArgb(70, 78, 90);
            lblInfo.Location = new Point(20, 46);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(370, 54);
            lblInfo.Text = "Guest:\nRoom:\nReservation Fee: PHP 1,000.00";

            // 
            // lblChannel
            // 
            lblChannel.AutoSize = true;
            lblChannel.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblChannel.Location = new Point(20, 108);
            lblChannel.Name = "lblChannel";
            lblChannel.Text = "Online Payment Method *:";

            // 
            // cmbChannel
            // 
            cmbChannel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChannel.Items.AddRange(new object[]
            {
                "Online - GCash",
                "Online - Maya",
                "Online - QR Ph / Bank Transfer"
            });
            cmbChannel.Location = new Point(20, 130);
            cmbChannel.Name = "cmbChannel";
            cmbChannel.Size = new Size(370, 23);
            cmbChannel.SelectedIndexChanged += CmbChannel_SelectedIndexChanged;

            // 
            // pbQrCode
            // 
            pbQrCode.BackColor = Color.White;
            pbQrCode.BorderStyle = BorderStyle.FixedSingle;
            pbQrCode.Location = new Point(135, 166);
            pbQrCode.Name = "pbQrCode";
            pbQrCode.Size = new Size(140, 140);
            pbQrCode.SizeMode = PictureBoxSizeMode.Zoom;
            pbQrCode.TabStop = false;

            // 
            // lblQrCaption
            // 
            lblQrCaption.Font = new Font("Segoe UI", 8F);
            lblQrCaption.ForeColor = Color.FromArgb(95, 102, 114);
            lblQrCaption.Location = new Point(20, 310);
            lblQrCaption.Name = "lblQrCaption";
            lblQrCaption.Size = new Size(370, 20);
            lblQrCaption.Text = "Scan QR with your e-wallet/bank app, then enter Reference No.";
            lblQrCaption.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblRef
            // 
            lblRef.AutoSize = true;
            lblRef.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblRef.Location = new Point(20, 334);
            lblRef.Name = "lblRef";
            lblRef.Text = "Payment Reference Number *:";

            // 
            // txtReferenceNumber
            // 
            txtReferenceNumber.Location = new Point(20, 356);
            txtReferenceNumber.Name = "txtReferenceNumber";
            txtReferenceNumber.PlaceholderText = "Enter reference number after scanning & paying";
            txtReferenceNumber.Size = new Size(370, 23);

            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(238, 236, 203);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(20, 26, 40);
            btnCancel.Location = new Point(196, 396);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(92, 34);
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;

            // 
            // btnConfirmPayment
            // 
            btnConfirmPayment.BackColor = Color.FromArgb(184, 172, 102);
            btnConfirmPayment.FlatAppearance.BorderSize = 0;
            btnConfirmPayment.FlatStyle = FlatStyle.Flat;
            btnConfirmPayment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirmPayment.ForeColor = Color.White;
            btnConfirmPayment.Location = new Point(298, 396);
            btnConfirmPayment.Name = "btnConfirmPayment";
            btnConfirmPayment.Size = new Size(92, 34);
            btnConfirmPayment.Text = "Confirm Paid";
            btnConfirmPayment.UseVisualStyleBackColor = false;
            btnConfirmPayment.Click += BtnConfirmPayment_Click;

            // 
            // ReservationPaymentForm
            // 
            AcceptButton = btnConfirmPayment;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(410, 445);
            Controls.AddRange(new Control[]
            {
                lblTitle,
                lblInfo,
                lblChannel,
                cmbChannel,
                pbQrCode,
                lblQrCaption,
                lblRef,
                txtReferenceNumber,
                btnCancel,
                btnConfirmPayment
            });
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReservationPaymentForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reservation Payment - Online QR";

            ((System.ComponentModel.ISupportInitialize)pbQrCode).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}