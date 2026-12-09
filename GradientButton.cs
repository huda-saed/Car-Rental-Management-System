using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>A button with rounded corners and a blue gradient (lighter when the mouse is over it).</summary>
    public class GradientButton : Button
    {
        private bool _hover = false;
        private bool _down = false;

        public Color ColorTop { get; set; } = Color.FromArgb(59, 130, 246);
        public Color ColorBottom { get; set; } = Color.FromArgb(29, 78, 216);
        public int CornerRadius { get; set; } = 12;

        public GradientButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            ForeColor = Color.White;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            if (Parent != null) ButtonRenderer.DrawParentBackground(g, ClientRectangle, this);
            else g.Clear(Color.White);
            if (Width < 4 || Height < 4) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Color top = ColorTop, bottom = ColorBottom;
            if (_down) { top = bottom; }
            else if (_hover) { top = ControlPaint.Light(top, 0.2f); bottom = ControlPaint.Light(bottom, 0.2f); }

            int d = Math.Max(2, CornerRadius * 2);
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                using (LinearGradientBrush br = new LinearGradientBrush(r, top, bottom, 0f))
                {
                    g.FillPath(br, path);
                }
            }
            TextRenderer.DrawText(g, Text, Font, r, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }
}
