namespace CarRentalManagementSystem
{
    partial class InsuranceForm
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
            this.lblCap_txtProvider = new System.Windows.Forms.Label();
            this.txtProvider = new System.Windows.Forms.TextBox();
            this.lblCap_txtPolicyNumber = new System.Windows.Forms.Label();
            this.txtPolicyNumber = new System.Windows.Forms.TextBox();
            this.lblCap_dtpStart = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblCap_dtpExpiry = new System.Windows.Forms.Label();
            this.dtpExpiry = new System.Windows.Forms.DateTimePicker();
            this.lblCap_numPremium = new System.Windows.Forms.Label();
            this.numPremium = new System.Windows.Forms.NumericUpDown();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnAdd = new CarRentalManagementSystem.GradientButton();
            this.btnUpdate = new CarRentalManagementSystem.GradientButton();
            this.btnDelete = new CarRentalManagementSystem.GradientButton();
            this.btnClear = new CarRentalManagementSystem.GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPremium)).BeginInit();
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
            this.lblTitle.Text = "🛡  Insurance";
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
            this.pnlFields.Controls.Add(this.lblCap_txtProvider);
            this.pnlFields.Controls.Add(this.txtProvider);
            this.pnlFields.Controls.Add(this.lblCap_txtPolicyNumber);
            this.pnlFields.Controls.Add(this.txtPolicyNumber);
            this.pnlFields.Controls.Add(this.lblCap_dtpStart);
            this.pnlFields.Controls.Add(this.dtpStart);
            this.pnlFields.Controls.Add(this.lblCap_dtpExpiry);
            this.pnlFields.Controls.Add(this.dtpExpiry);
            this.pnlFields.Controls.Add(this.lblCap_numPremium);
            this.pnlFields.Controls.Add(this.numPremium);
            this.pnlFields.Controls.Add(this.lblHint);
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
            // lblCap_txtProvider
            // 
            this.lblCap_txtProvider.AutoSize = false;
            this.lblCap_txtProvider.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtProvider.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtProvider.Location = new System.Drawing.Point(16, 69);
            this.lblCap_txtProvider.Name = "lblCap_txtProvider";
            this.lblCap_txtProvider.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtProvider.Text = "Insurance company";
            // 
            // txtProvider
            // 
            this.txtProvider.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProvider.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtProvider.MaxLength = 80;
            this.txtProvider.Location = new System.Drawing.Point(16, 88);
            this.txtProvider.Name = "txtProvider";
            this.txtProvider.Size = new System.Drawing.Size(300, 26);
            this.txtProvider.TabIndex = 1;
            // 
            // lblCap_txtPolicyNumber
            // 
            this.lblCap_txtPolicyNumber.AutoSize = false;
            this.lblCap_txtPolicyNumber.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtPolicyNumber.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtPolicyNumber.Location = new System.Drawing.Point(16, 124);
            this.lblCap_txtPolicyNumber.Name = "lblCap_txtPolicyNumber";
            this.lblCap_txtPolicyNumber.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtPolicyNumber.Text = "Policy number";
            // 
            // txtPolicyNumber
            // 
            this.txtPolicyNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPolicyNumber.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtPolicyNumber.MaxLength = 40;
            this.txtPolicyNumber.Location = new System.Drawing.Point(16, 143);
            this.txtPolicyNumber.Name = "txtPolicyNumber";
            this.txtPolicyNumber.Size = new System.Drawing.Size(300, 26);
            this.txtPolicyNumber.TabIndex = 2;
            // 
            // lblCap_dtpStart
            // 
            this.lblCap_dtpStart.AutoSize = false;
            this.lblCap_dtpStart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_dtpStart.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_dtpStart.Location = new System.Drawing.Point(16, 179);
            this.lblCap_dtpStart.Name = "lblCap_dtpStart";
            this.lblCap_dtpStart.Size = new System.Drawing.Size(300, 18);
            this.lblCap_dtpStart.Text = "Start date";
            // 
            // dtpStart
            // 
            this.dtpStart.CustomFormat = "yyyy-MM-dd";
            this.dtpStart.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(16, 198);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(300, 28);
            this.dtpStart.TabIndex = 3;
            // 
            // lblCap_dtpExpiry
            // 
            this.lblCap_dtpExpiry.AutoSize = false;
            this.lblCap_dtpExpiry.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_dtpExpiry.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_dtpExpiry.Location = new System.Drawing.Point(16, 236);
            this.lblCap_dtpExpiry.Name = "lblCap_dtpExpiry";
            this.lblCap_dtpExpiry.Size = new System.Drawing.Size(300, 18);
            this.lblCap_dtpExpiry.Text = "Expiry date";
            // 
            // dtpExpiry
            // 
            this.dtpExpiry.CustomFormat = "yyyy-MM-dd";
            this.dtpExpiry.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dtpExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpExpiry.Location = new System.Drawing.Point(16, 255);
            this.dtpExpiry.Name = "dtpExpiry";
            this.dtpExpiry.Size = new System.Drawing.Size(300, 28);
            this.dtpExpiry.TabIndex = 4;
            // 
            // lblCap_numPremium
            // 
            this.lblCap_numPremium.AutoSize = false;
            this.lblCap_numPremium.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_numPremium.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_numPremium.Location = new System.Drawing.Point(16, 293);
            this.lblCap_numPremium.Name = "lblCap_numPremium";
            this.lblCap_numPremium.Size = new System.Drawing.Size(300, 18);
            this.lblCap_numPremium.Text = "Premium ($)";
            // 
            // numPremium
            // 
            this.numPremium.DecimalPlaces = 2;
            this.numPremium.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numPremium.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numPremium.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numPremium.ThousandsSeparator = true;
            this.numPremium.Location = new System.Drawing.Point(16, 312);
            this.numPremium.Name = "numPremium";
            this.numPremium.Size = new System.Drawing.Size(300, 28);
            this.numPremium.TabIndex = 5;
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = false;
            this.lblHint.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblHint.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblHint.Text = "The system reminds you 30 days before a policy expires (see the bell on the Dashboard).";
            this.lblHint.Location = new System.Drawing.Point(16, 350);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(300, 48);
            this.lblHint.TabIndex = 6;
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
            this.txtSearch.PlaceholderText = "Search by car, company or policy number...";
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
            // InsuranceForm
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
            this.Name = "InsuranceForm";
            this.Text = "Insurance";
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPremium)).EndInit();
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
        private System.Windows.Forms.Label lblCap_txtProvider;
        private System.Windows.Forms.TextBox txtProvider;
        private System.Windows.Forms.Label lblCap_txtPolicyNumber;
        private System.Windows.Forms.TextBox txtPolicyNumber;
        private System.Windows.Forms.Label lblCap_dtpStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblCap_dtpExpiry;
        private System.Windows.Forms.DateTimePicker dtpExpiry;
        private System.Windows.Forms.Label lblCap_numPremium;
        private System.Windows.Forms.NumericUpDown numPremium;
        private System.Windows.Forms.Label lblHint;
        private CarRentalManagementSystem.GradientButton btnAdd;
        private CarRentalManagementSystem.GradientButton btnUpdate;
        private CarRentalManagementSystem.GradientButton btnDelete;
        private CarRentalManagementSystem.GradientButton btnClear;
    }
}
