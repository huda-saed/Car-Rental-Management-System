using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    public partial class LoginForm : Form
    {
        // ---- lets the user drag the borderless window ----
        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 2;

        private static readonly Color FieldNormal = Color.FromArgb(241, 245, 249);
        private static readonly Color FieldFocus = Color.FromArgb(219, 234, 254);

        // ---- car slideshow (photos change by themselves with a fade) ----
        private static readonly string[] SlideFiles = { "landcruiser", "bmw", "ranger", "sportage", "corolla", "elantra" };
        private static readonly string[] SlideTitles =
        {
            "Toyota Land Cruiser   •   from $100 / day",
            "BMW 3 Series   •   from $80 / day",
            "Ford Ranger   •   from $70 / day",
            "Kia Sportage   •   from $50 / day",
            "Toyota Corolla   •   from $40 / day",
            "Hyundai Elantra   •   from $35 / day"
        };
        private readonly List<Bitmap> _slides = new List<Bitmap>();
        private readonly List<string> _titles = new List<string>();
        private int _current = 0, _next = 0, _holdTicks = 0;
        private float _progress = 1f;               // 1 = showing _current, 0..1 = fading to _next
        private Bitmap _composed = null;
        private readonly Timer _slideTimer = new Timer();
        private readonly Timer _fadeTimer = new Timer();

        public LoginForm()
        {
            InitializeComponent();
            // small round "person" icon on top of the login card
            picLogo.Image = UserIcon.Create(200, Color.FromArgb(241, 245, 249), Color.FromArgb(36, 42, 56));
            this.Opacity = 0;                       // window fade-in (see LoginForm_Load)
            WireUpDesignExtras();
            this.SizeChanged += delegate { ApplyRoundedCorners(); };
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            ApplyRoundedCorners();

            _fadeTimer.Interval = 15;
            _fadeTimer.Tick += delegate
            {
                this.Opacity += 0.1;
                if (this.Opacity >= 1) _fadeTimer.Stop();
            };
            _fadeTimer.Start();

            StartSlideshow();
            txtUsername.Focus();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _slideTimer.Stop(); _fadeTimer.Stop();
            foreach (Bitmap b in _slides) b.Dispose();
            if (_composed != null) _composed.Dispose();
            base.OnFormClosed(e);
        }

        // ------------------------- look & feel -------------------------
        private void ApplyRoundedCorners()
        {
            int w = this.ClientSize.Width, h = this.ClientSize.Height, d = 48;   // d = corner diameter
            if (w <= d || h <= d) return;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(w - d, 0, d, d, 270, 90);
                path.AddArc(w - d, h - d, d, d, 0, 90);
                path.AddArc(0, h - d, d, d, 90, 90);
                path.CloseFigure();
                this.Region = new Region(path);
            }
        }

        private void WireUpDesignExtras()
        {
            // drag the window by the background, the titles and the logo
            Control[] dragHandles = { this, lblBadge, lblBrandTitle, lblBrandTagline, lblCarCaption, picLogo, lblWelcome, lblSub };
            foreach (Control c in dragHandles) c.MouseDown += DragWindow;

            // minimize / close buttons
            lblMin.Click += delegate { this.WindowState = FormWindowState.Minimized; };
            lblClose.Click += delegate { this.Close(); };
            lblMin.MouseEnter += delegate { lblMin.BackColor = Color.FromArgb(70, 255, 255, 255); };
            lblMin.MouseLeave += delegate { lblMin.BackColor = Color.Transparent; };
            lblClose.MouseEnter += delegate { lblClose.BackColor = Color.FromArgb(220, 38, 38); };
            lblClose.MouseLeave += delegate { lblClose.BackColor = Color.Transparent; };

            // the input boxes light up in blue while typing
            txtUsername.Enter += delegate { SetFocusStyle(cardUser, txtUsername, true); };
            txtUsername.Leave += delegate { SetFocusStyle(cardUser, txtUsername, false); };
            txtPassword.Enter += delegate { SetFocusStyle(cardPass, txtPassword, true); };
            txtPassword.Leave += delegate { SetFocusStyle(cardPass, txtPassword, false); };

            // clicking anywhere on the rounded box puts the cursor in the text box
            cardUser.Click += delegate { txtUsername.Focus(); };
            cardPass.Click += delegate { txtPassword.Focus(); };

            // hide the red error message as soon as the user types again
            txtUsername.TextChanged += delegate { lblError.Text = ""; };
            txtPassword.TextChanged += delegate { lblError.Text = ""; };
        }

        private void SetFocusStyle(RoundedPanel card, TextBox box, bool focused)
        {
            Color c = focused ? FieldFocus : FieldNormal;
            card.BackColor = c;
            box.BackColor = c;
        }

        private void DragWindow(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }

        // ------------------------- car slideshow -------------------------
        private void StartSlideshow()
        {
            int w = pnlCar.Width, h = pnlCar.Height;
            for (int i = 0; i < SlideFiles.Length; i++)
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Images", "Cars", SlideFiles[i] + ".png");
                if (!File.Exists(path)) continue;
                try
                {
                    using (Image src = Image.FromFile(path))
                    {
                        _slides.Add(MakeSlide(src, w, h));
                        _titles.Add(SlideTitles[i]);
                    }
                }
                catch { /* skip a photo that cannot be read */ }
            }

            if (_slides.Count == 0) { pnlCar.Visible = false; lblCarCaption.Visible = false; return; }

            picCar.Image = _slides[0];
            lblCarCaption.Text = _titles[0];
            if (_slides.Count < 2) return;

            _slideTimer.Interval = 40;
            _slideTimer.Tick += SlideTick;
            _slideTimer.Start();
        }

        /// <summary>Crops the photo (the right edge of the generated photos is blurry) and fills the box.</summary>
        private static Bitmap MakeSlide(Image src, int w, int h)
        {
            int cropW = (int)(src.Width * 0.90);
            float scale = Math.Max((float)w / cropW, (float)h / src.Height);
            int sw = (int)(w / scale), sh = (int)(h / scale);
            int sx = Math.Max(0, (cropW - sw) / 2), sy = Math.Max(0, (src.Height - sh) / 2);

            Bitmap b = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(src, new Rectangle(0, 0, w, h), sx, sy, sw, sh, GraphicsUnit.Pixel);
            }
            return b;
        }

        private void SlideTick(object sender, EventArgs e)
        {
            if (_progress >= 1f)
            {
                // holding the current photo for about 3 seconds
                _holdTicks++;
                if (_holdTicks < 75) return;
                _holdTicks = 0;
                _next = (_current + 1) % _slides.Count;
                _progress = 0f;
            }

            _progress = Math.Min(1f, _progress + 0.07f);
            Bitmap frame = new Bitmap(pnlCar.Width, pnlCar.Height);
            using (Graphics g = Graphics.FromImage(frame))
            {
                g.DrawImage(_slides[_current], 0, 0);
                ColorMatrix cm = new ColorMatrix();
                cm.Matrix33 = _progress;               // transparency of the next photo
                using (ImageAttributes ia = new ImageAttributes())
                {
                    ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                    g.DrawImage(_slides[_next], new Rectangle(0, 0, frame.Width, frame.Height),
                                0, 0, frame.Width, frame.Height, GraphicsUnit.Pixel, ia);
                }
            }

            picCar.Image = frame;
            if (_composed != null) _composed.Dispose();
            _composed = frame;

            if (_progress >= 0.5f) lblCarCaption.Text = _titles[_next];
            if (_progress >= 1f) { _current = _next; picCar.Image = _slides[_current]; }
        }

        // ------------------------- login logic -------------------------
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                lblError.Text = "Please enter your username and password.";
                (username == "" ? txtUsername : txtPassword).Focus();
                return;
            }

            try
            {
                // AuthService checks the HASH of the password, disabled accounts and the 5-attempt lock-out.
                string error;
                AppUser user = new AuthService().Login(username, password, out error);

                if (user != null)
                {
                    DashboardForm dashboard = new DashboardForm(this, user.Username);
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    txtPassword.Clear();
                    lblError.Text = error;
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                DatabaseHelper.ShowError(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            lblError.Text = "";
            txtUsername.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        /// <summary>Called by the Dashboard after Logout.</summary>
        public void ResetAndShow()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            lblError.Text = "";
            chkShowPassword.Checked = false;
            this.Show();
            txtUsername.Focus();
        }
    }
}
