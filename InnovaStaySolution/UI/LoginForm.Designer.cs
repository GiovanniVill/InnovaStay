using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UI
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private static readonly Color NavyDark = Color.FromArgb(20, 26, 40);
        private static readonly Color OliveGold = Color.FromArgb(184, 172, 102);
        private static readonly Color OliveDark = Color.FromArgb(145, 134, 75);
        private static readonly Color CreamBg = Color.FromArgb(245, 244, 238);
        private static readonly Color InputCream = Color.FromArgb(252, 250, 235);
        private static readonly Color BorderLight = Color.FromArgb(222, 226, 232);

        private Panel pnlPhotoSide;
        private PictureBox pbHotelPhoto;
        private Panel pnlLoginSide;
        private Panel pnlLoginCard;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                if (pbHotelPhoto?.Image != null)
                {
                    pbHotelPhoto.Image.Dispose();
                    pbHotelPhoto.Image = null;
                }
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void ApplyLoginLayoutAndTheme()
        {
            WindowState = FormWindowState.Maximized;
            DoubleBuffered = true;

            if (pbHotelPhoto.Image == null)
            {
                pbHotelPhoto.Image = Properties.Resources.Elegant_Hotel_Lobby;
            }

            pbHotelPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            pbHotelPhoto.BackColor = NavyDark;

            pnlLoginSide.BackColor = CreamBg;
            pnlLoginCard.BackColor = Color.White;

            label1.ForeColor = NavyDark;
            label2.ForeColor = OliveDark;
            label3.ForeColor = NavyDark;
            label4.ForeColor = NavyDark;

            txtUsername.Multiline = false;
            txtUsername.BackColor = InputCream;
            txtUsername.ForeColor = NavyDark;

            txtPassword.UseSystemPasswordChar = true;
            txtPassword.BackColor = InputCream;
            txtPassword.ForeColor = NavyDark;

            btnLogin.BackColor = OliveGold;
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = OliveDark;

            lblEmptyF.BackColor = Color.Transparent;
            lblEmptyF.ForeColor = Color.FromArgb(220, 38, 38);

            pnlLoginCard.Paint -= PnlLoginCard_Paint;
            pnlLoginCard.Paint += PnlLoginCard_Paint;

            Resize -= LoginForm_Resize;
            Resize += LoginForm_Resize;

            LayoutLoginSplit();
        }

        private void LoginForm_Resize(object? sender, EventArgs e)
        {
            LayoutLoginSplit();
        }

        private void LayoutLoginSplit()
        {
            if (pnlPhotoSide == null || pnlLoginSide == null || pbHotelPhoto == null || pnlLoginCard == null)
                return;

            int totalWidth = Math.Max(800, ClientSize.Width);
            int totalHeight = Math.Max(500, ClientSize.Height);

            // Photo on the left side (~55% width), login form on the right side (~45% width)
            int photoWidth = (int)(totalWidth * 0.55);
            int loginWidth = totalWidth - photoWidth;

            pnlPhotoSide.Bounds = new Rectangle(0, 0, photoWidth, totalHeight);
            pbHotelPhoto.Bounds = new Rectangle(16, 16, Math.Max(100, photoWidth - 32), Math.Max(100, totalHeight - 32));

            pnlLoginSide.Bounds = new Rectangle(photoWidth, 0, loginWidth, totalHeight);

            int cardWidth = Math.Min(440, Math.Max(320, loginWidth - 64));
            int cardHeight = 420;
            int cardX = Math.Max(16, (loginWidth - cardWidth) / 2);
            int cardY = Math.Max(20, (totalHeight - cardHeight) / 2);

            pnlLoginCard.Bounds = new Rectangle(cardX, cardY, cardWidth, cardHeight);

            int padX = 32;
            int fieldWidth = cardWidth - (padX * 2);

            label1.AutoSize = false;
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            label1.Bounds = new Rectangle(padX, 26, fieldWidth, 42);

            label2.AutoSize = false;
            label2.TextAlign = ContentAlignment.MiddleLeft;
            label2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label2.Bounds = new Rectangle(padX, 70, fieldWidth, 24);

            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label3.Location = new Point(padX, 114);

            txtUsername.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            txtUsername.Bounds = new Rectangle(padX, 138, fieldWidth, 32);

            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label4.Location = new Point(padX, 184);

            txtPassword.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            txtPassword.Bounds = new Rectangle(padX, 208, fieldWidth, 32);

            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogin.Bounds = new Rectangle(padX, 264, fieldWidth, 42);

            lblEmptyF.AutoSize = false;
            lblEmptyF.TextAlign = ContentAlignment.MiddleCenter;
            lblEmptyF.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmptyF.Bounds = new Rectangle(padX, 318, fieldWidth, 44);
        }

        private void PnlLoginCard_Paint(object? sender, PaintEventArgs e)
        {
            using var pen = new Pen(BorderLight, 1f);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlLoginCard.Width - 1, pnlLoginCard.Height - 1);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            pnlPhotoSide = new Panel();
            pbHotelPhoto = new PictureBox();
            pnlLoginSide = new Panel();
            pnlLoginCard = new Panel();
            label1 = new Label();
            lblEmptyF = new Label();
            label2 = new Label();
            txtPassword = new TextBox();
            label4 = new Label();
            btnLogin = new Button();
            label3 = new Label();
            txtUsername = new TextBox();
            panel1 = new Panel();

            pnlPhotoSide.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbHotelPhoto).BeginInit();
            pnlLoginSide.SuspendLayout();
            pnlLoginCard.SuspendLayout();
            SuspendLayout();

            // 
            // pnlPhotoSide
            // 
            pnlPhotoSide.BackColor = NavyDark;
            pnlPhotoSide.Controls.Add(pbHotelPhoto);
            pnlPhotoSide.Location = new Point(0, 0);
            pnlPhotoSide.Name = "pnlPhotoSide";
            pnlPhotoSide.Size = new Size(720, 720);
            pnlPhotoSide.TabIndex = 0;

            // 
            // pbHotelPhoto
            // 
            pbHotelPhoto.BackColor = NavyDark;
            pbHotelPhoto.Location = new Point(16, 16);
            pbHotelPhoto.Name = "pbHotelPhoto";
            pbHotelPhoto.Size = new Size(688, 688);
            pbHotelPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            pbHotelPhoto.TabIndex = 0;
            pbHotelPhoto.TabStop = false;

            // 
            // pnlLoginSide
            // 
            pnlLoginSide.BackColor = CreamBg;
            pnlLoginSide.Controls.Add(pnlLoginCard);
            pnlLoginSide.Location = new Point(720, 0);
            pnlLoginSide.Name = "pnlLoginSide";
            pnlLoginSide.Size = new Size(560, 720);
            pnlLoginSide.TabIndex = 1;

            // 
            // pnlLoginCard
            // 
            pnlLoginCard.BackColor = Color.White;
            pnlLoginCard.Controls.Add(label1);
            pnlLoginCard.Controls.Add(label2);
            pnlLoginCard.Controls.Add(label3);
            pnlLoginCard.Controls.Add(txtUsername);
            pnlLoginCard.Controls.Add(label4);
            pnlLoginCard.Controls.Add(txtPassword);
            pnlLoginCard.Controls.Add(btnLogin);
            pnlLoginCard.Controls.Add(lblEmptyF);
            pnlLoginCard.Location = new Point(60, 140);
            pnlLoginCard.Name = "pnlLoginCard";
            pnlLoginCard.Size = new Size(440, 420);
            pnlLoginCard.TabIndex = 0;

            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            label1.ForeColor = NavyDark;
            label1.Location = new Point(32, 26);
            label1.Name = "label1";
            label1.Size = new Size(376, 42);
            label1.TabIndex = 0;
            label1.Text = "INNOVASTAY HOTEL";

            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label2.ForeColor = OliveDark;
            label2.Location = new Point(32, 70);
            label2.Name = "label2";
            label2.Size = new Size(376, 24);
            label2.TabIndex = 1;
            label2.Text = "SIGN IN TO ACCESS YOUR DASHBOARD";

            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label3.ForeColor = NavyDark;
            label3.Location = new Point(32, 114);
            label3.Name = "label3";
            label3.Size = new Size(83, 17);
            label3.TabIndex = 2;
            label3.Text = "Username";

            // 
            // txtUsername
            // 
            txtUsername.BackColor = InputCream;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 10.5F);
            txtUsername.Location = new Point(32, 138);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(376, 28);
            txtUsername.TabIndex = 3;
            txtUsername.TextChanged += txtUsername_TextChanged;

            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label4.ForeColor = NavyDark;
            label4.Location = new Point(32, 184);
            label4.Name = "label4";
            label4.Size = new Size(79, 17);
            label4.TabIndex = 4;
            label4.Text = "Password";

            // 
            // txtPassword
            // 
            txtPassword.BackColor = InputCream;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Location = new Point(32, 208);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(376, 28);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TextChanged += txtPassword_TextChanged;

            // 
            // btnLogin
            // 
            btnLogin.BackColor = OliveGold;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(32, 264);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(376, 42);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Log In";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click_1;

            // 
            // lblEmptyF
            // 
            lblEmptyF.BackColor = Color.Transparent;
            lblEmptyF.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmptyF.ForeColor = Color.FromArgb(220, 38, 38);
            lblEmptyF.Location = new Point(32, 318);
            lblEmptyF.Name = "lblEmptyF";
            lblEmptyF.Size = new Size(376, 44);
            lblEmptyF.TabIndex = 7;
            lblEmptyF.Text = "---";
            lblEmptyF.Visible = false;

            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = CreamBg;
            ClientSize = new Size(1280, 720);
            Controls.Add(pnlLoginSide);
            Controls.Add(pnlPhotoSide);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.Sizable;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = true;
            MinimizeBox = true;
            MinimumSize = new Size(900, 600);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "InnovaStay Hotel";
            WindowState = FormWindowState.Maximized;

            pnlPhotoSide.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbHotelPhoto).EndInit();
            pnlLoginSide.ResumeLayout(false);
            pnlLoginCard.ResumeLayout(false);
            pnlLoginCard.PerformLayout();
            ResumeLayout(false);

            ApplyLoginLayoutAndTheme();
        }

        #endregion

        private Label label1;
        private Label label3;
        private Label label4;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblEmptyF;
        private Button btnLogin;
        private Label label2;
        private Panel panel1;
    }
}