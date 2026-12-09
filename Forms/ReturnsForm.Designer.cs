namespace CarRentalManagementSystem
{
    partial class ReturnsForm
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
            this.lblCap_cmbRental = new System.Windows.Forms.Label();
            this.cmbRental = new System.Windows.Forms.ComboBox();
            this.lblCap_dtpReturnDate = new System.Windows.Forms.Label();
            this.dtpReturnDate = new System.Windows.Forms.DateTimePicker();
            this.lblCap_cmbFuel = new System.Windows.Forms.Label();
            this.cmbFuel = new System.Windows.Forms.ComboBox();
            this.lblCap_numMileageIn = new System.Windows.Forms.Label();
            this.numMileageIn = new System.Windows.Forms.NumericUpDown();
            this.lblCap_numDamage = new System.Windows.Forms.Label();
            this.numDamage = new System.Windows.Forms.NumericUpDown();
            this.lblCap_txtDamageNotes = new System.Windows.Forms.Label();
            this.txtDamageNotes = new System.Windows.Forms.TextBox();
            this.lblCap_cmbMethod = new System.Windows.Forms.Label();
            this.cmbMethod = new System.Windows.Forms.ComboBox();
            this.chkRefundNow = new System.Windows.Forms.CheckBox();
            this.lblCap_txtPreview = new System.Windows.Forms.Label();
            this.txtPreview = new System.Windows.Forms.TextBox();
            this.btnAdd = new CarRentalManagementSystem.GradientButton();
            this.btnClear = new CarRentalManagementSystem.GradientButton();
            this.btnPrint = new CarRentalManagementSystem.GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMileageIn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDamage)).BeginInit();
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
            this.lblTitle.Text = "↩  Car Returns";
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
            this.pnlFields.Controls.Add(this.lblCap_cmbRental);
            this.pnlFields.Controls.Add(this.cmbRental);
            this.pnlFields.Controls.Add(this.lblCap_dtpReturnDate);
            this.pnlFields.Controls.Add(this.dtpReturnDate);
            this.pnlFields.Controls.Add(this.lblCap_cmbFuel);
            this.pnlFields.Controls.Add(this.cmbFuel);
            this.pnlFields.Controls.Add(this.lblCap_numMileageIn);
            this.pnlFields.Controls.Add(this.numMileageIn);
            this.pnlFields.Controls.Add(this.lblCap_numDamage);
            this.pnlFields.Controls.Add(this.numDamage);
            this.pnlFields.Controls.Add(this.lblCap_txtDamageNotes);
            this.pnlFields.Controls.Add(this.txtDamageNotes);
            this.pnlFields.Controls.Add(this.lblCap_cmbMethod);
            this.pnlFields.Controls.Add(this.cmbMethod);
            this.pnlFields.Controls.Add(this.chkRefundNow);
            this.pnlFields.Controls.Add(this.lblCap_txtPreview);
            this.pnlFields.Controls.Add(this.txtPreview);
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
            // lblCap_cmbRental
            // 
            this.lblCap_cmbRental.AutoSize = false;
            this.lblCap_cmbRental.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbRental.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbRental.Location = new System.Drawing.Point(16, 12);
            this.lblCap_cmbRental.Name = "lblCap_cmbRental";
            this.lblCap_cmbRental.Size = new System.Drawing.Size(300, 18);
            this.lblCap_cmbRental.Text = "Rental being returned";
            // 
            // cmbRental
            // 
            this.cmbRental.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRental.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbRental.FormattingEnabled = true;
            this.cmbRental.Location = new System.Drawing.Point(16, 31);
            this.cmbRental.Name = "cmbRental";
            this.cmbRental.Size = new System.Drawing.Size(300, 28);
            this.cmbRental.TabIndex = 0;
            // 
            // lblCap_dtpReturnDate
            // 
            this.lblCap_dtpReturnDate.AutoSize = false;
            this.lblCap_dtpReturnDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_dtpReturnDate.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_dtpReturnDate.Location = new System.Drawing.Point(16, 69);
            this.lblCap_dtpReturnDate.Name = "lblCap_dtpReturnDate";
            this.lblCap_dtpReturnDate.Size = new System.Drawing.Size(300, 18);
            this.lblCap_dtpReturnDate.Text = "Return date and time";
            // 
            // dtpReturnDate
            // 
            this.dtpReturnDate.CustomFormat = "yyyy-MM-dd  HH:mm";
            this.dtpReturnDate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dtpReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpReturnDate.Location = new System.Drawing.Point(16, 88);
            this.dtpReturnDate.Name = "dtpReturnDate";
            this.dtpReturnDate.Size = new System.Drawing.Size(300, 28);
            this.dtpReturnDate.TabIndex = 1;
            // 
            // lblCap_cmbFuel
            // 
            this.lblCap_cmbFuel.AutoSize = false;
            this.lblCap_cmbFuel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbFuel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbFuel.Location = new System.Drawing.Point(16, 126);
            this.lblCap_cmbFuel.Name = "lblCap_cmbFuel";
            this.lblCap_cmbFuel.Size = new System.Drawing.Size(300, 18);
            this.lblCap_cmbFuel.Text = "Fuel level now";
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
            this.cmbFuel.Location = new System.Drawing.Point(16, 145);
            this.cmbFuel.Name = "cmbFuel";
            this.cmbFuel.Size = new System.Drawing.Size(300, 28);
            this.cmbFuel.TabIndex = 2;
            // 
            // lblCap_numMileageIn
            // 
            this.lblCap_numMileageIn.AutoSize = false;
            this.lblCap_numMileageIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_numMileageIn.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_numMileageIn.Location = new System.Drawing.Point(16, 183);
            this.lblCap_numMileageIn.Name = "lblCap_numMileageIn";
            this.lblCap_numMileageIn.Size = new System.Drawing.Size(300, 18);
            this.lblCap_numMileageIn.Text = "Mileage now (km)";
            // 
            // numMileageIn
            // 
            this.numMileageIn.DecimalPlaces = 0;
            this.numMileageIn.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numMileageIn.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numMileageIn.Maximum = new decimal(new int[] { 5000000, 0, 0, 0 });
            this.numMileageIn.ThousandsSeparator = true;
            this.numMileageIn.Location = new System.Drawing.Point(16, 202);
            this.numMileageIn.Name = "numMileageIn";
            this.numMileageIn.Size = new System.Drawing.Size(300, 28);
            this.numMileageIn.TabIndex = 3;
            // 
            // lblCap_numDamage
            // 
            this.lblCap_numDamage.AutoSize = false;
            this.lblCap_numDamage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_numDamage.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_numDamage.Location = new System.Drawing.Point(16, 240);
            this.lblCap_numDamage.Name = "lblCap_numDamage";
            this.lblCap_numDamage.Size = new System.Drawing.Size(300, 18);
            this.lblCap_numDamage.Text = "Damage charge ($)";
            // 
            // numDamage
            // 
            this.numDamage.DecimalPlaces = 2;
            this.numDamage.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numDamage.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numDamage.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numDamage.ThousandsSeparator = true;
            this.numDamage.Location = new System.Drawing.Point(16, 259);
            this.numDamage.Name = "numDamage";
            this.numDamage.Size = new System.Drawing.Size(300, 28);
            this.numDamage.TabIndex = 4;
            // 
            // lblCap_txtDamageNotes
            // 
            this.lblCap_txtDamageNotes.AutoSize = false;
            this.lblCap_txtDamageNotes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtDamageNotes.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtDamageNotes.Location = new System.Drawing.Point(16, 297);
            this.lblCap_txtDamageNotes.Name = "lblCap_txtDamageNotes";
            this.lblCap_txtDamageNotes.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtDamageNotes.Text = "Damage description";
            // 
            // txtDamageNotes
            // 
            this.txtDamageNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDamageNotes.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtDamageNotes.MaxLength = 200;
            this.txtDamageNotes.Location = new System.Drawing.Point(16, 316);
            this.txtDamageNotes.Name = "txtDamageNotes";
            this.txtDamageNotes.Size = new System.Drawing.Size(300, 26);
            this.txtDamageNotes.TabIndex = 5;
            // 
            // lblCap_cmbMethod
            // 
            this.lblCap_cmbMethod.AutoSize = false;
            this.lblCap_cmbMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_cmbMethod.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_cmbMethod.Location = new System.Drawing.Point(16, 352);
            this.lblCap_cmbMethod.Name = "lblCap_cmbMethod";
            this.lblCap_cmbMethod.Size = new System.Drawing.Size(300, 18);
            this.lblCap_cmbMethod.Text = "Payment / refund method";
            // 
            // cmbMethod
            // 
            this.cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMethod.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbMethod.FormattingEnabled = true;
            this.cmbMethod.Items.AddRange(new object[] {
                "Cash",
                "Card",
                "Mobile Money",
                "Bank Transfer"
            });
            this.cmbMethod.Location = new System.Drawing.Point(16, 371);
            this.cmbMethod.Name = "cmbMethod";
            this.cmbMethod.Size = new System.Drawing.Size(300, 28);
            this.cmbMethod.TabIndex = 6;
            // 
            // chkRefundNow
            // 
            this.chkRefundNow.AutoSize = false;
            this.chkRefundNow.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chkRefundNow.Text = "Refund the remaining deposit now";
            this.chkRefundNow.UseVisualStyleBackColor = true;
            this.chkRefundNow.Location = new System.Drawing.Point(16, 409);
            this.chkRefundNow.Name = "chkRefundNow";
            this.chkRefundNow.Size = new System.Drawing.Size(300, 24);
            this.chkRefundNow.TabIndex = 7;
            // 
            // lblCap_txtPreview
            // 
            this.lblCap_txtPreview.AutoSize = false;
            this.lblCap_txtPreview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCap_txtPreview.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCap_txtPreview.Location = new System.Drawing.Point(16, 443);
            this.lblCap_txtPreview.Name = "lblCap_txtPreview";
            this.lblCap_txtPreview.Size = new System.Drawing.Size(300, 18);
            this.lblCap_txtPreview.Text = "Final invoice preview";
            // 
            // txtPreview
            // 
            this.txtPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPreview.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtPreview.MaxLength = 2000;
            this.txtPreview.Multiline = true;
            this.txtPreview.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPreview.ReadOnly = true;
            this.txtPreview.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtPreview.Location = new System.Drawing.Point(16, 462);
            this.txtPreview.Name = "txtPreview";
            this.txtPreview.Size = new System.Drawing.Size(300, 288);
            this.txtPreview.TabIndex = 8;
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
            this.btnAdd.Text = "✔  Complete Return";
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
            this.btnPrint.Text = "🖨  Print Invoice";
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
            this.txtSearch.PlaceholderText = "Search by invoice, customer or plate...";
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
            // ReturnsForm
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
            this.Name = "ReturnsForm";
            this.Text = "Returns";
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMileageIn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDamage)).EndInit();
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
        private System.Windows.Forms.Label lblCap_cmbRental;
        private System.Windows.Forms.ComboBox cmbRental;
        private System.Windows.Forms.Label lblCap_dtpReturnDate;
        private System.Windows.Forms.DateTimePicker dtpReturnDate;
        private System.Windows.Forms.Label lblCap_cmbFuel;
        private System.Windows.Forms.ComboBox cmbFuel;
        private System.Windows.Forms.Label lblCap_numMileageIn;
        private System.Windows.Forms.NumericUpDown numMileageIn;
        private System.Windows.Forms.Label lblCap_numDamage;
        private System.Windows.Forms.NumericUpDown numDamage;
        private System.Windows.Forms.Label lblCap_txtDamageNotes;
        private System.Windows.Forms.TextBox txtDamageNotes;
        private System.Windows.Forms.Label lblCap_cmbMethod;
        private System.Windows.Forms.ComboBox cmbMethod;
        private System.Windows.Forms.CheckBox chkRefundNow;
        private System.Windows.Forms.Label lblCap_txtPreview;
        private System.Windows.Forms.TextBox txtPreview;
        private CarRentalManagementSystem.GradientButton btnAdd;
        private CarRentalManagementSystem.GradientButton btnClear;
        private CarRentalManagementSystem.GradientButton btnPrint;
    }
}
