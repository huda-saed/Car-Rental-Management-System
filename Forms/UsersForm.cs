using System;
using System.Data;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>Administrator only: system users and roles, database backup and the audit log.</summary>
    public partial class UsersForm : ModuleForm
    {
        private readonly UserRepository _repo = new UserRepository();

        public UsersForm()
        {
            InitializeComponent();
            SetupModule(Modules.Users, dgvData, txtSearch, lblCount, lblTitle, pnlFields, btnAdd, btnUpdate, btnDelete, btnClear);
            IdColumn = "UserID";
            StatusColumn = "Status";
            RecordName = "user";
        }

        protected override void LoadLookups()
        {
            UiTheme.BindCombo(cmbRole, _repo.Roles(), "RoleID", "RoleName");
        }

        protected override DataTable LoadTable(string search) { return _repo.Search(search); }

        protected override void FillEditor(int id)
        {
            UserAccount u = _repo.GetById(id);
            if (u == null) return;
            txtUsername.Text = u.Username;
            txtFullName.Text = u.FullName;
            cmbRole.SelectedValue = u.RoleId;
            txtPassword.Clear();
            chkActive.Checked = u.IsActive;
        }

        protected override void ClearEditor()
        {
            ResetFields();
            chkActive.Checked = true;
        }

        private UserAccount Build(int id, bool isNew)
        {
            UserAccount u = new UserAccount();
            u.UserId = id;
            u.Username = txtUsername.Text;
            u.FullName = txtFullName.Text;
            u.RoleId = UiTheme.SelectedInt(cmbRole);
            u.IsActive = chkActive.Checked;
            u.NewPassword = txtPassword.Text;
            u.Validate(isNew);
            return u;
        }

        protected override void OnAdd()
        {
            UserAccount u = Build(0, true);
            _repo.Insert(u);
            AuditService.Log("User", "Created user " + u.Username);
        }

        protected override void OnUpdate(int id)
        {
            UserAccount u = Build(id, false);
            if (id == Session.UserId && (!u.IsActive || u.RoleId != 1))
                throw new ValidationException("You cannot disable your own account or remove your own administrator role.", "chkActive");
            _repo.Update(u);
            AuditService.Log("User", "Updated user " + u.Username + (string.IsNullOrEmpty(u.NewPassword) ? "" : " (password changed)"));
        }

        protected override void OnDelete(int id)
        {
            if (id == Session.UserId) throw new ValidationException("You cannot delete the account you are logged in with.");
            _repo.Delete(id);
            AuditService.Log("User", "Deleted user #" + id);
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "Backup the database";
                dlg.Filter = "SQL Server backup (*.bak)|*.bak";
                dlg.FileName = DatabaseHelper.DatabaseName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".bak";
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    Cursor = Cursors.WaitCursor;
                    DatabaseHelper.Execute("BACKUP DATABASE [" + DatabaseHelper.DatabaseName + "] TO DISK = @path WITH INIT",
                                           DatabaseHelper.P("@path", dlg.FileName));
                    AuditService.Log("Backup", "Database backup created: " + dlg.FileName);
                    DatabaseHelper.Info("Backup created:\n" + dlg.FileName);
                }
                catch (Exception ex)
                {
                    DatabaseHelper.ShowError(new Exception(ex.Message + "\n\nTip: choose a folder that SQL Server is allowed to write to (for example C:\\Temp).", ex));
                }
                finally { Cursor = Cursors.Default; }
            }
        }

        private void btnAudit_Click(object sender, EventArgs e)
        {
            using (AuditLogForm f = new AuditLogForm()) f.ShowDialog(this);
        }
    }
}
