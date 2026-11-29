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
            this.pnlBanner = new Panel();
            this.lblHeader = new Label();
            this.lblRoomSummary = new Label();
            this.lblCheckInDate = new Label();
            this.dtpCheckInDate = new DateTimePicker();
            this.lblCheckInTime = new Label();
            this.dtpCheckInTime = new DateTimePicker();
            this.lblCheckOutDate = new Label();
            this.dtpCheckOutDate = new DateTimePicker();
            this.lblCheckOutTime = new Label();
            this.dtpCheckOutTime = new DateTimePicker();
            this.lblTotalEstimate = new Label();
            this.btnConfirmBooking = new Button();
            this.btnCancel = new Button();
            this.pnlBanner.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBanner
            // 
            this.pnlBanner.BackColor = Color.FromArgb(20, 26, 40);
            this.pnlBanner.Controls.Add(this.lblHeader);
            this.pnlBanner.Controls.Add(this.lblRoomSummary);
            this.pnlBanner.Dock = DockStyle.Top;
            this.pnlBanner.Location = new Point(0, 0);
            this.pnlBanner.Name = "pnlBanner";
            this.pnlBanner.Size = new Size(510, 82);
            this.pnlBanner.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblHeader.ForeColor = Color.White;
            this.lblHeader.Location = new Point(26, 15);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new Size(192, 25);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Quick Room Booking";
            // 
            // lblRoomSummary
            // 
            this.lblRoomSummary.AutoSize = true;
            this.lblRoomSummary.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblRoomSummary.ForeColor = Color.FromArgb(238, 236, 203);
            this.lblRoomSummary.Location = new Point(28, 45);
            this.lblRoomSummary.Name = "lblRoomSummary";
            this.lblRoomSummary.Size = new Size(265, 17);
            this.lblRoomSummary.TabIndex = 1;
            this.lblRoomSummary.Text = "Single Room #101  •  PHP 2,500.00 / night";
            // 
            // lblCheckInDate
            // 
            this.lblCheckInDate.AutoSize = true;
            this.lblCheckInDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblCheckInDate.Location = new Point(28, 108);
            this.lblCheckInDate.Name = "lblCheckInDate";
            this.lblCheckInDate.Size = new Size(106, 17);
            this.lblCheckInDate.TabIndex = 1;
            this.lblCheckInDate.Text = "Check-In Date:";
            // 
            // dtpCheckInDate
            // 
            this.dtpCheckInDate.Font = new Font("Segoe UI", 9.5F);
            this.dtpCheckInDate.Format = DateTimePickerFormat.Short;
            this.dtpCheckInDate.Location = new Point(28, 128);
            this.dtpCheckInDate.Name = "dtpCheckInDate";
            this.dtpCheckInDate.Size = new Size(125, 24);
            this.dtpCheckInDate.TabIndex = 2;
            // 
            // lblCheckInTime
            // 
            this.lblCheckInTime.AutoSize = true;
            this.lblCheckInTime.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblCheckInTime.Location = new Point(161, 108);
            this.lblCheckInTime.Name = "lblCheckInTime";
            this.lblCheckInTime.Size = new Size(104, 17);
            this.lblCheckInTime.TabIndex = 3;
            this.lblCheckInTime.Text = "Check-In Time:";
            // 
            // dtpCheckInTime
            // 
            this.dtpCheckInTime.CustomFormat = "hh:mm tt";
            this.dtpCheckInTime.Font = new Font("Segoe UI", 9.5F);
            this.dtpCheckInTime.Format = DateTimePickerFormat.Custom;
            this.dtpCheckInTime.Location = new Point(161, 128);
            this.dtpCheckInTime.Name = "dtpCheckInTime";
            this.dtpCheckInTime.ShowUpDown = true;
            this.dtpCheckInTime.Size = new Size(100, 24);
            this.dtpCheckInTime.TabIndex = 4;
            // 
            // lblCheckOutDate
            // 
            this.lblCheckOutDate.AutoSize = true;
            this.lblCheckOutDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblCheckOutDate.Location = new Point(271, 108);
            this.lblCheckOutDate.Name = "lblCheckOutDate";
            this.lblCheckOutDate.Size = new Size(116, 17);
            this.lblCheckOutDate.TabIndex = 5;
            this.lblCheckOutDate.Text = "Check-Out Date:";
            // 
            // dtpCheckOutDate
            // 
            this.dtpCheckOutDate.Font = new Font("Segoe UI", 9.5F);
            this.dtpCheckOutDate.Format = DateTimePickerFormat.Short;
            this.dtpCheckOutDate.Location = new Point(271, 128);
            this.dtpCheckOutDate.Name = "dtpCheckOutDate";
            this.dtpCheckOutDate.Size = new Size(122, 24);
            this.dtpCheckOutDate.TabIndex = 6;
            // 
            // lblCheckOutTime
            // 
            this.lblCheckOutTime.AutoSize = true;
            this.lblCheckOutTime.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblCheckOutTime.Location = new Point(401, 108);
            this.lblCheckOutTime.Name = "lblCheckOutTime";
            this.lblCheckOutTime.Size = new Size(76, 17);
            this.lblCheckOutTime.TabIndex = 7;
            this.lblCheckOutTime.Text = "Out Time:";
            // 
            // dtpCheckOutTime
            // 
            this.dtpCheckOutTime.CustomFormat = "hh:mm tt";
            this.dtpCheckOutTime.Font = new Font("Segoe UI", 9.5F);
            this.dtpCheckOutTime.Format = DateTimePickerFormat.Custom;
            this.dtpCheckOutTime.Location = new Point(401, 128);
            this.dtpCheckOutTime.Name = "dtpCheckOutTime";
            this.dtpCheckOutTime.ShowUpDown = true;
            this.dtpCheckOutTime.Size = new Size(81, 24);
            this.dtpCheckOutTime.TabIndex = 8;
            // 
            // lblTotalEstimate
            // 
            this.lblTotalEstimate.AutoSize = true;
            this.lblTotalEstimate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTotalEstimate.ForeColor = Color.FromArgb(0, 128, 105);
            this.lblTotalEstimate.Location = new Point(28, 172);
            this.lblTotalEstimate.Name = "lblTotalEstimate";
            this.lblTotalEstimate.Size = new Size(228, 20);
            this.lblTotalEstimate.TabIndex = 9;
            this.lblTotalEstimate.Text = "Total (1 Night): PHP 2,500.00";
            // 
            // btnConfirmBooking
            // 
            this.btnConfirmBooking.BackColor = Color.FromArgb(184, 172, 102);
            this.btnConfirmBooking.Cursor = Cursors.Hand;
            this.btnConfirmBooking.FlatAppearance.BorderSize = 0;
            this.btnConfirmBooking.FlatStyle = FlatStyle.Flat;
            this.btnConfirmBooking.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnConfirmBooking.ForeColor = Color.White;
            this.btnConfirmBooking.Location = new Point(28, 212);
            this.btnConfirmBooking.Name = "btnConfirmBooking";
            this.btnConfirmBooking.Size = new Size(318, 38);
            this.btnConfirmBooking.TabIndex = 10;
            this.btnConfirmBooking.Text = "Confirm Reservation";
            this.btnConfirmBooking.UseVisualStyleBackColor = false;
            this.btnConfirmBooking.Click += new EventHandler(this.btnConfirmBooking_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = Color.FromArgb(238, 236, 203);
            this.btnCancel.Cursor = Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnCancel.ForeColor = Color.FromArgb(20, 26, 40);
            this.btnCancel.Location = new Point(358, 212);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(124, 38);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
            // 
            // GuestBookingModal
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(510, 274);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnConfirmBooking);
            this.Controls.Add(this.lblTotalEstimate);
            this.Controls.Add(this.dtpCheckOutTime);
            this.Controls.Add(this.lblCheckOutTime);
            this.Controls.Add(this.dtpCheckOutDate);
            this.Controls.Add(this.lblCheckOutDate);
            this.Controls.Add(this.dtpCheckInTime);
            this.Controls.Add(this.lblCheckInTime);
            this.Controls.Add(this.dtpCheckInDate);
            this.Controls.Add(this.lblCheckInDate);
            this.Controls.Add(this.pnlBanner);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GuestBookingModal";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Reserve Room - InnovaStay";
            this.pnlBanner.ResumeLayout(false);
            this.pnlBanner.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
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