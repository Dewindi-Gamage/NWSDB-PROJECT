namespace NWSDB.Desktop
{
    partial class MakePaymentForm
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
            lblBillingPeriodValue = new Label();
            lblDueDateValue = new Label();
            lblAmountValue = new Label();
            btnConfirmPayment = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblBillingPeriodValue
            // 
            lblBillingPeriodValue.AutoSize = true;
            lblBillingPeriodValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBillingPeriodValue.Location = new Point(73, 81);
            lblBillingPeriodValue.Name = "lblBillingPeriodValue";
            lblBillingPeriodValue.Size = new Size(125, 25);
            lblBillingPeriodValue.TabIndex = 0;
            lblBillingPeriodValue.Text = "Billing Period";
            // 
            // lblDueDateValue
            // 
            lblDueDateValue.AutoSize = true;
            lblDueDateValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDueDateValue.Location = new Point(73, 163);
            lblDueDateValue.Name = "lblDueDateValue";
            lblDueDateValue.Size = new Size(91, 25);
            lblDueDateValue.TabIndex = 1;
            lblDueDateValue.Text = "Due Date";
            // 
            // lblAmountValue
            // 
            lblAmountValue.AutoSize = true;
            lblAmountValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAmountValue.Location = new Point(73, 246);
            lblAmountValue.Name = "lblAmountValue";
            lblAmountValue.Size = new Size(81, 25);
            lblAmountValue.TabIndex = 2;
            lblAmountValue.Text = "Amount";
            // 
            // btnConfirmPayment
            // 
            btnConfirmPayment.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirmPayment.Location = new Point(62, 342);
            btnConfirmPayment.Name = "btnConfirmPayment";
            btnConfirmPayment.Size = new Size(127, 39);
            btnConfirmPayment.TabIndex = 3;
            btnConfirmPayment.Text = "Confirm Payment";
            btnConfirmPayment.UseVisualStyleBackColor = true;
            btnConfirmPayment.Click += btnConfirmPayment_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(500, 345);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(133, 32);
            btnCancel.TabIndex = 4;
            btnCancel.Text = " Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // MakePaymentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(683, 465);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirmPayment);
            Controls.Add(lblAmountValue);
            Controls.Add(lblDueDateValue);
            Controls.Add(lblBillingPeriodValue);
            Name = "MakePaymentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NWSDB Make Payment";
            Load += MakePaymentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBillingPeriodValue;
        private Label lblDueDateValue;
        private Label lblAmountValue;
        private Button btnConfirmPayment;
        private Button btnCancel;
    }
}