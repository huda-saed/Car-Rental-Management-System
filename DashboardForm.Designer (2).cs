namespace CarRentalManagementSystem
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnCars = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnBookings = new System.Windows.Forms.Button();
            this.btnRentals = new System.Windows.Forms.Button();
            this.btnReturns = new System.Windows.Forms.Button();
            this.btnPayments = new System.Windows.Forms.Button();
            this.btnMaintenance = new System.Windows.Forms.Button();
            this.btnInsurance = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlHome = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblNotification = new System.Windows.Forms.Label();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.picBanner = new System.Windows.Forms.PictureBox();
            this.lblBannerTitle = new System.Windows.Forms.Label();
            this.lblBannerSub = new System.Windows.Forms.Label();
            this.pnlCardCars = new CarRentalManagementSystem.RoundedPanel();
            this.lblIcon_pnlCardCars = new System.Windows.Forms.Label();
            this.lblCarsValue = new System.Windows.Forms.Label();
            this.lblCarsTitle = new System.Windows.Forms.Label();
            this.pnlCardCustomers = new CarRentalManagementSystem.RoundedPanel();
            this.lblIcon_pnlCardCustomers = new System.Windows.Forms.Label();
            this.lblCustomersValue = new System.Windows.Forms.Label();
            this.lblCustomersTitle = new System.Windows.Forms.Label();
            this.pnlCardBookings = new CarRentalManagementSystem.RoundedPanel();
            this.lblIcon_pnlCardBookings = new System.Windows.Forms.Label();
            this.lblBookingsValue = new System.Windows.Forms.Label();
            this.lblBookingsTitle = new System.Windows.Forms.Label();
            this.pnlCardRevenue = new CarRentalManagementSystem.RoundedPanel();
            this.lblIcon_pnlCardRevenue = new System.Windows.Forms.Label();
            this.lblRevenueValue = new System.Windows.Forms.Label();
            this.lblRevenueTitle = new System.Windows.Forms.Label();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.dgvRecent = new System.Windows.Forms.DataGridView();
            this.lblShowcaseTitle = new System.Windows.Forms.Label();
            this.picFeatured1 = new System.Windows.Forms.PictureBox();
            this.picFeatured2 = new System.Windows.Forms.PictureBox();
            System.Windows.Forms.DataGridViewCellStyle dgvRecentHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvRecentCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvRecentAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFeatured1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFeatured2)).BeginInit();
            this.pnlContent.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlHome.SuspendLayout();
            this.picBanner.SuspendLayout();
            this.pnlCardCars.SuspendLayout();
            this.pnlCardCustomers.SuspendLayout();
            this.pnlCardBookings.SuspendLayout();
            this.pnlCardRevenue.SuspendLayout();
            this.picFeatured1.SuspendLayout();
            this.picFeatured2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContent
            // 
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.TabIndex = 0;
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.pnlContent.Controls.Add(this.pnlHome);
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 690);
            this.pnlSidebar.TabIndex = 1;
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnCars);
            this.pnlSidebar.Controls.Add(this.btnCustomers);
            this.pnlSidebar.Controls.Add(this.btnBookings);
            this.pnlSidebar.Controls.Add(this.btnRentals);
            this.pnlSidebar.Controls.Add(this.btnReturns);
            this.pnlSidebar.Controls.Add(this.btnPayments);
            this.pnlSidebar.Controls.Add(this.btnMaintenance);
            this.pnlSidebar.Controls.Add(this.btnInsurance);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.btnUsers);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            // 
            // lblLogo
            // 
            this.lblLogo.Location = new System.Drawing.Point(16, 22);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(190, 76);
            this.lblLogo.TabIndex = 2;
            this.lblLogo.AutoSize = false;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblLogo.Text = "🚗 Car Rental Management System";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnDashboard
            // 
            this.btnDashboard.Location = new System.Drawing.Point(0, 108);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(220, 38);
            this.btnDashboard.TabIndex = 3;
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnDashboard.Text = "📊   Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 58, 120);
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnCars
            // 
            this.btnCars.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.btnCars.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCars.FlatAppearance.BorderSize = 0;
            this.btnCars.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 58, 120);
            this.btnCars.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCars.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCars.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnCars.Location = new System.Drawing.Point(0, 146);
            this.btnCars.Name = "btnCars";
            this.btnCars.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnCars.Size = new System.Drawing.Size(220, 38);
            this.btnCars.TabIndex = 4;
            this.btnCars.Text = "🚘   Cars";
            this.btnCars.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCars.UseVisualStyleBackColor = false;
            this.btnCars.Click += new System.EventHandler(this.btnCars_Click);
            // 
            // btnCustomers
            // 
            this.btnCustomers.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.btnCustomers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomers.FlatAppearance.BorderSize = 0;
            this.btnCustomers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 58, 120);
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCustomers.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnCustomers.Location = new System.Drawing.Point(0, 184);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnCustomers.Size = new System.Drawing.Size(220, 38);
            this.btnCustomers.TabIndex = 5;
            this.btnCustomers.Text = "👥   Customers";
            this.btnCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomers.UseVisualStyleBackColor = false;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
            // 
            // btnBookings
            // 
            this.btnBookings.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.btnBookings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBookings.FlatAppearance.BorderSize = 0;
            this.btnBookings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 58, 120);
            this.btnBookings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBookings.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnBookings.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnBookings.Location = new System.Drawing.Point(0, 222);
            this.btnBookings.Name = "btnBookings";
            this.btnBookings.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnBookings.Size = new System.Drawing.Size(220, 38);
            this.btnBookings.TabIndex = 6;
            this.btnBookings.Text = "📅   Bookings";
            this.btnBookings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBookings.UseVisualStyleBackColor = false;
            this.btnBookings.Click += new System.EventHandler(this.btnBookings_Click);
            // 
            // btnRentals
            // 
            this.btnRentals.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.btnRentals.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRentals.FlatAppearance.BorderSize = 0;
            this.btnRentals.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 58, 120);
            this.btnRentals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRentals.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnRentals.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnRentals.Location = new System.Drawing.Point(0, 260);
            this.btnRentals.Name = "btnRentals";
            this.btnRentals.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnRentals.Size = new System.Drawing.Size(220, 38);
            this.btnRentals.TabIndex = 7;
            this.btnRentals.Text = "🔑   Rentals";
            this.btnRentals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRentals.UseVisualStyleBackColor = false;
            this.btnRentals.Click += new System.EventHandler(this.btnRentals_Click);
            // 
            // btnReturns
            // 
            this.btnReturns.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.btnReturns.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturns.FlatAppearance.BorderSize = 0;
            this.btnReturns.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 58, 120);
            this.btnReturns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturns.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnReturns.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnReturns.Location = new System.Drawing.Point(0, 298);
            this.btnReturns.Name = "btnReturns";
            this.btnReturns.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnReturns.Size = new System.Drawing.Size(220, 38);
            this.btnReturns.TabIndex = 8;
            this.btnReturns.Text = "↩   Returns";
            this.btnReturns.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReturns.UseVisualStyleBackColor = false;
            this.btnReturns.Click += new System.EventHandler(this.btnReturns_Click);
            // 
            // btnPayments
            // 
            this.btnPayments.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.btnPayments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPayments.FlatAppearance.BorderSize = 0;
            this.btnPayments.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 58, 120);
            this.btnPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayments.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnPayments.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnPayments.Location = new System.Drawing.Point(0, 336);
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnPayments.Size = new System.Drawing.Size(220, 38);
            this.btnPayments.TabIndex = 9;
            this.btnPayments.Text = "💳   Payments";
            this.btnPayments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPayments.UseVisualStyleBackColor = false;
            this.btnPayments.Click += new System.EventHandler(this.btnPayments_Click);
            // 
            // btnMaintenance
            // 
            this.btnMaintenance.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.btnMaintenance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMaintenance.FlatAppearance.BorderSize = 0;
            this.btnMaintenance.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 58, 120);
            this.btnMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaintenance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnMaintenance.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnMaintenance.Location = new System.Drawing.Point(0, 374);
            this.btnMaintenance.Name = "btnMaintenance";
            this.btnMaintenance.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnMaintenance.Size = new System.Drawing.Size(220, 38);
            this.btnMaintenance.TabIndex = 10;
            this.btnMaintenance.Text = "🛠   Maintenance";
            this.btnMaintenance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMaintenance.UseVisualStyleBackColor = false;
            this.btnMaintenance.Click += new System.EventHandler(this.btnMaintenance_Click);
            // 
            // btnInsurance
            // 
            this.btnInsurance.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.btnInsurance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInsurance.FlatAppearance.BorderSize = 0;
            this.btnInsurance.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 58, 120);
            this.btnInsurance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsurance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnInsurance.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnInsurance.Location = new System.Drawing.Point(0, 412);
            this.btnInsurance.Name = "btnInsurance";
            this.btnInsurance.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnInsurance.Size = new System.Drawing.Size(220, 38);
            this.btnInsurance.TabIndex = 11;
            this.btnInsurance.Text = "🛡   Insurance";
            this.btnInsurance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInsurance.UseVisualStyleBackColor = false;
            this.btnInsurance.Click += new System.EventHandler(this.btnInsurance_Click);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 58, 120);
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnReports.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnReports.Location = new System.Drawing.Point(0, 450);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(220, 38);
            this.btnReports.TabIndex = 12;
            this.btnReports.Text = "📈   Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.btnUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsers.FlatAppearance.BorderSize = 0;
            this.btnUsers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 58, 120);
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnUsers.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnUsers.Location = new System.Drawing.Point(0, 488);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnUsers.Size = new System.Drawing.Size(220, 38);
            this.btnUsers.TabIndex = 13;
            this.btnUsers.Text = "🔐   Users";
            this.btnUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(0, 626);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(220, 48);
            this.btnLogout.TabIndex = 9;
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(153, 27, 27);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnLogout.Text = "🚪   Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnLogout.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pnlHome
            // 
            this.pnlHome.Name = "pnlHome";
            this.pnlHome.TabIndex = 10;
            this.pnlHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHome.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.pnlHome.Controls.Add(this.lblWelcome);
            this.pnlHome.Controls.Add(this.txtSearch);
            this.pnlHome.Controls.Add(this.lblNotification);
            this.pnlHome.Controls.Add(this.lblUserInfo);
            this.pnlHome.Controls.Add(this.picBanner);
            this.pnlHome.Controls.Add(this.pnlCardCars);
            this.pnlHome.Controls.Add(this.pnlCardCustomers);
            this.pnlHome.Controls.Add(this.pnlCardBookings);
            this.pnlHome.Controls.Add(this.pnlCardRevenue);
            this.pnlHome.Controls.Add(this.lblRecentTitle);
            this.pnlHome.Controls.Add(this.dgvRecent);
            this.pnlHome.Controls.Add(this.lblShowcaseTitle);
            this.pnlHome.Controls.Add(this.picFeatured1);
            this.pnlHome.Controls.Add(this.picFeatured2);
            // 
            // lblWelcome
            // 
            this.lblWelcome.Location = new System.Drawing.Point(20, 14);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(420, 36);
            this.lblWelcome.TabIndex = 11;
            this.lblWelcome.AutoSize = false;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.lblWelcome.Text = "Welcome Back, Admin!";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(500, 16);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(240, 28);
            this.txtSearch.TabIndex = 12;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtSearch.PlaceholderText = "Search bookings...";
            this.txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblNotification
            // 
            this.lblNotification.Location = new System.Drawing.Point(752, 12);
            this.lblNotification.Name = "lblNotification";
            this.lblNotification.Size = new System.Drawing.Size(36, 36);
            this.lblNotification.TabIndex = 13;
            this.lblNotification.AutoSize = false;
            this.lblNotification.Font = new System.Drawing.Font("Segoe UI Emoji", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNotification.ForeColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.lblNotification.Text = "🔔";
            this.lblNotification.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNotification.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblNotification.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblNotification.Click += new System.EventHandler(this.lblNotification_Click);
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Location = new System.Drawing.Point(796, 16);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(150, 28);
            this.lblUserInfo.TabIndex = 14;
            this.lblUserInfo.AutoSize = false;
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.lblUserInfo.Text = "👤 Admin";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUserInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            // 
            // picBanner
            // 
            this.picBanner.Location = new System.Drawing.Point(20, 64);
            this.picBanner.Name = "picBanner";
            this.picBanner.Size = new System.Drawing.Size(920, 150);
            this.picBanner.TabIndex = 15;
            this.picBanner.Image = global::CarRentalManagementSystem.Properties.Resources.Banner;
            this.picBanner.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBanner.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.picBanner.TabStop = false;
            this.picBanner.Controls.Add(this.lblBannerTitle);
            this.picBanner.Controls.Add(this.lblBannerSub);
            // 
            // lblBannerTitle
            // 
            this.lblBannerTitle.Location = new System.Drawing.Point(30, 32);
            this.lblBannerTitle.Name = "lblBannerTitle";
            this.lblBannerTitle.Size = new System.Drawing.Size(430, 52);
            this.lblBannerTitle.TabIndex = 16;
            this.lblBannerTitle.AutoSize = false;
            this.lblBannerTitle.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBannerTitle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblBannerTitle.Text = "Drive Your Dreams";
            this.lblBannerTitle.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblBannerSub
            // 
            this.lblBannerSub.Location = new System.Drawing.Point(32, 90);
            this.lblBannerSub.Name = "lblBannerSub";
            this.lblBannerSub.Size = new System.Drawing.Size(430, 28);
            this.lblBannerSub.TabIndex = 17;
            this.lblBannerSub.AutoSize = false;
            this.lblBannerSub.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBannerSub.ForeColor = System.Drawing.Color.FromArgb(191, 219, 254);
            this.lblBannerSub.Text = "Rent the perfect car for your journey";
            this.lblBannerSub.BackColor = System.Drawing.Color.Transparent;
            // 
            // pnlCardCars
            // 
            this.pnlCardCars.Location = new System.Drawing.Point(20, 228);
            this.pnlCardCars.Name = "pnlCardCars";
            this.pnlCardCars.Size = new System.Drawing.Size(212, 90);
            this.pnlCardCars.TabIndex = 18;
            this.pnlCardCars.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlCardCars.CornerRadius = 14;
            this.pnlCardCars.Controls.Add(this.lblIcon_pnlCardCars);
            this.pnlCardCars.Controls.Add(this.lblCarsValue);
            this.pnlCardCars.Controls.Add(this.lblCarsTitle);
            // 
            // lblIcon_pnlCardCars
            // 
            this.lblIcon_pnlCardCars.Location = new System.Drawing.Point(12, 21);
            this.lblIcon_pnlCardCars.Name = "lblIcon_pnlCardCars";
            this.lblIcon_pnlCardCars.Size = new System.Drawing.Size(50, 48);
            this.lblIcon_pnlCardCars.TabIndex = 19;
            this.lblIcon_pnlCardCars.AutoSize = false;
            this.lblIcon_pnlCardCars.Font = new System.Drawing.Font("Segoe UI Emoji", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblIcon_pnlCardCars.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblIcon_pnlCardCars.Text = "🚘";
            this.lblIcon_pnlCardCars.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCarsValue
            // 
            this.lblCarsValue.Location = new System.Drawing.Point(64, 15);
            this.lblCarsValue.Name = "lblCarsValue";
            this.lblCarsValue.Size = new System.Drawing.Size(142, 34);
            this.lblCarsValue.TabIndex = 20;
            this.lblCarsValue.AutoSize = false;
            this.lblCarsValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCarsValue.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblCarsValue.Text = "0";
            this.lblCarsValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCarsTitle
            // 
            this.lblCarsTitle.Location = new System.Drawing.Point(66, 49);
            this.lblCarsTitle.Name = "lblCarsTitle";
            this.lblCarsTitle.Size = new System.Drawing.Size(140, 22);
            this.lblCarsTitle.TabIndex = 21;
            this.lblCarsTitle.AutoSize = false;
            this.lblCarsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblCarsTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCarsTitle.Text = "Total Cars";
            this.lblCarsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCardCustomers
            // 
            this.pnlCardCustomers.Location = new System.Drawing.Point(256, 228);
            this.pnlCardCustomers.Name = "pnlCardCustomers";
            this.pnlCardCustomers.Size = new System.Drawing.Size(212, 90);
            this.pnlCardCustomers.TabIndex = 22;
            this.pnlCardCustomers.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlCardCustomers.CornerRadius = 14;
            this.pnlCardCustomers.Controls.Add(this.lblIcon_pnlCardCustomers);
            this.pnlCardCustomers.Controls.Add(this.lblCustomersValue);
            this.pnlCardCustomers.Controls.Add(this.lblCustomersTitle);
            // 
            // lblIcon_pnlCardCustomers
            // 
            this.lblIcon_pnlCardCustomers.Location = new System.Drawing.Point(12, 21);
            this.lblIcon_pnlCardCustomers.Name = "lblIcon_pnlCardCustomers";
            this.lblIcon_pnlCardCustomers.Size = new System.Drawing.Size(50, 48);
            this.lblIcon_pnlCardCustomers.TabIndex = 23;
            this.lblIcon_pnlCardCustomers.AutoSize = false;
            this.lblIcon_pnlCardCustomers.Font = new System.Drawing.Font("Segoe UI Emoji", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblIcon_pnlCardCustomers.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblIcon_pnlCardCustomers.Text = "👥";
            this.lblIcon_pnlCardCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCustomersValue
            // 
            this.lblCustomersValue.Location = new System.Drawing.Point(64, 15);
            this.lblCustomersValue.Name = "lblCustomersValue";
            this.lblCustomersValue.Size = new System.Drawing.Size(142, 34);
            this.lblCustomersValue.TabIndex = 24;
            this.lblCustomersValue.AutoSize = false;
            this.lblCustomersValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCustomersValue.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblCustomersValue.Text = "0";
            this.lblCustomersValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCustomersTitle
            // 
            this.lblCustomersTitle.Location = new System.Drawing.Point(66, 49);
            this.lblCustomersTitle.Name = "lblCustomersTitle";
            this.lblCustomersTitle.Size = new System.Drawing.Size(140, 22);
            this.lblCustomersTitle.TabIndex = 25;
            this.lblCustomersTitle.AutoSize = false;
            this.lblCustomersTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblCustomersTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCustomersTitle.Text = "Total Customers";
            this.lblCustomersTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCardBookings
            // 
            this.pnlCardBookings.Location = new System.Drawing.Point(492, 228);
            this.pnlCardBookings.Name = "pnlCardBookings";
            this.pnlCardBookings.Size = new System.Drawing.Size(212, 90);
            this.pnlCardBookings.TabIndex = 26;
            this.pnlCardBookings.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlCardBookings.CornerRadius = 14;
            this.pnlCardBookings.Controls.Add(this.lblIcon_pnlCardBookings);
            this.pnlCardBookings.Controls.Add(this.lblBookingsValue);
            this.pnlCardBookings.Controls.Add(this.lblBookingsTitle);
            // 
            // lblIcon_pnlCardBookings
            // 
            this.lblIcon_pnlCardBookings.Location = new System.Drawing.Point(12, 21);
            this.lblIcon_pnlCardBookings.Name = "lblIcon_pnlCardBookings";
            this.lblIcon_pnlCardBookings.Size = new System.Drawing.Size(50, 48);
            this.lblIcon_pnlCardBookings.TabIndex = 27;
            this.lblIcon_pnlCardBookings.AutoSize = false;
            this.lblIcon_pnlCardBookings.Font = new System.Drawing.Font("Segoe UI Emoji", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblIcon_pnlCardBookings.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblIcon_pnlCardBookings.Text = "📅";
            this.lblIcon_pnlCardBookings.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBookingsValue
            // 
            this.lblBookingsValue.Location = new System.Drawing.Point(64, 15);
            this.lblBookingsValue.Name = "lblBookingsValue";
            this.lblBookingsValue.Size = new System.Drawing.Size(142, 34);
            this.lblBookingsValue.TabIndex = 28;
            this.lblBookingsValue.AutoSize = false;
            this.lblBookingsValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBookingsValue.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBookingsValue.Text = "0";
            this.lblBookingsValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBookingsTitle
            // 
            this.lblBookingsTitle.Location = new System.Drawing.Point(66, 49);
            this.lblBookingsTitle.Name = "lblBookingsTitle";
            this.lblBookingsTitle.Size = new System.Drawing.Size(140, 22);
            this.lblBookingsTitle.TabIndex = 29;
            this.lblBookingsTitle.AutoSize = false;
            this.lblBookingsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBookingsTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblBookingsTitle.Text = "Total Bookings";
            this.lblBookingsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCardRevenue
            // 
            this.pnlCardRevenue.Location = new System.Drawing.Point(728, 228);
            this.pnlCardRevenue.Name = "pnlCardRevenue";
            this.pnlCardRevenue.Size = new System.Drawing.Size(212, 90);
            this.pnlCardRevenue.TabIndex = 30;
            this.pnlCardRevenue.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlCardRevenue.CornerRadius = 14;
            this.pnlCardRevenue.Controls.Add(this.lblIcon_pnlCardRevenue);
            this.pnlCardRevenue.Controls.Add(this.lblRevenueValue);
            this.pnlCardRevenue.Controls.Add(this.lblRevenueTitle);
            // 
            // lblIcon_pnlCardRevenue
            // 
            this.lblIcon_pnlCardRevenue.Location = new System.Drawing.Point(12, 21);
            this.lblIcon_pnlCardRevenue.Name = "lblIcon_pnlCardRevenue";
            this.lblIcon_pnlCardRevenue.Size = new System.Drawing.Size(50, 48);
            this.lblIcon_pnlCardRevenue.TabIndex = 31;
            this.lblIcon_pnlCardRevenue.AutoSize = false;
            this.lblIcon_pnlCardRevenue.Font = new System.Drawing.Font("Segoe UI Emoji", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblIcon_pnlCardRevenue.ForeColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.lblIcon_pnlCardRevenue.Text = "💰";
            this.lblIcon_pnlCardRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRevenueValue
            // 
            this.lblRevenueValue.Location = new System.Drawing.Point(64, 15);
            this.lblRevenueValue.Name = "lblRevenueValue";
            this.lblRevenueValue.Size = new System.Drawing.Size(142, 34);
            this.lblRevenueValue.TabIndex = 32;
            this.lblRevenueValue.AutoSize = false;
            this.lblRevenueValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblRevenueValue.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblRevenueValue.Text = "$0";
            this.lblRevenueValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRevenueTitle
            // 
            this.lblRevenueTitle.Location = new System.Drawing.Point(66, 49);
            this.lblRevenueTitle.Name = "lblRevenueTitle";
            this.lblRevenueTitle.Size = new System.Drawing.Size(140, 22);
            this.lblRevenueTitle.TabIndex = 33;
            this.lblRevenueTitle.AutoSize = false;
            this.lblRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblRevenueTitle.Text = "Total Revenue";
            this.lblRevenueTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRecentTitle
            // 
            this.lblRecentTitle.Location = new System.Drawing.Point(20, 330);
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.Size = new System.Drawing.Size(300, 26);
            this.lblRecentTitle.TabIndex = 34;
            this.lblRecentTitle.AutoSize = false;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.lblRecentTitle.Text = "Recent Bookings";
            this.lblRecentTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvRecent
            // 
            this.dgvRecent.Location = new System.Drawing.Point(20, 360);
            this.dgvRecent.Name = "dgvRecent";
            this.dgvRecent.Size = new System.Drawing.Size(560, 305);
            this.dgvRecent.TabIndex = 35;
            this.dgvRecent.AllowUserToAddRows = false;
            this.dgvRecent.AllowUserToDeleteRows = false;
            this.dgvRecent.AllowUserToResizeRows = false;
            this.dgvRecent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecent.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvRecent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecent.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRecent.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvRecent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRecent.ColumnHeadersHeight = 34;
            this.dgvRecent.EnableHeadersVisualStyles = false;
            this.dgvRecent.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvRecent.MultiSelect = false;
            this.dgvRecent.ReadOnly = true;
            this.dgvRecent.RowHeadersVisible = false;
            this.dgvRecent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecent.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Bottom;
            dgvRecentHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvRecentHeaderStyle.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            dgvRecentHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            dgvRecentHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            dgvRecentHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            dgvRecentHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            dgvRecentHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRecent.ColumnHeadersDefaultCellStyle = dgvRecentHeaderStyle;
            dgvRecentCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            dgvRecentCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dgvRecentCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dgvRecentCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            dgvRecentCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dgvRecent.DefaultCellStyle = dgvRecentCellStyle;
            dgvRecentAltStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvRecent.AlternatingRowsDefaultCellStyle = dgvRecentAltStyle;
            this.dgvRecent.RowTemplate.Height = 30;
            // 
            // lblShowcaseTitle
            // 
            this.lblShowcaseTitle.Location = new System.Drawing.Point(600, 330);
            this.lblShowcaseTitle.Name = "lblShowcaseTitle";
            this.lblShowcaseTitle.Size = new System.Drawing.Size(300, 26);
            this.lblShowcaseTitle.TabIndex = 36;
            this.lblShowcaseTitle.AutoSize = false;
            this.lblShowcaseTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblShowcaseTitle.ForeColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.lblShowcaseTitle.Text = "Featured Cars";
            this.lblShowcaseTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picFeatured1
            // 
            this.picFeatured1.Location = new System.Drawing.Point(600, 360);
            this.picFeatured1.Name = "picFeatured1";
            this.picFeatured1.Size = new System.Drawing.Size(340, 146);
            this.picFeatured1.TabIndex = 37;
            this.picFeatured1.Image = global::CarRentalManagementSystem.Properties.Resources.CarSuv;
            this.picFeatured1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picFeatured1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.picFeatured1.TabStop = false;
            // 
            // picFeatured2
            // 
            this.picFeatured2.Location = new System.Drawing.Point(600, 516);
            this.picFeatured2.Name = "picFeatured2";
            this.picFeatured2.Size = new System.Drawing.Size(340, 149);
            this.picFeatured2.TabIndex = 38;
            this.picFeatured2.Image = global::CarRentalManagementSystem.Properties.Resources.CarSport;
            this.picFeatured2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picFeatured2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.picFeatured2.TabStop = false;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.ClientSize = new System.Drawing.Size(1180, 690);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "DashboardForm";
            this.Text = "Car Rental Management System";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DashboardForm_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.DashboardForm_FormClosed);
            this.pnlContent.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlHome.ResumeLayout(false);
            this.picBanner.ResumeLayout(false);
            this.pnlCardCars.ResumeLayout(false);
            this.pnlCardCustomers.ResumeLayout(false);
            this.pnlCardBookings.ResumeLayout(false);
            this.pnlCardRevenue.ResumeLayout(false);
            this.picFeatured1.ResumeLayout(false);
            this.picFeatured2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFeatured1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFeatured2)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnCars;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnBookings;
        private System.Windows.Forms.Button btnRentals;
        private System.Windows.Forms.Button btnReturns;
        private System.Windows.Forms.Button btnPayments;
        private System.Windows.Forms.Button btnMaintenance;
        private System.Windows.Forms.Button btnInsurance;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlHome;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblNotification;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.PictureBox picBanner;
        private System.Windows.Forms.Label lblBannerTitle;
        private System.Windows.Forms.Label lblBannerSub;
        private CarRentalManagementSystem.RoundedPanel pnlCardCars;
        private System.Windows.Forms.Label lblIcon_pnlCardCars;
        private System.Windows.Forms.Label lblCarsValue;
        private System.Windows.Forms.Label lblCarsTitle;
        private CarRentalManagementSystem.RoundedPanel pnlCardCustomers;
        private System.Windows.Forms.Label lblIcon_pnlCardCustomers;
        private System.Windows.Forms.Label lblCustomersValue;
        private System.Windows.Forms.Label lblCustomersTitle;
        private CarRentalManagementSystem.RoundedPanel pnlCardBookings;
        private System.Windows.Forms.Label lblIcon_pnlCardBookings;
        private System.Windows.Forms.Label lblBookingsValue;
        private System.Windows.Forms.Label lblBookingsTitle;
        private CarRentalManagementSystem.RoundedPanel pnlCardRevenue;
        private System.Windows.Forms.Label lblIcon_pnlCardRevenue;
        private System.Windows.Forms.Label lblRevenueValue;
        private System.Windows.Forms.Label lblRevenueTitle;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.DataGridView dgvRecent;
        private System.Windows.Forms.Label lblShowcaseTitle;
        private System.Windows.Forms.PictureBox picFeatured1;
        private System.Windows.Forms.PictureBox picFeatured2;
    }
}
