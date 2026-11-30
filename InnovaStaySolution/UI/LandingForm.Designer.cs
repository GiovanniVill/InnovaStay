using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace UI
{
    partial class LandingForm
    {
        private System.ComponentModel.IContainer components = null;

        private Image? _heroBannerBg;

        private NumericUpDown? _nudAdults;
        private NumericUpDown? _nudChildren;
        private NumericUpDown? _nudRoomsWanted;
        private Label? _lblAdults;
        private Label? _lblChildren;
        private Label? _lblRoomsWanted;

        private Panel? _pnlRoomCart;
        private Label? _lblCartSummary;
        private Button? _btnClearCart;
        private Button? _btnCheckoutCart;

        private static readonly Color NavyDark = Color.FromArgb(20, 26, 40);
        private static readonly Color OliveGold = Color.FromArgb(184, 172, 102);
        private static readonly Color InCartTeal = Color.FromArgb(0, 128, 105);
        private static readonly Color ReservedBadgeRed = Color.FromArgb(180, 55, 45);
        private static readonly Color ReservedButtonGray = Color.FromArgb(145, 148, 154);
        private static readonly Color BorderLight = Color.FromArgb(222, 226, 232);

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void ApplyLandingThemeAndControls()
        {
            WindowState = FormWindowState.Maximized;

            if (_nudAdults == null)
            {
                try
                {
                    nudSearchGuests.Visible = false;
                    nudSearchGuests.Enabled = false;
                }
                catch
                {
                    // Ignore if designer control name differs
                }

                foreach (Control ctrl in pnlSearchBox.Controls)
                {
                    if (ctrl is Label lbl &&
                        string.Equals(lbl.Text?.Trim(), "Guests", StringComparison.OrdinalIgnoreCase))
                    {
                        lbl.Visible = false;
                    }
                }

                int rowTopLabel = cmbSearchRoomType.Top - 18;
                int rowTopInput = cmbSearchRoomType.Top;
                int inputHeight = cmbSearchRoomType.Height;
                int baseLeft = cmbSearchRoomType.Right + 18;
                int boxWidth = 88;
                int gap = 14;

                Label MakeLabel(string text, int x) => new Label
                {
                    Text = text,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = NavyDark,
                    Location = new Point(x, rowTopLabel),
                    AutoSize = true
                };

                NumericUpDown MakeCounter(string name, int x, int min, int max, int initial) => new NumericUpDown
                {
                    Name = name,
                    Minimum = min,
                    Maximum = max,
                    Value = initial,
                    Font = new Font("Segoe UI", 9F),
                    Size = new Size(boxWidth, inputHeight),
                    Location = new Point(x, rowTopInput)
                };

                int xAdults = baseLeft;
                int xChildren = xAdults + boxWidth + gap;
                int xRooms = xChildren + boxWidth + gap;

                _lblAdults = MakeLabel("Adults", xAdults);
                _nudAdults = MakeCounter("nudAdults", xAdults, 1, 20, 1);

                _lblChildren = MakeLabel("Children", xChildren);
                _nudChildren = MakeCounter("nudChildren", xChildren, 0, 20, 0);

                _lblRoomsWanted = MakeLabel("Rooms wanted", xRooms);
                _nudRoomsWanted = MakeCounter("nudRoomsWanted", xRooms, 1, 10, 1);
                _nudRoomsWanted.ValueChanged += (s, e) => HandleRoomsWantedChanged();

                pnlSearchBox.Controls.AddRange(new Control[]
                {
                    _lblAdults, _nudAdults,
                    _lblChildren, _nudChildren,
                    _lblRoomsWanted, _nudRoomsWanted
                });
            }

            if (_pnlRoomCart == null)
            {
                Control parent = flpFeaturedRooms.Parent ?? pnlMainScroll;

                _pnlRoomCart = new Panel
                {
                    Name = "pnlRoomCart",
                    Size = new Size(1094, 52),
                    BackColor = NavyDark,
                    Visible = false
                };

                _lblCartSummary = new Label
                {
                    Text = "Room Cart: 0 / 1 rooms selected",
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(16, 16),
                    AutoSize = true
                };

                _btnClearCart = new Button
                {
                    Text = "Clear Cart",
                    Size = new Size(98, 32),
                    BackColor = Color.FromArgb(62, 70, 88),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                _btnClearCart.FlatAppearance.BorderSize = 0;
                _btnClearCart.Click += (s, e) => ClearRoomCart();

                _btnCheckoutCart = new Button
                {
                    Text = "Reserve Selected Rooms",
                    Size = new Size(232, 32),
                    BackColor = OliveGold,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                _btnCheckoutCart.FlatAppearance.BorderSize = 0;
                _btnCheckoutCart.Click += (s, e) => OpenCartReservationModal();

                _pnlRoomCart.Controls.AddRange(new Control[] { _lblCartSummary, _btnClearCart, _btnCheckoutCart });
                parent.Controls.Add(_pnlRoomCart);
                _pnlRoomCart.BringToFront();
            }

            LoadHeroBannerImage();
            pnlHero.Paint += PnlHero_Paint;
            Resize += (s, e) => CenterLandingSections();
            pnlMainScroll.Resize += (s, e) => CenterLandingSections();
        }

        private void LoadHeroBannerImage()
        {
            if (_heroBannerBg != null) return;

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RoomImages");
            string[] candidates = { "suite.png", "suite.jpg", "deluxe.png", "deluxe.jpg" };

            foreach (string file in candidates)
            {
                string fullPath = Path.Combine(folder, file);
                if (File.Exists(fullPath))
                {
                    byte[] bytes = File.ReadAllBytes(fullPath);
                    using var ms = new MemoryStream(bytes);
                    _heroBannerBg = Image.FromStream(ms);
                    break;
                }
            }
        }

        private void PnlHero_Paint(object? sender, PaintEventArgs e)
        {
            if (_heroBannerBg == null) return;

            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            float srcRatio = (float)_heroBannerBg.Width / _heroBannerBg.Height;
            float destRatio = (float)pnlHero.Width / pnlHero.Height;

            Rectangle srcRect = srcRatio > destRatio
                ? new Rectangle((_heroBannerBg.Width - (int)(_heroBannerBg.Height * destRatio)) / 2, 0, (int)(_heroBannerBg.Height * destRatio), _heroBannerBg.Height)
                : new Rectangle(0, (_heroBannerBg.Height - (int)(_heroBannerBg.Width / destRatio)) / 2, _heroBannerBg.Width, (int)(_heroBannerBg.Width / destRatio));

            g.DrawImage(_heroBannerBg, pnlHero.ClientRectangle, srcRect, GraphicsUnit.Pixel);

            using var overlay = new LinearGradientBrush(
                pnlHero.ClientRectangle,
                Color.FromArgb(215, 20, 26, 40),
                Color.FromArgb(115, 20, 26, 40),
                LinearGradientMode.Horizontal);
            g.FillRectangle(overlay, pnlHero.ClientRectangle);
        }

        private void CenterLandingSections()
        {
            int viewportWidth = Math.Max(1000, pnlMainScroll.ClientSize.Width);
            int contentWidth = 1102;
            int leftMargin = Math.Max(24, (viewportWidth - contentWidth) / 2);

            lblHeroTitle.Left = leftMargin;
            lblHeroSub.Left = leftMargin + 4;
            pnlSearchBox.Left = leftMargin + 4;
            pnlSearchBox.Width = contentWidth - 8;
            btnHeroSearch.Left = pnlSearchBox.Width - btnHeroSearch.Width - 18;

            lblFeaturedTitle.Left = leftMargin;

            int cardsTop = lblFeaturedTitle.Bottom + 12;
            if (_pnlRoomCart != null && _pnlRoomCart.Visible)
            {
                _pnlRoomCart.Left = leftMargin;
                _pnlRoomCart.Top = lblFeaturedTitle.Bottom + 10;
                _pnlRoomCart.Width = contentWidth - 8;

                if (_btnCheckoutCart != null && _btnClearCart != null)
                {
                    _btnCheckoutCart.Width = 232;
                    _btnCheckoutCart.Left = _pnlRoomCart.Width - _btnCheckoutCart.Width - 16;
                    _btnCheckoutCart.Top = 10;

                    _btnClearCart.Width = 98;
                    _btnClearCart.Left = _btnCheckoutCart.Left - _btnClearCart.Width - 10;
                    _btnClearCart.Top = 10;
                }

                cardsTop = _pnlRoomCart.Bottom + 14;
            }

            flpFeaturedRooms.Left = leftMargin;
            flpFeaturedRooms.Top = cardsTop;
            flpFeaturedRooms.MaximumSize = new Size(contentWidth + 20, 0);
        }

        private static Image? LoadCardPhoto(string roomType, int width, int height)
        {
            string baseName = roomType.Trim().ToLower() switch
            {
                "deluxe" => "deluxe",
                "suite" => "suite",
                _ => "single"
            };

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RoomImages");
            foreach (string ext in new[] { ".png", ".jpg", ".jpeg" })
            {
                string fullPath = Path.Combine(folder, baseName + ext);
                if (File.Exists(fullPath))
                {
                    byte[] bytes = File.ReadAllBytes(fullPath);
                    using var ms = new MemoryStream(bytes);
                    using var raw = Image.FromStream(ms);

                    var bmp = new Bitmap(width, height);
                    using (var g = Graphics.FromImage(bmp))
                    {
                        float srcRatio = (float)raw.Width / raw.Height;
                        float destRatio = (float)width / height;
                        Rectangle srcRect = srcRatio > destRatio
                            ? new Rectangle((raw.Width - (int)(raw.Height * destRatio)) / 2, 0, (int)(raw.Height * destRatio), raw.Height)
                            : new Rectangle(0, (raw.Height - (int)(raw.Width / destRatio)) / 2, raw.Width, (int)(raw.Width / destRatio));

                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.DrawImage(raw, new Rectangle(0, 0, width, height), srcRect, GraphicsUnit.Pixel);
                    }
                    return bmp;
                }
            }
            return null;
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlTopNav = new Panel();
            lblBrand = new Label();
            lblTagline = new Label();
            btnStaffLogin = new Button();
            pnlMainScroll = new Panel();
            pnlHero = new Panel();
            lblHeroTitle = new Label();
            lblHeroSub = new Label();
            pnlSearchBox = new Panel();
            lblInDate = new Label();
            dtpCheckInDate = new DateTimePicker();
            lblInTime = new Label();
            dtpCheckInTime = new DateTimePicker();
            lblOutDate = new Label();
            dtpCheckOutDate = new DateTimePicker();
            lblOutTime = new Label();
            dtpCheckOutTime = new DateTimePicker();
            lblTypeFilter = new Label();
            cmbSearchRoomType = new ComboBox();
            lblGuestFilter = new Label();
            nudSearchGuests = new NumericUpDown();
            btnHeroSearch = new Button();
            lblFeaturedTitle = new Label();
            flpFeaturedRooms = new FlowLayoutPanel();
            pnlTopNav.SuspendLayout();
            pnlMainScroll.SuspendLayout();
            pnlHero.SuspendLayout();
            pnlSearchBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSearchGuests).BeginInit();
            SuspendLayout();
            // 
            // pnlTopNav
            // 
            pnlTopNav.BackColor = Color.White;
            pnlTopNav.Controls.Add(lblBrand);
            pnlTopNav.Controls.Add(lblTagline);
            pnlTopNav.Controls.Add(btnStaffLogin);
            pnlTopNav.Dock = DockStyle.Top;
            pnlTopNav.Location = new Point(0, 0);
            pnlTopNav.Name = "pnlTopNav";
            pnlTopNav.Size = new Size(1280, 68);
            pnlTopNav.TabIndex = 0;
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBrand.ForeColor = Color.FromArgb(20, 26, 40);
            lblBrand.Location = new Point(36, 14);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(155, 30);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "INNOVASTAY";
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblTagline.ForeColor = Color.FromArgb(156, 144, 78);
            lblTagline.Location = new Point(38, 42);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(134, 13);
            lblTagline.TabIndex = 1;
            lblTagline.Text = "HOTEL & RESORT PORTAL";
            // 
            // btnStaffLogin
            // 
            btnStaffLogin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnStaffLogin.BackColor = Color.FromArgb(184, 172, 102);
            btnStaffLogin.Cursor = Cursors.Hand;
            btnStaffLogin.FlatAppearance.BorderSize = 0;
            btnStaffLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(156, 144, 78);
            btnStaffLogin.FlatStyle = FlatStyle.Flat;
            btnStaffLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnStaffLogin.ForeColor = Color.White;
            btnStaffLogin.Location = new Point(1116, 16);
            btnStaffLogin.Name = "btnStaffLogin";
            btnStaffLogin.Size = new Size(128, 36);
            btnStaffLogin.TabIndex = 2;
            btnStaffLogin.Text = "Staff Log In";
            btnStaffLogin.UseVisualStyleBackColor = false;
            btnStaffLogin.Click += btnStaffLogin_Click;
            // 
            // pnlMainScroll
            // 
            pnlMainScroll.AutoScroll = true;
            pnlMainScroll.BackColor = Color.FromArgb(248, 248, 244);
            pnlMainScroll.Controls.Add(flpFeaturedRooms);
            pnlMainScroll.Controls.Add(lblFeaturedTitle);
            pnlMainScroll.Controls.Add(pnlHero);
            pnlMainScroll.Dock = DockStyle.Fill;
            pnlMainScroll.Location = new Point(0, 68);
            pnlMainScroll.Name = "pnlMainScroll";
            pnlMainScroll.Size = new Size(1280, 752);
            pnlMainScroll.TabIndex = 1;
            // 
            // pnlHero
            // 
            pnlHero.BackColor = Color.FromArgb(20, 26, 40);
            pnlHero.Controls.Add(pnlSearchBox);
            pnlHero.Controls.Add(lblHeroSub);
            pnlHero.Controls.Add(lblHeroTitle);
            pnlHero.Dock = DockStyle.Top;
            pnlHero.Location = new Point(0, 0);
            pnlHero.Name = "pnlHero";
            pnlHero.Size = new Size(1280, 345);
            pnlHero.TabIndex = 0;
            // 
            // lblHeroTitle
            // 
            lblHeroTitle.AutoSize = true;
            lblHeroTitle.BackColor = Color.Transparent;
            lblHeroTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblHeroTitle.ForeColor = Color.White;
            lblHeroTitle.Location = new Point(80, 40);
            lblHeroTitle.Name = "lblHeroTitle";
            lblHeroTitle.Size = new Size(495, 50);
            lblHeroTitle.TabIndex = 0;
            lblHeroTitle.Text = "Your world of restful stays";
            // 
            // lblHeroSub
            // 
            lblHeroSub.AutoSize = true;
            lblHeroSub.BackColor = Color.Transparent;
            lblHeroSub.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblHeroSub.ForeColor = Color.FromArgb(238, 236, 203);
            lblHeroSub.Location = new Point(84, 94);
            lblHeroSub.Name = "lblHeroSub";
            lblHeroSub.Size = new Size(650, 20);
            lblHeroSub.TabIndex = 1;
            lblHeroSub.Text = "Select your check-in and check-out date and time to see rooms available for your stay.";
            // 
            // pnlSearchBox
            // 
            pnlSearchBox.BackColor = Color.White;
            pnlSearchBox.Controls.Add(lblInDate);
            pnlSearchBox.Controls.Add(dtpCheckInDate);
            pnlSearchBox.Controls.Add(lblInTime);
            pnlSearchBox.Controls.Add(dtpCheckInTime);
            pnlSearchBox.Controls.Add(lblOutDate);
            pnlSearchBox.Controls.Add(dtpCheckOutDate);
            pnlSearchBox.Controls.Add(lblOutTime);
            pnlSearchBox.Controls.Add(dtpCheckOutTime);
            pnlSearchBox.Controls.Add(lblTypeFilter);
            pnlSearchBox.Controls.Add(cmbSearchRoomType);
            pnlSearchBox.Controls.Add(lblGuestFilter);
            pnlSearchBox.Controls.Add(nudSearchGuests);
            pnlSearchBox.Controls.Add(btnHeroSearch);
            pnlSearchBox.Location = new Point(84, 130);
            pnlSearchBox.Name = "pnlSearchBox";
            pnlSearchBox.Size = new Size(1060, 142);
            pnlSearchBox.TabIndex = 2;
            // 
            // lblInDate
            // 
            lblInDate.AutoSize = true;
            lblInDate.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblInDate.ForeColor = Color.FromArgb(20, 26, 40);
            lblInDate.Location = new Point(16, 12);
            lblInDate.Name = "lblInDate";
            lblInDate.Size = new Size(88, 13);
            lblInDate.TabIndex = 0;
            lblInDate.Text = "Check-In Date";
            // 
            // dtpCheckInDate
            // 
            dtpCheckInDate.Font = new Font("Segoe UI", 9.5F);
            dtpCheckInDate.Format = DateTimePickerFormat.Short;
            dtpCheckInDate.Location = new Point(16, 30);
            dtpCheckInDate.Name = "dtpCheckInDate";
            dtpCheckInDate.Size = new Size(155, 24);
            dtpCheckInDate.TabIndex = 1;
            // 
            // lblInTime
            // 
            lblInTime.AutoSize = true;
            lblInTime.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblInTime.ForeColor = Color.FromArgb(20, 26, 40);
            lblInTime.Location = new Point(183, 12);
            lblInTime.Name = "lblInTime";
            lblInTime.Size = new Size(86, 13);
            lblInTime.TabIndex = 2;
            lblInTime.Text = "Check-In Time";
            // 
            // dtpCheckInTime
            // 
            dtpCheckInTime.CustomFormat = "hh:mm tt";
            dtpCheckInTime.Font = new Font("Segoe UI", 9.5F);
            dtpCheckInTime.Format = DateTimePickerFormat.Custom;
            dtpCheckInTime.Location = new Point(183, 30);
            dtpCheckInTime.Name = "dtpCheckInTime";
            dtpCheckInTime.ShowUpDown = true;
            dtpCheckInTime.Size = new Size(125, 24);
            dtpCheckInTime.TabIndex = 3;
            // 
            // lblOutDate
            // 
            lblOutDate.AutoSize = true;
            lblOutDate.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblOutDate.ForeColor = Color.FromArgb(20, 26, 40);
            lblOutDate.Location = new Point(324, 12);
            lblOutDate.Name = "lblOutDate";
            lblOutDate.Size = new Size(98, 13);
            lblOutDate.TabIndex = 4;
            lblOutDate.Text = "Check-Out Date";
            // 
            // dtpCheckOutDate
            // 
            dtpCheckOutDate.Font = new Font("Segoe UI", 9.5F);
            dtpCheckOutDate.Format = DateTimePickerFormat.Short;
            dtpCheckOutDate.Location = new Point(324, 30);
            dtpCheckOutDate.Name = "dtpCheckOutDate";
            dtpCheckOutDate.Size = new Size(155, 24);
            dtpCheckOutDate.TabIndex = 5;
            // 
            // lblOutTime
            // 
            lblOutTime.AutoSize = true;
            lblOutTime.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblOutTime.ForeColor = Color.FromArgb(20, 26, 40);
            lblOutTime.Location = new Point(491, 12);
            lblOutTime.Name = "lblOutTime";
            lblOutTime.Size = new Size(96, 13);
            lblOutTime.TabIndex = 6;
            lblOutTime.Text = "Check-Out Time";
            // 
            // dtpCheckOutTime
            // 
            dtpCheckOutTime.CustomFormat = "hh:mm tt";
            dtpCheckOutTime.Font = new Font("Segoe UI", 9.5F);
            dtpCheckOutTime.Format = DateTimePickerFormat.Custom;
            dtpCheckOutTime.Location = new Point(491, 30);
            dtpCheckOutTime.Name = "dtpCheckOutTime";
            dtpCheckOutTime.ShowUpDown = true;
            dtpCheckOutTime.Size = new Size(125, 24);
            dtpCheckOutTime.TabIndex = 7;
            // 
            // lblTypeFilter
            // 
            lblTypeFilter.AutoSize = true;
            lblTypeFilter.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTypeFilter.ForeColor = Color.FromArgb(20, 26, 40);
            lblTypeFilter.Location = new Point(16, 72);
            lblTypeFilter.Name = "lblTypeFilter";
            lblTypeFilter.Size = new Size(73, 13);
            lblTypeFilter.TabIndex = 8;
            lblTypeFilter.Text = "Room Type";
            // 
            // cmbSearchRoomType
            // 
            cmbSearchRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchRoomType.FlatStyle = FlatStyle.Flat;
            cmbSearchRoomType.Font = new Font("Segoe UI", 9.5F);
            cmbSearchRoomType.FormattingEnabled = true;
            cmbSearchRoomType.Items.AddRange(new object[] { "All Room Types", "Single", "Deluxe", "Suite" });
            cmbSearchRoomType.Location = new Point(16, 90);
            cmbSearchRoomType.Name = "cmbSearchRoomType";
            cmbSearchRoomType.Size = new Size(210, 25);
            cmbSearchRoomType.TabIndex = 9;
            // 
            // lblGuestFilter
            // 
            lblGuestFilter.AutoSize = true;
            lblGuestFilter.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblGuestFilter.ForeColor = Color.FromArgb(20, 26, 40);
            lblGuestFilter.Location = new Point(242, 72);
            lblGuestFilter.Name = "lblGuestFilter";
            lblGuestFilter.Size = new Size(46, 13);
            lblGuestFilter.TabIndex = 10;
            lblGuestFilter.Text = "Guests";
            // 
            // nudSearchGuests
            // 
            nudSearchGuests.BorderStyle = BorderStyle.FixedSingle;
            nudSearchGuests.Font = new Font("Segoe UI", 9.5F);
            nudSearchGuests.Location = new Point(242, 90);
            nudSearchGuests.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            nudSearchGuests.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSearchGuests.Name = "nudSearchGuests";
            nudSearchGuests.Size = new Size(110, 24);
            nudSearchGuests.TabIndex = 11;
            nudSearchGuests.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnHeroSearch
            // 
            btnHeroSearch.BackColor = Color.FromArgb(184, 172, 102);
            btnHeroSearch.Cursor = Cursors.Hand;
            btnHeroSearch.FlatAppearance.BorderSize = 0;
            btnHeroSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(156, 144, 78);
            btnHeroSearch.FlatStyle = FlatStyle.Flat;
            btnHeroSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHeroSearch.ForeColor = Color.White;
            btnHeroSearch.Location = new Point(866, 78);
            btnHeroSearch.Name = "btnHeroSearch";
            btnHeroSearch.Size = new Size(176, 42);
            btnHeroSearch.TabIndex = 12;
            btnHeroSearch.Text = "Check Availability";
            btnHeroSearch.UseVisualStyleBackColor = false;
            btnHeroSearch.Click += btnHeroSearch_Click;
            // 
            // lblFeaturedTitle
            // 
            lblFeaturedTitle.AutoSize = true;
            lblFeaturedTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblFeaturedTitle.ForeColor = Color.FromArgb(20, 26, 40);
            lblFeaturedTitle.Location = new Point(80, 372);
            lblFeaturedTitle.Name = "lblFeaturedTitle";
            lblFeaturedTitle.Size = new Size(248, 28);
            lblFeaturedTitle.TabIndex = 1;
            lblFeaturedTitle.Text = "Available Rooms & Suites";
            // 
            // flpFeaturedRooms
            // 
            flpFeaturedRooms.AutoSize = true;
            flpFeaturedRooms.Location = new Point(80, 412);
            flpFeaturedRooms.MaximumSize = new Size(1130, 0);
            flpFeaturedRooms.Name = "flpFeaturedRooms";
            flpFeaturedRooms.Padding = new Padding(0, 0, 0, 32);
            flpFeaturedRooms.Size = new Size(1120, 340);
            flpFeaturedRooms.TabIndex = 2;
            // 
            // LandingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1280, 820);
            Controls.Add(pnlMainScroll);
            Controls.Add(pnlTopNav);
            MinimumSize = new Size(1160, 740);
            Name = "LandingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "InnovaStay - Book Your Stay";
            Load += LandingForm_Load;
            pnlTopNav.ResumeLayout(false);
            pnlTopNav.PerformLayout();
            pnlMainScroll.ResumeLayout(false);
            pnlMainScroll.PerformLayout();
            pnlHero.ResumeLayout(false);
            pnlHero.PerformLayout();
            pnlSearchBox.ResumeLayout(false);
            pnlSearchBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSearchGuests).EndInit();
            ResumeLayout(false);

            ApplyLandingThemeAndControls();
        }

        #endregion

        private Panel pnlTopNav;
        private Label lblBrand;
        private Label lblTagline;
        private Button btnStaffLogin;
        private Panel pnlMainScroll;
        private Panel pnlHero;
        private Label lblHeroTitle;
        private Label lblHeroSub;
        private Panel pnlSearchBox;
        private Label lblInDate;
        private DateTimePicker dtpCheckInDate;
        private Label lblInTime;
        private DateTimePicker dtpCheckInTime;
        private Label lblOutDate;
        private DateTimePicker dtpCheckOutDate;
        private Label lblOutTime;
        private DateTimePicker dtpCheckOutTime;
        private Label lblTypeFilter;
        private ComboBox cmbSearchRoomType;
        private Label lblGuestFilter;
        private NumericUpDown nudSearchGuests;
        private Button btnHeroSearch;
        private Label lblFeaturedTitle;
        private FlowLayoutPanel flpFeaturedRooms;
    }
}