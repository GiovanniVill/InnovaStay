using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class GuestBookingModal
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
            pnlBanner = new Panel();
            lblHeader = new Label();
            lblRoomSummary = new Label();
            lblCheckInDate = new Label();
            dtpCheckInDate = new DateTimePicker();
            lblCheckInTime = new Label();
            dtpCheckInTime = new DateTimePicker();
            lblCheckOutDate = new Label();
            dtpCheckOutDate = new DateTimePicker();
            lblCheckOutTime = new Label();
            dtpCheckOutTime = new DateTimePicker();
            lblTotalEstimate = new Label();
            btnConfirmBooking = new Button();
            btnCancel = new Button();
            pnlBanner.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBanner
            // 
            pnlBanner.BackColor = Color.DarkKhaki;
            pnlBanner.Controls.Add(lblHeader);
            pnlBanner.Controls.Add(lblRoomSummary);
            pnlBanner.Dock = DockStyle.Top;
            pnlBanner.Location = new Point(0, 0);
            pnlBanner.Margin = new Padding(3, 4, 3, 4);
            pnlBanner.Name = "pnlBanner";
            pnlBanner.Size = new Size(583, 109);
            pnlBanner.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(30, 20);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(255, 32);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Quick Room Booking";
            // 
            // lblRoomSummary
            // 
            lblRoomSummary.AutoSize = true;
            lblRoomSummary.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomSummary.ForeColor = Color.FromArgb(238, 236, 203);
            lblRoomSummary.Location = new Point(32, 60);
            lblRoomSummary.Name = "lblRoomSummary";
            lblRoomSummary.Size = new Size(324, 21);
            lblRoomSummary.TabIndex = 1;
            lblRoomSummary.Text = "Single Room #101  •  PHP 2,500.00 / night";
            // 
            // lblCheckInDate
            // 
            lblCheckInDate.AutoSize = true;
            lblCheckInDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckInDate.Location = new Point(32, 144);
            lblCheckInDate.Name = "lblCheckInDate";
            lblCheckInDate.Size = new Size(120, 21);
            lblCheckInDate.TabIndex = 1;
            lblCheckInDate.Text = "Check-In Date:";
            // 
            // dtpCheckInDate
            // 
            dtpCheckInDate.Font = new Font("Segoe UI", 9.5F);
            dtpCheckInDate.Format = DateTimePickerFormat.Short;
            dtpCheckInDate.Location = new Point(32, 171);
            dtpCheckInDate.Margin = new Padding(3, 4, 3, 4);
            dtpCheckInDate.Name = "dtpCheckInDate";
            dtpCheckInDate.Size = new Size(142, 29);
            dtpCheckInDate.TabIndex = 2;
            // 
            // lblCheckInTime
            // 
            lblCheckInTime.AutoSize = true;
            lblCheckInTime.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckInTime.Location = new Point(184, 144);
            lblCheckInTime.Name = "lblCheckInTime";
            lblCheckInTime.Size = new Size(122, 21);
            lblCheckInTime.TabIndex = 3;
            lblCheckInTime.Text = "Check-In Time:";
            // 
            // dtpCheckInTime
            // 
            dtpCheckInTime.CustomFormat = "hh:mm tt";
            dtpCheckInTime.Font = new Font("Segoe UI", 9.5F);
            dtpCheckInTime.Format = DateTimePickerFormat.Custom;
            dtpCheckInTime.Location = new Point(184, 171);
            dtpCheckInTime.Margin = new Padding(3, 4, 3, 4);
            dtpCheckInTime.Name = "dtpCheckInTime";
            dtpCheckInTime.ShowUpDown = true;
            dtpCheckInTime.Size = new Size(114, 29);
            dtpCheckInTime.TabIndex = 4;
            // 
            // lblCheckOutDate
            // 
            lblCheckOutDate.AutoSize = true;
            lblCheckOutDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckOutDate.Location = new Point(310, 144);
            lblCheckOutDate.Name = "lblCheckOutDate";
            lblCheckOutDate.Size = new Size(133, 21);
            lblCheckOutDate.TabIndex = 5;
            lblCheckOutDate.Text = "Check-Out Date:";
            // 
            // dtpCheckOutDate
            // 
            dtpCheckOutDate.Font = new Font("Segoe UI", 9.5F);
            dtpCheckOutDate.Format = DateTimePickerFormat.Short;
            dtpCheckOutDate.Location = new Point(310, 171);
            dtpCheckOutDate.Margin = new Padding(3, 4, 3, 4);
            dtpCheckOutDate.Name = "dtpCheckOutDate";
            dtpCheckOutDate.Size = new Size(139, 29);
            dtpCheckOutDate.TabIndex = 6;
            // 
            // lblCheckOutTime
            // 
            lblCheckOutTime.AutoSize = true;
            lblCheckOutTime.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckOutTime.Location = new Point(458, 144);
            lblCheckOutTime.Name = "lblCheckOutTime";
            lblCheckOutTime.Size = new Size(84, 21);
            lblCheckOutTime.TabIndex = 7;
            lblCheckOutTime.Text = "Out Time:";
            // 
            // dtpCheckOutTime
            // 
            dtpCheckOutTime.CustomFormat = "hh:mm tt";
            dtpCheckOutTime.Font = new Font("Segoe UI", 9.5F);
            dtpCheckOutTime.Format = DateTimePickerFormat.Custom;
            dtpCheckOutTime.Location = new Point(458, 171);
            dtpCheckOutTime.Margin = new Padding(3, 4, 3, 4);
            dtpCheckOutTime.Name = "dtpCheckOutTime";
            dtpCheckOutTime.ShowUpDown = true;
            dtpCheckOutTime.Size = new Size(92, 29);
            dtpCheckOutTime.TabIndex = 8;
            // 
            // lblTotalEstimate
            // 
            lblTotalEstimate.AutoSize = true;
            lblTotalEstimate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalEstimate.ForeColor = Color.FromArgb(0, 128, 105);
            lblTotalEstimate.Location = new Point(32, 229);
            lblTotalEstimate.Name = "lblTotalEstimate";
            lblTotalEstimate.Size = new Size(270, 25);
            lblTotalEstimate.TabIndex = 9;
            lblTotalEstimate.Text = "Total (1 Night): PHP 2,500.00";
            // 
            // btnConfirmBooking
            // 
            btnConfirmBooking.BackColor = Color.FromArgb(184, 172, 102);
            btnConfirmBooking.Cursor = Cursors.Hand;
            btnConfirmBooking.FlatAppearance.BorderSize = 0;
            btnConfirmBooking.FlatStyle = FlatStyle.Flat;
            btnConfirmBooking.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnConfirmBooking.ForeColor = Color.White;
            btnConfirmBooking.Location = new Point(32, 283);
            btnConfirmBooking.Margin = new Padding(3, 4, 3, 4);
            btnConfirmBooking.Name = "btnConfirmBooking";
            btnConfirmBooking.Size = new Size(363, 51);
            btnConfirmBooking.TabIndex = 10;
            btnConfirmBooking.Text = "Confirm Reservation";
            btnConfirmBooking.UseVisualStyleBackColor = false;
            btnConfirmBooking.Click += btnConfirmBooking_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(238, 236, 203);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(20, 26, 40);
            btnCancel.Location = new Point(409, 283);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(142, 51);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // GuestBookingModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(583, 365);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirmBooking);
            Controls.Add(lblTotalEstimate);
            Controls.Add(dtpCheckOutTime);
            Controls.Add(lblCheckOutTime);
            Controls.Add(dtpCheckOutDate);
            Controls.Add(lblCheckOutDate);
            Controls.Add(dtpCheckInTime);
            Controls.Add(lblCheckInTime);
            Controls.Add(dtpCheckInDate);
            Controls.Add(lblCheckInDate);
            Controls.Add(pnlBanner);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "GuestBookingModal";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reserve Room - InnovaStay";
            pnlBanner.ResumeLayout(false);
            pnlBanner.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBanner;
        private Label lblHeader;
        private Label lblRoomSummary;
        private Label lblCheckInDate;
        private DateTimePicker dtpCheckInDate;
        private Label lblCheckInTime;
        private DateTimePicker dtpCheckInTime;
        private Label lblCheckOutDate;
        private DateTimePicker dtpCheckOutDate;
        private Label lblCheckOutTime;
        private DateTimePicker dtpCheckOutTime;
        private Label lblTotalEstimate;
        private Button btnConfirmBooking;
        private Button btnCancel;
    }
}