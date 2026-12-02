namespace FinalProject
{
    partial class ManagerForm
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
            headerBar = new FinalProject.UI.HeaderBar();
            tabMain = new TabControl();
            tabDashboard = new TabPage();
            tabSales = new TabPage();
            tabMenu = new TabPage();
            tabUsers = new TabPage();
            tabTables = new TabPage();
            tabSettings = new TabPage();
            btnResetData = new Button();
            lblSettingsTitle = new Label();
            lblSettingsHint = new Label();
            lblName = new Label();
            txtRestaurantName = new TextBox();
            lblTaxRate = new Label();
            numTaxRate = new NumericUpDown();
            lblTaxLabel = new Label();
            txtTaxLabel = new TextBox();
            btnSaveSettings = new Button();
            lblSettingsSaved = new Label();
            tabMain.SuspendLayout();
            tabSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTaxRate).BeginInit();
            SuspendLayout();
            // 
            // headerBar
            // 
            headerBar.BackColor = Color.FromArgb(31, 36, 58);
            headerBar.Dock = DockStyle.Top;
            headerBar.Location = new Point(0, 0);
            headerBar.Name = "headerBar";
            headerBar.Size = new Size(1184, 64);
            headerBar.TabIndex = 0;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabDashboard);
            tabMain.Controls.Add(tabSales);
            tabMain.Controls.Add(tabMenu);
            tabMain.Controls.Add(tabUsers);
            tabMain.Controls.Add(tabTables);
            tabMain.Controls.Add(tabSettings);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            tabMain.Location = new Point(0, 64);
            tabMain.Name = "tabMain";
            tabMain.Padding = new Point(18, 8);
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1184, 697);
            tabMain.TabIndex = 1;
            // 
            // tabDashboard
            // 
            tabDashboard.BackColor = Color.FromArgb(250, 247, 242);
            tabDashboard.Location = new Point(4, 36);
            tabDashboard.Name = "tabDashboard";
            tabDashboard.Size = new Size(1176, 657);
            tabDashboard.TabIndex = 4;
            tabDashboard.Text = "Dashboard";
            // 
            // tabSales
            // 
            tabSales.BackColor = Color.FromArgb(250, 247, 242);
            tabSales.Location = new Point(4, 36);
            tabSales.Name = "tabSales";
            tabSales.Size = new Size(1176, 657);
            tabSales.TabIndex = 5;
            tabSales.Text = "Sales history";
            // 
            // tabMenu
            // 
            tabMenu.BackColor = Color.FromArgb(250, 247, 242);
            tabMenu.Location = new Point(4, 36);
            tabMenu.Name = "tabMenu";
            tabMenu.Size = new Size(1176, 657);
            tabMenu.TabIndex = 0;
            tabMenu.Text = "Menu";
            // 
            // tabUsers
            // 
            tabUsers.BackColor = Color.FromArgb(250, 247, 242);
            tabUsers.Location = new Point(4, 36);
            tabUsers.Name = "tabUsers";
            tabUsers.Size = new Size(1176, 657);
            tabUsers.TabIndex = 1;
            tabUsers.Text = "Staff";
            // 
            // tabTables
            // 
            tabTables.BackColor = Color.FromArgb(250, 247, 242);
            tabTables.Location = new Point(4, 36);
            tabTables.Name = "tabTables";
            tabTables.Size = new Size(1176, 657);
            tabTables.TabIndex = 2;
            tabTables.Text = "Tables";
            // 
            // tabSettings
            // 
            tabSettings.BackColor = Color.FromArgb(250, 247, 242);
            tabSettings.Controls.Add(btnResetData);
            tabSettings.Controls.Add(lblSettingsTitle);
            tabSettings.Controls.Add(lblSettingsHint);
            tabSettings.Controls.Add(lblName);
            tabSettings.Controls.Add(txtRestaurantName);
            tabSettings.Controls.Add(lblTaxRate);
            tabSettings.Controls.Add(numTaxRate);
            tabSettings.Controls.Add(lblTaxLabel);
            tabSettings.Controls.Add(txtTaxLabel);
            tabSettings.Controls.Add(btnSaveSettings);
            tabSettings.Controls.Add(lblSettingsSaved);
            tabSettings.Location = new Point(4, 36);
            tabSettings.Name = "tabSettings";
            tabSettings.Size = new Size(1176, 657);
            tabSettings.TabIndex = 3;
            tabSettings.Text = "Settings";
            // 
            // btnResetData
            // 
            btnResetData.Location = new Point(27, 470);
            btnResetData.Name = "btnResetData";
            btnResetData.Size = new Size(200, 40);
            btnResetData.TabIndex = 10;
            btnResetData.Text = "Reset demo data";
            btnResetData.UseVisualStyleBackColor = true;
            btnResetData.Click += btnResetData_Click;
            // 
            // lblSettingsTitle
            // 
            lblSettingsTitle.AutoSize = true;
            lblSettingsTitle.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            lblSettingsTitle.Location = new Point(24, 24);
            lblSettingsTitle.Name = "lblSettingsTitle";
            lblSettingsTitle.Size = new Size(203, 30);
            lblSettingsTitle.TabIndex = 0;
            lblSettingsTitle.Text = "Restaurant settings";
            // 
            // lblSettingsHint
            // 
            lblSettingsHint.AutoSize = true;
            lblSettingsHint.Font = new Font("Segoe UI", 10F);
            lblSettingsHint.ForeColor = Color.Gray;
            lblSettingsHint.Location = new Point(27, 62);
            lblSettingsHint.Name = "lblSettingsHint";
            lblSettingsHint.Size = new Size(463, 19);
            lblSettingsHint.TabIndex = 1;
            lblSettingsHint.Text = "Changes apply to new orders. Past orders keep the tax they were charged.";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblName.Location = new Point(27, 110);
            lblName.Name = "lblName";
            lblName.Size = new Size(114, 19);
            lblName.TabIndex = 2;
            lblName.Text = "Restaurant name";
            // 
            // txtRestaurantName
            // 
            txtRestaurantName.Font = new Font("Segoe UI", 11F);
            txtRestaurantName.Location = new Point(27, 134);
            txtRestaurantName.Name = "txtRestaurantName";
            txtRestaurantName.Size = new Size(360, 27);
            txtRestaurantName.TabIndex = 3;
            // 
            // lblTaxRate
            // 
            lblTaxRate.AutoSize = true;
            lblTaxRate.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblTaxRate.Location = new Point(27, 186);
            lblTaxRate.Name = "lblTaxRate";
            lblTaxRate.Size = new Size(84, 19);
            lblTaxRate.TabIndex = 4;
            lblTaxRate.Text = "Tax rate (%)";
            // 
            // numTaxRate
            // 
            numTaxRate.DecimalPlaces = 2;
            numTaxRate.Font = new Font("Segoe UI", 11F);
            numTaxRate.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            numTaxRate.Location = new Point(27, 210);
            numTaxRate.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            numTaxRate.Name = "numTaxRate";
            numTaxRate.Size = new Size(140, 27);
            numTaxRate.TabIndex = 5;
            // 
            // lblTaxLabel
            // 
            lblTaxLabel.AutoSize = true;
            lblTaxLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblTaxLabel.Location = new Point(27, 262);
            lblTaxLabel.Name = "lblTaxLabel";
            lblTaxLabel.Size = new Size(186, 19);
            lblTaxLabel.TabIndex = 6;
            lblTaxLabel.Text = "Tax name (shown on orders)";
            // 
            // txtTaxLabel
            // 
            txtTaxLabel.Font = new Font("Segoe UI", 11F);
            txtTaxLabel.Location = new Point(27, 286);
            txtTaxLabel.Name = "txtTaxLabel";
            txtTaxLabel.Size = new Size(200, 27);
            txtTaxLabel.TabIndex = 7;
            // 
            // btnSaveSettings
            // 
            btnSaveSettings.Location = new Point(27, 344);
            btnSaveSettings.Name = "btnSaveSettings";
            btnSaveSettings.Size = new Size(200, 44);
            btnSaveSettings.TabIndex = 8;
            btnSaveSettings.Text = "Save settings";
            btnSaveSettings.UseVisualStyleBackColor = true;
            btnSaveSettings.Click += btnSaveSettings_Click;
            // 
            // lblSettingsSaved
            // 
            lblSettingsSaved.Font = new Font("Segoe UI", 10F);
            lblSettingsSaved.ForeColor = Color.FromArgb(46, 158, 91);
            lblSettingsSaved.Location = new Point(27, 400);
            lblSettingsSaved.Name = "lblSettingsSaved";
            lblSettingsSaved.Size = new Size(700, 48);
            lblSettingsSaved.TabIndex = 9;
            // 
            // ManagerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 242);
            ClientSize = new Size(1184, 761);
            Controls.Add(tabMain);
            Controls.Add(headerBar);
            MinimumSize = new Size(1000, 700);
            Name = "ManagerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Servora - Manager";
            WindowState = FormWindowState.Maximized;
            tabMain.ResumeLayout(false);
            tabSettings.ResumeLayout(false);
            tabSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTaxRate).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FinalProject.UI.HeaderBar headerBar;
        private TabControl tabMain;
        private TabPage tabDashboard;
        private TabPage tabSales;
        private TabPage tabMenu;
        private TabPage tabUsers;
        private TabPage tabTables;
        private TabPage tabSettings;
        private Label lblSettingsTitle;
        private Label lblSettingsHint;
        private Label lblName;
        private TextBox txtRestaurantName;
        private Label lblTaxRate;
        private NumericUpDown numTaxRate;
        private Label lblTaxLabel;
        private TextBox txtTaxLabel;
        private Button btnSaveSettings;
        private Label lblSettingsSaved;
        private Button btnResetData;
    }
}