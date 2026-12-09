using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>Reminders: insurance / maintenance expiry, overdue returns and licence expiry.</summary>
    public partial class RemindersForm : Form
    {
        public RemindersForm()
        {
            InitializeComponent();
            UiTheme.StyleGrid(dgvReminders);
        }

        private void RemindersForm_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable t = new ReminderRepository().GetReminders();
                dgvReminders.DataSource = t;
                lblSummary.Text = t.Rows.Count == 0 ? "Nothing needs your attention. Everything is up to date." :
                                  t.Rows.Count + " item(s) need attention. Negative 'Days Left' means the date has already passed.";
            }
            catch (Exception ex) { DatabaseHelper.ShowError(ex); }
        }

        private void dgvReminders_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvReminders.Columns[e.ColumnIndex].Name != "Days Left" || e.Value == null || e.Value == DBNull.Value) return;
            int days = Convert.ToInt32(e.Value);
            e.CellStyle.ForeColor = days < 0 ? UiTheme.Red : days <= 7 ? UiTheme.Amber : UiTheme.Slate;
            e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        public static int Count()
        {
            try { return new ReminderRepository().GetReminders().Rows.Count; }
            catch { return 0; }
        }
    }
}
