using System;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>
    /// A Panel with rounded corners. Change the CornerRadius property in the Properties window.
    /// </summary>
    public class RoundedPanel : Panel
    {
        private int _cornerRadius = 16;

        [Category("Appearance"), DefaultValue(16)]
        public int CornerRadius
        {
            get { return _cornerRadius; }
            set { _cornerRadius = value; UpdateRegion(); Invalidate(); }
        }

        public RoundedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            int d = Math.Max(1, _cornerRadius * 2);
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(Width - d, 0, d, d, 270, 90);
                path.AddArc(Width - d, Height - d, d, d, 0, 90);
                path.AddArc(0, Height - d, d, d, 90, 90);
                path.CloseFigure();
                Region = new System.Drawing.Region(path);
            }
        }
    }
}
