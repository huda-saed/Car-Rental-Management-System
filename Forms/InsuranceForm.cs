using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>Insurance tracking with reminders before expiry.</summary>
    public partial class InsuranceForm : ModuleForm
    {
        private readonly InsuranceRepository _repo = new InsuranceRepository();
        private readonly CarRepository _cars = new CarRepository();

        public InsuranceForm()
        {
            InitializeComponent();
            SetupModule(Modules.Insurance, dgvData, txtSearch, lblCount, lblTitle, pnlFields, btnAdd, btnUpdate, btnDelete, btnClear);
            IdColumn = "InsuranceID";
            StatusColumn = "Status";
            MoneyColumns = new string[] { "Premium" };
            RecordName = "policy";
        }

        protected override void LoadLookups()
        {
            UiTheme.BindCombo(cmbCar, _cars.ForCombo(), "CarID", "Display");
        }

        protected override DataTable LoadTable(string search) { return _repo.Search(search); }

        protected override void AfterBind()
        {
            if (dgvData.Columns.Contains("CarID")) dgvData.Columns["CarID"].Visible = false;
        }

        protected override void FillEditor(int id)
        {
            InsurancePolicy p = _repo.GetById(id);
            if (p == null) return;
            cmbCar.SelectedValue = p.CarId;
            txtProvider.Text = p.Provider;
            txtPolicyNumber.Text = p.PolicyNumber;
            dtpStart.Value = p.StartDate;
            dtpExpiry.Value = p.ExpiryDate;
            numPremium.Value = Math.Min(numPremium.Maximum, p.Premium);
        }

        protected override void ClearEditor()
        {
            ResetFields();
            dtpStart.Value = DateTime.Today;
            dtpExpiry.Value = DateTime.Today.AddYears(1);
        }

        private InsurancePolicy Build(int id)
        {
            InsurancePolicy p = new InsurancePolicy();
            p.InsuranceId = id;
            p.CarId = UiTheme.SelectedInt(cmbCar);
            p.Provider = txtProvider.Text;
            p.PolicyNumber = txtPolicyNumber.Text;
            p.StartDate = dtpStart.Value.Date;
            p.ExpiryDate = dtpExpiry.Value.Date;
            p.Premium = numPremium.Value;
            p.Validate();
            return p;
        }

        protected override void OnAdd()
        {
            InsurancePolicy p = Build(0);
            _repo.Insert(p);
            AuditService.Log("Insurance", "Added policy " + p.PolicyNumber);
        }

        protected override void OnUpdate(int id)
        {
            InsurancePolicy p = Build(id);
            _repo.Update(p);
            AuditService.Log("Insurance", "Updated policy " + p.PolicyNumber);
        }

        protected override void OnDelete(int id)
        {
            _repo.Delete(id);
            AuditService.Log("Insurance", "Deleted policy #" + id);
        }
    }
}
