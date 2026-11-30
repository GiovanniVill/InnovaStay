using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Model;

namespace UI
{
    partial class RoomMaintenanceForm
    {
        private System.ComponentModel.IContainer components = null;

        private int _hoveredViewRowIndex = -1;

        private static readonly Dictionary<string, Image?> _roomImageCache =
            new Dictionary<string, Image?>(StringComparer.OrdinalIgnoreCase);

        // Cached GDI+ Resources for flicker-free card painting
        private static readonly Font TitleFont = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        private static readonly Font SubBoldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        private static readonly Font OccBoldFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        private static readonly Font BodyFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        private static readonly Font SmallFont = new Font("Segoe UI", 8F, FontStyle.Regular);
        private static readonly Font PriceFont = new Font("Segoe UI", 14F, FontStyle.Bold);
        private static readonly Font BtnFont = new Font("Segoe UI", 9F, FontStyle.Bold);

        private static readonly SolidBrush NavyBrush = new SolidBrush(Color.FromArgb(20, 26, 40));
        private static readonly SolidBrush TealBrush = new SolidBrush(Color.FromArgb(0, 128, 105));
        private static readonly SolidBrush MutedBrush = new SolidBrush(Color.FromArgb(95, 102, 114));
        private static readonly SolidBrush DarkBrush = new SolidBrush(Color.FromArgb(45, 50, 60));
        private static readonly SolidBrush CreamBrush = new SolidBrush(Color.FromArgb(249, 248, 236));
        private static readonly SolidBrush SelectionBrush = new SolidBrush(Color.FromArgb(238, 236, 203));
        private static readonly SolidBrush OliveBtnBrush = new SolidBrush(Color.FromArgb(184, 172, 102));
        private static readonly SolidBrush OliveHoverBrush = new SolidBrush(Color.FromArgb(156, 144, 78));
        private static readonly SolidBrush AvailBgBrush = new SolidBrush(Color.FromArgb(228, 246, 236));
        private static readonly SolidBrush AvailFgBrush = new SolidBrush(Color.FromArgb(0, 128, 85));
        private static readonly SolidBrush ResBgBrush = new SolidBrush(Color.FromArgb(254, 243, 199));
        private static readonly SolidBrush ResFgBrush = new SolidBrush(Color.FromArgb(180, 83, 9));
        private static readonly SolidBrush OccBgBrush = new SolidBrush(Color.FromArgb(253, 234, 236));
        private static readonly SolidBrush OccFgBrush = new SolidBrush(Color.FromArgb(190, 45, 55));
        private static readonly Pen BorderPen = new Pen(Color.FromArgb(222, 226, 232), 1f);

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeGridDesignBehavior()
        {
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                dgvRooms,
                new object[] { true });

            dgvRooms.CellPainting -= DgvRooms_CellPainting;
            dgvRooms.CellPainting += DgvRooms_CellPainting;

            dgvRooms.CellMouseMove -= DgvRooms_CellMouseMove;
            dgvRooms.CellMouseMove += DgvRooms_CellMouseMove;

            dgvRooms.MouseLeave -= DgvRooms_MouseLeave;
            dgvRooms.MouseLeave += DgvRooms_MouseLeave;
        }

        private static Rectangle GetViewButtonBounds(Rectangle cellBounds)
        {
            int btnWidth = 108;
            int btnHeight = 32;
            int rightEdge = cellBounds.Right - 14;
            return new Rectangle(rightEdge - btnWidth, cellBounds.Top + 106, btnWidth, btnHeight);
        }

        private void DgvRooms_CellMouseMove(object? sender, DataGridViewCellMouseEventArgs e)
        {
            int newHover = -1;
            if (e.RowIndex >= 0 && e.ColumnIndex == 2)
            {
                Rectangle cellBounds = dgvRooms.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                Rectangle viewBtnRect = GetViewButtonBounds(new Rectangle(0, 0, cellBounds.Width, cellBounds.Height));
                if (viewBtnRect.Contains(e.Location))
                {
                    newHover = e.RowIndex;
                }
            }

            if (_hoveredViewRowIndex != newHover)
            {
                int oldHover = _hoveredViewRowIndex;
                _hoveredViewRowIndex = newHover;
                dgvRooms.Cursor = newHover >= 0 ? Cursors.Hand : Cursors.Default;

                if (oldHover >= 0 && oldHover < dgvRooms.Rows.Count)
                    dgvRooms.InvalidateCell(2, oldHover);
                if (newHover >= 0 && newHover < dgvRooms.Rows.Count)
                    dgvRooms.InvalidateCell(2, newHover);
            }
        }

        private void DgvRooms_MouseLeave(object? sender, EventArgs e)
        {
            if (_hoveredViewRowIndex >= 0)
            {
                int old = _hoveredViewRowIndex;
                _hoveredViewRowIndex = -1;
                dgvRooms.Cursor = Cursors.Default;
                if (old < dgvRooms.Rows.Count)
                    dgvRooms.InvalidateCell(2, old);
            }
        }

        private static Image? GetRoomThumbnail(string roomType)
        {
            string key = string.IsNullOrWhiteSpace(roomType) ? "Single" : roomType.Trim();
            if (_roomImageCache.TryGetValue(key, out var cached))
                return cached;

            string baseName = key.ToLower() switch
            {
                "deluxe" => "deluxe",
                "suite" => "suite",
                _ => "single"
            };

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RoomImages");
            string[] extensions = { ".png", ".jpg", ".jpeg" };

            Image? loaded = null;
            foreach (string ext in extensions)
            {
                string fullPath = Path.Combine(folder, baseName + ext);
                if (File.Exists(fullPath))
                {
                    byte[] bytes = File.ReadAllBytes(fullPath);
                    using var ms = new MemoryStream(bytes);
                    using var raw = Image.FromStream(ms);

                    var scaled = new Bitmap(155, 157);
                    using (var g = Graphics.FromImage(scaled))
                    {
                        DrawImageCover(g, raw, new Rectangle(0, 0, 155, 157));
                    }
                    loaded = scaled;
                    break;
                }
            }

            _roomImageCache[key] = loaded;
            return loaded;
        }

        private static void DrawImageCover(Graphics g, Image img, Rectangle destRect)
        {
            float srcRatio = (float)img.Width / img.Height;
            float destRatio = (float)destRect.Width / destRect.Height;

            Rectangle srcRect;
            if (srcRatio > destRatio)
            {
                int newWidth = (int)(img.Height * destRatio);
                int xOffset = (img.Width - newWidth) / 2;
                srcRect = new Rectangle(xOffset, 0, newWidth, img.Height);
            }
            else
            {
                int newHeight = (int)(img.Width / destRatio);
                int yOffset = (img.Height - newHeight) / 2;
                srcRect = new Rectangle(0, yOffset, img.Width, newHeight);
            }

            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(img, destRect, srcRect, GraphicsUnit.Pixel);
        }

        private void DgvRooms_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var room = dgvRooms.Rows[e.RowIndex].Tag as RoomModel;
            if (room == null) return;

            e.Handled = true;
            Graphics g = e.Graphics!;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            bool isSelected = dgvRooms.Rows[e.RowIndex].Selected;
            Brush bgBrush = isSelected ? SelectionBrush : (e.ColumnIndex == 0 ? CreamBrush : Brushes.White);
            g.FillRectangle(bgBrush, e.CellBounds);

            g.DrawLine(BorderPen, e.CellBounds.Right - 1, e.CellBounds.Top, e.CellBounds.Right - 1, e.CellBounds.Bottom);
            g.DrawLine(BorderPen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);

            string type = string.IsNullOrWhiteSpace(room.RoomType) ? "Single" : room.RoomType;
            int maxBeds = GetMaxBedsForRoomType(type);
            int beds = Math.Clamp(Math.Max(1, room.BedCount), 1, maxBeds);
            string bedType = string.IsNullOrWhiteSpace(room.BedType) ? "Single Bed" : room.BedType;
            int cap = Math.Max(1, room.Capacity);
            var (area, view, breakfast, packageInc, amenities) = GetRoomTierDetails(type);

            int x = e.CellBounds.Left + 14;
            int y = e.CellBounds.Top + 14;

            if (e.ColumnIndex == 0)
            {
                var imgRect = new Rectangle(
                    e.CellBounds.Left + 12,
                    e.CellBounds.Top + 14,
                    155,
                    e.CellBounds.Height - 28);

                Image? thumb = GetRoomThumbnail(type);
                if (thumb != null)
                {
                    g.DrawImageUnscaled(thumb, imgRect.Left, imgRect.Top);
                }
                else
                {
                    g.FillRectangle(NavyBrush, imgRect);
                    g.DrawString(type.ToUpper(), SubBoldFont, Brushes.White, imgRect.Left + 24, imgRect.Top + 68);
                }

                g.DrawRectangle(BorderPen, imgRect);

                int textX = imgRect.Right + 14;
                int textY = e.CellBounds.Top + 14;

                g.DrawString($"{type} Room  •  #{room.RoomNumber}", TitleFont, NavyBrush, textX, textY);
                textY += 26;

                g.DrawString($"▣ {area}   |   Max {cap} {(cap == 1 ? "Guest" : "Guests")}", BodyFont, DarkBrush, textX, textY);
                textY += 18;
                g.DrawString($"🚭 Non-smoking   •   ⛰ {view}", BodyFont, MutedBrush, textX, textY);
                textY += 26;

                int col2X = textX + 115;
                for (int i = 0; i < amenities.Length; i++)
                {
                    int drawX = (i % 2 == 0) ? textX : col2X;
                    int drawY = textY + (i / 2) * 21;
                    g.DrawString($"✓ {amenities[i]}", SmallFont, DarkBrush, drawX, drawY);
                }
            }
            else if (e.ColumnIndex == 1)
            {
                string plural = (beds > 1 && !bedType.EndsWith("s")) ? "s" : "";
                g.DrawString($"{beds} {bedType}{plural}  ›", SubBoldFont, NavyBrush, x, y);
                y += 24;

                string occHeadline = GetOccupancyHeadline(cap);
                g.DrawString($"👥 {occHeadline}", OccBoldFont, NavyBrush, x, y);
                y += 24;

                g.DrawString($"☕ {breakfast}", BodyFont, TealBrush, x, y);
                y += 26;

                g.DrawString("Package inclusions", SubBoldFont, NavyBrush, x, y);
                y += 20;

                g.DrawString($"♥ {packageInc}", BodyFont, DarkBrush, x, y);
            }
            else if (e.ColumnIndex == 2)
            {
                int rightEdge = e.CellBounds.Right - 14;
                string statusText = string.IsNullOrWhiteSpace(room.Status) ? "Available" : room.Status.Trim();
                bool isAvail = statusText.Equals("Available", StringComparison.OrdinalIgnoreCase);
                bool isReserved = statusText.Equals("Reserved", StringComparison.OrdinalIgnoreCase);

                SizeF statusSize = g.MeasureString(statusText, SmallFont);
                var statusRect = new Rectangle(
                    rightEdge - (int)statusSize.Width - 16,
                    y,
                    (int)statusSize.Width + 16,
                    22);

                Brush badgeBg = isAvail ? AvailBgBrush : (isReserved ? ResBgBrush : OccBgBrush);
                Brush badgeFg = isAvail ? AvailFgBrush : (isReserved ? ResFgBrush : OccFgBrush);

                g.FillRectangle(badgeBg, statusRect);
                g.DrawString(statusText, SmallFont, badgeFg, statusRect.Left + 8, statusRect.Top + 4);

                y += 48;
                string priceText = $"PHP {room.PricePerNight:N2}";
                SizeF priceSize = g.MeasureString(priceText, PriceFont);
                g.DrawString(priceText, PriceFont, NavyBrush, rightEdge - priceSize.Width, y);

                Rectangle btnRect = GetViewButtonBounds(e.CellBounds);
                bool isHovered = (_hoveredViewRowIndex == e.RowIndex);
                g.FillRectangle(isHovered ? OliveHoverBrush : OliveBtnBrush, btnRect);

                string btnLabel = "View Room";
                SizeF lblSize = g.MeasureString(btnLabel, BtnFont);
                float textX = btnRect.Left + (btnRect.Width - lblSize.Width) / 2f;
                float textY = btnRect.Top + (btnRect.Height - lblSize.Height) / 2f;
                g.DrawString(btnLabel, BtnFont, Brushes.White, textX, textY);
            }
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlLeft = new Panel();
            lblRoomType = new Label();
            cmbRoomType = new ComboBox();
            lblRoomRate = new Label();
            txtRoomRate = new TextBox();
            lblBedType = new Label();
            cmbBedType = new ComboBox();
            lblBedCount = new Label();
            nudBedCount = new NumericUpDown();
            lblCapacity = new Label();
            txtCapacity = new TextBox();
            btnAddRoom = new Button();
            btnEditRoom = new Button();
            pnlRight = new Panel();
            pnlHeader = new Panel();
            lblInventoryTitle = new Label();
            lblSearch = new Label();
            txtSearchRooms = new TextBox();
            btnClearSearchRooms = new Button();
            dgvRooms = new DataGridView();
            colOverview = new DataGridViewTextBoxColumn();
            colInclusions = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            DataGridViewCellStyle headerCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle defaultCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle altCellStyle = new DataGridViewCellStyle();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudBedCount).BeginInit();
            pnlRight.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(238, 236, 203);
            pnlLeft.Controls.Add(lblRoomType);
            pnlLeft.Controls.Add(cmbRoomType);
            pnlLeft.Controls.Add(lblRoomRate);
            pnlLeft.Controls.Add(txtRoomRate);
            pnlLeft.Controls.Add(lblBedType);
            pnlLeft.Controls.Add(cmbBedType);
            pnlLeft.Controls.Add(lblBedCount);
            pnlLeft.Controls.Add(nudBedCount);
            pnlLeft.Controls.Add(lblCapacity);
            pnlLeft.Controls.Add(txtCapacity);
            pnlLeft.Controls.Add(btnAddRoom);
            pnlLeft.Controls.Add(btnEditRoom);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(300, 720);
            pnlLeft.TabIndex = 0;
            // 
            // lblRoomType
            // 
            lblRoomType.AutoSize = true;
            lblRoomType.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblRoomType.ForeColor = Color.FromArgb(40, 40, 40);
            lblRoomType.Location = new Point(22, 26);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(73, 17);
            lblRoomType.TabIndex = 0;
            lblRoomType.Text = "Room Type:";
            // 
            // cmbRoomType
            // 
            cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomType.FlatStyle = FlatStyle.Flat;
            cmbRoomType.Font = new Font("Segoe UI", 10F);
            cmbRoomType.FormattingEnabled = true;
            cmbRoomType.Items.AddRange(new object[] { "Single", "Deluxe", "Suite" });
            cmbRoomType.Location = new Point(22, 48);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(254, 25);
            cmbRoomType.TabIndex = 1;
            // 
            // lblRoomRate
            // 
            lblRoomRate.AutoSize = true;
            lblRoomRate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblRoomRate.ForeColor = Color.FromArgb(40, 40, 40);
            lblRoomRate.Location = new Point(22, 88);
            lblRoomRate.Name = "lblRoomRate";
            lblRoomRate.Size = new Size(71, 17);
            lblRoomRate.TabIndex = 2;
            lblRoomRate.Text = "Room Rate:";
            // 
            // txtRoomRate
            // 
            txtRoomRate.BorderStyle = BorderStyle.FixedSingle;
            txtRoomRate.Font = new Font("Segoe UI", 10F);
            txtRoomRate.Location = new Point(22, 110);
            txtRoomRate.Name = "txtRoomRate";
            txtRoomRate.Size = new Size(254, 25);
            txtRoomRate.TabIndex = 3;
            txtRoomRate.Text = "2500.00";
            // 
            // lblBedType
            // 
            lblBedType.AutoSize = true;
            lblBedType.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblBedType.ForeColor = Color.FromArgb(40, 40, 40);
            lblBedType.Location = new Point(22, 150);
            lblBedType.Name = "lblBedType";
            lblBedType.Size = new Size(61, 17);
            lblBedType.TabIndex = 4;
            lblBedType.Text = "Bed Type:";
            // 
            // cmbBedType
            // 
            cmbBedType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBedType.FlatStyle = FlatStyle.Flat;
            cmbBedType.Font = new Font("Segoe UI", 10F);
            cmbBedType.FormattingEnabled = true;
            cmbBedType.Items.AddRange(new object[] { "Single Bed", "Queen Bed", "King Bed" });
            cmbBedType.Location = new Point(22, 172);
            cmbBedType.Name = "cmbBedType";
            cmbBedType.Size = new Size(254, 25);
            cmbBedType.TabIndex = 5;
            // 
            // lblBedCount
            // 
            lblBedCount.AutoSize = true;
            lblBedCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblBedCount.ForeColor = Color.FromArgb(40, 40, 40);
            lblBedCount.Location = new Point(22, 212);
            lblBedCount.Name = "lblBedCount";
            lblBedCount.Size = new Size(88, 17);
            lblBedCount.TabIndex = 6;
            lblBedCount.Text = "Beds (Max 2):";
            // 
            // nudBedCount
            // 
            nudBedCount.BorderStyle = BorderStyle.FixedSingle;
            nudBedCount.Font = new Font("Segoe UI", 10F);
            nudBedCount.Location = new Point(22, 234);
            nudBedCount.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            nudBedCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudBedCount.Name = "nudBedCount";
            nudBedCount.Size = new Size(118, 25);
            nudBedCount.TabIndex = 7;
            nudBedCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCapacity
            // 
            lblCapacity.AutoSize = true;
            lblCapacity.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblCapacity.ForeColor = Color.FromArgb(40, 40, 40);
            lblCapacity.Location = new Point(154, 212);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.Size = new Size(97, 17);
            lblCapacity.TabIndex = 8;
            lblCapacity.Text = "Guest Capacity:";
            // 
            // txtCapacity
            // 
            txtCapacity.BackColor = Color.FromArgb(245, 245, 240);
            txtCapacity.BorderStyle = BorderStyle.FixedSingle;
            txtCapacity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtCapacity.Location = new Point(154, 234);
            txtCapacity.Name = "txtCapacity";
            txtCapacity.ReadOnly = true;
            txtCapacity.Size = new Size(122, 25);
            txtCapacity.TabIndex = 9;
            txtCapacity.TabStop = false;
            txtCapacity.Text = "1 Guest";
            // 
            // btnAddRoom
            // 
            btnAddRoom.BackColor = Color.FromArgb(184, 172, 102);
            btnAddRoom.Cursor = Cursors.Hand;
            btnAddRoom.FlatAppearance.BorderSize = 0;
            btnAddRoom.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 150, 85);
            btnAddRoom.FlatStyle = FlatStyle.Flat;
            btnAddRoom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddRoom.ForeColor = Color.White;
            btnAddRoom.Location = new Point(22, 290);
            btnAddRoom.Name = "btnAddRoom";
            btnAddRoom.Size = new Size(120, 38);
            btnAddRoom.TabIndex = 10;
            btnAddRoom.Text = "Add Room";
            btnAddRoom.UseVisualStyleBackColor = false;
            btnAddRoom.Click += btnAddRoom_Click_1;
            // 
            // btnEditRoom
            // 
            btnEditRoom.BackColor = Color.FromArgb(184, 172, 102);
            btnEditRoom.Cursor = Cursors.Hand;
            btnEditRoom.FlatAppearance.BorderSize = 0;
            btnEditRoom.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 150, 85);
            btnEditRoom.FlatStyle = FlatStyle.Flat;
            btnEditRoom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEditRoom.ForeColor = Color.White;
            btnEditRoom.Location = new Point(156, 290);
            btnEditRoom.Name = "btnEditRoom";
            btnEditRoom.Size = new Size(120, 38);
            btnEditRoom.TabIndex = 11;
            btnEditRoom.Text = "Edit Room";
            btnEditRoom.UseVisualStyleBackColor = false;
            btnEditRoom.Click += btnEditRoom_Click_1;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(dgvRooms);
            pnlRight.Controls.Add(pnlHeader);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(300, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(920, 720);
            pnlRight.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(195, 198, 202);
            pnlHeader.Controls.Add(lblInventoryTitle);
            pnlHeader.Controls.Add(lblSearch);
            pnlHeader.Controls.Add(txtSearchRooms);
            pnlHeader.Controls.Add(btnClearSearchRooms);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(920, 44);
            pnlHeader.TabIndex = 0;
            // 
            // lblInventoryTitle
            // 
            lblInventoryTitle.AutoSize = true;
            lblInventoryTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblInventoryTitle.ForeColor = Color.FromArgb(20, 26, 40);
            lblInventoryTitle.Location = new Point(14, 11);
            lblInventoryTitle.Name = "lblInventoryTitle";
            lblInventoryTitle.Size = new Size(158, 20);
            lblInventoryTitle.TabIndex = 0;
            lblInventoryTitle.Text = "Room Inventory List";
            // 
            // lblSearch
            // 
            lblSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(20, 26, 40);
            lblSearch.Location = new Point(544, 13);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(47, 15);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search:";
            // 
            // txtSearchRooms
            // 
            txtSearchRooms.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearchRooms.BorderStyle = BorderStyle.FixedSingle;
            txtSearchRooms.Font = new Font("Segoe UI", 9.5F);
            txtSearchRooms.Location = new Point(602, 9);
            txtSearchRooms.Name = "txtSearchRooms";
            txtSearchRooms.PlaceholderText = "Room #, type, status...";
            txtSearchRooms.Size = new Size(230, 24);
            txtSearchRooms.TabIndex = 2;
            // 
            // btnClearSearchRooms
            // 
            btnClearSearchRooms.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearSearchRooms.BackColor = Color.FromArgb(184, 172, 102);
            btnClearSearchRooms.Cursor = Cursors.Hand;
            btnClearSearchRooms.FlatAppearance.BorderSize = 0;
            btnClearSearchRooms.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 150, 85);
            btnClearSearchRooms.FlatStyle = FlatStyle.Flat;
            btnClearSearchRooms.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearSearchRooms.ForeColor = Color.White;
            btnClearSearchRooms.Location = new Point(840, 9);
            btnClearSearchRooms.Name = "btnClearSearchRooms";
            btnClearSearchRooms.Size = new Size(65, 26);
            btnClearSearchRooms.TabIndex = 3;
            btnClearSearchRooms.Text = "Clear";
            btnClearSearchRooms.UseVisualStyleBackColor = false;
            // 
            // dgvRooms
            // 
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.AllowUserToDeleteRows = false;
            dgvRooms.AllowUserToResizeColumns = false;
            dgvRooms.AllowUserToResizeRows = false;
            altCellStyle.BackColor = Color.FromArgb(250, 250, 246);
            altCellStyle.SelectionBackColor = Color.FromArgb(238, 236, 203);
            altCellStyle.SelectionForeColor = Color.FromArgb(20, 26, 40);
            dgvRooms.AlternatingRowsDefaultCellStyle = altCellStyle;
            dgvRooms.AutoGenerateColumns = false;
            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.BackgroundColor = Color.FromArgb(245, 246, 248);
            dgvRooms.BorderStyle = BorderStyle.None;
            dgvRooms.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRooms.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerCellStyle.BackColor = Color.FromArgb(20, 26, 40);
            headerCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerCellStyle.ForeColor = Color.White;
            headerCellStyle.SelectionBackColor = Color.FromArgb(20, 26, 40);
            headerCellStyle.SelectionForeColor = Color.White;
            headerCellStyle.WrapMode = DataGridViewTriState.True;
            dgvRooms.ColumnHeadersDefaultCellStyle = headerCellStyle;
            dgvRooms.ColumnHeadersHeight = 38;
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRooms.Columns.AddRange(new DataGridViewColumn[] { colOverview, colInclusions, colPrice });
            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = Color.White;
            defaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            defaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            defaultCellStyle.SelectionBackColor = Color.FromArgb(238, 236, 203);
            defaultCellStyle.SelectionForeColor = Color.FromArgb(20, 26, 40);
            defaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvRooms.DefaultCellStyle = defaultCellStyle;
            dgvRooms.Dock = DockStyle.Fill;
            dgvRooms.EnableHeadersVisualStyles = false;
            dgvRooms.GridColor = Color.FromArgb(222, 226, 232);
            dgvRooms.Location = new Point(0, 44);
            dgvRooms.MultiSelect = false;
            dgvRooms.Name = "dgvRooms";
            dgvRooms.ReadOnly = true;
            dgvRooms.RowHeadersVisible = false;
            dgvRooms.RowTemplate.Height = 185;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.Size = new Size(920, 676);
            dgvRooms.TabIndex = 1;
            // 
            // colOverview
            // 
            colOverview.FillWeight = 44F;
            colOverview.HeaderText = "Room Type & Facilities";
            colOverview.Name = "colOverview";
            colOverview.ReadOnly = true;
            colOverview.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colInclusions
            // 
            colInclusions.FillWeight = 37F;
            colInclusions.HeaderText = "Recommended Configuration & Inclusions";
            colInclusions.Name = "colInclusions";
            colInclusions.ReadOnly = true;
            colInclusions.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPrice
            // 
            colPrice.FillWeight = 19F;
            colPrice.HeaderText = "Price per Night";
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // RoomMaintenanceForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(238, 236, 203);
            ClientSize = new Size(1220, 720);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RoomMaintenanceForm";
            Text = "RoomMaintenanceForm";
            Load += DesignRoomMaintenanceForm_Load_1;
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudBedCount).EndInit();
            pnlRight.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeft;
        private Label lblRoomType;
        private ComboBox cmbRoomType;
        private Label lblRoomRate;
        private TextBox txtRoomRate;
        private Label lblBedType;
        private ComboBox cmbBedType;
        private Label lblBedCount;
        private NumericUpDown nudBedCount;
        private Label lblCapacity;
        private TextBox txtCapacity;
        private Button btnAddRoom;
        private Button btnEditRoom;
        private Panel pnlRight;
        private Panel pnlHeader;
        private Label lblInventoryTitle;
        private Label lblSearch;
        private TextBox txtSearchRooms;
        private Button btnClearSearchRooms;
        private DataGridView dgvRooms;
        private DataGridViewTextBoxColumn colOverview;
        private DataGridViewTextBoxColumn colInclusions;
        private DataGridViewTextBoxColumn colPrice;
    }
}