using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>Rental agreement: issue the car, record fuel level and mileage, take the deposit, print the contract.</summary>
    public partial class RentalsForm : ModuleForm
    {
        private readonly RentalRepository _repo = new RentalRepository();
        private readonly RentalService _service = new RentalService();
        private int _lastRentalId;

        public RentalsForm()
        {
            InitializeComponent();
            SetupModule(Modules.Rentals, dgvData, txtSearch, lblCount, lblTitle, pnlFields, btnAdd, null, null, btnClear);
            IdColumn = "RentalID";
            StatusColumn = "Status";
            MoneyColumns = new string[] { "Deposit" };
            RecordName = "rental";
            cmbBooking.SelectedIndexChanged += cmbBooking_SelectedIndexChanged;
        }

        protected override void LoadLookups()
        {
            UiTheme.BindCombo(cmbBooking, _repo.IssuableBookings(), "BookingID", "Display");
        }

        protected override DataTable LoadTable(string search) { return _repo.Search(search); }

        private void cmbBooking_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = UiTheme.SelectedInt(cmbBooking);
            if (id == 0) { txtBookingInfo.Clear(); return; }
            DataRow r = _repo.BookingInfo(id);
            if (r == null) return;
            decimal total = Convert.ToDecimal(r["TotalAmount"]);
            decimal paid = Convert.ToDecimal(r["Paid"]);
            txtBookingInfo.Text =
                r["FullName"] + "  (" + r["Phone"] + ")\r\n" +
                r["PlateNumber"] + "  " + r["CarName"] + "  - " + r["CarStatus"] + "\r\n" +
                Convert.ToDateTime(r["PickupDate"]).ToString("yyyy-MM-dd") + " to " + Convert.ToDateTime(r["ReturnDate"]).ToString("yyyy-MM-dd") +
                "  (" + r["TotalDays"] + " days)\r\n" +
                "Total $" + total.ToString("N2") + "   Paid $" + paid.ToString("N2") +
                (Convert.ToBoolean(r["IsBlacklisted"]) ? "\r\n⛔ CUSTOMER IS BLACKLISTED" : "");
            numMileage.Value = Math.Min(numMileage.Maximum, Convert.ToInt32(r["Mileage"]));
            numDeposit.Value = Math.Min(numDeposit.Maximum, Convert.ToDecimal(r["DefaultDeposit"]));
        }

        protected override void FillEditor(int id)
        {
            _lastRentalId = id;     // the table row is selected: it can be printed
        }

        protected override void ClearEditor()
        {
            ResetFields();
            cmbFuel.SelectedIndex = RentalService.FuelLevels.Length - 1;
            cmbDepositMethod.SelectedIndex = 0;
            cmbAdvanceMethod.SelectedIndex = 0;
            txtBookingInfo.Clear();
        }

        protected override void OnAdd()
        {
            IssueRequest q = new IssueRequest();
            q.BookingId = UiTheme.SelectedInt(cmbBooking);
            q.FuelOut = cmbFuel.Text;
            q.MileageOut = (int)numMileage.Value;
            q.Deposit = numDeposit.Value;
            q.DepositMethod = cmbDepositMethod.Text;
            q.AdvancePayment = numAdvance.Value;
            q.AdvanceMethod = cmbAdvanceMethod.Text;
            _lastRentalId = _service.Issue(q);

            if (DatabaseHelper.Confirm("The car was issued. Do you want to print the rental contract now?"))
                PrintContract(_lastRentalId);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            int id = SelectedId;
            if (id == 0) { DatabaseHelper.Warn("Please select a rental from the table first.", dgvData); return; }
            PrintContract(id);
        }

        private void PrintContract(int rentalId)
        {
            try { PrintHelper.PreviewDocument(this, DocumentFactory.Contract(rentalId)); }
            catch (ValidationException vx) { DatabaseHelper.Warn(vx.Message, null); }
            catch (Exception ex) { DatabaseHelper.ShowError(ex); }
        }
    }
}
