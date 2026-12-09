namespace CarRentalManagementSystem
{
    partial class CustomersForm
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
            this.lblCap_txtFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblCap_txtPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblCap_txtEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblCap_txtAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblCap_txtIdNumber = new System.Windows.Forms.Label();
            this.txtIdNumber = new System.Windows.Forms.TextBox();
            this.lblCap_txtLicenceNumber = new System.Windows.Forms.Label();
            this.txtLicenceNumber = new System.Windows.Forms.TextBox();
            this.lblCap_dtpLicenceExpiry = new System.Windows.Forms.Label();
            this.dtpLicenceExpiry = new System.Windows.Forms.DateTimePicker();
            this.chkBlacklisted = new System.Windows.Forms.CheckBox();
            this.lblCap_txtBlacklistReason = new System.Windows.Forms.Label();
            this.txtBlacklistReason = new System.Windows.Forms.TextBox();
            this.btnAdd = new CarRentalManagementSystem.GradientButton();
            this.btnUpdate = new CarRentalManagementSystem.GradientButton();
            this.btnDelete = new CarRentalManagementSystem.GradientButton();
            this.btnClear = new CarRentalManagementSystem.GradientButton();
            this.btnHistory = new CarRentalManagementSystem.GradientButton();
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
            this.lblTitle.Text = "👥  Customers";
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
            this.pnlFields.Controls.Add(this.lblCap_txtFullName);
            this.pnlFields.Controls.Add(this.txtFullName);
            this.pnlFields.Controls.Add(this.lblCap_txtPhone);
            this.pnlFields.Controls.Add(this.txtPhone);
            this.pnlFields.Controls.Add(this.lblCap_txtEmail);
            this.pnlFields.Controls.Add(this.txtEmail);
            this.pnlFields.Controls.Add(this.lblCap_txtAddress);
            this.pnlFields.Controls.Add(this.txtAddress);
            this.pnlFields.Controls.Add(this.lblCap_txtIdNumber);
            this.pnlFields.Controls.Add(this.txtIdNumber);
            this.pnlFields.Controls.Add(this.lblCap_txtLicenceNumber);
            this.pnlFields.Controls.Add(this.txtLicenceNumber);
            this.pnlFields.Controls.Add(this.lblCap_dtpLicenceExpiry);
            this.pnlFields.Controls.Add(this.dtpLicenceExpiry);
            this.pnlFields.Controls.Add(this.chkBlacklisted);
            this.pnlFields.Controls.Add(this.lblCap_txtBlacklistReason);
            this.pnlFields.Controls.Add(this.txtBlacklistReason);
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
            this.pnlButtons.Controls.Add(this.btnHistory);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Location = new System.Drawing.Point(0, 500);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(8, 6, 8, 10);
            this.pnlButtons.Size = new System.Drawing.Size(340, 80);
            this.pnlButtons.TabIndex = 1;
            // 
            // lblCap_txtFullName
            // 
            this.lblCap_txtFullName.AutoSize = false;
            this.lblCap_txtFullName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtFullName.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtFullName.Location = new System.Drawing.Point(16, 12);
            this.lblCap_txtFullName.Name = "lblCap_txtFullName";
            this.lblCap_txtFullName.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtFullName.Text = "Full name";
            // 
            // txtFullName
            // 
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtFullName.MaxLength = 100;
            this.txtFullName.Location = new System.Drawing.Point(16, 31);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(300, 26);
            this.txtFullName.TabIndex = 0;
            // 
            // lblCap_txtPhone
            // 
            this.lblCap_txtPhone.AutoSize = false;
            this.lblCap_txtPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtPhone.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtPhone.Location = new System.Drawing.Point(16, 67);
            this.lblCap_txtPhone.Name = "lblCap_txtPhone";
            this.lblCap_txtPhone.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtPhone.Text = "Phone (e.g. +252 61 5551234)";
            // 
            // txtPhone
            // 
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtPhone.MaxLength = 20;
            this.txtPhone.Location = new System.Drawing.Point(16, 86);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(300, 26);
            this.txtPhone.TabIndex = 1;
            // 
            // lblCap_txtEmail
            // 
            this.lblCap_txtEmail.AutoSize = false;
            this.lblCap_txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtEmail.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtEmail.Location = new System.Drawing.Point(16, 122);
            this.lblCap_txtEmail.Name = "lblCap_txtEmail";
            this.lblCap_txtEmail.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtEmail.Text = "Email (optional)";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Location = new System.Drawing.Point(16, 141);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(300, 26);
            this.txtEmail.TabIndex = 2;
            // 
            // lblCap_txtAddress
            // 
            this.lblCap_txtAddress.AutoSize = false;
            this.lblCap_txtAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtAddress.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtAddress.Location = new System.Drawing.Point(16, 177);
            this.lblCap_txtAddress.Name = "lblCap_txtAddress";
            this.lblCap_txtAddress.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtAddress.Text = "Address";
            // 
            // txtAddress
            // 
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtAddress.MaxLength = 200;
            this.txtAddress.Location = new System.Drawing.Point(16, 196);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(300, 26);
            this.txtAddress.TabIndex = 3;
            // 
            // lblCap_txtIdNumber
            // 
            this.lblCap_txtIdNumber.AutoSize = false;
            this.lblCap_txtIdNumber.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtIdNumber.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtIdNumber.Location = new System.Drawing.Point(16, 232);
            this.lblCap_txtIdNumber.Name = "lblCap_txtIdNumber";
            this.lblCap_txtIdNumber.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtIdNumber.Text = "ID number";
            // 
            // txtIdNumber
            // 
            this.txtIdNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIdNumber.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtIdNumber.MaxLength = 30;
            this.txtIdNumber.Location = new System.Drawing.Point(16, 251);
            this.txtIdNumber.Name = "txtIdNumber";
            this.txtIdNumber.Size = new System.Drawing.Size(300, 26);
            this.txtIdNumber.TabIndex = 4;
            // 
            // lblCap_txtLicenceNumber
            // 
            this.lblCap_txtLicenceNumber.AutoSize = false;
            this.lblCap_txtLicenceNumber.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtLicenceNumber.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtLicenceNumber.Location = new System.Drawing.Point(16, 287);
            this.lblCap_txtLicenceNumber.Name = "lblCap_txtLicenceNumber";
            this.lblCap_txtLicenceNumber.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtLicenceNumber.Text = "Driving licence number";
            // 
            // txtLicenceNumber
            // 
            this.txtLicenceNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLicenceNumber.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtLicenceNumber.MaxLength = 30;
            this.txtLicenceNumber.Location = new System.Drawing.Point(16, 306);
            this.txtLicenceNumber.Name = "txtLicenceNumber";
            this.txtLicenceNumber.Size = new System.Drawing.Size(300, 26);
            this.txtLicenceNumber.TabIndex = 5;
            // 
            // lblCap_dtpLicenceExpiry
            // 
            this.lblCap_dtpLicenceExpiry.AutoSize = false;
            this.lblCap_dtpLicenceExpiry.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_dtpLicenceExpiry.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_dtpLicenceExpiry.Location = new System.Drawing.Point(16, 342);
            this.lblCap_dtpLicenceExpiry.Name = "lblCap_dtpLicenceExpiry";
            this.lblCap_dtpLicenceExpiry.Size = new System.Drawing.Size(300, 18);
            this.lblCap_dtpLicenceExpiry.Text = "Licence expiry date";
            // 
            // dtpLicenceExpiry
            // 
            this.dtpLicenceExpiry.CustomFormat = "yyyy-MM-dd";
            this.dtpLicenceExpiry.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dtpLicenceExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpLicenceExpiry.Location = new System.Drawing.Point(16, 361);
            this.dtpLicenceExpiry.Name = "dtpLicenceExpiry";
            this.dtpLicenceExpiry.Size = new System.Drawing.Size(300, 28);
            this.dtpLicenceExpiry.TabIndex = 6;
            // 
            // chkBlacklisted
            // 
            this.chkBlacklisted.AutoSize = false;
            this.chkBlacklisted.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chkBlacklisted.Text = "⛔  Blacklist this customer";
            this.chkBlacklisted.UseVisualStyleBackColor = true;
            this.chkBlacklisted.Location = new System.Drawing.Point(16, 399);
            this.chkBlacklisted.Name = "chkBlacklisted";
            this.chkBlacklisted.Size = new System.Drawing.Size(300, 24);
            this.chkBlacklisted.TabIndex = 7;
            // 
            // lblCap_txtBlacklistReason
            // 
            this.lblCap_txtBlacklistReason.AutoSize = false;
            this.lblCap_txtBlacklistReason.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtBlacklistReason.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtBlacklistReason.Location = new System.Drawing.Point(16, 433);
            this.lblCap_txtBlacklistReason.Name = "lblCap_txtBlacklistReason";
            this.lblCap_txtBlacklistReason.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtBlacklistReason.Text = "Blacklist reason";
            // 
            // txtBlacklistReason
            // 
            this.txtBlacklistReason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBlacklistReason.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtBlacklistReason.MaxLength = 200;
            this.txtBlacklistReason.Location = new System.Drawing.Point(16, 452);
            this.txtBlacklistReason.Name = "txtBlacklistReason";
            this.txtBlacklistReason.Size = new System.Drawing.Size(300, 26);
            this.txtBlacklistReason.TabIndex = 8;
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
            // btnHistory
            // 
            this.btnHistory.ColorBottom = System.Drawing.Color.FromArgb(91, 33, 182);
            this.btnHistory.ColorTop = System.Drawing.Color.FromArgb(124, 58, 237);
            this.btnHistory.CornerRadius = 10;
            this.btnHistory.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnHistory.Margin = new System.Windows.Forms.Padding(4);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(152, 38);
            this.btnHistory.TabIndex = 104;
            this.btnHistory.Text = "📄  History";
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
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
            this.txtSearch.PlaceholderText = "Search by name, phone, ID or licence number...";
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
            // CustomersForm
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
            this.Name = "CustomersForm";
            this.Text = "Customers";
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
        private System.Windows.Forms.Label lblCap_txtFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblCap_txtPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblCap_txtEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblCap_txtAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblCap_txtIdNumber;
        private System.Windows.Forms.TextBox txtIdNumber;
        private System.Windows.Forms.Label lblCap_txtLicenceNumber;
        private System.Windows.Forms.TextBox txtLicenceNumber;
        private System.Windows.Forms.Label lblCap_dtpLicenceExpiry;
        private System.Windows.Forms.DateTimePicker dtpLicenceExpiry;
        private System.Windows.Forms.CheckBox chkBlacklisted;
        private System.Windows.Forms.Label lblCap_txtBlacklistReason;
        private System.Windows.Forms.TextBox txtBlacklistReason;
        private CarRentalManagementSystem.GradientButton btnAdd;
        private CarRentalManagementSystem.GradientButton btnUpdate;
        private CarRentalManagementSystem.GradientButton btnDelete;
        private CarRentalManagementSystem.GradientButton btnClear;
        private CarRentalManagementSystem.GradientButton btnHistory;
    }
}
