using System;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>The audit log: who did what and when.</summary>
    public partial class AuditLogForm : Form
    {
        public AuditLogForm()
        {
            InitializeComponent();
            UiTheme.StyleGrid(dgvLog);
        }

        private void AuditLogForm_Load(object sender, EventArgs e)
        {
            try
            {
                dgvLog.DataSource = new AuditRepository().Recent(300);
                lblSummary.Text = "The latest 300 actions in the system.";
            }
            catch (Exception ex) { DatabaseHelper.ShowError(ex); }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
