namespace NWSDB.Desktop
{
    partial class AdminDashboardForm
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
            lblWelcome = new Label();
            btnCustomers = new Button();
            btnBills = new Button();
            btnUsage = new Button();
            btnPayments = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(222, 42);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(242, 28);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome, Administrator";
            // 
            // btnCustomers
            // 
            btnCustomers.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCustomers.Location = new Point(69, 150);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(94, 29);
            btnCustomers.TabIndex = 1;
            btnCustomers.Text = "Customers";
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnBills
            // 
            btnBills.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBills.Location = new Point(397, 150);
            btnBills.Name = "btnBills";
            btnBills.Size = new Size(94, 29);
            btnBills.TabIndex = 2;
            btnBills.Text = "Bills";
            btnBills.UseVisualStyleBackColor = true;
            btnBills.Click += btnBills_Click;
            // 
            // btnUsage
            // 
            btnUsage.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUsage.Location = new Point(69, 255);
            btnUsage.Name = "btnUsage";
            btnUsage.Size = new Size(94, 29);
            btnUsage.TabIndex = 3;
            btnUsage.Text = "Water Usage";
            btnUsage.UseVisualStyleBackColor = true;
            btnUsage.Click += btnUsage_Click;
            // 
            // btnPayments
            // 
            btnPayments.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPayments.Location = new Point(397, 255);
            btnPayments.Name = "btnPayments";
            btnPayments.Size = new Size(94, 29);
            btnPayments.TabIndex = 4;
            btnPayments.Text = "Payments";
            btnPayments.UseVisualStyleBackColor = true;
            btnPayments.Click += btnPayments_Click;
            // 
            // btnLogout
            // 
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(239, 371);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 29);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // AdminDashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 453);
            Controls.Add(btnLogout);
            Controls.Add(btnPayments);
            Controls.Add(btnUsage);
            Controls.Add(btnBills);
            Controls.Add(btnCustomers);
            Controls.Add(lblWelcome);
            Name = "AdminDashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NWSDB Admin Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Button btnCustomers;
        private Button btnBills;
        private Button btnUsage;
        private Button btnPayments;
        private Button btnLogout;
    }
}