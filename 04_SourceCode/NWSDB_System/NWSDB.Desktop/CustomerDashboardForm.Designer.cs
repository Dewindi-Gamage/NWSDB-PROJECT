namespace NWSDB.Desktop
{
    partial class CustomerDashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
        /// Required method for Designer support.
        /// </summary>
        private void InitializeComponent()
        {
            lblWelcome = new Label();
            btnCurrentBill = new Button();
            btnBillHistory = new Button();
            btnPaymentHistory = new Button();
            btnWaterUsage = new Button();
            btnProfile = new Button();
            btnLogout = new Button();
            btnMakePayment = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.Location = new Point(46, 40);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(136, 37);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome";
            // 
            // btnCurrentBill
            // 
            btnCurrentBill.Location = new Point(46, 133);
            btnCurrentBill.Margin = new Padding(3, 4, 3, 4);
            btnCurrentBill.Name = "btnCurrentBill";
            btnCurrentBill.Size = new Size(206, 67);
            btnCurrentBill.TabIndex = 1;
            btnCurrentBill.Text = "Current Bill";
            btnCurrentBill.UseVisualStyleBackColor = true;
            btnCurrentBill.Click += btnCurrentBill_Click;
            // 
            // btnBillHistory
            // 
            btnBillHistory.Location = new Point(286, 133);
            btnBillHistory.Margin = new Padding(3, 4, 3, 4);
            btnBillHistory.Name = "btnBillHistory";
            btnBillHistory.Size = new Size(206, 67);
            btnBillHistory.TabIndex = 2;
            btnBillHistory.Text = "Bill History";
            btnBillHistory.UseVisualStyleBackColor = true;
            btnBillHistory.Click += btnBillHistory_Click;
            // 
            // btnPaymentHistory
            // 
            btnPaymentHistory.Location = new Point(46, 240);
            btnPaymentHistory.Margin = new Padding(3, 4, 3, 4);
            btnPaymentHistory.Name = "btnPaymentHistory";
            btnPaymentHistory.Size = new Size(206, 67);
            btnPaymentHistory.TabIndex = 3;
            btnPaymentHistory.Text = "Payment History";
            btnPaymentHistory.UseVisualStyleBackColor = true;
            btnPaymentHistory.Click += btnPaymentHistory_Click;
            // 
            // btnWaterUsage
            // 
            btnWaterUsage.Location = new Point(286, 240);
            btnWaterUsage.Margin = new Padding(3, 4, 3, 4);
            btnWaterUsage.Name = "btnWaterUsage";
            btnWaterUsage.Size = new Size(206, 67);
            btnWaterUsage.TabIndex = 4;
            btnWaterUsage.Text = "Water Usage";
            btnWaterUsage.UseVisualStyleBackColor = true;
            btnWaterUsage.Click += btnWaterUsage_Click;
            // 
            // btnProfile
            // 
            btnProfile.Location = new Point(46, 347);
            btnProfile.Margin = new Padding(3, 4, 3, 4);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(206, 67);
            btnProfile.TabIndex = 5;
            btnProfile.Text = "My Profile";
            btnProfile.UseVisualStyleBackColor = true;
            btnProfile.Click += btnProfile_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(286, 347);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(206, 67);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnMakePayment
            // 
            btnMakePayment.Location = new Point(168, 441);
            btnMakePayment.Name = "btnMakePayment";
            btnMakePayment.Size = new Size(193, 45);
            btnMakePayment.TabIndex = 7;
            btnMakePayment.Text = "Make Payment";
            btnMakePayment.UseVisualStyleBackColor = true;
            btnMakePayment.Click += btnMakePayment_Click;
            // 
            // CustomerDashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(571, 507);
            Controls.Add(btnMakePayment);
            Controls.Add(btnLogout);
            Controls.Add(btnProfile);
            Controls.Add(btnWaterUsage);
            Controls.Add(btnPaymentHistory);
            Controls.Add(btnBillHistory);
            Controls.Add(btnCurrentBill);
            Controls.Add(lblWelcome);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "CustomerDashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NWSDB Customer Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Button btnCurrentBill;
        private Button btnBillHistory;
        private Button btnPaymentHistory;
        private Button btnWaterUsage;
        private Button btnProfile;
        private Button btnLogout;
        private Button btnMakePayment;
    }
}