namespace CarRentalManagementSystem
{
    partial class MaintenanceForm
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
            this.lblCap_cmbCar = new System.Windows.Forms.Label();
            this.cmbCar = new System.Windows.Forms.ComboBox();
            this.lblCap_cmbServiceType = new System.Windows.Forms.Label();
            this.cmbServiceType = new System.Windows.Forms.ComboBox();
            this.lblCap_dtpServiceDate = new System.Windows.Forms.Label();
            this.dtpServiceDate = new System.Windows.Forms.DateTimePicker();
            this.lblCap_numCost = new System.Windows.Forms.Label();
            this.numCost = new System.Windows.Forms.NumericUpDown();
            this.chkNextService = new System.Windows.Forms.CheckBox();
            this.lblCap_dtpNextService = new System.Windows.Forms.Label();
            this.dtpNextService = new System.Windows.Forms.DateTimePicker();
            this.lblCap_cmbStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblCap_txtNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnAdd = new CarRentalManagementSystem.GradientButton();
            this.btnUpdate = new CarRentalManagementSystem.GradientButton();
            this.btnDelete = new CarRentalManagementSystem.GradientButton();
            this.btnClear = new CarRentalManagementSystem.GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).BeginInit();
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
            this.lblTitle.Text = "🛠  Maintenance";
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
            this.pnlFields.Controls.Add(this.lblCap_cmbCar);
            this.pnlFields.Controls.Add(this.cmbCar);
            this.pnlFields.Controls.Add(this.lblCap_cmbServiceType);
            this.pnlFields.Controls.Add(this.cmbServiceType);
            this.pnlFields.Controls.Add(this.lblCap_dtpServiceDate);
            this.pnlFields.Controls.Add(this.dtpServiceDate);
            this.pnlFields.Controls.Add(this.lblCap_numCost);
            this.pnlFields.Controls.Add(this.numCost);
            this.pnlFields.Controls.Add(this.chkNextService);
            this.pnlFields.Controls.Add(this.lblCap_dtpNextService);
            this.pnlFields.Controls.Add(this.dtpNextService);
            this.pnlFields.Controls.Add(this.lblCap_cmbStatus);
            this.pnlFields.Controls.Add(this.cmbStatus);
            this.pnlFields.Controls.Add(this.lblCap_txtNotes);
            this.pnlFields.Controls.Add(this.txtNotes);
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
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Location = new System.Drawing.Point(0, 500);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(8, 6, 8, 10);
            this.pnlButtons.Size = new System.Drawing.Size(340, 80);
            this.pnlButtons.TabIndex = 1;
            // 
            // lblCap_cmbCar
            // 
            this.lblCap_cmbCar.AutoSize = false;
            this.lblCap_cmbCar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbCar.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbCar.Location = new System.Drawing.Point(16, 12);
            this.lblCap_cmbCar.Name = "lblCap_cmbCar";
            this.lblCap_cmbCar.Size = new System.Drawing.Size(300, 18);
            this.lblCap_cmbCar.Text = "Car";
            // 
            // cmbCar
            // 
            this.cmbCar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCar.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbCar.FormattingEnabled = true;
            this.cmbCar.Location = new System.Drawing.Point(16, 31);
            this.cmbCar.Name = "cmbCar";
            this.cmbCar.Size = new System.Drawing.Size(300, 28);
            this.cmbCar.TabIndex = 0;
            // 
            // lblCap_cmbServiceType
            // 
            this.lblCap_cmbServiceType.AutoSize = false;
            this.lblCap_cmbServiceType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbServiceType.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbServiceType.Location = new System.Drawing.Point(16, 69);
            this.lblCap_cmbServiceType.Name = "lblCap_cmbServiceType";
            this.lblCap_cmbServiceType.Size = new System.Drawing.Size(300, 18);
            this.lblCap_cmbServiceType.Text = "Service type";
            // 
            // cmbServiceType
            // 
            this.cmbServiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbServiceType.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbServiceType.FormattingEnabled = true;
            this.cmbServiceType.Items.AddRange(new object[] {
                "Oil Change",
                "General Service",
                "Tyres",
                "Brakes",
                "Battery",
                "Air Conditioning",
                "Inspection",
                "Repair"
            });
            this.cmbServiceType.Location = new System.Drawing.Point(16, 88);
            this.cmbServiceType.Name = "cmbServiceType";
            this.cmbServiceType.Size = new System.Drawing.Size(300, 28);
            this.cmbServiceType.TabIndex = 1;
            // 
            // lblCap_dtpServiceDate
            // 
            this.lblCap_dtpServiceDate.AutoSize = false;
            this.lblCap_dtpServiceDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_dtpServiceDate.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_dtpServiceDate.Location = new System.Drawing.Point(16, 126);
            this.lblCap_dtpServiceDate.Name = "lblCap_dtpServiceDate";
            this.lblCap_dtpServiceDate.Size = new System.Drawing.Size(300, 18);
            this.lblCap_dtpServiceDate.Text = "Service date";
            // 
            // dtpServiceDate
            // 
            this.dtpServiceDate.CustomFormat = "yyyy-MM-dd";
            this.dtpServiceDate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dtpServiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpServiceDate.Location = new System.Drawing.Point(16, 145);
            this.dtpServiceDate.Name = "dtpServiceDate";
            this.dtpServiceDate.Size = new System.Drawing.Size(300, 28);
            this.dtpServiceDate.TabIndex = 2;
            // 
            // lblCap_numCost
            // 
            this.lblCap_numCost.AutoSize = false;
            this.lblCap_numCost.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_numCost.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_numCost.Location = new System.Drawing.Point(16, 183);
            this.lblCap_numCost.Name = "lblCap_numCost";
            this.lblCap_numCost.Size = new System.Drawing.Size(300, 18);
            this.lblCap_numCost.Text = "Cost ($)";
            // 
            // numCost
            // 
            this.numCost.DecimalPlaces = 2;
            this.numCost.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numCost.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numCost.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numCost.ThousandsSeparator = true;
            this.numCost.Location = new System.Drawing.Point(16, 202);
            this.numCost.Name = "numCost";
            this.numCost.Size = new System.Drawing.Size(300, 28);
            this.numCost.TabIndex = 3;
            // 
            // chkNextService
            // 
            this.chkNextService.AutoSize = false;
            this.chkNextService.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chkNextService.Text = "Set a date for the next service";
            this.chkNextService.UseVisualStyleBackColor = true;
            this.chkNextService.Location = new System.Drawing.Point(16, 240);
            this.chkNextService.Name = "chkNextService";
            this.chkNextService.Size = new System.Drawing.Size(300, 24);
            this.chkNextService.TabIndex = 4;
            // 
            // lblCap_dtpNextService
            // 
            this.lblCap_dtpNextService.AutoSize = false;
            this.lblCap_dtpNextService.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_dtpNextService.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_dtpNextService.Location = new System.Drawing.Point(16, 274);
            this.lblCap_dtpNextService.Name = "lblCap_dtpNextService";
            this.lblCap_dtpNextService.Size = new System.Drawing.Size(300, 18);
            this.lblCap_dtpNextService.Text = "Next service date";
            // 
            // dtpNextService
            // 
            this.dtpNextService.CustomFormat = "yyyy-MM-dd";
            this.dtpNextService.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dtpNextService.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNextService.Location = new System.Drawing.Point(16, 293);
            this.dtpNextService.Name = "dtpNextService";
            this.dtpNextService.Size = new System.Drawing.Size(300, 28);
            this.dtpNextService.TabIndex = 5;
            // 
            // lblCap_cmbStatus
            // 
            this.lblCap_cmbStatus.AutoSize = false;
            this.lblCap_cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbStatus.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbStatus.Location = new System.Drawing.Point(16, 331);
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
                "Scheduled",
                "In Progress",
                "Completed"
            });
            this.cmbStatus.Location = new System.Drawing.Point(16, 350);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(300, 28);
            this.cmbStatus.TabIndex = 6;
            // 
            // lblCap_txtNotes
            // 
            this.lblCap_txtNotes.AutoSize = false;
            this.lblCap_txtNotes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtNotes.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtNotes.Location = new System.Drawing.Point(16, 388);
            this.lblCap_txtNotes.Name = "lblCap_txtNotes";
            this.lblCap_txtNotes.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtNotes.Text = "Notes (optional)";
            // 
            // txtNotes
            // 
            this.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtNotes.MaxLength = 200;
            this.txtNotes.Location = new System.Drawing.Point(16, 407);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(300, 26);
            this.txtNotes.TabIndex = 7;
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
            this.txtSearch.PlaceholderText = "Search by car, service or status...";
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
            // MaintenanceForm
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
            this.Name = "MaintenanceForm";
            this.Text = "Maintenance";
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).EndInit();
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
        private System.Windows.Forms.Label lblCap_cmbCar;
        private System.Windows.Forms.ComboBox cmbCar;
        private System.Windows.Forms.Label lblCap_cmbServiceType;
        private System.Windows.Forms.ComboBox cmbServiceType;
        private System.Windows.Forms.Label lblCap_dtpServiceDate;
        private System.Windows.Forms.DateTimePicker dtpServiceDate;
        private System.Windows.Forms.Label lblCap_numCost;
        private System.Windows.Forms.NumericUpDown numCost;
        private System.Windows.Forms.CheckBox chkNextService;
        private System.Windows.Forms.Label lblCap_dtpNextService;
        private System.Windows.Forms.DateTimePicker dtpNextService;
        private System.Windows.Forms.Label lblCap_cmbStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblCap_txtNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private CarRentalManagementSystem.GradientButton btnAdd;
        private CarRentalManagementSystem.GradientButton btnUpdate;
        private CarRentalManagementSystem.GradientButton btnDelete;
        private CarRentalManagementSystem.GradientButton btnClear;
    }
}
