namespace NWSDB.Desktop
{
    partial class AdminUsageForm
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
            dgvUsage = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUsage).BeginInit();
            SuspendLayout();
            // 
            // dgvUsage
            // 
            dgvUsage.AllowUserToAddRows = false;
            dgvUsage.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsage.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsage.Dock = DockStyle.Fill;
            dgvUsage.Location = new Point(0, 0);
            dgvUsage.Name = "dgvUsage";
            dgvUsage.ReadOnly = true;
            dgvUsage.RowHeadersWidth = 51;
            dgvUsage.Size = new Size(882, 403);
            dgvUsage.TabIndex = 0;
            // 
            // AdminUsageForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 403);
            Controls.Add(dgvUsage);
            Name = "AdminUsageForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NWSDB Water Usage";
            Load += AdminUsageForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvUsage;
    }
}