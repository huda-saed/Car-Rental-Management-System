using System;
using System.Data;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>Customer registration with driving licence and ID details, plus the blacklist option.</summary>
    public partial class CustomersForm : ModuleForm
    {
        private readonly CustomerRepository _repo = new CustomerRepository();

        public CustomersForm()
        {
            InitializeComponent();
            SetupModule(Modules.Customers, dgvData, txtSearch, lblCount, lblTitle, pnlFields, btnAdd, btnUpdate, btnDelete, btnClear);
            IdColumn = "CustomerID";
            StatusColumn = "Standing";
            RecordName = "customer";
            chkBlacklisted.CheckedChanged += delegate { txtBlacklistReason.Enabled = chkBlacklisted.Checked; };
        }

        protected override DataTable LoadTable(string search) { return _repo.Search(search); }

        protected override void FillEditor(int id)
        {
            Customer c = _repo.GetById(id);
            if (c == null) return;
            txtFullName.Text = c.FullName;
            txtPhone.Text = c.Phone;
            txtEmail.Text = c.Email;
            txtAddress.Text = c.Address;
            txtIdNumber.Text = c.IdNumber;
            txtLicenceNumber.Text = c.LicenceNumber;
            dtpLicenceExpiry.Value = c.LicenceExpiry;
            chkBlacklisted.Checked = c.IsBlacklisted;
            txtBlacklistReason.Text = c.BlacklistReason;
            txtBlacklistReason.Enabled = c.IsBlacklisted;
        }

        protected override void ClearEditor()
        {
            ResetFields();
            dtpLicenceExpiry.Value = DateTime.Today.AddYears(1);
            txtBlacklistReason.Enabled = false;
            txtFullName.Focus();
        }

        private Customer Build(int id)
        {
            Customer c = new Customer();
            c.CustomerId = id;
            c.FullName = txtFullName.Text;
            c.Phone = txtPhone.Text;
            c.Email = txtEmail.Text;
            c.Address = txtAddress.Text;
            c.IdNumber = txtIdNumber.Text;
            c.LicenceNumber = txtLicenceNumber.Text;
            c.LicenceExpiry = dtpLicenceExpiry.Value.Date;
            c.IsBlacklisted = chkBlacklisted.Checked;
            c.BlacklistReason = txtBlacklistReason.Text;
            return c;
        }

        protected override void OnAdd()
        {
            Customer c = Build(0);
            c.ValidateForRegistration();
            _repo.Insert(c);
            AuditService.Log("Customer", "Registered customer " + c.FullName);
        }

        protected override void OnUpdate(int id)
        {
            Customer c = Build(id);
            c.Validate();
            _repo.Update(c);
            AuditService.Log("Customer", "Updated customer " + c.FullName + (c.IsBlacklisted ? " (blacklisted)" : ""));
        }

        protected override void OnDelete(int id)
        {
            string name = CellText("Full Name");
            _repo.Delete(id);
            AuditService.Log("Customer", "Deleted customer " + name);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            int id = SelectedId;
            if (id == 0) { DatabaseHelper.Warn("Please select a customer from the table first.", dgvData); return; }
            try
            {
                DataTable t = new ReportRepository().CustomerHistory(id);
                PrintHelper.PreviewTable(this, "Customer History", "Customer: " + CellText("Full Name") + "   |   Phone: " + CellText("Phone"), t);
            }
            catch (Exception ex) { DatabaseHelper.ShowError(ex); }
        }
    }
}
