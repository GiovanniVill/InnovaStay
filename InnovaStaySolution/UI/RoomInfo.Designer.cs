using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace UI
{
    partial class RoomInfo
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

        private void ApplyStatusBadgeStyle(string status)
        {
            bool isAvail = string.Equals(status, "Available", StringComparison.OrdinalIgnoreCase);
            lblStatusBadge.Text = status;
            lblStatusBadge.BackColor = isAvail ? Color.FromArgb(228, 246, 236) : Color.FromArgb(253, 234, 236);
            lblStatusBadge.ForeColor = isAvail ? Color.FromArgb(0, 128, 85) : Color.FromArgb(190, 45, 55);
        }

        private void RenderAmenityChips(string[] amenities)
        {
            flpAmenities.Controls.Clear();
            foreach (string item in amenities)
            {
                var chip = new Label
                {
                    Text = $"✓  {item}",
                    AutoSize = false,
                    Size = new Size(225, 28),
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                    ForeColor = Color.FromArgb(40, 45, 55),
                    BackColor = Color.FromArgb(249, 248, 236),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(10, 0, 0, 0),
                    Margin = new Padding(0, 0, 10, 6)
                };
                flpAmenities.Controls.Add(chip);
            }
        }

        private void ApplyBannerPhotoByRoomType(string roomType)
        {
            string baseName = roomType.Trim().ToLower() switch
            {
                "deluxe" => "deluxe",
                "suite" => "suite",
                _ => "single"
            };

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RoomImages");
            string[] extensions = { ".png", ".jpg", ".jpeg" };

            foreach (string ext in extensions)
            {
                string fullPath = Path.Combine(folder, baseName + ext);
                if (File.Exists(fullPath))
                {
                    byte[] bytes = File.ReadAllBytes(fullPath);
                    using var ms = new MemoryStream(bytes);
                    using var raw = Image.FromStream(ms);

                    var bannerBmp = new Bitmap(760, 230);
                    using (var g = Graphics.FromImage(bannerBmp))
                    {
                        float srcRatio = (float)raw.Width / raw.Height;
                        float destRatio = 760f / 230f;

                        Rectangle srcRect;
                        if (srcRatio > destRatio)
                        {
                            int newW = (int)(raw.Height * destRatio);
                            srcRect = new Rectangle((raw.Width - newW) / 2, 0, newW, raw.Height);
                        }
                        else
                        {
                            int newH = (int)(raw.Width / destRatio);
                            srcRect = new Rectangle(0, (raw.Height - newH) / 2, raw.Width, newH);
                        }

                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.DrawImage(raw, new Rectangle(0, 0, 760, 230), srcRect, GraphicsUnit.Pixel);
                    }

                    pbRoomPhoto.SizeMode = PictureBoxSizeMode.Normal;
                    pbRoomPhoto.Image = bannerBmp;
                    return;
                }
            }
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlBanner = new Panel();
            pbRoomPhoto = new PictureBox();
            pnlHeaderBar = new Panel();
            lblRoomTitle = new Label();
            lblStatusBadge = new Label();
            lblPriceTag = new Label();
            pnlDetails = new Panel();
            lblOverviewHeading = new Label();
            lblRoomNumberVal = new Label();
            lblRoomTypeVal = new Label();
            lblRoomSizeVal = new Label();
            lblBedConfigVal = new Label();
            lblCapacityVal = new Label();
            lblViewPolicyVal = new Label();
            lblDescriptionHeading = new Label();
            lblDescriptionVal = new Label();
            lblAmenitiesHeading = new Label();
            flpAmenities = new FlowLayoutPanel();
            lblInclusionsHeading = new Label();
            lblInclusionsVal = new Label();
            btnClose = new Button();
            pnlBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbRoomPhoto).BeginInit();
            pnlHeaderBar.SuspendLayout();
            pnlDetails.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBanner
            // 
            pnlBanner.BackColor = Color.FromArgb(20, 26, 40);
            pnlBanner.Controls.Add(pbRoomPhoto);
            pnlBanner.Dock = DockStyle.Top;
            pnlBanner.Location = new Point(0, 0);
            pnlBanner.Name = "pnlBanner";
            pnlBanner.Size = new Size(760, 230);
            pnlBanner.TabIndex = 0;
            // 
            // pbRoomPhoto
            // 
            pbRoomPhoto.BackColor = Color.FromArgb(20, 26, 40);
            pbRoomPhoto.Dock = DockStyle.Fill;
            pbRoomPhoto.Location = new Point(0, 0);
            pbRoomPhoto.Name = "pbRoomPhoto";
            pbRoomPhoto.Size = new Size(760, 230);
            pbRoomPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            pbRoomPhoto.TabIndex = 0;
            pbRoomPhoto.TabStop = false;
            // 
            // pnlHeaderBar
            // 
            pnlHeaderBar.BackColor = Color.FromArgb(238, 236, 203);
            pnlHeaderBar.Controls.Add(lblRoomTitle);
            pnlHeaderBar.Controls.Add(lblStatusBadge);
            pnlHeaderBar.Controls.Add(lblPriceTag);
            pnlHeaderBar.Dock = DockStyle.Top;
            pnlHeaderBar.Location = new Point(0, 230);
            pnlHeaderBar.Name = "pnlHeaderBar";
            pnlHeaderBar.Size = new Size(760, 58);
            pnlHeaderBar.TabIndex = 1;
            // 
            // lblRoomTitle
            // 
            lblRoomTitle.AutoSize = true;
            lblRoomTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblRoomTitle.ForeColor = Color.FromArgb(20, 26, 40);
            lblRoomTitle.Location = new Point(22, 15);
            lblRoomTitle.Name = "lblRoomTitle";
            lblRoomTitle.Size = new Size(218, 28);
            lblRoomTitle.TabIndex = 0;
            lblRoomTitle.Text = "Single Room  •  #101";
            // 
            // lblStatusBadge
            // 
            lblStatusBadge.AutoSize = true;
            lblStatusBadge.BackColor = Color.FromArgb(228, 246, 236);
            lblStatusBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatusBadge.ForeColor = Color.FromArgb(0, 128, 85);
            lblStatusBadge.Location = new Point(260, 20);
            lblStatusBadge.Name = "lblStatusBadge";
            lblStatusBadge.Padding = new Padding(8, 3, 8, 3);
            lblStatusBadge.Size = new Size(72, 21);
            lblStatusBadge.TabIndex = 1;
            lblStatusBadge.Text = "Available";
            // 
            // lblPriceTag
            // 
            lblPriceTag.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPriceTag.AutoSize = true;
            lblPriceTag.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPriceTag.ForeColor = Color.FromArgb(20, 26, 40);
            lblPriceTag.Location = new Point(552, 16);
            lblPriceTag.Name = "lblPriceTag";
            lblPriceTag.Size = new Size(184, 25);
            lblPriceTag.TabIndex = 2;
            lblPriceTag.Text = "PHP 2,500.00 / night";
            // 
            // pnlDetails
            // 
            pnlDetails.BackColor = Color.White;
            pnlDetails.Controls.Add(lblOverviewHeading);
            pnlDetails.Controls.Add(lblRoomNumberVal);
            pnlDetails.Controls.Add(lblRoomTypeVal);
            pnlDetails.Controls.Add(lblRoomSizeVal);
            pnlDetails.Controls.Add(lblBedConfigVal);
            pnlDetails.Controls.Add(lblCapacityVal);
            pnlDetails.Controls.Add(lblViewPolicyVal);
            pnlDetails.Controls.Add(lblDescriptionHeading);
            pnlDetails.Controls.Add(lblDescriptionVal);
            pnlDetails.Controls.Add(lblAmenitiesHeading);
            pnlDetails.Controls.Add(flpAmenities);
            pnlDetails.Controls.Add(lblInclusionsHeading);
            pnlDetails.Controls.Add(lblInclusionsVal);
            pnlDetails.Controls.Add(btnClose);
            pnlDetails.Dock = DockStyle.Fill;
            pnlDetails.Location = new Point(0, 288);
            pnlDetails.Name = "pnlDetails";
            pnlDetails.Size = new Size(760, 392);
            pnlDetails.TabIndex = 2;
            // 
            // lblOverviewHeading
            // 
            lblOverviewHeading.AutoSize = true;
            lblOverviewHeading.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblOverviewHeading.ForeColor = Color.FromArgb(20, 26, 40);
            lblOverviewHeading.Location = new Point(24, 14);
            lblOverviewHeading.Name = "lblOverviewHeading";
            lblOverviewHeading.Size = new Size(161, 19);
            lblOverviewHeading.TabIndex = 0;
            lblOverviewHeading.Text = "Room Specifications";
            // 
            // lblRoomNumberVal
            // 
            lblRoomNumberVal.AutoSize = true;
            lblRoomNumberVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblRoomNumberVal.ForeColor = Color.FromArgb(45, 50, 60);
            lblRoomNumberVal.Location = new Point(24, 40);
            lblRoomNumberVal.Name = "lblRoomNumberVal";
            lblRoomNumberVal.Size = new Size(140, 17);
            lblRoomNumberVal.TabIndex = 1;
            lblRoomNumberVal.Text = "Room Number: #101";
            // 
            // lblRoomTypeVal
            // 
            lblRoomTypeVal.AutoSize = true;
            lblRoomTypeVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblRoomTypeVal.ForeColor = Color.FromArgb(45, 50, 60);
            lblRoomTypeVal.Location = new Point(275, 40);
            lblRoomTypeVal.Name = "lblRoomTypeVal";
            lblRoomTypeVal.Size = new Size(125, 17);
            lblRoomTypeVal.TabIndex = 2;
            lblRoomTypeVal.Text = "Category: Single";
            // 
            // lblRoomSizeVal
            // 
            lblRoomSizeVal.AutoSize = true;
            lblRoomSizeVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblRoomSizeVal.ForeColor = Color.FromArgb(45, 50, 60);
            lblRoomSizeVal.Location = new Point(515, 40);
            lblRoomSizeVal.Name = "lblRoomSizeVal";
            lblRoomSizeVal.Size = new Size(122, 17);
            lblRoomSizeVal.TabIndex = 3;
            lblRoomSizeVal.Text = "Floor Area: 22 m²";
            // 
            // lblBedConfigVal
            // 
            lblBedConfigVal.AutoSize = true;
            lblBedConfigVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblBedConfigVal.ForeColor = Color.FromArgb(45, 50, 60);
            lblBedConfigVal.Location = new Point(24, 65);
            lblBedConfigVal.Name = "lblBedConfigVal";
            lblBedConfigVal.Size = new Size(165, 17);
            lblBedConfigVal.TabIndex = 4;
            lblBedConfigVal.Text = "Bed Setup: 1 Single Bed";
            // 
            // lblCapacityVal
            // 
            lblCapacityVal.AutoSize = true;
            lblCapacityVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblCapacityVal.ForeColor = Color.FromArgb(45, 50, 60);
            lblCapacityVal.Location = new Point(275, 65);
            lblCapacityVal.Name = "lblCapacityVal";
            lblCapacityVal.Size = new Size(148, 17);
            lblCapacityVal.TabIndex = 5;
            lblCapacityVal.Text = "Max Occupancy: 1 Guest";
            // 
            // lblViewPolicyVal
            // 
            lblViewPolicyVal.AutoSize = true;
            lblViewPolicyVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblViewPolicyVal.ForeColor = Color.FromArgb(45, 50, 60);
            lblViewPolicyVal.Location = new Point(515, 65);
            lblViewPolicyVal.Name = "lblViewPolicyVal";
            lblViewPolicyVal.Size = new Size(134, 17);
            lblViewPolicyVal.TabIndex = 6;
            lblViewPolicyVal.Text = "Policy: Non-smoking";
            // 
            // lblDescriptionHeading
            // 
            lblDescriptionHeading.AutoSize = true;
            lblDescriptionHeading.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDescriptionHeading.ForeColor = Color.FromArgb(20, 26, 40);
            lblDescriptionHeading.Location = new Point(24, 98);
            lblDescriptionHeading.Name = "lblDescriptionHeading";
            lblDescriptionHeading.Size = new Size(133, 19);
            lblDescriptionHeading.TabIndex = 7;
            lblDescriptionHeading.Text = "Room Description";
            // 
            // lblDescriptionVal
            // 
            lblDescriptionVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblDescriptionVal.ForeColor = Color.FromArgb(70, 76, 88);
            lblDescriptionVal.Location = new Point(24, 121);
            lblDescriptionVal.Name = "lblDescriptionVal";
            lblDescriptionVal.Size = new Size(710, 40);
            lblDescriptionVal.TabIndex = 8;
            lblDescriptionVal.Text = "22 m² Single Room (Courtyard / Mountain View, Non-smoking) • 1 Single Bed • Fits 1 adult, suitable for your stay";
            // 
            // lblAmenitiesHeading
            // 
            lblAmenitiesHeading.AutoSize = true;
            lblAmenitiesHeading.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblAmenitiesHeading.ForeColor = Color.FromArgb(20, 26, 40);
            lblAmenitiesHeading.Location = new Point(24, 170);
            lblAmenitiesHeading.Name = "lblAmenitiesHeading";
            lblAmenitiesHeading.Size = new Size(184, 19);
            lblAmenitiesHeading.TabIndex = 9;
            lblAmenitiesHeading.Text = "Room Amenities & Facilities";
            // 
            // flpAmenities
            // 
            flpAmenities.Location = new Point(24, 195);
            flpAmenities.Name = "flpAmenities";
            flpAmenities.Size = new Size(710, 68);
            flpAmenities.TabIndex = 10;
            // 
            // lblInclusionsHeading
            // 
            lblInclusionsHeading.AutoSize = true;
            lblInclusionsHeading.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblInclusionsHeading.ForeColor = Color.FromArgb(20, 26, 40);
            lblInclusionsHeading.Location = new Point(24, 272);
            lblInclusionsHeading.Name = "lblInclusionsHeading";
            lblInclusionsHeading.Size = new Size(144, 19);
            lblInclusionsHeading.TabIndex = 11;
            lblInclusionsHeading.Text = "Package Inclusions";
            // 
            // lblInclusionsVal
            // 
            lblInclusionsVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblInclusionsVal.ForeColor = Color.FromArgb(0, 128, 105);
            lblInclusionsVal.Location = new Point(24, 296);
            lblInclusionsVal.Name = "lblInclusionsVal";
            lblInclusionsVal.Size = new Size(710, 38);
            lblInclusionsVal.TabIndex = 12;
            lblInclusionsVal.Text = "☕ Complimentary coffee & bottled water   •   ♥ Free High-Speed Wi-Fi & Gym Access";
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(184, 172, 102);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 150, 85);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(614, 342);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 36);
            btnClose.TabIndex = 13;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // RoomInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(760, 680);
            Controls.Add(pnlDetails);
            Controls.Add(pnlHeaderBar);
            Controls.Add(pnlBanner);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RoomInfo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Room Details - InnovaStay";
            pnlBanner.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbRoomPhoto).EndInit();
            pnlHeaderBar.ResumeLayout(false);
            pnlHeaderBar.PerformLayout();
            pnlDetails.ResumeLayout(false);
            pnlDetails.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBanner;
        private PictureBox pbRoomPhoto;
        private Panel pnlHeaderBar;
        private Label lblRoomTitle;
        private Label lblStatusBadge;
        private Label lblPriceTag;
        private Panel pnlDetails;
        private Label lblOverviewHeading;
        private Label lblRoomNumberVal;
        private Label lblRoomTypeVal;
        private Label lblRoomSizeVal;
        private Label lblBedConfigVal;
        private Label lblCapacityVal;
        private Label lblViewPolicyVal;
        private Label lblDescriptionHeading;
        private Label lblDescriptionVal;
        private Label lblAmenitiesHeading;
        private FlowLayoutPanel flpAmenities;
        private Label lblInclusionsHeading;
        private Label lblInclusionsVal;
        private Button btnClose;
    }
}