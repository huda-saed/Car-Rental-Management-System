using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace CarRentalManagementSystem
{
    /// <summary>Draws the round "person" icon (head + shoulders) used on the Login and Dashboard.</summary>
    public static class UserIcon
    {
        public static Bitmap Create(int size, Color circleColor, Color figureColor)
        {
            Bitmap b = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(b))
            using (SolidBrush circle = new SolidBrush(circleColor))
            using (SolidBrush figure = new SolidBrush(figureColor))
            using (GraphicsPath clip = new GraphicsPath())
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float s = size;
                g.FillEllipse(circle, 0, 0, s - 1, s - 1);

                clip.AddEllipse(0, 0, s - 1, s - 1);
                g.SetClip(clip);

                // head
                g.FillEllipse(figure, s * 0.33f, s * 0.17f, s * 0.34f, s * 0.29f);
                // shoulders (half ellipse)
                g.FillPie(figure, s * 0.20f, s * 0.52f, s * 0.60f, s * 0.64f, 180, 180);
            }
            return b;
        }
    }
}
