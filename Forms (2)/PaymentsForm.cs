using System;
using System.Data;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>Payments and deposits, with receipts and refunds of deposit.</summary>
    public partial class PaymentsForm : ModuleForm
    {
        private readonly PaymentRepository _repo = new PaymentRepository();
        private readonly PaymentService _service = new PaymentService();

        public PaymentsForm()
        {
            InitializeComponent();
            SetupModule(Modules.Payments, dgvData, txtSearch, lblCount, lblTitle, pnlFields, btnAdd, null, btnDelete, btnClear);
            IdColumn = "PaymentID";
            MoneyColumns = new string[] { "Amount" };
            RecordName = "payment";
            cmbBooking.SelectedIndexChanged += delegate { ShowBalance(); };
        }

        protected override void LoadLookups()
        {
            UiTheme.BindCombo(cmbBooking, _repo.BookingsForCombo(), "BookingID", "Display");
        }

        protected override DataTable LoadTable(string search) { return _repo.Search(search); }

        private void ShowBalance()
        {
            int id = UiTheme.SelectedInt(cmbBooking);
            if (id == 0) { lblBalance.Text = "Choose a booking to see its balance."; return; }
            DataRow r = _repo.BookingBalance(id);
            if (r == null) return;
            decimal total = Convert.ToDecimal(r["TotalAmount"]), paid = Convert.ToDecimal(r["Paid"]);
            lblBalance.Text = "Rental total $" + total.ToString("N2") + "   Paid $" + paid.ToString("N2") +
                              "\r\nBALANCE $" + (total - paid).ToString("N2");
            numAmount.Value = Math.Min(numAmount.Maximum, Math.Max(0, total - paid));
        }

        protected override void AfterBind()
        {
            if (dgvData.Columns.Contains("RentalID")) dgvData.Columns["RentalID"].Visible = false;
            if (dgvData.Columns.Contains("BookingID")) dgvData.Columns["BookingID"].Visible = false;
        }

        protected override void FillEditor(int id) { }

        protected override void ClearEditor()
        {
            ResetFields();
            cmbType.SelectedIndex = 0;
            cmbMethod.SelectedIndex = 0;
            lblBalance.Text = "Choose a booking to see its balance.";
        }

        protected override void OnAdd()
        {
            int paymentId = _service.Record(UiTheme.SelectedInt(cmbBooking), cmbType.Text, numAmount.Value, cmbMethod.Text, txtNotes.Text);
            if (DatabaseHelper.Confirm("Payment saved. Print the receipt now?"))
                PrintReceipt(paymentId);
        }

        protected override void OnDelete(int id)
        {
            if (Session.CurrentUser == null || Session.CurrentUser.RoleName != "Administrator")
                throw new ValidationException("Only the administrator can delete a payment.");
            _service.Delete(id);
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            int id = SelectedId;
            if (id == 0) { DatabaseHelper.Warn("Please select a payment from the table first.", dgvData); return; }
            PrintReceipt(id);
        }

        private void PrintReceipt(int paymentId)
        {
            try { PrintHelper.PreviewDocument(this, DocumentFactory.Receipt(paymentId)); }
            catch (ValidationException vx) { DatabaseHelper.Warn(vx.Message, null); }
            catch (Exception ex) { DatabaseHelper.ShowError(ex); }
        }

        private void btnRefund_Click(object sender, EventArgs e)
        {
            if (SelectedId == 0) { DatabaseHelper.Warn("Select any payment of the rental (in the table) whose deposit you want to refund.", dgvData); return; }
            object rid = dgvData.CurrentRow.Cells["RentalID"].Value;
            if (rid == null || rid == DBNull.Value) { DatabaseHelper.Warn("This payment is not linked to a rental.", dgvData); return; }
            int rentalId = Convert.ToInt32(rid);
            try
            {
                decimal held = _repo.DepositHeld(rentalId);
                if (held <= 0) { DatabaseHelper.Info("There is no deposit left to refund for this rental."); return; }
                if (!DatabaseHelper.Confirm("Refund the deposit of $" + held.ToString("N2") + " to the customer?")) return;
                decimal paid = _service.RefundDeposit(rentalId, cmbMethod.SelectedIndex >= 0 ? cmbMethod.Text : "Cash");
                DatabaseHelper.Info("Deposit of $" + paid.ToString("N2") + " refunded.");
                RefreshGrid();
            }
            catch (ValidationException vx) { DatabaseHelper.Warn(vx.Message, null); }
            catch (Exception ex) { DatabaseHelper.ShowError(ex); }
        }
    }
}
