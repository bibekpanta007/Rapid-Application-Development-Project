namespace FinalProject
{
    partial class ReceiptForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblRestaurant = new Label();
            lblInfo = new Label();
            lblItems = new Label();
            lblTotals = new Label();
            lblThanks = new Label();
            lblPowered = new Label();
            btnClose = new Button();
            btnPrint = new Button();
            SuspendLayout();
            // 
            // lblRestaurant
            // 
            lblRestaurant.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRestaurant.Location = new Point(20, 20);
            lblRestaurant.Name = "lblRestaurant";
            lblRestaurant.Size = new Size(385, 36);
            lblRestaurant.TabIndex = 0;
            lblRestaurant.Text = "Demo Restaurant";
            lblRestaurant.TextAlign = ContentAlignment.MiddleCenter;
            lblRestaurant.UseMnemonic = false;
            // 
            // lblInfo
            // 
            lblInfo.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInfo.Location = new Point(20, 66);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(385, 84);
            lblInfo.TabIndex = 1;
            lblInfo.Text = "Order info";
            // 
            // lblItems
            // 
            lblItems.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblItems.Location = new Point(20, 160);
            lblItems.Name = "lblItems";
            lblItems.RightToLeft = RightToLeft.No;
            lblItems.Size = new Size(385, 260);
            lblItems.TabIndex = 2;
            lblItems.Text = "Items";
            // 
            // lblTotals
            // 
            lblTotals.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotals.Location = new Point(20, 430);
            lblTotals.Name = "lblTotals";
            lblTotals.Size = new Size(385, 90);
            lblTotals.TabIndex = 3;
            lblTotals.Text = "Totals";
            // 
            // lblThanks
            // 
            lblThanks.Font = new Font("Segoe UI", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblThanks.Location = new Point(20, 530);
            lblThanks.Name = "lblThanks";
            lblThanks.Size = new Size(385, 28);
            lblThanks.TabIndex = 4;
            lblThanks.Text = "Thank you for dining with us!";
            lblThanks.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPowered
            // 
            lblPowered.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPowered.ForeColor = Color.Gray;
            lblPowered.Location = new Point(20, 558);
            lblPowered.Name = "lblPowered";
            lblPowered.Size = new Size(385, 20);
            lblPowered.TabIndex = 6;
            lblPowered.Text = "Powered by Servora";
            lblPowered.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(217, 590);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(188, 40);
            btnClose.TabIndex = 7;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(20, 590);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(188, 40);
            btnPrint.TabIndex = 8;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // ReceiptForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(424, 641);
            Controls.Add(btnPrint);
            Controls.Add(btnClose);
            Controls.Add(lblPowered);
            Controls.Add(lblThanks);
            Controls.Add(lblTotals);
            Controls.Add(lblItems);
            Controls.Add(lblInfo);
            Controls.Add(lblRestaurant);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReceiptForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Receipt";
            ResumeLayout(false);
        }

        #endregion

        private Label lblRestaurant;
        private Label lblInfo;
        private Label lblItems;
        private Label lblTotals;
        private Label lblThanks;
        private Label lblPowered;
        private Button btnClose;
        private Button btnPrint;
    }
}