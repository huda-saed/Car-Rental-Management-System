using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    public partial class DashboardForm : Form
    {
        private readonly LoginForm _loginForm;
        private bool _loggingOut = false;
        private Form _activeChild = null;
        private DataTable _recentTable = null;
        private Button[] _menuButtons;
        private string _displayName = "Admin";
        private string _roleName = "Administrator";
        private bool _reminderShown = false;

        // The Designer needs a constructor without parameters.
        public DashboardForm() : this(null, "Admin")
        {
        }

        public DashboardForm(LoginForm loginForm, string username)
        {
            InitializeComponent();
            _loginForm = loginForm;
            _userName = username;
            if (Session.CurrentUser != null)
            {
                _displayName = Session.CurrentUser.FullName;
                _roleName = Session.CurrentUser.RoleName;
            }
            BuildMenu();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            ApplyModernStyle();
            ShowDashboard();
            // show the reminders (insurance / maintenance / overdue) once after login
            BeginInvoke(new Action(ShowStartupReminders));
        }

        private void ShowStartupReminders()
        {
            if (_reminderShown) return;
            _reminderShown = true;
            if (RemindersForm.Count() > 0)
                using (RemindersForm f = new RemindersForm()) f.ShowDialog(this);
        }

        // ------------------------- menu (buttons are in the Designer; the role decides which are visible) -------------------------
        private void BuildMenu()
        {
            Button[] all = { btnCars, btnCustomers, btnBookings, btnRentals, btnReturns, btnPayments, btnMaintenance, btnInsurance, btnReports, btnUsers };
            string[] modules = { Modules.Cars, Modules.Customers, Modules.Bookings, Modules.Rentals, Modules.Returns,
                                 Modules.Payments, Modules.Maintenance, Modules.Insurance, Modules.Reports, Modules.Users };

            List<Button> buttons = new List<Button>();
            int y = 108;
            btnDashboard.SetBounds(0, y, 220, 38);
            buttons.Add(btnDashboard);
            y += 38;
            for (int i = 0; i < all.Length; i++)
            {
                bool allowed = Session.CurrentUser == null || Session.CurrentUser.CanAccess(modules[i]);
                all[i].Visible = allowed;
                if (!allowed) continue;
                all[i].SetBounds(0, y, 220, 38);
                y += 38;
                buttons.Add(all[i]);
            }
            _menuButtons = buttons.ToArray();
        }

        private void Open(Button button, Func<Form> factory)
        {
            try { OpenChild(factory(), button); }
            catch (Exception ex) { DatabaseHelper.ShowError(ex); }
        }

        private void btnCars_Click(object sender, EventArgs e) { Open(btnCars, delegate { return new CarsForm(); }); }
        private void btnCustomers_Click(object sender, EventArgs e) { Open(btnCustomers, delegate { return new CustomersForm(); }); }
        private void btnBookings_Click(object sender, EventArgs e) { Open(btnBookings, delegate { return new BookingsForm(); }); }
        private void btnRentals_Click(object sender, EventArgs e) { Open(btnRentals, delegate { return new RentalsForm(); }); }
        private void btnReturns_Click(object sender, EventArgs e) { Open(btnReturns, delegate { return new ReturnsForm(); }); }
        private void btnPayments_Click(object sender, EventArgs e) { Open(btnPayments, delegate { return new PaymentsForm(); }); }
        private void btnMaintenance_Click(object sender, EventArgs e) { Open(btnMaintenance, delegate { return new MaintenanceForm(); }); }
        private void btnInsurance_Click(object sender, EventArgs e) { Open(btnInsurance, delegate { return new InsuranceForm(); }); }
        private void btnReports_Click(object sender, EventArgs e) { Open(btnReports, delegate { return new ReportsForm(); }); }
        private void btnUsers_Click(object sender, EventArgs e) { Open(btnUsers, delegate { return new UsersForm(); }); }

        // ------------------------- navigation -------------------------
        private void SetActiveButton(Button active)
        {
            foreach (Button b in _menuButtons)
            {
                b.BackColor = (b == active) ? Color.FromArgb(30, 64, 175) : Color.FromArgb(15, 32, 68);
            }
            MoveActiveBar(active);
        }

        private void CloseActiveChild()
        {
            if (_activeChild != null)
            {
                _activeChild.Close();
                _activeChild.Dispose();
                _activeChild = null;
            }
        }

        private void OpenChild(Form child, Button menuButton)
        {
            CloseActiveChild();
            SetActiveButton(menuButton);
            _activeChild = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(child);
            child.BringToFront();
            child.Show();
        }

        private void ShowDashboard()
        {
            CloseActiveChild();
            SetActiveButton(btnDashboard);
            pnlHome.BringToFront();
            LoadDashboardData();
        }

        private void btnDashboard_Click(object sender, EventArgs e) { ShowDashboard(); }

        // ------------------------- dashboard data -------------------------
        private void LoadDashboardData()
        {
            try
            {
                string totalCars = DatabaseHelper.Scalar("SELECT COUNT(*) FROM Cars").ToString();
                string freeCars = DatabaseHelper.Scalar("SELECT COUNT(*) FROM Cars WHERE Status = 'Available'").ToString();
                lblCarsValue.Text = freeCars + " / " + totalCars;
                lblCarsTitle.Text = "Available Cars";
                lblIcon_pnlCardCustomers.Text = "🔑";
                lblIcon_pnlCardBookings.Text = "⏰";

                lblCustomersValue.Text = DatabaseHelper.Scalar("SELECT COUNT(*) FROM Rentals WHERE Status = 'Active'").ToString();
                lblCustomersTitle.Text = "Active Rentals";

                lblBookingsValue.Text = DatabaseHelper.Scalar(
                    "SELECT COUNT(*) FROM Rentals r INNER JOIN Bookings b ON b.BookingID = r.BookingID " +
                    "WHERE r.Status = 'Active' AND b.ReturnDate < CAST(GETDATE() AS DATE)").ToString();
                lblBookingsTitle.Text = "Overdue Returns";

                lblRevenueTitle.Text = "Total Revenue";
                if (_roleName == "Booking Agent")
                {
                    lblRevenueValue.Text = "—";
                }
                else
                {
                    decimal revenue = Convert.ToDecimal(DatabaseHelper.Scalar(
                        "SELECT ISNULL(SUM(Amount), 0) FROM Payments WHERE PaymentType IN ('Rental Payment', 'Deposit Applied', 'Final Settlement')"));
                    lblRevenueValue.Text = "$" + revenue.ToString("N0");
                }

                _recentTable = DatabaseHelper.GetTable(
                    "SELECT TOP 10 b.BookingID AS [Booking ID], c.FullName AS [Customer Name], " +
                    "ca.Make + ' ' + ca.Model AS [Car Name], CONVERT(VARCHAR(10), b.PickupDate, 23) AS [Booking Date], " +
                    "b.Status AS [Status] " +
                    "FROM Bookings b " +
                    "INNER JOIN Customers c ON b.CustomerID = c.CustomerID " +
                    "INNER JOIN Cars ca ON b.CarID = ca.CarID " +
                    "ORDER BY b.BookingID DESC");
                dgvRecent.DataSource = _recentTable;
                ApplySearchFilter();
                UpdateHeaderExtras();
                LoadFeatured();
            }
            catch (Exception ex)
            {
                DatabaseHelper.ShowError(ex);
            }
        }

        private void ApplySearchFilter()
        {
            if (_recentTable == null) return;
            string text = txtSearch.Text.Trim().Replace("'", "''");
            if (text == "")
            {
                _recentTable.DefaultView.RowFilter = "";
            }
            else
            {
                _recentTable.DefaultView.RowFilter =
                    "[Customer Name] LIKE '%" + text + "%' OR [Car Name] LIKE '%" + text + "%' OR [Status] LIKE '%" + text + "%'";
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try { ApplySearchFilter(); }
            catch { /* ignore special characters typed in the search box */ }
        }

        private void lblNotification_Click(object sender, EventArgs e)
        {
            using (RemindersForm f = new RemindersForm()) f.ShowDialog(this);
            UpdateHeaderExtras();
        }

        // ------------------------- logout / close -------------------------
        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (DatabaseHelper.Confirm("Are you sure you want to log out?"))
            {
                _loggingOut = true;
                this.Close();
            }
        }

        private void DashboardForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Clicking the X button = Exit. Ask first.
            if (!_loggingOut && e.CloseReason == CloseReason.UserClosing)
            {
                if (!DatabaseHelper.Confirm("Do you want to exit the application?"))
                    e.Cancel = true;
            }
        }

        private void DashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            StopRotation();
            AuditService.Log("Logout", _userName + " logged out");
            Session.CurrentUser = null;
            if (_loggingOut && _loginForm != null)
                _loginForm.ResetAndShow();      // back to the Login form
            else
                Application.Exit();             // user chose to exit
        }
    }
}
