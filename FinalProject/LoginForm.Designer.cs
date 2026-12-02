namespace FinalProject
{
    partial class LoginForm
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
            pnlBrand = new Panel();
            lblTagline = new Label();
            lblBrandName = new Label();
            picLogo = new PictureBox();
            pnlLogin = new Panel();
            chkShowPassword = new CheckBox();
            lblWelcome = new Label();
            lblSubtitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lblError = new Label();
            lblHint = new Label();
            pnlBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBrand
            // 
            pnlBrand.BackColor = Color.FromArgb(31, 36, 58);
            pnlBrand.Controls.Add(lblTagline);
            pnlBrand.Controls.Add(lblBrandName);
            pnlBrand.Controls.Add(picLogo);
            pnlBrand.Dock = DockStyle.Left;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(380, 521);
            pnlBrand.TabIndex = 0;
            // 
            // lblTagline
            // 
            lblTagline.Font = new Font("Segoe UI", 11F);
            lblTagline.ForeColor = Color.FromArgb(240, 140, 40);
            lblTagline.Location = new Point(0, 330);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(380, 30);
            lblTagline.TabIndex = 2;
            lblTagline.Text = "Restaurant order & kitchen system";
            lblTagline.TextAlign = ContentAlignment.MiddleCenter;
            lblTagline.UseMnemonic = false;
            // 
            // lblBrandName
            // 
            lblBrandName.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblBrandName.ForeColor = Color.White;
            lblBrandName.Location = new Point(0, 280);
            lblBrandName.Name = "lblBrandName";
            lblBrandName.Size = new Size(380, 50);
            lblBrandName.TabIndex = 1;
            lblBrandName.Text = "Servora";
            lblBrandName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picLogo
            // 
            picLogo.Location = new Point(100, 80);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(180, 180);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = Color.FromArgb(250, 247, 242);
            pnlLogin.Controls.Add(chkShowPassword);
            pnlLogin.Controls.Add(lblWelcome);
            pnlLogin.Controls.Add(lblSubtitle);
            pnlLogin.Controls.Add(lblUsername);
            pnlLogin.Controls.Add(txtUsername);
            pnlLogin.Controls.Add(lblPassword);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(lblError);
            pnlLogin.Controls.Add(lblHint);
            pnlLogin.Location = new Point(440, 45);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(480, 500);
            pnlLogin.TabIndex = 1;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 10F);
            chkShowPassword.ForeColor = Color.Gray;
            chkShowPassword.Location = new Point(3, 306);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(123, 23);
            chkShowPassword.TabIndex = 16;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoEllipsis = true;
            lblWelcome.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblWelcome.Location = new Point(0, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(480, 90);
            lblWelcome.TabIndex = 10;
            lblWelcome.Text = "Welcome back";
            lblWelcome.TextAlign = ContentAlignment.BottomLeft;
            lblWelcome.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 11F);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(3, 96);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(133, 20);
            lblSubtitle.TabIndex = 11;
            lblSubtitle.Text = "Sign in to continue";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblUsername.Location = new Point(3, 146);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(78, 20);
            lblUsername.TabIndex = 12;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 14F);
            txtUsername.Location = new Point(3, 174);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(470, 32);
            txtUsername.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblPassword.Location = new Point(3, 234);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(73, 20);
            lblPassword.TabIndex = 13;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 14F);
            txtPassword.Location = new Point(3, 262);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(470, 32);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(3, 344);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(470, 54);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Log in";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 10F);
            lblError.ForeColor = Color.FromArgb(214, 69, 69);
            lblError.Location = new Point(3, 408);
            lblError.Name = "lblError";
            lblError.Size = new Size(470, 40);
            lblError.TabIndex = 14;
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.Font = new Font("Segoe UI", 9F);
            lblHint.ForeColor = Color.Gray;
            lblHint.Location = new Point(3, 460);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(277, 15);
            lblHint.TabIndex = 15;
            lblHint.Text = "Demo: manager / server1 / cook1  -  password 1234";
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 242);
            ClientSize = new Size(884, 521);
            Controls.Add(pnlLogin);
            Controls.Add(pnlBrand);
            MinimumSize = new Size(900, 560);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Servora - Login";
            WindowState = FormWindowState.Maximized;
            pnlBrand.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBrand;
        private PictureBox picLogo;
        private Label lblBrandName;
        private Label lblTagline;
        private Panel pnlLogin;
        private Label lblWelcome;
        private Label lblSubtitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;
        private Label lblHint;
        private CheckBox chkShowPassword;
    }
}