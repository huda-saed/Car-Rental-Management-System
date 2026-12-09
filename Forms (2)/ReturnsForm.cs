using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>Return process: late charge, damage charge, fuel charge, final invoice and deposit refund.</summary>
    public partial class ReturnsForm : ModuleForm
    {
        private readonly ReturnRepository _repo = new ReturnRepository();
        private readonly RentalRepository _rentals = new RentalRepository();
        private readonly ReturnService _service = new ReturnService();
        private bool _clearing;

        public ReturnsForm()
        {
            InitializeComponent();
            SetupModule(Modules.Returns, dgvData, txtSearch, lblCount, lblTitle, pnlFields, btnAdd, null, null, btnClear);
            IdColumn = "ReturnID";
            MoneyColumns = new string[] { "Late Charge", "Damage", "Fuel", "Total Due", "Deposit Refund" };
            RecordName = "return";
            cmbRental.SelectedIndexChanged += cmbRental_SelectedIndexChanged;
            dtpReturnDate.ValueChanged += delegate { UpdatePreview(); };
            cmbFuel.SelectedIndexChanged += delegate { UpdatePreview(); };
            numMileageIn.ValueChanged += delegate { UpdatePreview(); };
            numDamage.ValueChanged += delegate { UpdatePreview(); };
        }

        protected override void LoadLookups()
        {
            UiTheme.BindCombo(cmbRental, _rentals.ActiveRentalsForCombo(), "RentalID", "Display");
        }

        protected override DataTable LoadTable(string search) { return _repo.Search(search); }

        protected override void FillEditor(int id) { }

        protected override void ClearEditor()
        {
            _clearing = true;
            ResetFields();
            cmbFuel.SelectedIndex = RentalService.FuelLevels.Length - 1;
            cmbMethod.SelectedIndex = 0;
            chkRefundNow.Checked = true;
            dtpReturnDate.Value = DateTime.Now;
            _clearing = false;
            txtPreview.Text = "Choose a rental to see the invoice.";
        }

        private void cmbRental_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_clearing) return;
            int id = UiTheme.SelectedInt(cmbRental);
            if (id == 0) return;
            DataRow r = _rentals.Details(id);
            if (r != null) numMileageIn.Value = Math.Min(numMileageIn.Maximum, Convert.ToInt32(r["MileageOut"]));
            UpdatePreview();
        }

        private ReturnCalculation TryCalculate(out string message)
        {
            message = "";
            try
            {
                return _service.Calculate(UiTheme.SelectedInt(cmbRental), dtpReturnDate.Value, cmbFuel.Text,
                                          (int)numMileageIn.Value, numDamage.Value);
            }
            catch (ValidationException vx) { message = vx.Message; return null; }
        }

        private void UpdatePreview()
        {
            if (_clearing || UiTheme.SelectedInt(cmbRental) == 0) return;
            try
            {
                string msg;
                ReturnCalculation c = TryCalculate(out msg);
                if (c == null) { txtPreview.Text = msg; return; }
                txtPreview.Text =
                    Line("Rental total", c.RentalTotal) +
                    Line("Already paid", c.RentalPaid) +
                    Line("Unpaid balance", c.RentalBalance) +
                    Line("Late (" + c.LateDays + " day)", c.LateCharge) +
                    Line("Damage", c.DamageCharge) +
                    Line("Fuel", c.FuelCharge) +
                    "-----------------------------\r\n" +
                    Line("TOTAL DUE", c.TotalDue) +
                    Line("Deposit held", c.Deposit) +
                    Line("Used for charges", c.DepositApplied) +
                    Line("Collect from customer", c.AmountToCollect) +
                    Line("Refund to customer", c.DepositRefund);
            }
            catch (Exception ex) { txtPreview.Text = ex.Message; }
        }

        private static string Line(string label, decimal value)
        {
            return label.PadRight(22) + ("$" + value.ToString("N2")).PadLeft(10) + "\r\n";
        }

        protected override void OnAdd()
        {
            int rentalId = UiTheme.SelectedInt(cmbRental);
            int returnId = _service.Complete(rentalId, dtpReturnDate.Value, cmbFuel.Text, (int)numMileageIn.Value, numDamage.Value,
                                             txtDamageNotes.Text, cmbMethod.Text, chkRefundNow.Checked);
            if (DatabaseHelper.Confirm("Return completed. Do you want to print the final invoice now?"))
                PrintInvoice(returnId);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            int id = SelectedId;
            if (id == 0) { DatabaseHelper.Warn("Please select a return from the table first.", dgvData); return; }
            PrintInvoice(id);
        }

        private void PrintInvoice(int returnId)
        {
            try { PrintHelper.PreviewDocument(this, DocumentFactory.Invoice(returnId)); }
            catch (ValidationException vx) { DatabaseHelper.Warn(vx.Message, null); }
            catch (Exception ex) { DatabaseHelper.ShowError(ex); }
        }
    }
}
