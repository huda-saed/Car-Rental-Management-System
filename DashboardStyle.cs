using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    // The "modern look" of the Dashboard: sidebar, header, cards, banner, status colours and featured cars.
    // It is applied from DashboardForm_Load, so the Visual Studio Designer is not affected.
    public partial class DashboardForm
    {
        private string _userName = "Admin";
        private Panel _activeBar;
        private PictureBox _picAvatar;
        private Label _badge;
        private RoundedPanel _searchBox;
        private DataTable _featured;
        private Bitmap _bannerBmp;

        // auto-changing pictures (banner + featured cars)
        private Timer _rotateTimer;
        private Timer _fadeTimer;
        private string[] _carFiles = new string[0];
        private int _bannerIndex = 0;
        private readonly int[] _featIdx = { 0, 1 };      // which car each of the two featured boxes shows
        private int _featTurn = 0;                          // which box changes next (they take turns)
        private Timer _featTimer, _featFadeTimer;
        private readonly Bitmap[] _fFrom = new Bitmap[2];
        private readonly Bitmap[] _fTo = new Bitmap[2];
        private readonly int[] _fStep = new int[2];
        private int _fadeStep = 0;
        private Bitmap _fadeFrom, _fadeTo;
        private readonly Bitmap[] _featBmps = new Bitmap[2];

        private static readonly Color Navy = Color.FromArgb(15, 32, 68);

        private void ApplyModernStyle()
        {
            StyleSidebar();
            StyleHeader();
            StyleCards();

            dgvRecent.RowTemplate.Height = 36;
            dgvRecent.CellPainting += dgvRecent_CellPainting;

            // lighter, cleaner table look
            dgvRecent.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvRecent.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            dgvRecent.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dgvRecent.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dgvRecent.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgvRecent.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgvRecent.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            dgvRecent.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvRecent.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvRecent.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            dgvRecent.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);

            picBanner.SizeMode = PictureBoxSizeMode.Normal;
            picBanner.BackColor = Color.Transparent;
            picFeatured1.BackColor = Color.Transparent;
            picFeatured2.BackColor = Color.Transparent;
            picFeatured1.SizeMode = PictureBoxSizeMode.Normal;
            picFeatured2.SizeMode = PictureBoxSizeMode.Normal;
            lblShowcaseTitle.Text = "Featured Cars";
            lblBannerSub.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy") + "   •   Rent the perfect car for your journey";

            // every car photo in Images\Cars is used by the rotating banner
            try
            {
                string dir = Path.Combine(AppContext.BaseDirectory, "Images", "Cars");
                if (Directory.Exists(dir))
                {
                    _carFiles = Directory.GetFiles(dir, "*.png");
                    Array.Sort(_carFiles);
                }
            }
            catch { _carFiles = new string[0]; }

            pnlHome.Resize += delegate { LayoutHome(); };
            LayoutHome();

            // pictures change automatically every 5 seconds
            _rotateTimer = new Timer();
            _rotateTimer.Interval = 5000;
            _rotateTimer.Tick += RotateTimer_Tick;
            _rotateTimer.Start();

            _fadeTimer = new Timer();
            _fadeTimer.Interval = 30;
            _fadeTimer.Tick += FadeTimer_Tick;

            _featTimer = new Timer();
            _featTimer.Interval = 3500;
            _featTimer.Tick += FeatTimer_Tick;
            _featTimer.Start();

            _featFadeTimer = new Timer();
            _featFadeTimer.Interval = 30;
            _featFadeTimer.Tick += FeatFadeTimer_Tick;
        }

        private void RotateTimer_Tick(object sender, EventArgs e)
        {
            // only change the pictures while the Dashboard home page is really visible
            if (_activeChild != null || !Visible || WindowState == FormWindowState.Minimized) return;

            if (_carFiles.Length > 1)
            {
                _bannerIndex = (_bannerIndex + 1) % _carFiles.Length;
                StartBannerFade();
            }
        }

        // the two featured cars take turns: every 3.5 s ONE of them fades to another car
        private void FeatTimer_Tick(object sender, EventArgs e)
        {
            if (_activeChild != null || !Visible || WindowState == FormWindowState.Minimized) return;
            if (_featured == null || _featured.Rows.Count < 3) return;

            int n = _featured.Rows.Count;
            int i = _featTurn;
            _featTurn = 1 - _featTurn;

            int other = _featIdx[1 - i];
            int next = (_featIdx[i] + 1) % n;
            while (next == other || next == _featIdx[i]) next = (next + 1) % n;
            _featIdx[i] = next;
            StartFeatFade(i);
        }

        private void StopRotation()
        {
            if (_rotateTimer != null) _rotateTimer.Stop();
            if (_fadeTimer != null) _fadeTimer.Stop();
            if (_featTimer != null) _featTimer.Stop();
            if (_featFadeTimer != null) _featFadeTimer.Stop();
        }

        // ------------------------- sidebar -------------------------
        private void StyleSidebar()
        {
            lblLogo.Text = "🚗  Car Rental";
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblLogo.Size = new Size(200, 34);
            lblLogo.Location = new Point(18, 24);

            Label sub = new Label();
            sub.Text = "Management System";
            sub.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            sub.ForeColor = Color.FromArgb(125, 211, 252);
            sub.AutoSize = false;
            sub.Size = new Size(190, 22);
            sub.Location = new Point(22, 58);
            pnlSidebar.Controls.Add(sub);

            Panel line = new Panel();
            line.BackColor = Color.FromArgb(40, 64, 120);
            line.Location = new Point(20, 96);
            line.Size = new Size(180, 1);
            pnlSidebar.Controls.Add(line);

            foreach (Button b in _menuButtons)
            {
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(24, 0, 0, 0);
                b.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 55, 110);
            }
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.Padding = new Padding(24, 0, 0, 0);
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // the light-blue bar that shows which menu item is open
            _activeBar = new Panel();
            _activeBar.BackColor = Color.FromArgb(56, 189, 248);
            _activeBar.Width = 5;
            _activeBar.Visible = false;
            pnlSidebar.Controls.Add(_activeBar);

            // small profile box above "Logout"
            RoundedPanel profile = new RoundedPanel();
            profile.CornerRadius = 14;
            profile.BackColor = Color.FromArgb(25, 48, 98);
            profile.Location = new Point(12, 548);
            profile.Size = new Size(196, 62);
            profile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            PictureBox avatar = new PictureBox();
            avatar.Image = UserIcon.Create(96, Color.FromArgb(219, 234, 254), Color.FromArgb(30, 41, 59));
            avatar.SizeMode = PictureBoxSizeMode.Zoom;
            avatar.BackColor = Color.Transparent;
            avatar.Location = new Point(10, 11);
            avatar.Size = new Size(40, 40);

            Label name = new Label();
            name.Text = _userName;
            name.AutoSize = false;
            name.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            name.ForeColor = Color.White;
            name.BackColor = Color.Transparent;
            name.Location = new Point(58, 10);
            name.Size = new Size(132, 22);

            Label role = new Label();
            role.Text = _roleName;
            role.AutoSize = false;
            role.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            role.ForeColor = Color.FromArgb(148, 163, 184);
            role.BackColor = Color.Transparent;
            role.Location = new Point(58, 32);
            role.Size = new Size(132, 20);

            profile.Controls.Add(avatar);
            profile.Controls.Add(name);
            profile.Controls.Add(role);
            pnlSidebar.Controls.Add(profile);
        }

        /// <summary>Called by SetActiveButton: moves the blue bar next to the open menu item.</summary>
        private void MoveActiveBar(Button active)
        {
            if (_activeBar == null || active == null) return;
            _activeBar.SetBounds(0, active.Top, 5, active.Height);
            _activeBar.Visible = true;
            _activeBar.BringToFront();
        }

        // ------------------------- header -------------------------
        private void StyleHeader()
        {
            lblWelcome.Text = "Welcome Back, " + _displayName + "!";
            lblWelcome.Size = new Size(460, 36);

            lblUserInfo.Text = _userName;
            txtSearch.PlaceholderText = "Search bookings...";
            lblUserInfo.TextAlign = ContentAlignment.MiddleLeft;

            _picAvatar = new PictureBox();
            _picAvatar.Image = UserIcon.Create(72, Color.FromArgb(219, 234, 254), Color.FromArgb(30, 41, 59));
            _picAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            _picAvatar.Size = new Size(36, 36);
            pnlHome.Controls.Add(_picAvatar);

            // search box with rounded corners and a magnifier icon
            _searchBox = new RoundedPanel();
            _searchBox.CornerRadius = 14;
            _searchBox.BackColor = Color.White;
            _searchBox.Size = new Size(280, 40);
            Label glass = new Label();
            glass.Font = new Font("Segoe MDL2 Assets", 11F, FontStyle.Regular, GraphicsUnit.Point);
            glass.Text = "\uE721";
            glass.ForeColor = Color.FromArgb(100, 116, 139);
            glass.AutoSize = false;
            glass.TextAlign = ContentAlignment.MiddleCenter;
            glass.BackColor = Color.Transparent;
            glass.Location = new Point(8, 6);
            glass.Size = new Size(28, 28);
            pnlHome.Controls.Add(_searchBox);
            _searchBox.Controls.Add(glass);
            _searchBox.Controls.Add(txtSearch);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.BackColor = Color.White;
            txtSearch.Location = new Point(40, 10);
            txtSearch.Size = new Size(230, 22);
            _searchBox.Click += delegate { txtSearch.Focus(); };

            lblNotification.Cursor = Cursors.Hand;
            lblNotification.TextAlign = ContentAlignment.MiddleCenter;

            // red number on the bell = pending bookings
            _badge = new Label();
            _badge.AutoSize = false;
            _badge.Size = new Size(18, 18);
            _badge.BackColor = Color.FromArgb(239, 68, 68);
            _badge.ForeColor = Color.White;
            _badge.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            _badge.TextAlign = ContentAlignment.MiddleCenter;
            _badge.Visible = false;
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddEllipse(0, 0, 17, 17);
                _badge.Region = new Region(p);
            }
            _badge.Click += lblNotification_Click;
            pnlHome.Controls.Add(_badge);
            _badge.BringToFront();
        }

        private void UpdateHeaderExtras()
        {
            try
            {
                int pending = RemindersForm.Count();
                _badge.Text = pending > 9 ? "9+" : pending.ToString();
                _badge.Visible = pending > 0;
            }
            catch { _badge.Visible = false; }
        }

        // ------------------------- statistic cards -------------------------
        private void StyleCards()
        {
            AddCardLook(pnlCardCars, lblIcon_pnlCardCars, Color.FromArgb(37, 99, 235));
            AddCardLook(pnlCardCustomers, lblIcon_pnlCardCustomers, Color.FromArgb(22, 163, 74));
            AddCardLook(pnlCardBookings, lblIcon_pnlCardBookings, Color.FromArgb(234, 88, 12));
            AddCardLook(pnlCardRevenue, lblIcon_pnlCardRevenue, Color.FromArgb(124, 58, 237));
        }

        private void AddCardLook(RoundedPanel card, Label icon, Color accent)
        {
            icon.BackColor = Color.Transparent;
            bool hot = false;

            // hover effect: the border becomes the card colour
            EventHandler enter = delegate { if (!hot) { hot = true; card.Invalidate(true); } };
            EventHandler leave = delegate
            {
                if (card.ClientRectangle.Contains(card.PointToClient(Cursor.Position))) return;
                hot = false;
                card.Invalidate(true);
            };
            card.MouseEnter += enter;
            card.MouseLeave += leave;
            foreach (Control c in card.Controls)
            {
                c.MouseEnter += enter;
                c.MouseLeave += leave;
            }

            card.Paint += delegate (object s, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // coloured stripe on the left
                using (SolidBrush stripe = new SolidBrush(accent))
                    g.FillRectangle(stripe, 0, 0, 5, card.Height);

                // soft coloured square behind the icon
                Rectangle r = Rectangle.Inflate(icon.Bounds, 4, 4);
                using (GraphicsPath p = RoundedRect(r, 14))
                using (SolidBrush tint = new SolidBrush(Color.FromArgb(hot ? 56 : 32, accent)))
                    g.FillPath(tint, p);

                // border (coloured and thicker when the mouse is over the card)
                using (GraphicsPath border = RoundedRect(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 14))
                using (Pen pen = hot ? new Pen(accent, 2f) : new Pen(Color.FromArgb(226, 232, 240)))
                    g.DrawPath(pen, border);
            };
        }

        // ------------------------- recent bookings: coloured status -------------------------
        private void dgvRecent_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
            if (dgvRecent.Columns[e.ColumnIndex].Name != "Status") return;

            string text = Convert.ToString(e.Value);
            Color c;
            switch (text)
            {
                case "Confirmed": c = Color.FromArgb(22, 163, 74); break;
                case "Pending": c = Color.FromArgb(217, 119, 6); break;
                case "Completed": c = Color.FromArgb(37, 99, 235); break;
                case "Cancelled": c = Color.FromArgb(220, 38, 38); break;
                default: return;
            }

            bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
            e.PaintBackground(e.ClipBounds, selected);
            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);

            using (Font f = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point))
            {
                Size ts = TextRenderer.MeasureText(e.Graphics, text, f);
                int pw = ts.Width + 22, ph = 22;
                Rectangle pill = new Rectangle(e.CellBounds.X + 10, e.CellBounds.Y + (e.CellBounds.Height - ph) / 2, pw, ph);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath gp = RoundedRect(pill, 11))
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(30, c)))
                    e.Graphics.FillPath(bg, gp);
                TextRenderer.DrawText(e.Graphics, text, f, pill, c,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            }
            e.Handled = true;
        }

        // ------------------------- layout (works when the window is resized) -------------------------
        private void LayoutHome()
        {
            if (pnlHome == null || _searchBox == null) return;
            int W = pnlHome.ClientSize.Width, H = pnlHome.ClientSize.Height;
            if (W < 600 || H < 400) return;
            int m = 20, gap = 16;

            // header, right to left
            int right = W - m;
            lblUserInfo.SetBounds(right - 110, 16, 110, 28);
            _picAvatar.SetBounds(lblUserInfo.Left - 44, 12, 36, 36);
            lblNotification.SetBounds(_picAvatar.Left - 46, 12, 36, 36);
            _badge.SetBounds(lblNotification.Left + 20, 8, 18, 18);
            _searchBox.SetBounds(lblNotification.Left - 14 - 280, 10, 280, 40);

            // banner
            picBanner.SetBounds(m, 64, W - 2 * m, 150);
            ComposeBanner();

            // four cards
            int cw = (W - 2 * m - 3 * gap) / 4;
            RoundedPanel[] cards = { pnlCardCars, pnlCardCustomers, pnlCardBookings, pnlCardRevenue };
            for (int i = 0; i < cards.Length; i++)
                cards[i].SetBounds(m + i * (cw + gap), 232, cw, 90);

            // recent bookings (left) + featured cars (right)
            int top = 340;
            int avail = Math.Max(220, H - m - (top + 32));
            int gridW = (int)((W - 2 * m - gap) * 0.58);
            lblRecentTitle.SetBounds(m, top, 300, 26);
            dgvRecent.SetBounds(m, top + 32, gridW, avail);
            using (GraphicsPath gp = RoundedRect(new Rectangle(0, 0, dgvRecent.Width, dgvRecent.Height), 14))
                dgvRecent.Region = new Region(gp);

            int fx = m + gridW + gap, fw = W - m - fx;
            lblShowcaseTitle.SetBounds(fx, top, 300, 26);
            int ph = (avail - 12) / 2;
            picFeatured1.SetBounds(fx, top + 32, fw, ph);
            picFeatured2.SetBounds(fx, top + 32 + ph + 12, fw, ph);
            ComposeFeatured();
        }

        // ------------------------- banner (drawn by code so it fits any width) -------------------------
        private void SetBannerImage(Bitmap next)
        {
            Bitmap prev = _bannerBmp;       // only our own bitmaps are disposed, never the Designer's resource image
            picBanner.Image = next;
            _bannerBmp = next;
            if (prev != null && prev != next) prev.Dispose();
        }

        private void ComposeBanner()
        {
            int w = picBanner.Width, h = picBanner.Height;
            if (w < 50 || h < 50) return;

            // a resize cancels a running fade
            if (_fadeTimer != null) _fadeTimer.Stop();
            if (_fadeFrom != null) { _fadeFrom.Dispose(); _fadeFrom = null; }
            if (_fadeTo != null) { _fadeTo.Dispose(); _fadeTo = null; }

            SetBannerImage(BuildBanner(_bannerIndex));
        }

        private Bitmap BuildBanner(int index)
        {
            int w = picBanner.Width, h = picBanner.Height;

            Color c1 = Color.FromArgb(8, 18, 50), c2 = Color.FromArgb(37, 99, 235);
            Bitmap b = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(b))
            using (GraphicsPath clip = RoundedRect(new Rectangle(0, 0, w, h), 18))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SetClip(clip);

                using (LinearGradientBrush br = new LinearGradientBrush(new Rectangle(0, 0, w, h), c1, c2, 0f))
                    g.FillRectangle(br, 0, 0, w, h);

                Random rnd = new Random(11);
                for (int i = 0; i < 14; i++)
                {
                    int r = rnd.Next(14, 46), x = rnd.Next(0, w), y = rnd.Next(-10, h);
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(rnd.Next(14, 34), 255, 255, 255)))
                        g.FillEllipse(sb, x - r, y - r, 2 * r, 2 * r);
                }

                // car photo on the right side, fading into the blue
                string file = (_carFiles.Length > 0) ? _carFiles[index % _carFiles.Length] : @"Images\Cars\landcruiser.png";
                int pw = Math.Min(460, (int)(w * 0.46));
                using (Bitmap car = LoadCarPhoto(file, "SUV"))
                {
                    DrawCover(g, car, new Rectangle(w - pw, 0, pw, h));
                    float t = (float)(w - pw) / w;
                    Color under = Color.FromArgb(
                        (int)(c1.R + (c2.R - c1.R) * t), (int)(c1.G + (c2.G - c1.G) * t), (int)(c1.B + (c2.B - c1.B) * t));
                    Rectangle fade = new Rectangle(w - pw - 1, 0, (int)(pw * 0.45) + 1, h);
                    using (LinearGradientBrush fb = new LinearGradientBrush(fade, under, Color.FromArgb(0, under), 0f))
                        g.FillRectangle(fb, fade);
                }

                // small dots: which picture is showing now
                int n = Math.Min(_carFiles.Length, 8);
                if (n > 1)
                {
                    int active = index % n;
                    int x = 32, y = h - 24;
                    for (int i = 0; i < n; i++)
                    {
                        bool on = (i == active);
                        Rectangle dot = new Rectangle(x, y, on ? 24 : 8, 8);
                        using (GraphicsPath dp = RoundedRect(dot, 4))
                        using (SolidBrush db = new SolidBrush(on ? Color.White : Color.FromArgb(110, 255, 255, 255)))
                            g.FillPath(db, dp);
                        x += dot.Width + 6;
                    }
                }
            }
            return b;
        }

        // ------------------------- smooth change between two banner pictures -------------------------
        private void StartBannerFade()
        {
            int w = picBanner.Width, h = picBanner.Height;
            if (w < 50 || h < 50 || picBanner.Image == null) return;
            if (_fadeTimer.Enabled) return;

            _fadeFrom = new Bitmap(picBanner.Image);
            _fadeTo = BuildBanner(_bannerIndex);
            _fadeStep = 0;
            _fadeTimer.Start();
        }

        private void FadeTimer_Tick(object sender, EventArgs e)
        {
            if (_fadeFrom == null || _fadeTo == null) { _fadeTimer.Stop(); return; }

            const int steps = 10;
            _fadeStep++;

            if (_fadeStep >= steps)
            {
                _fadeTimer.Stop();
                Bitmap done = _fadeTo;
                Bitmap old = _fadeFrom;
                _fadeTo = null;
                _fadeFrom = null;
                SetBannerImage(done);       // the new picture is now owned by the PictureBox
                old.Dispose();
                return;
            }

            Bitmap frame = new Bitmap(_fadeFrom.Width, _fadeFrom.Height);
            using (Graphics g = Graphics.FromImage(frame))
            {
                g.DrawImageUnscaled(_fadeFrom, 0, 0);
                ColorMatrix cm = new ColorMatrix();
                cm.Matrix33 = (float)_fadeStep / steps;     // opacity of the new picture
                using (ImageAttributes ia = new ImageAttributes())
                {
                    ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                    g.DrawImage(_fadeTo, new Rectangle(0, 0, frame.Width, frame.Height),
                                0, 0, _fadeTo.Width, _fadeTo.Height, GraphicsUnit.Pixel, ia);
                }
            }
            SetBannerImage(frame);
        }

        // ------------------------- featured cars (real photos from the Cars table) -------------------------
        private void LoadFeatured()
        {
            try
            {
                _featured = DatabaseHelper.GetTable(
                    "SELECT ca.Make + ' ' + ca.Model AS CarName, cat.CategoryName AS Model, ca.DailyRate AS PricePerDay, ca.Status, " +
                    "ISNULL(ca.ImagePath, '') AS ImagePath FROM Cars ca INNER JOIN CarCategories cat ON cat.CategoryID = ca.CategoryID " +
                    "ORDER BY CASE WHEN ca.Status = 'Available' THEN 0 ELSE 1 END, ca.DailyRate DESC");
                ComposeFeatured();
            }
            catch { /* the featured pictures are only decoration */ }
        }

        private void CancelFeatFades()
        {
            if (_featFadeTimer != null) _featFadeTimer.Stop();
            for (int i = 0; i < 2; i++)
            {
                if (_fFrom[i] != null) { _fFrom[i].Dispose(); _fFrom[i] = null; }
                if (_fTo[i] != null) { _fTo[i].Dispose(); _fTo[i] = null; }
            }
        }

        private void SetFeatImage(int i, Bitmap next)
        {
            PictureBox[] boxes = { picFeatured1, picFeatured2 };
            Bitmap prev = _featBmps[i];
            boxes[i].Image = next;
            boxes[i].Visible = true;
            _featBmps[i] = next;
            if (prev != null && prev != next) prev.Dispose();
        }

        private void ComposeFeatured()
        {
            if (_featured == null) return;
            PictureBox[] boxes = { picFeatured1, picFeatured2 };
            CancelFeatFades();
            for (int i = 0; i < boxes.Length; i++)
            {
                if (_featured.Rows.Count == 0) { boxes[i].Visible = false; continue; }
                int w = boxes[i].Width, h = boxes[i].Height;
                if (w < 60 || h < 60) continue;
                SetFeatImage(i, BuildFeatured(_featured.Rows[_featIdx[i] % _featured.Rows.Count], w, h));
            }
        }

        private void StartFeatFade(int i)
        {
            PictureBox[] boxes = { picFeatured1, picFeatured2 };
            int w = boxes[i].Width, h = boxes[i].Height;
            if (w < 60 || h < 60 || boxes[i].Image == null || _fFrom[i] != null) return;

            _fFrom[i] = new Bitmap(boxes[i].Image);
            _fTo[i] = BuildFeatured(_featured.Rows[_featIdx[i] % _featured.Rows.Count], w, h);
            _fStep[i] = 0;
            _featFadeTimer.Start();
        }

        private void FeatFadeTimer_Tick(object sender, EventArgs e)
        {
            const int steps = 10;
            bool any = false;
            for (int i = 0; i < 2; i++)
            {
                if (_fFrom[i] == null || _fTo[i] == null) continue;
                any = true;
                _fStep[i]++;

                if (_fStep[i] >= steps)
                {
                    Bitmap done = _fTo[i], old = _fFrom[i];
                    _fTo[i] = null;
                    _fFrom[i] = null;
                    SetFeatImage(i, done);
                    old.Dispose();
                    continue;
                }

                Bitmap frame = new Bitmap(_fFrom[i].Width, _fFrom[i].Height);
                using (Graphics g = Graphics.FromImage(frame))
                {
                    g.DrawImageUnscaled(_fFrom[i], 0, 0);
                    ColorMatrix cm = new ColorMatrix();
                    cm.Matrix33 = (float)_fStep[i] / steps;
                    using (ImageAttributes ia = new ImageAttributes())
                    {
                        ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                        g.DrawImage(_fTo[i], new Rectangle(0, 0, frame.Width, frame.Height),
                                    0, 0, _fTo[i].Width, _fTo[i].Height, GraphicsUnit.Pixel, ia);
                    }
                }
                SetFeatImage(i, frame);
            }
            if (!any) _featFadeTimer.Stop();
        }

        /// <summary>Draws one featured-car card (photo, name, price, status).</summary>
        private Bitmap BuildFeatured(DataRow r, int w, int h)
        {
            string status = Convert.ToString(r["Status"]);
            Bitmap b = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(b))
            using (GraphicsPath clip = RoundedRect(new Rectangle(0, 0, w, h), 18))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                g.SetClip(clip);

                using (Bitmap car = LoadCarPhoto(Convert.ToString(r["ImagePath"]), Convert.ToString(r["Model"])))
                    DrawCover(g, car, new Rectangle(0, 0, w, h));

                // dark strip at the bottom with the name and the price
                Rectangle strip = new Rectangle(0, h - 74, w, 74);
                using (LinearGradientBrush sb = new LinearGradientBrush(strip, Color.FromArgb(0, 5, 12, 35), Color.FromArgb(215, 5, 12, 35), 90f))
                    g.FillRectangle(sb, strip);
                using (Font f1 = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point))
                using (Font f2 = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point))
                using (Font f3 = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point))
                using (SolidBrush priceBrush = new SolidBrush(Color.FromArgb(125, 211, 252)))
                using (StringFormat far = new StringFormat { Alignment = StringAlignment.Far })
                {
                    g.DrawString(Convert.ToString(r["CarName"]), f1, Brushes.White, 14, h - 36);
                    g.DrawString("$" + Convert.ToDecimal(r["PricePerDay"]).ToString("N0") + " / day", f2,
                                 priceBrush, new RectangleF(0, h - 35, w - 14, 26), far);

                    // status pill (top-left)
                    Color pc = status == "Available" ? Color.FromArgb(22, 163, 74)
                             : status == "Rented" ? Color.FromArgb(217, 119, 6) : Color.FromArgb(100, 116, 139);
                    SizeF sz = g.MeasureString(status, f3);
                    Rectangle pill = new Rectangle(12, 12, (int)sz.Width + 18, 24);
                    using (GraphicsPath pp = RoundedRect(pill, 12))
                    using (SolidBrush pb = new SolidBrush(pc))
                        g.FillPath(pb, pp);
                    g.DrawString(status, f3, Brushes.White, pill.X + 9, pill.Y + 4);
                }
            }
            return b;
        }

        // ------------------------- small helpers -------------------------
        private static GraphicsPath RoundedRect(Rectangle r, int radius)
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

        /// <summary>Draws the photo so that it fills the rectangle (the blurry right edge of the photos is cut off).</summary>
        private static void DrawCover(Graphics g, Image src, Rectangle dest)
        {
            int cropW = (int)(src.Width * 0.90);
            float scale = Math.Max((float)dest.Width / cropW, (float)dest.Height / src.Height);
            int sw = Math.Max(1, (int)(dest.Width / scale)), sh = Math.Max(1, (int)(dest.Height / scale));
            int sx = Math.Max(0, (cropW - sw) / 2), sy = Math.Max(0, (src.Height - sh) / 2);
            g.DrawImage(src, dest, sx, sy, sw, sh, GraphicsUnit.Pixel);
        }

        private static Bitmap LoadCarPhoto(string path, string model)
        {
            if (!string.IsNullOrEmpty(path))
            {
                string full = Path.IsPathRooted(path) ? path : Path.Combine(AppContext.BaseDirectory, path);
                if (File.Exists(full))
                {
                    try
                    {
                        using (Image temp = Image.FromFile(full)) return new Bitmap(temp);
                    }
                    catch { }
                }
            }
            string m = (model ?? "").ToLowerInvariant();
            Bitmap res = (m.Contains("suv") || m.Contains("pickup")) ? Properties.Resources.CarSuv
                       : m.Contains("sport") ? Properties.Resources.CarSport : Properties.Resources.CarSedan;
            return new Bitmap(res);
        }
    }
}
