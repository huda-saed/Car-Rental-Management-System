using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>The look of the whole application (same colours and fonts as the Login / Dashboard).</summary>
    public static class UiTheme
    {
        public static readonly Color Navy = Color.FromArgb(15, 32, 68);
        public static readonly Color Background = Color.FromArgb(243, 246, 251);
        public static readonly Color Slate = Color.FromArgb(71, 85, 105);
        public static readonly Color Green = Color.FromArgb(22, 163, 74);
        public static readonly Color Amber = Color.FromArgb(217, 119, 6);
        public static readonly Color Red = Color.FromArgb(220, 38, 38);
        public static readonly Color Blue = Color.FromArgb(37, 99, 235);
        public static readonly Color Purple = Color.FromArgb(124, 58, 237);
        public static readonly Color Grey = Color.FromArgb(100, 116, 139);

        /// <summary>Colour of a status word (null = no special colour).</summary>
        public static Color? StatusColor(string status)
        {
            switch (status)
            {
                case "Available": case "Active": case "OK": case "Confirmed": case "Paid": return Green;
                case "Pending": case "Rented": case "In Progress": case "Expiring Soon": return Amber;
                case "Completed": case "Scheduled": return Blue;
                case "Issued": return Purple;
                case "Cancelled": case "Overdue": case "Expired": case "Blacklisted": case "Disabled": return Red;
                case "Maintenance": case "Closed": return Grey;
                default: return null;
            }
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(226, 232, 240);
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeight = 38;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Slate;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Slate;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            g.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            g.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            g.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            g.RowTemplate.Height = 36;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>Paints a column that contains status words as small coloured "pills".</summary>
        public static void PaintStatus(DataGridView grid, string columnName, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
            if (grid.Columns[e.ColumnIndex].Name != columnName) return;
            string text = Convert.ToString(e.Value);
            Color? c = StatusColor(text);
            if (c == null) return;

            bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
            e.PaintBackground(e.ClipBounds, selected);
            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
            using (Font f = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            {
                Size ts = TextRenderer.MeasureText(e.Graphics, text, f);
                Rectangle pill = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 22) / 2, ts.Width + 22, 22);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath gp = RoundedRect(pill, 11))
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(32, c.Value)))
                    e.Graphics.FillPath(bg, gp);
                TextRenderer.DrawText(e.Graphics, text, f, pill, c.Value,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            }
            e.Handled = true;
        }

        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static GradientButton MakeButton(string text, int width, int height, Color top, Color bottom)
        {
            GradientButton b = new GradientButton();
            b.Text = text;
            b.Size = new Size(width, height);
            b.ColorTop = top;
            b.ColorBottom = bottom;
            b.Font = new Font("Segoe UI Semibold", 9.5F);
            b.CornerRadius = 10;
            return b;
        }

        public static void BindCombo(ComboBox box, DataTable table, string valueMember, string displayMember)
        {
            box.DataSource = null;
            box.DisplayMember = displayMember;
            box.ValueMember = valueMember;
            box.DataSource = table;
            box.SelectedIndex = -1;
        }

        public static int SelectedInt(ComboBox box)
        {
            if (box.SelectedValue == null) return 0;
            try { return Convert.ToInt32(box.SelectedValue); } catch { return 0; }
        }

        // ---------------------------- car pictures ----------------------------
        public static Bitmap LoadCarImage(string path, string category)
        {
            if (!string.IsNullOrEmpty(path))
            {
                string full = Path.IsPathRooted(path) ? path : Path.Combine(AppContext.BaseDirectory, path);
                if (File.Exists(full))
                {
                    try { using (Image temp = Image.FromFile(full)) return new Bitmap(temp); }
                    catch { }
                }
            }
            string c = (category ?? "").ToLowerInvariant();
            Bitmap res = (c.Contains("suv") || c.Contains("pickup")) ? Properties.Resources.CarSuv
                       : (c.Contains("luxury") || c.Contains("sport")) ? Properties.Resources.CarSport : Properties.Resources.CarSedan;
            return new Bitmap(res);
        }

        public static Bitmap FitInto(Image src, int w, int h)
        {
            float r = Math.Min((float)w / src.Width, (float)h / src.Height);
            int nw = Math.Max(1, (int)(src.Width * r)), nh = Math.Max(1, (int)(src.Height * r));
            Bitmap b = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(src, (w - nw) / 2, (h - nh) / 2, nw, nh);
            }
            return b;
        }
    }
}
