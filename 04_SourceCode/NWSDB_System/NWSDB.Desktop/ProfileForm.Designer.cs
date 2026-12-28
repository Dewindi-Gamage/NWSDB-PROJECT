namespace NWSDB.Desktop
{
    partial class ProfileForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">
        /// true if managed resources should be disposed; otherwise false.
        /// </param>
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            lblCustomerIdValue = new Label();
            lblAccountNumberValue = new Label();
            lblFullNameValue = new Label();
            lblPhoneValue = new Label();
            lblEmailValue = new Label();
            lblAddressValue = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 68);
            label1.Name = "label1";
            label1.Size = new Size(117, 25);
            label1.TabIndex = 0;
            label1.Text = "Customer ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(25, 154);
            label2.Name = "label2";
            label2.Size = new Size(157, 25);
            label2.TabIndex = 1;
            label2.Text = "Account Number";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(25, 230);
            label3.Name = "label3";
            label3.Size = new Size(97, 25);
            label3.TabIndex = 2;
            label3.Text = "Full Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(390, 68);
            label4.Name = "label4";
            label4.Size = new Size(66, 25);
            label4.TabIndex = 3;
            label4.Text = "Phone";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(390, 154);
            label5.Name = "label5";
            label5.Size = new Size(58, 25);
            label5.TabIndex = 4;
            label5.Text = "Email";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(390, 230);
            label6.Name = "label6";
            label6.Size = new Size(80, 25);
            label6.TabIndex = 5;
            label6.Text = "Address";
            // 
            // lblCustomerIdValue
            // 
            lblCustomerIdValue.AutoSize = true;
            lblCustomerIdValue.Location = new Point(206, 73);
            lblCustomerIdValue.Name = "lblCustomerIdValue";
            lblCustomerIdValue.Size = new Size(15, 20);
            lblCustomerIdValue.TabIndex = 6;
            lblCustomerIdValue.Text = "-";
            // 
            // lblAccountNumberValue
            // 
            lblAccountNumberValue.AutoSize = true;
            lblAccountNumberValue.Location = new Point(206, 158);
            lblAccountNumberValue.Name = "lblAccountNumberValue";
            lblAccountNumberValue.Size = new Size(15, 20);
            lblAccountNumberValue.TabIndex = 7;
            lblAccountNumberValue.Text = "-";
            // 
            // lblFullNameValue
            // 
            lblFullNameValue.AutoSize = true;
            lblFullNameValue.Location = new Point(206, 234);
            lblFullNameValue.Name = "lblFullNameValue";
            lblFullNameValue.Size = new Size(15, 20);
            lblFullNameValue.TabIndex = 8;
            lblFullNameValue.Text = "-";
            // 
            // lblPhoneValue
            // 
            lblPhoneValue.AutoSize = true;
            lblPhoneValue.Location = new Point(550, 72);
            lblPhoneValue.Name = "lblPhoneValue";
            lblPhoneValue.Size = new Size(15, 20);
            lblPhoneValue.TabIndex = 9;
            lblPhoneValue.Text = "-";
            // 
            // lblEmailValue
            // 
            lblEmailValue.AutoSize = true;
            lblEmailValue.Location = new Point(550, 158);
            lblEmailValue.Name = "lblEmailValue";
            lblEmailValue.Size = new Size(15, 20);
            lblEmailValue.TabIndex = 10;
            lblEmailValue.Text = "-";
            // 
            // lblAddressValue
            // 
            lblAddressValue.AutoSize = true;
            lblAddressValue.Location = new Point(550, 234);
            lblAddressValue.Name = "lblAddressValue";
            lblAddressValue.Size = new Size(15, 20);
            lblAddressValue.TabIndex = 11;
            lblAddressValue.Text = "-";
            // 
            // ProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 360);
            Controls.Add(lblAddressValue);
            Controls.Add(lblEmailValue);
            Controls.Add(lblPhoneValue);
            Controls.Add(lblFullNameValue);
            Controls.Add(lblAccountNumberValue);
            Controls.Add(lblCustomerIdValue);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NWSDB Customer Profile";
            Load += ProfileForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;

        private Label lblCustomerIdValue;
        private Label lblAccountNumberValue;
        private Label lblFullNameValue;
        private Label lblPhoneValue;
        private Label lblEmailValue;
        private Label lblAddressValue;
    }
}