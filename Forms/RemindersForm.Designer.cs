namespace CarRentalManagementSystem
{
    partial class RemindersForm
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.dgvReminders = new System.Windows.Forms.DataGridView();
            this.btnClose = new CarRentalManagementSystem.GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReminders)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = false;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.lblHeader.Location = new System.Drawing.Point(20, 14);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(840, 36);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "🔔  Reminders";
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = false;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSummary.Location = new System.Drawing.Point(22, 52);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(840, 22);
            this.lblSummary.TabIndex = 1;
            // 
            // dgvReminders
            // 
            this.dgvReminders.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvReminders.Location = new System.Drawing.Point(20, 80);
            this.dgvReminders.Name = "dgvReminders";
            this.dgvReminders.Size = new System.Drawing.Size(860, 370);
            this.dgvReminders.TabIndex = 2;
            this.dgvReminders.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvReminders_CellFormatting);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.ColorBottom = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnClose.ColorTop = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnClose.CornerRadius = 10;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnClose.Location = new System.Drawing.Point(760, 490);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 38);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // RemindersForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.dgvReminders);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RemindersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reminders";
            this.Load += new System.EventHandler(this.RemindersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReminders)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.DataGridView dgvReminders;
        private CarRentalManagementSystem.GradientButton btnClose;
    }
}
