namespace CarRentalManagementSystem
{
    partial class CarsForm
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
            this.picCar = new System.Windows.Forms.PictureBox();
            this.lblCap_txtPlate = new System.Windows.Forms.Label();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.lblCap_cmbCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblCap_txtMake = new System.Windows.Forms.Label();
            this.txtMake = new System.Windows.Forms.TextBox();
            this.lblCap_txtModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblCap_numYear = new System.Windows.Forms.Label();
            this.numYear = new System.Windows.Forms.NumericUpDown();
            this.lblCap_numRate = new System.Windows.Forms.Label();
            this.numRate = new System.Windows.Forms.NumericUpDown();
            this.lblCap_numMileage = new System.Windows.Forms.Label();
            this.numMileage = new System.Windows.Forms.NumericUpDown();
            this.lblCap_cmbStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnAdd = new CarRentalManagementSystem.GradientButton();
            this.btnUpdate = new CarRentalManagementSystem.GradientButton();
            this.btnDelete = new CarRentalManagementSystem.GradientButton();
            this.btnClear = new CarRentalManagementSystem.GradientButton();
            this.btnBrowse = new CarRentalManagementSystem.GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMileage)).BeginInit();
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
            this.lblTitle.Text = "🚘  Cars Management";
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
            this.pnlFields.Controls.Add(this.picCar);
            this.pnlFields.Controls.Add(this.lblCap_txtPlate);
            this.pnlFields.Controls.Add(this.txtPlate);
            this.pnlFields.Controls.Add(this.lblCap_cmbCategory);
            this.pnlFields.Controls.Add(this.cmbCategory);
            this.pnlFields.Controls.Add(this.lblCap_txtMake);
            this.pnlFields.Controls.Add(this.txtMake);
            this.pnlFields.Controls.Add(this.lblCap_txtModel);
            this.pnlFields.Controls.Add(this.txtModel);
            this.pnlFields.Controls.Add(this.lblCap_numYear);
            this.pnlFields.Controls.Add(this.numYear);
            this.pnlFields.Controls.Add(this.lblCap_numRate);
            this.pnlFields.Controls.Add(this.numRate);
            this.pnlFields.Controls.Add(this.lblCap_numMileage);
            this.pnlFields.Controls.Add(this.numMileage);
            this.pnlFields.Controls.Add(this.lblCap_cmbStatus);
            this.pnlFields.Controls.Add(this.cmbStatus);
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
            this.pnlButtons.Controls.Add(this.btnBrowse);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Location = new System.Drawing.Point(0, 500);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(8, 6, 8, 10);
            this.pnlButtons.Size = new System.Drawing.Size(340, 80);
            this.pnlButtons.TabIndex = 1;
            // 
            // picCar
            // 
            this.picCar.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.picCar.Location = new System.Drawing.Point(16, 12);
            this.picCar.Name = "picCar";
            this.picCar.Size = new System.Drawing.Size(300, 118);
            this.picCar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCar.TabStop = false;
            // 
            // lblCap_txtPlate
            // 
            this.lblCap_txtPlate.AutoSize = false;
            this.lblCap_txtPlate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtPlate.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtPlate.Location = new System.Drawing.Point(16, 140);
            this.lblCap_txtPlate.Name = "lblCap_txtPlate";
            this.lblCap_txtPlate.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtPlate.Text = "Plate number";
            // 
            // txtPlate
            // 
            this.txtPlate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtPlate.MaxLength = 15;
            this.txtPlate.Location = new System.Drawing.Point(16, 159);
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Size = new System.Drawing.Size(300, 26);
            this.txtPlate.TabIndex = 0;
            // 
            // lblCap_cmbCategory
            // 
            this.lblCap_cmbCategory.AutoSize = false;
            this.lblCap_cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbCategory.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbCategory.Location = new System.Drawing.Point(16, 195);
            this.lblCap_cmbCategory.Name = "lblCap_cmbCategory";
            this.lblCap_cmbCategory.Size = new System.Drawing.Size(300, 18);
            this.lblCap_cmbCategory.Text = "Category";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(16, 214);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(300, 28);
            this.cmbCategory.TabIndex = 1;
            // 
            // lblCap_txtMake
            // 
            this.lblCap_txtMake.AutoSize = false;
            this.lblCap_txtMake.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtMake.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtMake.Location = new System.Drawing.Point(16, 252);
            this.lblCap_txtMake.Name = "lblCap_txtMake";
            this.lblCap_txtMake.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtMake.Text = "Make (e.g. Toyota)";
            // 
            // txtMake
            // 
            this.txtMake.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMake.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtMake.MaxLength = 50;
            this.txtMake.Location = new System.Drawing.Point(16, 271);
            this.txtMake.Name = "txtMake";
            this.txtMake.Size = new System.Drawing.Size(300, 26);
            this.txtMake.TabIndex = 2;
            // 
            // lblCap_txtModel
            // 
            this.lblCap_txtModel.AutoSize = false;
            this.lblCap_txtModel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtModel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtModel.Location = new System.Drawing.Point(16, 307);
            this.lblCap_txtModel.Name = "lblCap_txtModel";
            this.lblCap_txtModel.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtModel.Text = "Model (e.g. Corolla)";
            // 
            // txtModel
            // 
            this.txtModel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtModel.MaxLength = 50;
            this.txtModel.Location = new System.Drawing.Point(16, 326);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(300, 26);
            this.txtModel.TabIndex = 3;
            // 
            // lblCap_numYear
            // 
            this.lblCap_numYear.AutoSize = false;
            this.lblCap_numYear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_numYear.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_numYear.Location = new System.Drawing.Point(16, 362);
            this.lblCap_numYear.Name = "lblCap_numYear";
            this.lblCap_numYear.Size = new System.Drawing.Size(300, 18);
            this.lblCap_numYear.Text = "Year";
            // 
            // numYear
            // 
            this.numYear.DecimalPlaces = 0;
            this.numYear.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numYear.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            this.numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.numYear.Minimum = new decimal(new int[] { 1990, 0, 0, 0 });
            this.numYear.ThousandsSeparator = true;
            this.numYear.Location = new System.Drawing.Point(16, 381);
            this.numYear.Name = "numYear";
            this.numYear.Size = new System.Drawing.Size(300, 28);
            this.numYear.TabIndex = 4;
            // 
            // lblCap_numRate
            // 
            this.lblCap_numRate.AutoSize = false;
            this.lblCap_numRate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_numRate.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_numRate.Location = new System.Drawing.Point(16, 419);
            this.lblCap_numRate.Name = "lblCap_numRate";
            this.lblCap_numRate.Size = new System.Drawing.Size(300, 18);
            this.lblCap_numRate.Text = "Daily rate ($)";
            // 
            // numRate
            // 
            this.numRate.DecimalPlaces = 2;
            this.numRate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numRate.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            this.numRate.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numRate.ThousandsSeparator = true;
            this.numRate.Location = new System.Drawing.Point(16, 438);
            this.numRate.Name = "numRate";
            this.numRate.Size = new System.Drawing.Size(300, 28);
            this.numRate.TabIndex = 5;
            // 
            // lblCap_numMileage
            // 
            this.lblCap_numMileage.AutoSize = false;
            this.lblCap_numMileage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_numMileage.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_numMileage.Location = new System.Drawing.Point(16, 476);
            this.lblCap_numMileage.Name = "lblCap_numMileage";
            this.lblCap_numMileage.Size = new System.Drawing.Size(300, 18);
            this.lblCap_numMileage.Text = "Mileage (km)";
            // 
            // numMileage
            // 
            this.numMileage.DecimalPlaces = 0;
            this.numMileage.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numMileage.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            this.numMileage.Maximum = new decimal(new int[] { 5000000, 0, 0, 0 });
            this.numMileage.ThousandsSeparator = true;
            this.numMileage.Location = new System.Drawing.Point(16, 495);
            this.numMileage.Name = "numMileage";
            this.numMileage.Size = new System.Drawing.Size(300, 28);
            this.numMileage.TabIndex = 6;
            // 
            // lblCap_cmbStatus
            // 
            this.lblCap_cmbStatus.AutoSize = false;
            this.lblCap_cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbStatus.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbStatus.Location = new System.Drawing.Point(16, 533);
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
                "Available",
                "Maintenance",
                "Rented"
            });
            this.cmbStatus.Location = new System.Drawing.Point(16, 552);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(300, 28);
            this.cmbStatus.TabIndex = 7;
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
            // btnBrowse
            // 
            this.btnBrowse.ColorBottom = System.Drawing.Color.FromArgb(91, 33, 182);
            this.btnBrowse.ColorTop = System.Drawing.Color.FromArgb(124, 58, 237);
            this.btnBrowse.CornerRadius = 10;
            this.btnBrowse.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnBrowse.Margin = new System.Windows.Forms.Padding(4);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(152, 38);
            this.btnBrowse.TabIndex = 104;
            this.btnBrowse.Text = "📷  Browse Photo";
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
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
            this.txtSearch.PlaceholderText = "Search by plate, make, model, category or status...";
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
            // CarsForm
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
            this.Name = "CarsForm";
            this.Text = "Cars";
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMileage)).EndInit();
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
        private System.Windows.Forms.PictureBox picCar;
        private System.Windows.Forms.Label lblCap_txtPlate;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.Label lblCap_cmbCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblCap_txtMake;
        private System.Windows.Forms.TextBox txtMake;
        private System.Windows.Forms.Label lblCap_txtModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblCap_numYear;
        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.Label lblCap_numRate;
        private System.Windows.Forms.NumericUpDown numRate;
        private System.Windows.Forms.Label lblCap_numMileage;
        private System.Windows.Forms.NumericUpDown numMileage;
        private System.Windows.Forms.Label lblCap_cmbStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private CarRentalManagementSystem.GradientButton btnAdd;
        private CarRentalManagementSystem.GradientButton btnUpdate;
        private CarRentalManagementSystem.GradientButton btnDelete;
        private CarRentalManagementSystem.GradientButton btnClear;
        private CarRentalManagementSystem.GradientButton btnBrowse;
    }
}
