using System;
using System.Data;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>Bookings with pick-up and return dates and an availability check for the chosen car.</summary>
    public partial class BookingsForm : ModuleForm
    {
        private readonly BookingRepository _repo = new BookingRepository();
        private readonly BookingService _service = new BookingService();
        private readonly CustomerRepository _customers = new CustomerRepository();
        private DataTable _availableCars;
        private bool _loadingEditor;
        private int _editingId;

        public BookingsForm()
        {
            InitializeComponent();
            SetupModule(Modules.Bookings, dgvData, txtSearch, lblCount, lblTitle, pnlFields, btnAdd, btnUpdate, btnDelete, btnClear);
            IdColumn = "BookingID";
            StatusColumn = "Status";
            MoneyColumns = new string[] { "Total" };
            RecordName = "booking";
            dtpPickup.ValueChanged += DatesChanged;
            dtpReturn.ValueChanged += DatesChanged;
            cmbCar.SelectedIndexChanged += delegate { UpdateSummary(); };
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            CheckAvailability(true);
        }


        protected override void LoadLookups()
        {
            int keep = UiTheme.SelectedInt(cmbCustomer);
            UiTheme.BindCombo(cmbCustomer, _customers.ForCombo(), "CustomerID", "Display");
            if (keep > 0) cmbCustomer.SelectedValue = keep;
        }

        protected override DataTable LoadTable(string search) { return _repo.Search(search); }

        private void DatesChanged(object sender, EventArgs e)
        {
            if (_loadingEditor) return;
            // when the dates change the list of free cars changes too
            if (dtpReturn.Value.Date <= dtpPickup.Value.Date)
            {
                _availableCars = null;
                cmbCar.DataSource = null;
                lblAvailability.Text = "The return date must be after the pick-up date.";
                UpdateSummary();
                return;
            }
            CheckAvailability(false);
        }

        private void CheckAvailability(bool showMessage)
        {
            try
            {
                if (dtpReturn.Value.Date <= dtpPickup.Value.Date)
                {
                    lblAvailability.Text = "The return date must be after the pick-up date.";
                    if (showMessage) DatabaseHelper.Warn("The return date must be AFTER the pick-up date.", dtpReturn);
                    return;
                }
                int keep = UiTheme.SelectedInt(cmbCar);
                _availableCars = _repo.AvailableCars(dtpPickup.Value, dtpReturn.Value, _editingId);
                UiTheme.BindCombo(cmbCar, _availableCars, "CarID", "Display");
                if (keep > 0) cmbCar.SelectedValue = keep;
                lblAvailability.Text = _availableCars.Rows.Count == 0
                    ? "✘  No car is available for these dates."
                    : "✔  " + _availableCars.Rows.Count + " car(s) available for these dates.";
                UpdateSummary();
            }
            catch (Exception ex) { DatabaseHelper.ShowError(ex); }
        }

        private void UpdateSummary()
        {
            int days = Math.Max(1, (dtpReturn.Value.Date - dtpPickup.Value.Date).Days);
            decimal rate = 0;
            if (_availableCars != null && cmbCar.SelectedValue != null)
            {
                DataRow[] rows = _availableCars.Select("CarID = " + UiTheme.SelectedInt(cmbCar));
                if (rows.Length > 0) rate = Convert.ToDecimal(rows[0]["DailyRate"]);
            }
            lblSummary.Text = days + " day(s)  x  $" + rate.ToString("N2") + "\r\nTotal: $" + (days * rate).ToString("N2");
        }

        protected override void FillEditor(int id)
        {
            Booking b = _repo.GetById(id);
            if (b == null) return;
            _loadingEditor = true;
            _editingId = id;
            cmbCustomer.SelectedValue = b.CustomerId;
            dtpPickup.Value = b.PickupDate;
            dtpReturn.Value = b.ReturnDate;
            _loadingEditor = false;
            CheckAvailability(false);
            cmbCar.SelectedValue = b.CarId;
            int idx = cmbStatus.Items.IndexOf(b.Status);
            if (idx < 0) idx = cmbStatus.Items.Add(b.Status);
            cmbStatus.SelectedIndex = idx;
            txtNotes.Text = b.Notes;
            UpdateSummary();
        }

        protected override void ClearEditor()
        {
            _loadingEditor = true;
            _editingId = 0;
            ResetFields();
            dtpPickup.Value = DateTime.Today;
            dtpReturn.Value = DateTime.Today.AddDays(1);
            _loadingEditor = false;
            cmbStatus.SelectedIndex = 0;
            // remove the system-only statuses that may have been added when an Issued/Completed booking was shown
            for (int i = cmbStatus.Items.Count - 1; i >= 3; i--) cmbStatus.Items.RemoveAt(i);
            CheckAvailability(false);
            cmbCar.SelectedIndex = -1;
            UpdateSummary();
        }

        private Booking Build(int id)
        {
            Booking b = new Booking();
            b.BookingId = id;
            b.CustomerId = UiTheme.SelectedInt(cmbCustomer);
            b.CarId = UiTheme.SelectedInt(cmbCar);
            b.PickupDate = dtpPickup.Value.Date;
            b.ReturnDate = dtpReturn.Value.Date;
            b.Status = cmbStatus.Text;
            b.Notes = txtNotes.Text;
            return b;
        }

        protected override void OnAdd()
        {
            _service.Create(Build(0));
        }

        protected override void OnUpdate(int id)
        {
            _service.Update(Build(id));
        }

        protected override void OnDelete(int id)
        {
            _service.Delete(id);
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            int id = SelectedId;
            if (id == 0) { DatabaseHelper.Warn("Please select a booking from the table first.", dgvData); return; }
            cmbStatus.SelectedIndex = cmbStatus.Items.IndexOf("Confirmed");
            RunAction(delegate { _service.Update(Build(id)); }, "booking confirmed.");
        }
    }
}
