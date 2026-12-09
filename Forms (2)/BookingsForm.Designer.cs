namespace CarRentalManagementSystem
{
    partial class BookingsForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlEditor = new CarRentalManagementSystem.RoundedPanel();
            this.pnlFields = new System.Windows.Forms.Panel();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlSearch = new CarRentalManagementSystem.RoundedPanel();
            this.lblSearchIcon = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvData = new System.Windows.Forms.DataGridView();
            this.lblCap_cmbCustomer = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblCap_dtpPickup = new System.Windows.Forms.Label();
            this.dtpPickup = new System.Windows.Forms.DateTimePicker();
            this.lblCap_dtpReturn = new System.Windows.Forms.Label();
            this.dtpReturn = new System.Windows.Forms.DateTimePicker();
            this.lblCap_cmbCar = new System.Windows.Forms.Label();
            this.cmbCar = new System.Windows.Forms.ComboBox();
            this.lblAvailability = new System.Windows.Forms.Label();
            this.lblCap_cmbStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblCap_txtNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblSummary = new System.Windows.Forms.Label();
            this.btnAdd = new CarRentalManagementSystem.GradientButton();
            this.btnUpdate = new CarRentalManagementSystem.GradientButton();
            this.btnDelete = new CarRentalManagementSystem.GradientButton();
            this.btnClear = new CarRentalManagementSystem.GradientButton();
            this.btnCheck = new CarRentalManagementSystem.GradientButton();
            this.btnConfirm = new CarRentalManagementSystem.GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.pnlEditor.SuspendLayout();
            this.pnlFields.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(700, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📅  Bookings";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlEditor
            // 
            this.pnlEditor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlEditor.BackColor = System.Drawing.Color.White;
            this.pnlEditor.Controls.Add(this.pnlFields);
            this.pnlEditor.Controls.Add(this.pnlButtons);
            this.pnlEditor.CornerRadius = 16;
            this.pnlEditor.Location = new System.Drawing.Point(20, 60);
            this.pnlEditor.Name = "pnlEditor";
            this.pnlEditor.Size = new System.Drawing.Size(340, 580);
            this.pnlEditor.TabIndex = 1;
            // 
            // pnlFields
            // 
            this.pnlFields.AutoScroll = true;
            this.pnlFields.BackColor = System.Drawing.Color.White;
            this.pnlFields.Controls.Add(this.lblCap_cmbCustomer);
            this.pnlFields.Controls.Add(this.cmbCustomer);
            this.pnlFields.Controls.Add(this.lblCap_dtpPickup);
            this.pnlFields.Controls.Add(this.dtpPickup);
            this.pnlFields.Controls.Add(this.lblCap_dtpReturn);
            this.pnlFields.Controls.Add(this.dtpReturn);
            this.pnlFields.Controls.Add(this.lblCap_cmbCar);
            this.pnlFields.Controls.Add(this.cmbCar);
            this.pnlFields.Controls.Add(this.lblAvailability);
            this.pnlFields.Controls.Add(this.lblCap_cmbStatus);
            this.pnlFields.Controls.Add(this.cmbStatus);
            this.pnlFields.Controls.Add(this.lblCap_txtNotes);
            this.pnlFields.Controls.Add(this.txtNotes);
            this.pnlFields.Controls.Add(this.lblSummary);
            this.pnlFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFields.Location = new System.Drawing.Point(0, 0);
            this.pnlFields.Name = "pnlFields";
            this.pnlFields.Size = new System.Drawing.Size(340, 500);
            this.pnlFields.TabIndex = 0;
            // 
            // pnlButtons
            // 
            this.pnlButtons.AutoSize = true;
            this.pnlButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlButtons.BackColor = System.Drawing.Color.White;
            this.pnlButtons.Controls.Add(this.btnAdd);
            this.pnlButtons.Controls.Add(this.btnUpdate);
            this.pnlButtons.Controls.Add(this.btnDelete);
            this.pnlButtons.Controls.Add(this.btnClear);
            this.pnlButtons.Controls.Add(this.btnCheck);
            this.pnlButtons.Controls.Add(this.btnConfirm);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Location = new System.Drawing.Point(0, 500);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(8, 6, 8, 10);
            this.pnlButtons.Size = new System.Drawing.Size(340, 80);
            this.pnlButtons.TabIndex = 1;
            // 
            // lblCap_cmbCustomer
            // 
            this.lblCap_cmbCustomer.AutoSize = false;
            this.lblCap_cmbCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbCustomer.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbCustomer.Location = new System.Drawing.Point(16, 12);
            this.lblCap_cmbCustomer.Name = "lblCap_cmbCustomer";
            this.lblCap_cmbCustomer.Size = new System.Drawing.Size(300, 18);
            this.lblCap_cmbCustomer.Text = "Customer";
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbCustomer.FormattingEnabled = true;
            this.cmbCustomer.Location = new System.Drawing.Point(16, 31);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(300, 28);
            this.cmbCustomer.TabIndex = 0;
            // 
            // lblCap_dtpPickup
            // 
            this.lblCap_dtpPickup.AutoSize = false;
            this.lblCap_dtpPickup.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_dtpPickup.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_dtpPickup.Location = new System.Drawing.Point(16, 69);
            this.lblCap_dtpPickup.Name = "lblCap_dtpPickup";
            this.lblCap_dtpPickup.Size = new System.Drawing.Size(300, 18);
            this.lblCap_dtpPickup.Text = "Pick-up date";
            // 
            // dtpPickup
            // 
            this.dtpPickup.CustomFormat = "yyyy-MM-dd";
            this.dtpPickup.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dtpPickup.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPickup.Location = new System.Drawing.Point(16, 88);
            this.dtpPickup.Name = "dtpPickup";
            this.dtpPickup.Size = new System.Drawing.Size(300, 28);
            this.dtpPickup.TabIndex = 1;
            // 
            // lblCap_dtpReturn
            // 
            this.lblCap_dtpReturn.AutoSize = false;
            this.lblCap_dtpReturn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_dtpReturn.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_dtpReturn.Location = new System.Drawing.Point(16, 126);
            this.lblCap_dtpReturn.Name = "lblCap_dtpReturn";
            this.lblCap_dtpReturn.Size = new System.Drawing.Size(300, 18);
            this.lblCap_dtpReturn.Text = "Return date";
            // 
            // dtpReturn
            // 
            this.dtpReturn.CustomFormat = "yyyy-MM-dd";
            this.dtpReturn.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dtpReturn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpReturn.Location = new System.Drawing.Point(16, 145);
            this.dtpReturn.Name = "dtpReturn";
            this.dtpReturn.Size = new System.Drawing.Size(300, 28);
            this.dtpReturn.TabIndex = 2;
            // 
            // lblCap_cmbCar
            // 
            this.lblCap_cmbCar.AutoSize = false;
            this.lblCap_cmbCar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbCar.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbCar.Location = new System.Drawing.Point(16, 183);
            this.lblCap_cmbCar.Name = "lblCap_cmbCar";
            this.lblCap_cmbCar.Size = new System.Drawing.Size(300, 18);
            this.lblCap_cmbCar.Text = "Car (available for these dates)";
            // 
            // cmbCar
            // 
            this.cmbCar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCar.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbCar.FormattingEnabled = true;
            this.cmbCar.Location = new System.Drawing.Point(16, 202);
            this.cmbCar.Name = "cmbCar";
            this.cmbCar.Size = new System.Drawing.Size(300, 28);
            this.cmbCar.TabIndex = 3;
            // 
            // lblAvailability
            // 
            this.lblAvailability.AutoSize = false;
            this.lblAvailability.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblAvailability.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblAvailability.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAvailability.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblAvailability.Text = "Choose the dates, then press 'Check Availability'.";
            this.lblAvailability.Location = new System.Drawing.Point(16, 240);
            this.lblAvailability.Name = "lblAvailability";
            this.lblAvailability.Size = new System.Drawing.Size(300, 28);
            this.lblAvailability.TabIndex = 4;
            // 
            // lblCap_cmbStatus
            // 
            this.lblCap_cmbStatus.AutoSize = false;
            this.lblCap_cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbStatus.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbStatus.Location = new System.Drawing.Point(16, 278);
            this.lblCap_cmbStatus.Name = "lblCap_cmbStatus";
            this.lblCap_cmbStatus.Size = new System.Drawing.Size(300, 18);
            this.lblCap_cmbStatus.Text = "Status";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
                "Pending",
                "Confirmed",
                "Cancelled"
            });
            this.cmbStatus.Location = new System.Drawing.Point(16, 297);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(300, 28);
            this.cmbStatus.TabIndex = 5;
            // 
            // lblCap_txtNotes
            // 
            this.lblCap_txtNotes.AutoSize = false;
            this.lblCap_txtNotes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtNotes.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtNotes.Location = new System.Drawing.Point(16, 335);
            this.lblCap_txtNotes.Name = "lblCap_txtNotes";
            this.lblCap_txtNotes.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtNotes.Text = "Notes (optional)";
            // 
            // txtNotes
            // 
            this.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtNotes.MaxLength = 200;
            this.txtNotes.Location = new System.Drawing.Point(16, 354);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(300, 26);
            this.txtNotes.TabIndex = 6;
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = false;
            this.lblSummary.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSummary.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblSummary.Text = "";
            this.lblSummary.Location = new System.Drawing.Point(16, 390);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(300, 48);
            this.lblSummary.TabIndex = 7;
            // 
            // btnAdd
            // 
            this.btnAdd.ColorBottom = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnAdd.ColorTop = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnAdd.CornerRadius = 10;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(152, 38);
            this.btnAdd.TabIndex = 100;
            this.btnAdd.Text = "＋  Add";
            // 
            // btnUpdate
            // 
            this.btnUpdate.ColorBottom = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnUpdate.ColorTop = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnUpdate.CornerRadius = 10;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(152, 38);
            this.btnUpdate.TabIndex = 101;
            this.btnUpdate.Text = "✎  Update";
            // 
            // btnDelete
            // 
            this.btnDelete.ColorBottom = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnDelete.ColorTop = System.Drawing.Color.FromArgb(239, 68, 68);
            this.btnDelete.CornerRadius = 10;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(152, 38);
            this.btnDelete.TabIndex = 102;
            this.btnDelete.Text = "🗑  Delete";
            // 
            // btnClear
            // 
            this.btnClear.ColorBottom = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnClear.ColorTop = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnClear.CornerRadius = 10;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(152, 38);
            this.btnClear.TabIndex = 103;
            this.btnClear.Text = "⟲  Clear";
            // 
            // btnCheck
            // 
            this.btnCheck.ColorBottom = System.Drawing.Color.FromArgb(13, 148, 136);
            this.btnCheck.ColorTop = System.Drawing.Color.FromArgb(20, 184, 166);
            this.btnCheck.CornerRadius = 10;
            this.btnCheck.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnCheck.Margin = new System.Windows.Forms.Padding(4);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(152, 38);
            this.btnCheck.TabIndex = 104;
            this.btnCheck.Text = "🔍  Check Availability";
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // btnConfirm
            // 
            this.btnConfirm.ColorBottom = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnConfirm.ColorTop = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnConfirm.CornerRadius = 10;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnConfirm.Margin = new System.Windows.Forms.Padding(4);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(152, 38);
            this.btnConfirm.TabIndex = 105;
            this.btnConfirm.Text = "✔  Confirm Booking";
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.White;
            this.pnlSearch.Controls.Add(this.lblSearchIcon);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.CornerRadius = 14;
            this.pnlSearch.Location = new System.Drawing.Point(380, 60);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(320, 40);
            this.pnlSearch.TabIndex = 2;
            // 
            // lblSearchIcon
            // 
            this.lblSearchIcon.Font = new System.Drawing.Font("Segoe MDL2 Assets", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSearchIcon.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSearchIcon.Location = new System.Drawing.Point(8, 6);
            this.lblSearchIcon.Name = "lblSearchIcon";
            this.lblSearchIcon.Size = new System.Drawing.Size(28, 28);
            this.lblSearchIcon.Text = "\uE721";
            this.lblSearchIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtSearch.Location = new System.Drawing.Point(40, 10);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search by customer, car, booking no or status...";
            this.txtSearch.Size = new System.Drawing.Size(270, 20);
            this.txtSearch.TabIndex = 0;
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = false;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCount.Location = new System.Drawing.Point(712, 60);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(260, 40);
            this.lblCount.TabIndex = 3;
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvData
            // 
            this.dgvData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvData.Location = new System.Drawing.Point(380, 112);
            this.dgvData.Name = "dgvData";
            this.dgvData.Size = new System.Drawing.Size(600, 528);
            this.dgvData.TabIndex = 4;
            // 
            // BookingsForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.ClientSize = new System.Drawing.Size(1000, 660);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlEditor);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.dgvData);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Name = "BookingsForm";
            this.Text = "Bookings";
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.pnlEditor.ResumeLayout(false);
            this.pnlEditor.PerformLayout();
            this.pnlFields.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private CarRentalManagementSystem.RoundedPanel pnlEditor;
        private System.Windows.Forms.Panel pnlFields;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private CarRentalManagementSystem.RoundedPanel pnlSearch;
        private System.Windows.Forms.Label lblSearchIcon;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvData;
        private System.Windows.Forms.Label lblCap_cmbCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblCap_dtpPickup;
        private System.Windows.Forms.DateTimePicker dtpPickup;
        private System.Windows.Forms.Label lblCap_dtpReturn;
        private System.Windows.Forms.DateTimePicker dtpReturn;
        private System.Windows.Forms.Label lblCap_cmbCar;
        private System.Windows.Forms.ComboBox cmbCar;
        private System.Windows.Forms.Label lblAvailability;
        private System.Windows.Forms.Label lblCap_cmbStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblCap_txtNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblSummary;
        private CarRentalManagementSystem.GradientButton btnAdd;
        private CarRentalManagementSystem.GradientButton btnUpdate;
        private CarRentalManagementSystem.GradientButton btnDelete;
        private CarRentalManagementSystem.GradientButton btnClear;
        private CarRentalManagementSystem.GradientButton btnCheck;
        private CarRentalManagementSystem.GradientButton btnConfirm;
    }
}
