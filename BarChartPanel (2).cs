using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>
    /// A very simple bar chart drawn with GDI+ (no extra packages needed).
    /// Call SetData(labels, values) to show data. Title and BarColor can be changed in the Designer.
    /// </summary>
    public class BarChartPanel : Panel
    {
        private List<string> _labels = new List<string>();
        private List<decimal> _values = new List<decimal>();

        [Category("Appearance"), DefaultValue("Chart")]
        public string Title { get; set; } = "Chart";

        [Category("Appearance")]
        public Color BarColor { get; set; } = Color.FromArgb(37, 99, 235);

        public BarChartPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        public void SetData(List<string> labels, List<decimal> values)
        {
            _labels = labels ?? new List<string>();
            _values = values ?? new List<decimal>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (Font titleFont = new Font("Segoe UI", 10.5F, FontStyle.Bold))
            using (Font textFont = new Font("Segoe UI", 8.5F))
            using (Brush darkBrush = new SolidBrush(Color.FromArgb(15, 23, 42)))
            using (Brush greyBrush = new SolidBrush(Color.FromArgb(100, 116, 139)))
            using (Brush barBrush = new SolidBrush(BarColor))
            using (Pen axisPen = new Pen(Color.FromArgb(203, 213, 225)))
            {
                g.DrawString(Title, titleFont, darkBrush, 12, 8);

                if (_values.Count == 0)
                {
                    StringFormat center = new StringFormat();
                    center.Alignment = StringAlignment.Center;
                    center.LineAlignment = StringAlignment.Center;
                    g.DrawString("No data for the selected dates", textFont, greyBrush,
                                 new RectangleF(0, 0, Width, Height), center);
                    center.Dispose();
                    return;
                }

                float left = 14, right = Width - 14, top = 52, bottom = Height - 40;
                float areaHeight = bottom - top;
                float slot = (right - left) / _values.Count;
                float barWidth = Math.Min(70, slot * 0.6F);

                decimal max = 0;
                foreach (decimal v in _values) if (v > max) max = v;
                if (max <= 0) max = 1;

                g.DrawLine(axisPen, left, bottom, right, bottom);

                StringFormat labelFormat = new StringFormat();
                labelFormat.Alignment = StringAlignment.Center;
                labelFormat.Trimming = StringTrimming.EllipsisCharacter;

                for (int i = 0; i < _values.Count; i++)
                {
                    float barHeight = (float)(_values[i] / max) * (areaHeight - 6);
                    float x = left + slot * i + (slot - barWidth) / 2;
                    float y = bottom - barHeight;
                    g.FillRectangle(barBrush, x, y, barWidth, barHeight);

                    string valueText = _values[i].ToString("0.##");
                    g.DrawString(valueText, textFont, darkBrush,
                                 new RectangleF(x - 20, y - 18, barWidth + 40, 16), labelFormat);
                    g.DrawString(_labels[i], textFont, greyBrush,
                                 new RectangleF(left + slot * i, bottom + 4, slot, 32), labelFormat);
                }
                labelFormat.Dispose();
            }
        }
    }
}
