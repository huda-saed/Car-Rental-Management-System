namespace CarRentalManagementSystem
{
    partial class RentalsForm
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
            this.lblCap_cmbBooking = new System.Windows.Forms.Label();
            this.cmbBooking = new System.Windows.Forms.ComboBox();
            this.lblCap_txtBookingInfo = new System.Windows.Forms.Label();
            this.txtBookingInfo = new System.Windows.Forms.TextBox();
            this.lblCap_cmbFuel = new System.Windows.Forms.Label();
            this.cmbFuel = new System.Windows.Forms.ComboBox();
            this.lblCap_numMileage = new System.Windows.Forms.Label();
            this.numMileage = new System.Windows.Forms.NumericUpDown();
            this.lblCap_numDeposit = new System.Windows.Forms.Label();
            this.numDeposit = new System.Windows.Forms.NumericUpDown();
            this.lblCap_cmbDepositMethod = new System.Windows.Forms.Label();
            this.cmbDepositMethod = new System.Windows.Forms.ComboBox();
            this.lblCap_numAdvance = new System.Windows.Forms.Label();
            this.numAdvance = new System.Windows.Forms.NumericUpDown();
            this.lblCap_cmbAdvanceMethod = new System.Windows.Forms.Label();
            this.cmbAdvanceMethod = new System.Windows.Forms.ComboBox();
            this.btnAdd = new CarRentalManagementSystem.GradientButton();
            this.btnClear = new CarRentalManagementSystem.GradientButton();
            this.btnPrint = new CarRentalManagementSystem.GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMileage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDeposit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAdvance)).BeginInit();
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
            this.lblTitle.Text = "🔑  Rental Agreements";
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
            this.pnlFields.Controls.Add(this.lblCap_cmbBooking);
            this.pnlFields.Controls.Add(this.cmbBooking);
            this.pnlFields.Controls.Add(this.lblCap_txtBookingInfo);
            this.pnlFields.Controls.Add(this.txtBookingInfo);
            this.pnlFields.Controls.Add(this.lblCap_cmbFuel);
            this.pnlFields.Controls.Add(this.cmbFuel);
            this.pnlFields.Controls.Add(this.lblCap_numMileage);
            this.pnlFields.Controls.Add(this.numMileage);
            this.pnlFields.Controls.Add(this.lblCap_numDeposit);
            this.pnlFields.Controls.Add(this.numDeposit);
            this.pnlFields.Controls.Add(this.lblCap_cmbDepositMethod);
            this.pnlFields.Controls.Add(this.cmbDepositMethod);
            this.pnlFields.Controls.Add(this.lblCap_numAdvance);
            this.pnlFields.Controls.Add(this.numAdvance);
            this.pnlFields.Controls.Add(this.lblCap_cmbAdvanceMethod);
            this.pnlFields.Controls.Add(this.cmbAdvanceMethod);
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
            this.pnlButtons.Controls.Add(this.btnClear);
            this.pnlButtons.Controls.Add(this.btnPrint);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Location = new System.Drawing.Point(0, 500);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(8, 6, 8, 10);
            this.pnlButtons.Size = new System.Drawing.Size(340, 80);
            this.pnlButtons.TabIndex = 1;
            // 
            // lblCap_cmbBooking
            // 
            this.lblCap_cmbBooking.AutoSize = false;
            this.lblCap_cmbBooking.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbBooking.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbBooking.Location = new System.Drawing.Point(16, 12);
            this.lblCap_cmbBooking.Name = "lblCap_cmbBooking";
            this.lblCap_cmbBooking.Size = new System.Drawing.Size(300, 18);
            this.lblCap_cmbBooking.Text = "Booking to issue";
            // 
            // cmbBooking
            // 
            this.cmbBooking.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBooking.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbBooking.FormattingEnabled = true;
            this.cmbBooking.Location = new System.Drawing.Point(16, 31);
            this.cmbBooking.Name = "cmbBooking";
            this.cmbBooking.Size = new System.Drawing.Size(300, 28);
            this.cmbBooking.TabIndex = 0;
            // 
            // lblCap_txtBookingInfo
            // 
            this.lblCap_txtBookingInfo.AutoSize = false;
            this.lblCap_txtBookingInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtBookingInfo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtBookingInfo.Location = new System.Drawing.Point(16, 69);
            this.lblCap_txtBookingInfo.Name = "lblCap_txtBookingInfo";
            this.lblCap_txtBookingInfo.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtBookingInfo.Text = "Booking details";
            // 
            // txtBookingInfo
            // 
            this.txtBookingInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBookingInfo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtBookingInfo.MaxLength = 400;
            this.txtBookingInfo.Multiline = true;
            this.txtBookingInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBookingInfo.ReadOnly = true;
            this.txtBookingInfo.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtBookingInfo.Location = new System.Drawing.Point(16, 88);
            this.txtBookingInfo.Name = "txtBookingInfo";
            this.txtBookingInfo.Size = new System.Drawing.Size(300, 96);
            this.txtBookingInfo.TabIndex = 1;
            // 
            // lblCap_cmbFuel
            // 
            this.lblCap_cmbFuel.AutoSize = false;
            this.lblCap_cmbFuel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbFuel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbFuel.Location = new System.Drawing.Point(16, 194);
            this.lblCap_cmbFuel.Name = "lblCap_cmbFuel";
            this.lblCap_cmbFuel.Size = new System.Drawing.Size(300, 18);
            this.lblCap_cmbFuel.Text = "Fuel level at pick-up";
            // 
            // cmbFuel
            // 
            this.cmbFuel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFuel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbFuel.FormattingEnabled = true;
            this.cmbFuel.Items.AddRange(new object[] {
                "Empty",
                "1/4",
                "1/2",
                "3/4",
                "Full"
            });
            this.cmbFuel.Location = new System.Drawing.Point(16, 213);
            this.cmbFuel.Name = "cmbFuel";
            this.cmbFuel.Size = new System.Drawing.Size(300, 28);
            this.cmbFuel.TabIndex = 2;
            // 
            // lblCap_numMileage
            // 
            this.lblCap_numMileage.AutoSize = false;
            this.lblCap_numMileage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_numMileage.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_numMileage.Location = new System.Drawing.Point(16, 251);
            this.lblCap_numMileage.Name = "lblCap_numMileage";
            this.lblCap_numMileage.Size = new System.Drawing.Size(300, 18);
            this.lblCap_numMileage.Text = "Mileage at pick-up (km)";
            // 
            // numMileage
            // 
            this.numMileage.DecimalPlaces = 0;
            this.numMileage.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numMileage.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numMileage.Maximum = new decimal(new int[] { 5000000, 0, 0, 0 });
            this.numMileage.ThousandsSeparator = true;
            this.numMileage.Location = new System.Drawing.Point(16, 270);
            this.numMileage.Name = "numMileage";
            this.numMileage.Size = new System.Drawing.Size(300, 28);
            this.numMileage.TabIndex = 3;
            // 
            // lblCap_numDeposit
            // 
            this.lblCap_numDeposit.AutoSize = false;
            this.lblCap_numDeposit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_numDeposit.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_numDeposit.Location = new System.Drawing.Point(16, 308);
            this.lblCap_numDeposit.Name = "lblCap_numDeposit";
            this.lblCap_numDeposit.Size = new System.Drawing.Size(300, 18);
            this.lblCap_numDeposit.Text = "Security deposit ($)";
            // 
            // numDeposit
            // 
            this.numDeposit.DecimalPlaces = 2;
            this.numDeposit.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numDeposit.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numDeposit.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numDeposit.ThousandsSeparator = true;
            this.numDeposit.Location = new System.Drawing.Point(16, 327);
            this.numDeposit.Name = "numDeposit";
            this.numDeposit.Size = new System.Drawing.Size(300, 28);
            this.numDeposit.TabIndex = 4;
            // 
            // lblCap_cmbDepositMethod
            // 
            this.lblCap_cmbDepositMethod.AutoSize = false;
            this.lblCap_cmbDepositMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbDepositMethod.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbDepositMethod.Location = new System.Drawing.Point(16, 365);
            this.lblCap_cmbDepositMethod.Name = "lblCap_cmbDepositMethod";
            this.lblCap_cmbDepositMethod.Size = new System.Drawing.Size(300, 18);
            this.lblCap_cmbDepositMethod.Text = "Deposit paid by";
            // 
            // cmbDepositMethod
            // 
            this.cmbDepositMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepositMethod.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbDepositMethod.FormattingEnabled = true;
            this.cmbDepositMethod.Items.AddRange(new object[] {
                "Cash",
                "Card",
                "Mobile Money",
                "Bank Transfer"
            });
            this.cmbDepositMethod.Location = new System.Drawing.Point(16, 384);
            this.cmbDepositMethod.Name = "cmbDepositMethod";
            this.cmbDepositMethod.Size = new System.Drawing.Size(300, 28);
            this.cmbDepositMethod.TabIndex = 5;
            // 
            // lblCap_numAdvance
            // 
            this.lblCap_numAdvance.AutoSize = false;
            this.lblCap_numAdvance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_numAdvance.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_numAdvance.Location = new System.Drawing.Point(16, 422);
            this.lblCap_numAdvance.Name = "lblCap_numAdvance";
            this.lblCap_numAdvance.Size = new System.Drawing.Size(300, 18);
            this.lblCap_numAdvance.Text = "Rental payment now ($, optional)";
            // 
            // numAdvance
            // 
            this.numAdvance.DecimalPlaces = 2;
            this.numAdvance.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numAdvance.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numAdvance.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numAdvance.ThousandsSeparator = true;
            this.numAdvance.Location = new System.Drawing.Point(16, 441);
            this.numAdvance.Name = "numAdvance";
            this.numAdvance.Size = new System.Drawing.Size(300, 28);
            this.numAdvance.TabIndex = 6;
            // 
            // lblCap_cmbAdvanceMethod
            // 
            this.lblCap_cmbAdvanceMethod.AutoSize = false;
            this.lblCap_cmbAdvanceMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbAdvanceMethod.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbAdvanceMethod.Location = new System.Drawing.Point(16, 479);
            this.lblCap_cmbAdvanceMethod.Name = "lblCap_cmbAdvanceMethod";
            this.lblCap_cmbAdvanceMethod.Size = new System.Drawing.Size(300, 18);
            this.lblCap_cmbAdvanceMethod.Text = "Rental payment method";
            // 
            // cmbAdvanceMethod
            // 
            this.cmbAdvanceMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAdvanceMethod.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbAdvanceMethod.FormattingEnabled = true;
            this.cmbAdvanceMethod.Items.AddRange(new object[] {
                "Cash",
                "Card",
                "Mobile Money",
                "Bank Transfer"
            });
            this.cmbAdvanceMethod.Location = new System.Drawing.Point(16, 498);
            this.cmbAdvanceMethod.Name = "cmbAdvanceMethod";
            this.cmbAdvanceMethod.Size = new System.Drawing.Size(300, 28);
            this.cmbAdvanceMethod.TabIndex = 7;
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
            this.btnAdd.Text = "🔑  Issue Car";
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
            this.btnClear.TabIndex = 101;
            this.btnClear.Text = "⟲  Clear";
            // 
            // btnPrint
            // 
            this.btnPrint.ColorBottom = System.Drawing.Color.FromArgb(91, 33, 182);
            this.btnPrint.ColorTop = System.Drawing.Color.FromArgb(124, 58, 237);
            this.btnPrint.CornerRadius = 10;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(152, 38);
            this.btnPrint.TabIndex = 102;
            this.btnPrint.Text = "🖨  Print Contract";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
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
            this.txtSearch.PlaceholderText = "Search by contract, customer, car or status...";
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
            // RentalsForm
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
            this.Name = "RentalsForm";
            this.Text = "Rentals";
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMileage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDeposit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAdvance)).EndInit();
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
        private System.Windows.Forms.Label lblCap_cmbBooking;
        private System.Windows.Forms.ComboBox cmbBooking;
        private System.Windows.Forms.Label lblCap_txtBookingInfo;
        private System.Windows.Forms.TextBox txtBookingInfo;
        private System.Windows.Forms.Label lblCap_cmbFuel;
        private System.Windows.Forms.ComboBox cmbFuel;
        private System.Windows.Forms.Label lblCap_numMileage;
        private System.Windows.Forms.NumericUpDown numMileage;
        private System.Windows.Forms.Label lblCap_numDeposit;
        private System.Windows.Forms.NumericUpDown numDeposit;
        private System.Windows.Forms.Label lblCap_cmbDepositMethod;
        private System.Windows.Forms.ComboBox cmbDepositMethod;
        private System.Windows.Forms.Label lblCap_numAdvance;
        private System.Windows.Forms.NumericUpDown numAdvance;
        private System.Windows.Forms.Label lblCap_cmbAdvanceMethod;
        private System.Windows.Forms.ComboBox cmbAdvanceMethod;
        private CarRentalManagementSystem.GradientButton btnAdd;
        private CarRentalManagementSystem.GradientButton btnClear;
        private CarRentalManagementSystem.GradientButton btnPrint;
    }
}
