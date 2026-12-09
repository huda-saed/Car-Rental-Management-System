using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>
    /// BASE CLASS of all management screens (Cars, Customers, Bookings ...).  INHERITANCE + POLYMORPHISM.
    /// The LOOK of every screen is built in its own .Designer.cs file (open the form in the Visual Studio Designer).
    /// This base class only holds the common BEHAVIOUR: fill the table, search, Add / Update / Delete, error messages.
    /// A child class calls SetupModule(...) after InitializeComponent() and overrides LoadTable / FillEditor /
    /// ClearEditor / OnAdd / OnUpdate / OnDelete.
    /// </summary>
    public class ModuleForm : Form
    {
        // controls of the child form (created by its Designer) that the base class works with
        private DataGridView _grid;
        private TextBox _search;
        private Label _count;
        private Label _title;
        private Panel _fields;
        private Button _add, _update, _delete, _clear;

        protected string ModuleName = "";
        protected bool Binding;                         // true while the table is being filled
        protected bool CanEdit = true;

        /// <summary>Name of the (hidden) ID column of the table.</summary>
        protected string IdColumn = "ID";
        /// <summary>Name of a column that shows coloured status pills (empty = none).</summary>
        protected string StatusColumn = "";
        /// <summary>Columns that show money (formatted with 2 decimals).</summary>
        protected string[] MoneyColumns = new string[0];
        protected string RecordName = "record";

        /// <summary>Connects the controls of the Designer with the standard behaviour. Call it right after InitializeComponent().</summary>
        protected void SetupModule(string moduleName, DataGridView grid, TextBox search, Label count, Label title,
                                   Panel fields, Button add, Button update, Button delete, Button clear)
        {
            ModuleName = moduleName;
            _grid = grid; _search = search; _count = count; _title = title; _fields = fields;
            _add = add; _update = update; _delete = delete; _clear = clear;

            UiTheme.StyleGrid(_grid);
            _grid.SelectionChanged += dgvData_SelectionChanged;
            _grid.CellPainting += delegate (object s, DataGridViewCellPaintingEventArgs e)
            {
                if (StatusColumn != "") UiTheme.PaintStatus(_grid, StatusColumn, e);
            };
            _grid.Resize += delegate { RoundGrid(); };

            _search.TextChanged += delegate { if (IsHandleCreated) RefreshGrid(); };

            if (_add != null) _add.Click += delegate { RunAction(OnAdd, RecordName + " added successfully."); };
            if (_update != null) _update.Click += btnUpdate_Click;
            if (_delete != null) _delete.Click += btnDelete_Click;
            if (_clear != null) _clear.Click += delegate { ClearEditor(); _grid.ClearSelection(); };
        }

        private void RoundGrid()
        {
            if (_grid.Width < 20 || _grid.Height < 20) return;
            using (var gp = UiTheme.RoundedRect(new Rectangle(0, 0, _grid.Width, _grid.Height), 14))
                _grid.Region = new Region(gp);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || _grid == null) return;
            CanEdit = Session.CurrentUser == null || Session.CurrentUser.CanEdit(ModuleName);
            if (!CanEdit)
            {
                if (_add != null) _add.Enabled = false;
                if (_update != null) _update.Enabled = false;
                if (_delete != null) _delete.Enabled = false;
                _title.Text += "   (view only)";
            }
            LoadLookups();
            RefreshGrid();
            ClearEditor();
            RoundGrid();
        }

        // ============================ standard behaviour ============================
        protected virtual void LoadLookups() { }
        protected virtual DataTable LoadTable(string search) { return new DataTable(); }
        protected virtual void FillEditor(int id) { }
        protected virtual void ClearEditor() { }
        protected virtual void OnAdd() { throw new ValidationException("Adding is not available here."); }
        protected virtual void OnUpdate(int id) { throw new ValidationException("Editing is not available here."); }
        protected virtual void OnDelete(int id) { throw new ValidationException("Deleting is not available here."); }
        /// <summary>Called after the table was filled (child classes add extra columns here).</summary>
        protected virtual void AfterBind() { }

        protected int SelectedId
        {
            get
            {
                if (_grid == null || _grid.CurrentRow == null || !_grid.CurrentRow.Selected) return 0;
                if (!_grid.Columns.Contains(IdColumn)) return 0;
                object v = _grid.CurrentRow.Cells[IdColumn].Value;
                return (v == null || v == DBNull.Value) ? 0 : Convert.ToInt32(v);
            }
        }

        protected string CellText(string column)
        {
            if (_grid == null || _grid.CurrentRow == null || !_grid.Columns.Contains(column)) return "";
            object v = _grid.CurrentRow.Cells[column].Value;
            return v == null || v == DBNull.Value ? "" : Convert.ToString(v);
        }

        protected void RefreshGrid()
        {
            try
            {
                Binding = true;
                DataTable t = LoadTable(_search.Text.Trim());
                _grid.DataSource = t;
                if (_grid.Columns.Contains(IdColumn)) _grid.Columns[IdColumn].Visible = false;
                foreach (string m in MoneyColumns)
                    if (_grid.Columns.Contains(m))
                    {
                        _grid.Columns[m].DefaultCellStyle.Format = "N2";
                        _grid.Columns[m].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                AfterBind();
                _grid.ClearSelection();
                _count.Text = t.Rows.Count + " " + RecordName + (t.Rows.Count == 1 ? "" : "s") + " found";
            }
            catch (Exception ex) { DatabaseHelper.ShowError(ex); }
            finally { Binding = false; }
        }

        private void dgvData_SelectionChanged(object sender, EventArgs e)
        {
            if (Binding) return;
            int id = SelectedId;
            if (id > 0)
            {
                try { FillEditor(id); }
                catch (Exception ex) { DatabaseHelper.ShowError(ex); }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = SelectedId;
            if (id == 0) { DatabaseHelper.Warn("Please select a " + RecordName + " from the table first.", _grid); return; }
            RunAction(delegate { OnUpdate(id); }, RecordName + " updated successfully.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = SelectedId;
            if (id == 0) { DatabaseHelper.Warn("Please select a " + RecordName + " from the table first.", _grid); return; }
            if (!DatabaseHelper.Confirm("Do you really want to delete this " + RecordName + "?")) return;
            RunAction(delegate { OnDelete(id); }, RecordName + " deleted successfully.");
        }

        /// <summary>Runs an action with the standard error handling used by every module.</summary>
        protected void RunAction(Action action, string successMessage)
        {
            try
            {
                action();
                if (!string.IsNullOrEmpty(successMessage)) DatabaseHelper.Info(Capital(successMessage));
                LoadLookups();
                RefreshGrid();
                ClearEditor();
            }
            catch (ValidationException vx)
            {
                DatabaseHelper.Warn(vx.Message, FindField(vx.FieldName));
            }
            catch (Exception ex)
            {
                DatabaseHelper.ShowError(ex);
            }
        }

        protected Control FindField(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            Control[] found = Controls.Find(name, true);
            return found.Length > 0 ? found[0] : null;
        }

        private static string Capital(string s)
        {
            return string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s.Substring(1);
        }

        /// <summary>Resets the common kinds of controls inside the editor card.</summary>
        protected void ResetFields()
        {
            foreach (Control c in _fields.Controls)
            {
                if (c is TextBox) ((TextBox)c).Clear();
                else if (c is ComboBox) ((ComboBox)c).SelectedIndex = -1;
                else if (c is CheckBox) ((CheckBox)c).Checked = false;
                else if (c is NumericUpDown) ((NumericUpDown)c).Value = ((NumericUpDown)c).Minimum;
                else if (c is DateTimePicker) ((DateTimePicker)c).Value = DateTime.Now;
            }
        }
    }
}
