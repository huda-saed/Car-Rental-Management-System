using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>Car management: plate number, make, model, year, daily rate, photo and status.</summary>
    public partial class CarsForm : ModuleForm
    {
        private readonly CarRepository _repo = new CarRepository();
        private string _pendingImageFile = "";      // photo chosen with Browse (not saved yet)
        private string _currentImagePath = "";      // photo already stored in the database
        private readonly Dictionary<int, Bitmap> _thumbs = new Dictionary<int, Bitmap>();

        public CarsForm()
        {
            InitializeComponent();
            SetupModule(Modules.Cars, dgvData, txtSearch, lblCount, lblTitle, pnlFields, btnAdd, btnUpdate, btnDelete, btnClear);
            IdColumn = "CarID";
            StatusColumn = "Status";
            MoneyColumns = new string[] { "Daily Rate" };
            RecordName = "car";
            dgvData.RowTemplate.Height = 48;
            dgvData.CellFormatting += dgvData_CellFormatting;
        }

        protected override void LoadLookups()
        {
            UiTheme.BindCombo(cmbCategory, _repo.Categories(), "CategoryID", "CategoryName");
        }

        protected override DataTable LoadTable(string search)
        {
            return _repo.Search(search);
        }

        protected override void AfterBind()
        {
            if (dgvData.Columns.Contains("ImagePath")) dgvData.Columns["ImagePath"].Visible = false;
            if (!dgvData.Columns.Contains("Photo"))
            {
                DataGridViewImageColumn photo = new DataGridViewImageColumn();
                photo.Name = "Photo";
                photo.HeaderText = "Photo";
                photo.ImageLayout = DataGridViewImageCellLayout.Zoom;
                photo.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                photo.Width = 96;
                photo.SortMode = DataGridViewColumnSortMode.NotSortable;
                dgvData.Columns.Insert(0, photo);
            }

            foreach (Bitmap b in _thumbs.Values) b.Dispose();
            _thumbs.Clear();
            DataTable t = (DataTable)dgvData.DataSource;
            foreach (DataRow r in t.Rows)
            {
                using (Bitmap full = UiTheme.LoadCarImage(Convert.ToString(r["ImagePath"]), Convert.ToString(r["Category"])))
                    _thumbs[Convert.ToInt32(r["CarID"])] = UiTheme.FitInto(full, 80, 42);
            }
        }

        private void dgvData_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvData.Columns.Contains("Photo")) return;
            if (dgvData.Columns[e.ColumnIndex].Name != "Photo") return;
            object id = dgvData.Rows[e.RowIndex].Cells["CarID"].Value;
            if (id != null && id != DBNull.Value && _thumbs.ContainsKey(Convert.ToInt32(id)))
                e.Value = _thumbs[Convert.ToInt32(id)];
        }

        protected override void FillEditor(int id)
        {
            Car c = _repo.GetById(id);
            if (c == null) return;
            txtPlate.Text = c.PlateNumber;
            cmbCategory.SelectedValue = c.CategoryId;
            txtMake.Text = c.Make;
            txtModel.Text = c.Model;
            numYear.Value = Math.Min(numYear.Maximum, Math.Max(numYear.Minimum, c.Year));
            numRate.Value = Math.Min(numRate.Maximum, c.DailyRate);
            numMileage.Value = Math.Min(numMileage.Maximum, c.Mileage);
            cmbStatus.Text = c.Status;
            _currentImagePath = c.ImagePath;
            _pendingImageFile = "";
            ShowPhoto(c.ImagePath, cmbCategory.Text);
        }

        protected override void ClearEditor()
        {
            ResetFields();
            numYear.Value = Math.Min(numYear.Maximum, DateTime.Today.Year);
            cmbStatus.SelectedIndex = 0;
            _currentImagePath = "";
            _pendingImageFile = "";
            ShowPhoto("", "Sedan");
            txtPlate.Focus();
        }

        private void ShowPhoto(string path, string category)
        {
            Image old = picCar.Image;
            picCar.Image = UiTheme.LoadCarImage(path, category);
            if (old != null) old.Dispose();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Choose a car photo";
                dlg.Filter = "Pictures|*.png;*.jpg;*.jpeg;*.bmp";
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    Image old = picCar.Image;
                    using (Image temp = Image.FromFile(dlg.FileName)) picCar.Image = new Bitmap(temp);
                    if (old != null) old.Dispose();
                    _pendingImageFile = dlg.FileName;
                }
                catch { DatabaseHelper.Warn("This file is not a valid picture.", null); }
            }
        }

        /// <summary>Copies the chosen photo into the Images\Cars folder and returns the relative path to store.</summary>
        private string StorePhoto(string plate)
        {
            if (_pendingImageFile == "") return _currentImagePath;
            string dir = Path.Combine(AppContext.BaseDirectory, "Images", "Cars");
            Directory.CreateDirectory(dir);
            string safe = plate.Replace(" ", "").Replace("-", "");
            string fileName = safe + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(_pendingImageFile);
            File.Copy(_pendingImageFile, Path.Combine(dir, fileName), true);
            return Path.Combine("Images", "Cars", fileName);
        }

        private Car BuildCar(int id)
        {
            Car c = new Car();
            c.CarId = id;
            c.PlateNumber = txtPlate.Text.Trim();
            c.CategoryId = UiTheme.SelectedInt(cmbCategory);
            c.Make = txtMake.Text.Trim();
            c.Model = txtModel.Text.Trim();
            c.Year = (int)numYear.Value;
            c.DailyRate = numRate.Value;
            c.Mileage = (int)numMileage.Value;
            c.Status = cmbStatus.Text;
            c.Validate();
            return c;
        }

        protected override void OnAdd()
        {
            Car c = BuildCar(0);
            if (c.Status == Car.Rented) c.ValidateStatusChange(Car.Available);
            c.ImagePath = StorePhoto(c.PlateNumber);
            int id = _repo.Insert(c);
            AuditService.Log("Car", "Added car " + c.PlateNumber);
        }

        protected override void OnUpdate(int id)
        {
            Car c = BuildCar(id);
            c.ValidateStatusChange(_repo.GetStatus(id));
            c.ImagePath = StorePhoto(c.PlateNumber);
            _repo.Update(c);
            AuditService.Log("Car", "Updated car " + c.PlateNumber);
        }

        protected override void OnDelete(int id)
        {
            string plate = CellText("Plate Number");
            _repo.Delete(id);
            AuditService.Log("Car", "Deleted car " + plate);
        }
    }
}
