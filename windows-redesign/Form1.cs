using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace m
{
    public partial class frmCalc : Form
    {
        private Label lblHeader;
        private Label lblSubtitle;
        private Label lblCardTitle;
        private Label lblKatbiTitle;
        private Label lblAmaliTitle;
        private Label lblResultTitle;
        private Panel emblemPanel;
        private RoundedPanel inputCard;
        private RoundedPanel resultCard;

        public frmCalc()
        {
            InitializeComponent();
            BuildModernInterface();
        }

        private void BuildModernInterface()
        {
            SuspendLayout();
            Controls.Clear();

            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            UpdateStyles();
            DoubleBuffered = true;

            Text = "محاسبه نمرات هنرستان";
            ClientSize = new Size(300, 400);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(224, 240, 255);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
            Font = new Font("Tahoma", 10F);
            KeyPreview = true;

            emblemPanel = new Panel();
            emblemPanel.Location = new Point(65, 4);
            emblemPanel.Size = new Size(78, 72);
            emblemPanel.BackColor = Color.Transparent;
            emblemPanel.Paint += DrawEmblem;
            Controls.Add(emblemPanel);

            lblHeader = MakeLabel("محاسبه نمرات", 24F, FontStyle.Bold, Color.FromArgb(25, 76, 142));
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.SetBounds(0, 76, 350, 38);
            Controls.Add(lblHeader);

            lblSubtitle = MakeLabel("سامانه محاسبه نمرات دروس کاردانش", 10F, FontStyle.Regular, Color.FromArgb(75, 105, 140));
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitle.SetBounds(0, 111, 350, 24);
            Controls.Add(lblSubtitle);

            inputCard = new RoundedPanel();
            inputCard.BackColor = Color.White;
            inputCard.CornerRadius = 22;
            inputCard.SetBounds(10, 140, 330, 190);
            Controls.Add(inputCard);

            lblCardTitle = MakeLabel("ورود نمرات", 15F, FontStyle.Bold, Color.FromArgb(35, 75, 125));
            lblCardTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblCardTitle.SetBounds(5, 7, 320, 28);
            inputCard.Controls.Add(lblCardTitle);

            lblKatbiTitle = MakeLabel("نمره کتبی", 11F, FontStyle.Bold, Color.FromArgb(55, 75, 100));
            lblKatbiTitle.TextAlign = ContentAlignment.MiddleRight;
            lblKatbiTitle.SetBounds(175, 47, 125, 26);
            inputCard.Controls.Add(lblKatbiTitle);

            txtkatbi.Font = new Font("Tahoma", 13F, FontStyle.Regular);
            txtkatbi.TextAlign = HorizontalAlignment.Center;
            txtkatbi.BorderStyle = BorderStyle.FixedSingle;
            txtkatbi.BackColor = Color.FromArgb(247, 250, 255);
            txtkatbi.ForeColor = Color.FromArgb(30, 55, 85);
            txtkatbi.SetBounds(20, 45, 130, 30);
            txtkatbi.MaxLength = 3;
            txtkatbi.Leave -= txtkatbi_Leave;
            txtkatbi.KeyPress += NumericTextBox_KeyPress;
            inputCard.Controls.Add(txtkatbi);

            lblAmaliTitle = MakeLabel("نمره عملی", 11F, FontStyle.Bold, Color.FromArgb(55, 75, 100));
            lblAmaliTitle.TextAlign = ContentAlignment.MiddleRight;
            lblAmaliTitle.SetBounds(175, 91, 125, 26);
            inputCard.Controls.Add(lblAmaliTitle);

            txtAmali.Font = new Font("Tahoma", 13F, FontStyle.Regular);
            txtAmali.TextAlign = HorizontalAlignment.Center;
            txtAmali.BorderStyle = BorderStyle.FixedSingle;
            txtAmali.BackColor = Color.FromArgb(247, 250, 255);
            txtAmali.ForeColor = Color.FromArgb(30, 55, 85);
            txtAmali.SetBounds(20, 89, 130, 30);
            txtAmali.MaxLength = 3;
            txtAmali.Leave -= txtAmali_Leave;
            txtAmali.KeyPress += NumericTextBox_KeyPress;
            inputCard.Controls.Add(txtAmali);

            btnProcess.Text = "محاسبه نمره";
            btnProcess.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            btnProcess.FlatStyle = FlatStyle.Flat;
            btnProcess.FlatAppearance.BorderSize = 0;
            btnProcess.BackColor = Color.FromArgb(35, 112, 205);
            btnProcess.ForeColor = Color.White;
            btnProcess.Cursor = Cursors.Hand;
            btnProcess.SetBounds(65, 137, 200, 40);
            btnProcess.Click -= btnProcess_Click;
            btnProcess.Click += btnProcess_Click;
            inputCard.Controls.Add(btnProcess);

            resultCard = new RoundedPanel();
            resultCard.BackColor = Color.FromArgb(255, 248, 225);
            resultCard.CornerRadius = 20;
            resultCard.SetBounds(10, 340, 330, 92);
            Controls.Add(resultCard);

            lblResultTitle = MakeLabel("نتیجه محاسبه", 11F, FontStyle.Bold, Color.FromArgb(130, 94, 20));
            lblResultTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblResultTitle.SetBounds(10, 4, 310, 22);
            resultCard.Controls.Add(lblResultTitle);

            txtResult.Font = new Font("Tahoma", 18F, FontStyle.Bold);
            txtResult.TextAlign = HorizontalAlignment.Center;
            txtResult.BorderStyle = BorderStyle.None;
            txtResult.BackColor = resultCard.BackColor;
            txtResult.ForeColor = Color.FromArgb(145, 102, 20);
            txtResult.SetBounds(85, 27, 160, 34);
            txtResult.ReadOnly = true;
            txtResult.TabStop = false;
            resultCard.Controls.Add(txtResult);

            lblResult.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            lblResult.ForeColor = Color.FromArgb(110, 80, 20);
            lblResult.SetBounds(10, 61, 310, 24);
            resultCard.Controls.Add(lblResult);

            label3 = MakeLabel("طراح: علی‌اکبر احمدی", 9F, FontStyle.Regular, Color.FromArgb(95, 120, 150));
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label3.SetBounds(10, 438, 330, 22);
            Controls.Add(label3);

            AcceptButton = btnProcess;
            KeyPress += frmCalc_KeyPress;
            ResumeLayout(false);
        }

        private Label MakeLabel(string text, float size, FontStyle style, Color color)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Tahoma", size, style),
                ForeColor = color,
                BackColor = Color.Transparent,
                AutoSize = false
            };
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Rectangle bounds = ClientRectangle;

            // همیشه ابتدا کل پس‌زمینه را با رنگ پایه پاک کن تا بعد از Restore
            // هیچ بخش رنگ‌نشده‌ای به صورت مشکی باقی نماند.
            e.Graphics.Clear(Color.FromArgb(224, 240, 255));

            if (bounds.Width < 2 || bounds.Height < 2)
                return;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                bounds,
                Color.FromArgb(239, 247, 255),
                Color.FromArgb(202, 225, 250),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, bounds);
            }
        }

        private void DrawEmblem(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.ScaleTransform(0.65f, 0.65f);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush blue = new SolidBrush(Color.FromArgb(38, 111, 190)))
            using (SolidBrush gold = new SolidBrush(Color.FromArgb(224, 170, 54)))
            using (Pen wheat = new Pen(Color.FromArgb(191, 145, 48), 3))
            {
                g.FillEllipse(new SolidBrush(Color.FromArgb(255, 255, 255)), 8, 4, 104, 104);
                Point[] cap = { new Point(25, 38), new Point(60, 22), new Point(95, 38), new Point(60, 53) };
                g.FillPolygon(blue, cap);
                g.FillRectangle(blue, 43, 46, 34, 8);
                g.DrawLine(new Pen(Color.FromArgb(38, 111, 190), 3), 91, 39, 91, 58);
                g.FillEllipse(gold, 87, 56, 8, 8);
                g.FillRectangle(gold, 43, 69, 34, 20);
                g.DrawLine(wheat, 29, 88, 42, 57);
                g.DrawLine(wheat, 29, 88, 19, 75);
                g.DrawLine(wheat, 34, 76, 20, 68);
                g.DrawLine(wheat, 38, 67, 27, 57);
                g.DrawLine(wheat, 91, 88, 78, 57);
                g.DrawLine(wheat, 91, 88, 101, 75);
                g.DrawLine(wheat, 86, 76, 100, 68);
                g.DrawLine(wheat, 82, 67, 93, 57);
            }
        }

        private string NormalizeDigits(string value)
        {
            return value.Replace('۰', '0').Replace('۱', '1').Replace('۲', '2')
                .Replace('۳', '3').Replace('۴', '4').Replace('۵', '5')
                .Replace('۶', '6').Replace('۷', '7').Replace('۸', '8')
                .Replace('۹', '9').Replace('٠', '0').Replace('١', '1')
                .Replace('٢', '2').Replace('٣', '3').Replace('٤', '4')
                .Replace('٥', '5').Replace('٦', '6').Replace('٧', '7')
                .Replace('٨', '8').Replace('٩', '9');
        }

        private void NumericTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (!char.IsDigit(e.KeyChar) &&
                "۰۱۲۳۴۵۶۷۸۹٠١٢٣٤٥٦٧٨٩".IndexOf(e.KeyChar) < 0)
                e.Handled = true;
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            int katbi, amali;
            string written = NormalizeDigits(txtkatbi.Text.Trim());
            string practical = NormalizeDigits(txtAmali.Text.Trim());

            if (!int.TryParse(written, out katbi) || katbi < 0 || katbi > 100)
            {
                ShowInputError("لطفاً نمره کتبی را از ۰ تا ۱۰۰ وارد کنید");
                txtkatbi.Focus();
                return;
            }
            if (!int.TryParse(practical, out amali) || amali < 0 || amali > 100)
            {
                ShowInputError("لطفاً نمره عملی را از ۰ تا ۱۰۰ وارد کنید");
                txtAmali.Focus();
                return;
            }

            double result = (katbi * 0.25 + amali * 0.75) / 5;
            if (result >= 14 && katbi >= 50 && amali >= 70)
            {
                txtResult.Text = result.ToString("0.##", CultureInfo.InvariantCulture);
                lblResult.Text = "قبول";
                lblResult.ForeColor = Color.FromArgb(34, 130, 75);
            }
            else
            {
                txtResult.Text = "92";
                lblResult.Text = "مردود";
                lblResult.ForeColor = Color.FromArgb(190, 55, 55);
            }

            txtkatbi.Clear();
            txtAmali.Clear();
            txtkatbi.Focus();
        }

        private void ShowInputError(string message)
        {
            txtResult.Clear();
            lblResult.Text = message;
            lblResult.ForeColor = Color.FromArgb(190, 55, 55);
        }

        private void frmCalc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                SelectNextControl(ActiveControl, true, true, true, true);
            }
        }

        private void txtkatbi_Leave(object sender, EventArgs e) { }
        private void txtAmali_Leave(object sender, EventArgs e) { }
    }

    internal class RoundedPanel : Panel
    {
        public int CornerRadius { get; set; }

        public RoundedPanel()
        {
            CornerRadius = 18;
            Resize += delegate
            {
                Rectangle bounds = ClientRectangle;
                if (bounds.Width < 2 || bounds.Height < 2)
                {
                    Region = null;
                    return;
                }

                using (GraphicsPath path = CreatePath(bounds, CornerRadius))
                    Region = new Region(path);
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Rectangle bounds = ClientRectangle;
            if (bounds.Width < 2 || bounds.Height < 2)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = CreatePath(bounds, CornerRadius))
            using (SolidBrush brush = new SolidBrush(BackColor))
                e.Graphics.FillPath(brush, path);
        }

        private static GraphicsPath CreatePath(Rectangle bounds, int radius)
        {
            int safeRadius = Math.Max(1, Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2));
            int d = safeRadius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
