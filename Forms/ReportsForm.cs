using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>
    /// Printable reports: DataGridView + Print Preview / Print / CSV export.
    /// Available cars, active rentals, revenue per car, overdue returns, customer history (+ bonus reports).
    /// </summary>
    public partial class ReportsForm : Form
    {
        private const string RAvailable = "Available cars";
        private const string RActive = "Active rentals";
        private const string RRevenue = "Revenue per car";
        private const string ROverdue = "Overdue returns";
        private const string RHistory = "Customer history";
        private const string RMonthly = "Monthly revenue (bonus)";
        private const string RReminders = "Insurance, maintenance & licence reminders (bonus)";

        private readonly ReportRepository _repo = new ReportRepository();
        private DataTable _current;
        private string _currentTitle = "", _currentSubtitle = "";

        public ReportsForm()
        {
            InitializeComponent();
            UiTheme.StyleGrid(dgvReport);
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            Generate();
        }

        private void cmbReport_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowParameters();
            Generate();
        }

        private void dgvReport_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            UiTheme.PaintStatus(dgvReport, "Status", e);
        }

        private void ReportsForm_Resize(object sender, EventArgs e)
        {
            LayoutReport();
        }

        private void LayoutReport()
        {
            int W = ClientSize.Width, H = ClientSize.Height;
            if (W < 400 || H < 300) return;
            pnlTop.Width = W - 40;
            int top = 192;
            int chartW = chart.Visible ? 360 : 0;
            dgvReport.SetBounds(20, top, W - 40 - (chart.Visible ? chartW + 16 : 0), H - top - 20);
            chart.SetBounds(W - 20 - chartW, top, chartW, H - top - 20);
            using (var gp = UiTheme.RoundedRect(new Rectangle(0, 0, dgvReport.Width, dgvReport.Height), 14))
                dgvReport.Region = new Region(gp);
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            // Booking agents may not see the money reports.
            bool money = Session.CurrentUser == null || Session.CurrentUser.RoleName != "Booking Agent";
            cmbReport.Items.Add(RAvailable);
            cmbReport.Items.Add(RActive);
            if (money) cmbReport.Items.Add(RRevenue);
            cmbReport.Items.Add(ROverdue);
            cmbReport.Items.Add(RHistory);
            if (money) cmbReport.Items.Add(RMonthly);
            cmbReport.Items.Add(RReminders);

            dtpFrom.Value = DateTime.Today.AddMonths(-6);
            dtpTo.Value = DateTime.Today;
            try { UiTheme.BindCombo(cmbCustomer, new CustomerRepository().ForCombo(), "CustomerID", "Display"); }
            catch (Exception ex) { DatabaseHelper.ShowError(ex); }
            cmbReport.SelectedIndex = 0;
            LayoutReport();
        }

        private void ShowParameters()
        {
            string r = Convert.ToString(cmbReport.SelectedItem);
            bool dates = r == RRevenue || r == RMonthly;
            bool customer = r == RHistory;
            lblFrom.Visible = lblTo.Visible = dtpFrom.Visible = dtpTo.Visible = dates;
            lblCustomer.Visible = cmbCustomer.Visible = customer;
        }

        private void Generate()
        {
            string r = Convert.ToString(cmbReport.SelectedItem);
            if (string.IsNullOrEmpty(r)) return;
            try
            {
                string range = dtpFrom.Value.ToString("yyyy-MM-dd") + " to " + dtpTo.Value.ToString("yyyy-MM-dd");
                if ((r == RRevenue || r == RMonthly) && dtpFrom.Value.Date > dtpTo.Value.Date)
                {
                    DatabaseHelper.Warn("The 'From' date must be before the 'To' date.", dtpFrom);
                    return;
                }

                chart.Visible = false;
                switch (r)
                {
                    case RAvailable:
                        _current = _repo.AvailableCars();
                        _currentTitle = "Available Cars"; _currentSubtitle = "Cars that can be rented today";
                        break;
                    case RActive:
                        _current = _repo.ActiveRentals();
                        _currentTitle = "Active Rentals"; _currentSubtitle = "Cars that are out with customers right now";
                        break;
                    case RRevenue:
                        _current = _repo.RevenuePerCar(dtpFrom.Value, dtpTo.Value);
                        _currentTitle = "Revenue per Car"; _currentSubtitle = "Period: " + range;
                        ShowChart(_current, 0, 4);
                        break;
                    case ROverdue:
                        _current = _repo.OverdueReturns();
                        _currentTitle = "Overdue Returns"; _currentSubtitle = "Cars that should already have been returned";
                        break;
                    case RHistory:
                        int cid = UiTheme.SelectedInt(cmbCustomer);
                        if (cid == 0) { dgvReport.DataSource = null; lblSummary.Text = "Choose a customer."; _current = null; return; }
                        _current = _repo.CustomerHistory(cid);
                        _currentTitle = "Customer History"; _currentSubtitle = "Customer: " + cmbCustomer.Text.Replace("⛔ ", "");
                        break;
                    case RMonthly:
                        _current = _repo.MonthlyRevenue(dtpFrom.Value, dtpTo.Value);
                        _currentTitle = "Monthly Revenue"; _currentSubtitle = "Period: " + range;
                        ShowChart(_current, 0, 2);
                        break;
                    default:
                        _current = new ReminderRepository().GetReminders();
                        _currentTitle = "Reminders"; _currentSubtitle = "Insurance, maintenance, overdue cars and licences needing attention";
                        break;
                }

                dgvReport.DataSource = _current;
                foreach (DataGridViewColumn c in dgvReport.Columns)
                {
                    Type t = _current.Columns[c.Index].DataType;
                    if (t == typeof(decimal)) { c.DefaultCellStyle.Format = "N2"; c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; }
                }
                lblSummary.Text = _current.Rows.Count + " row(s)" + MoneyTotal();
                LayoutReport();
            }
            catch (Exception ex) { DatabaseHelper.ShowError(ex); }
        }

        private string MoneyTotal()
        {
            if (_current == null) return "";
            string[] names = { "Revenue", "Total", "Late Charge So Far" };
            foreach (string n in names)
            {
                if (_current.Columns.Contains(n) && _current.Columns[n].DataType == typeof(decimal))
                {
                    decimal sum = 0;
                    foreach (DataRow row in _current.Rows) if (row[n] != DBNull.Value) sum += Convert.ToDecimal(row[n]);
                    return "     |     Total " + n.ToLower() + ": $" + sum.ToString("N2");
                }
            }
            return "";
        }

        private void ShowChart(DataTable t, int labelCol, int valueCol)
        {
            List<string> labels = new List<string>();
            List<decimal> values = new List<decimal>();
            int n = 0;
            foreach (DataRow row in t.Rows)
            {
                if (n++ >= 8) break;
                labels.Add(Convert.ToString(row[labelCol]));
                values.Add(row[valueCol] == DBNull.Value ? 0 : Convert.ToDecimal(row[valueCol]));
            }
            chart.SetData(labels, values);
            chart.Visible = true;
        }

        private bool HasData()
        {
            if (_current == null) { DatabaseHelper.Warn("Please generate a report first.", cmbReport); return false; }
            return true;
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            if (!HasData()) return;
            PrintHelper.PreviewTable(this, _currentTitle, _currentSubtitle, _current);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (!HasData()) return;
            try { PrintHelper.PrintTable(_currentTitle, _currentSubtitle, _current); }
            catch (Exception ex) { DatabaseHelper.ShowError(ex); }
        }

        private void btnCsv_Click(object sender, EventArgs e)
        {
            if (!HasData()) return;
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "CSV file (*.csv)|*.csv";
                dlg.FileName = _currentTitle.Replace(" ", "") + "_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    File.WriteAllText(dlg.FileName, PrintHelper.ToCsv(_current), new UTF8Encoding(true));
                    DatabaseHelper.Info("Report exported:\n" + dlg.FileName);
                }
                catch (Exception ex) { DatabaseHelper.ShowError(ex); }
            }
        }
    }
}
