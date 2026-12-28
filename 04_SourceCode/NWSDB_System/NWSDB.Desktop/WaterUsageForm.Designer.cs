namespace NWSDB.Desktop
{
    partial class WaterUsageForm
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
            dgvUsage.AllowUserToDeleteRows = false;
            dgvUsage.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsage.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsage.Dock = DockStyle.Fill;
            dgvUsage.Location = new Point(0, 0);
            dgvUsage.MultiSelect = false;
            dgvUsage.Name = "dgvUsage";
            dgvUsage.ReadOnly = true;
            dgvUsage.RowHeadersWidth = 51;
            dgvUsage.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsage.Size = new Size(732, 353);
            dgvUsage.TabIndex = 0;
            // 
            // WaterUsageForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(732, 353);
            Controls.Add(dgvUsage);
            Name = "WaterUsageForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NWSDB Water Usage";
            Load += WaterUsageForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvUsage;
    }
}