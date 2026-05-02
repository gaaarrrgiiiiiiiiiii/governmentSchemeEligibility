using govermentProj.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace govermentProj.Forms
{
    public partial class CertificateForm : Form
    {
        private string schemeName, appliedDate;
        private Panel pnlCert;
        private Button btnPrint;

        public CertificateForm(string scheme, string date)
        {
            InitializeComponent(); 
            ThemeManager.ApplyTheme(this);

            schemeName = scheme;
            appliedDate = date;

            this.Text = "GovScheme - Certificate";
            this.Size = new Size(720, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            pnlCert = new Panel();
            btnPrint = new Button();

            // Panel setup (Certificate must remain white regardless of theme)
            pnlCert.Location = new Point(10, 10);
            pnlCert.Size = new Size(680, 480);
            pnlCert.BackColor = Color.White;
            pnlCert.Paint += PnlCert_Paint;

            // Button setup
            btnPrint.Text = "🖨 Print Certificate";
            btnPrint.Location = new Point(10, 510);
            btnPrint.Size = new Size(180, 40);
            btnPrint.BackColor = ThemeManager.AccentColor;
            btnPrint.ForeColor = Color.White;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnPrint.Cursor = Cursors.Hand;
            btnPrint.Tag = "IgnoreTheme";
            btnPrint.Click += (s, e) => PrintCertificate();

            this.Controls.Add(pnlCert);
            this.Controls.Add(btnPrint);
        }

        private void PnlCert_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (var pen = new Pen(Color.FromArgb(46, 160, 67), 6))
                g.DrawRectangle(pen, 12, 12, 656, 456);

            using (var pen = new Pen(Color.FromArgb(88, 166, 255), 2))
                g.DrawRectangle(pen, 20, 20, 640, 440);

            using (var brush = new SolidBrush(Color.FromArgb(46, 160, 67)))
                g.FillRectangle(brush, 12, 12, 656, 6);

            using (var brush = new SolidBrush(Color.FromArgb(46, 160, 67, 30)))
                g.FillEllipse(brush, 300, 34, 80, 80);

            using (var pen = new Pen(Color.FromArgb(46, 160, 67), 2))
                g.DrawEllipse(pen, 300, 34, 80, 80);

            using (var f = new Font("Segoe UI", 9, FontStyle.Bold))
            using (var b = new SolidBrush(Color.FromArgb(46, 160, 67)))
                g.DrawString("GOI", f, b, new PointF(326, 66));

            using (var f = new Font("Times New Roman", 11, FontStyle.Italic))
            using (var b = new SolidBrush(Color.FromArgb(80, 80, 80)))
                g.DrawString("Government of India — Ministry of Social Welfare", f, b, new RectangleF(40, 126, 600, 30), new StringFormat { Alignment = StringAlignment.Center });

            using (var f = new Font("Times New Roman", 26, FontStyle.Bold))
            using (var b = new SolidBrush(Color.FromArgb(30, 30, 30)))
                g.DrawString("Certificate of Approval", f, b, new RectangleF(40, 162, 600, 44), new StringFormat { Alignment = StringAlignment.Center });

            using (var pen = new Pen(Color.FromArgb(46, 160, 67), 1.5f))
                g.DrawLine(pen, 80, 214, 600, 214);

            using (var f = new Font("Georgia", 11))
            using (var b = new SolidBrush(Color.FromArgb(50, 50, 50)))
                g.DrawString("This is to certify that", f, b, new RectangleF(40, 228, 600, 26), new StringFormat { Alignment = StringAlignment.Center });

            using (var f = new Font("Times New Roman", 20, FontStyle.Bold | FontStyle.Italic))
            using (var b = new SolidBrush(Color.FromArgb(46, 160, 67)))
                g.DrawString(Program.CurrentUser.FullName, f, b, new RectangleF(40, 258, 600, 34), new StringFormat { Alignment = StringAlignment.Center });

            using (var pen = new Pen(Color.FromArgb(46, 160, 67), 1))
                g.DrawLine(pen, 180, 294, 500, 294);

            using (var f = new Font("Georgia", 11))
            using (var b = new SolidBrush(Color.FromArgb(50, 50, 50)))
                g.DrawString("has been successfully approved and enrolled under the scheme", f, b, new RectangleF(40, 300, 600, 26), new StringFormat { Alignment = StringAlignment.Center });

            using (var f = new Font("Times New Roman", 15, FontStyle.Bold))
            using (var b = new SolidBrush(Color.FromArgb(30, 80, 160)))
                g.DrawString($"\"{schemeName}\"", f, b, new RectangleF(40, 330, 600, 28), new StringFormat { Alignment = StringAlignment.Center });

            using (var f = new Font("Georgia", 10))
            using (var b = new SolidBrush(Color.FromArgb(100, 100, 100)))
                g.DrawString($"Date of Application: {appliedDate}    |    Certificate ID: CERT-{DateTime.Now.Year}-{Program.CurrentUser.Id:D4}", f, b, new RectangleF(40, 368, 600, 24), new StringFormat { Alignment = StringAlignment.Center });

            using (var pen = new Pen(Color.FromArgb(80, 80, 80), 1))
            {
                g.DrawLine(pen, 80, 430, 240, 430);
                g.DrawLine(pen, 440, 430, 600, 430);
            }

            using (var f = new Font("Georgia", 9))
            using (var b = new SolidBrush(Color.FromArgb(100, 100, 100)))
            {
                g.DrawString("Applicant Signature", f, b, new PointF(90, 436));
                g.DrawString("Authorized Signatory", f, b, new PointF(445, 436));
            }
        }

        private void PrintCertificate()
        {
            var pd = new PrintDocument();
            pd.PrintPage += (s, e) =>
            {
                var bmp = new Bitmap(pnlCert.Width, pnlCert.Height);
                pnlCert.DrawToBitmap(bmp, new Rectangle(0, 0, pnlCert.Width, pnlCert.Height));
                e.Graphics.DrawImage(bmp, e.MarginBounds);
            };

            var ppd = new PrintPreviewDialog { Document = pd, Width = 800, Height = 650 };
            ppd.ShowDialog();
        }
    }
}