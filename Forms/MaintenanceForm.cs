using System;
using System.Data;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>Maintenance tracking: services, costs, the next service date and the car status.</summary>
    public partial class MaintenanceForm : ModuleForm
    {
        private readonly MaintenanceRepository _repo = new MaintenanceRepository();
        private readonly CarRepository _cars = new CarRepository();

        public MaintenanceForm()
        {
            InitializeComponent();
            SetupModule(Modules.Maintenance, dgvData, txtSearch, lblCount, lblTitle, pnlFields, btnAdd, btnUpdate, btnDelete, btnClear);
            IdColumn = "MaintenanceID";
            StatusColumn = "Status";
            MoneyColumns = new string[] { "Cost" };
            RecordName = "maintenance record";
            chkNextService.CheckedChanged += delegate { dtpNextService.Enabled = chkNextService.Checked; };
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
            MaintenanceRecord m = _repo.GetById(id);
            if (m == null) return;
            cmbCar.SelectedValue = m.CarId;
            cmbServiceType.Text = m.ServiceType;
            dtpServiceDate.Value = m.ServiceDate;
            numCost.Value = Math.Min(numCost.Maximum, m.Cost);
            chkNextService.Checked = m.NextServiceDate.HasValue;
            dtpNextService.Enabled = m.NextServiceDate.HasValue;
            dtpNextService.Value = m.NextServiceDate.HasValue ? m.NextServiceDate.Value : m.ServiceDate.AddMonths(3);
            cmbStatus.Text = m.Status;
            txtNotes.Text = m.Notes;
        }

        protected override void ClearEditor()
        {
            ResetFields();
            dtpServiceDate.Value = DateTime.Today;
            dtpNextService.Value = DateTime.Today.AddMonths(3);
            dtpNextService.Enabled = false;
            cmbStatus.SelectedIndex = 0;
        }

        private MaintenanceRecord Build(int id)
        {
            MaintenanceRecord m = new MaintenanceRecord();
            m.MaintenanceId = id;
            m.CarId = UiTheme.SelectedInt(cmbCar);
            m.ServiceType = cmbServiceType.Text;
            m.ServiceDate = dtpServiceDate.Value.Date;
            m.Cost = numCost.Value;
            m.NextServiceDate = chkNextService.Checked ? (DateTime?)dtpNextService.Value.Date : null;
            m.Status = cmbStatus.Text;
            m.Notes = txtNotes.Text;
            m.Validate();
            if (m.Status == "In Progress" && _cars.GetStatus(m.CarId) == Car.Rented)
                throw new ValidationException("This car is rented out right now. It cannot go into the garage until it is returned.", "cmbCar");
            return m;
        }

        protected override void OnAdd()
        {
            MaintenanceRecord m = Build(0);
            _repo.Insert(m);
            _repo.SyncCarStatus(m.CarId);
            AuditService.Log("Maintenance", "Added " + m.ServiceType + " for car #" + m.CarId);
        }

        protected override void OnUpdate(int id)
        {
            MaintenanceRecord old = _repo.GetById(id);
            MaintenanceRecord m = Build(id);
            _repo.Update(m);
            _repo.SyncCarStatus(m.CarId);
            if (old != null && old.CarId != m.CarId) _repo.SyncCarStatus(old.CarId);
            AuditService.Log("Maintenance", "Updated maintenance #" + id);
        }

        protected override void OnDelete(int id)
        {
            MaintenanceRecord old = _repo.GetById(id);
            _repo.Delete(id);
            if (old != null) _repo.SyncCarStatus(old.CarId);
            AuditService.Log("Maintenance", "Deleted maintenance #" + id);
        }
    }
}
