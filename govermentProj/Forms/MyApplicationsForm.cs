using govermentProj;
using govermentProj.Database;
using govermentProj.Forms;
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace OfflineGovSchemeSystem.Forms
{
    public partial class MyApplicationsForm : Form
    {
        private DataGridView dgv;
        private Button btnRefresh, btnCertificate, btnWithdraw, btnExportPdf;
        private Label lblCount;

        public MyApplicationsForm()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
            LoadApplications();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Text = "GovScheme - My Applications";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeManager.BackgroundColor;

            var pnlTool = new Panel { Size = new Size(1100, 56), Dock = DockStyle.Top, BackColor = ThemeManager.PanelColor };
            this.Controls.Add(pnlTool);

            btnRefresh = new govermentProj.UI.RoundedButton { Text = "↺ Refresh", Location = new Point(20, 12), Size = new Size(100, 32), BackColor = ThemeManager.SecondaryPanelColor, ForeColor = Color.White, Font = new Font("Segoe UI", 8), Tag = "IgnoreTheme", BorderRadius = 15 };
            btnRefresh.Click += (s, e) => LoadApplications();
            
            btnCertificate = new govermentProj.UI.RoundedButton { Text = "🏅 View Certificate", Location = new Point(130, 12), Size = new Size(130, 32), BackColor = ThemeManager.AccentColor, ForeColor = Color.Black, Font = new Font("Segoe UI", 8, FontStyle.Bold), Tag = "IgnoreTheme", BorderRadius = 15 };
            btnCertificate.Click += BtnCertificate_Click;

            btnWithdraw = new govermentProj.UI.RoundedButton { Text = "❌ Withdraw", Location = new Point(270, 12), Size = new Size(100, 32), BackColor = Color.FromArgb(45, 20, 20), ForeColor = Color.FromArgb(239, 68, 68), Font = new Font("Segoe UI", 8, FontStyle.Bold), Tag = "IgnoreTheme", BorderRadius = 15 };
            btnWithdraw.Click += BtnWithdraw_Click;
            
            btnExportPdf = new govermentProj.UI.RoundedButton { Text = "📄 Export PDF", Location = new Point(390, 12), Size = new Size(110, 32), BackColor = ThemeManager.AccentColor, ForeColor = Color.Black, Font = new Font("Segoe UI", 8, FontStyle.Bold), Tag = "IgnoreTheme", BorderRadius = 15 };
            btnExportPdf.Click += BtnExportPdf_Click;

            pnlTool.Controls.AddRange(new Control[] { btnRefresh, btnCertificate, btnWithdraw, btnExportPdf });

            lblCount = new Label { Text = "Total Applications: 0", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = ThemeManager.SecondaryTextColor, AutoSize = true, Location = new Point(900, 20), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            pnlTool.Controls.Add(lblCount);

            dgv = new DataGridView
            {
                Location = new Point(20, 76),
                Size = new Size(1040, 552),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "id", HeaderText = "ID", Width = 50 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "scheme", HeaderText = "Scheme Name", Width = 300 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "category", HeaderText = "Category", Width = 150 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "status", HeaderText = "Status", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "applied", HeaderText = "Applied On", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "remarks", HeaderText = "Remarks" });
            
            this.Controls.Add(dgv);

            this.ResumeLayout(false);
        }

        private void LoadApplications()
        {
            dgv.Rows.Clear();
            var sql = @"SELECT a.id, s.name, s.category, a.status, a.applied_at, COALESCE(a.remarks,'---') as remarks
                        FROM applications a
                        JOIN schemes s ON a.scheme_id=s.id
                        WHERE a.user_id=@uid ORDER BY a.applied_at DESC";
            try
            {
                var dt = DBHelper.ExecuteQuery(sql, new[] { new NpgsqlParameter("@uid", Program.CurrentUser.Id) });
                foreach (DataRow row in dt.Rows)
                {
                    int ri = dgv.Rows.Add(row["id"], row["name"], row["category"], row["status"],
                        Convert.ToDateTime(row["applied_at"]).ToString("dd MMM yyyy"), row["remarks"]);
                    var status = row["status"].ToString();
                    dgv.Rows[ri].Cells["status"].Style.ForeColor =
                        status == "Approved" ? Color.SeaGreen :
                        status == "Rejected" ? Color.IndianRed :
                        status == "Pending" ? Color.Orange : ThemeManager.ForegroundColor;
                }
                lblCount.Text = $"Total Applications: {dt.Rows.Count}";
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void BtnCertificate_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Select an application."); return; }
            var status = dgv.SelectedRows[0].Cells["status"].Value.ToString();
            if (status != "Approved")
            {
                MessageBox.Show("Certificate available only for Approved applications.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            new CertificateForm(
                dgv.SelectedRows[0].Cells["scheme"].Value.ToString(),
                dgv.SelectedRows[0].Cells["applied"].Value.ToString()
            ).Show();
        }

        private void BtnExportPdf_Click(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("No applications to export.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF Documents (*.pdf)|*.pdf", FileName = "MyApplications.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var pd = new System.Drawing.Printing.PrintDocument())
                        {
                            pd.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                            pd.PrinterSettings.PrintToFile = true;
                            pd.PrinterSettings.PrintFileName = sfd.FileName;

                            int rowIndex = 0;
                            pd.PrintPage += (s, args) =>
                            {
                                Graphics g = args.Graphics;
                                Font fontTitle = new Font("Segoe UI", 16, FontStyle.Bold);
                                Font fontHeader = new Font("Segoe UI", 10, FontStyle.Bold);
                                Font fontBody = new Font("Segoe UI", 9);
                                Brush brush = Brushes.Black;

                                int y = 50;
                                g.DrawString("GovernS - My Applications", fontTitle, brush, 50, y);
                                y += 40;
                                
                                g.DrawString($"Exported On: {DateTime.Now.ToString("g")}", fontBody, brush, 50, y);
                                y += 30;

                                // Draw table header
                                int[] colX = { 50, 100, 350, 500, 620, 720 };
                                string[] headers = { "ID", "Scheme Name", "Category", "Status", "Applied On" };
                                for (int i = 0; i < headers.Length; i++)
                                {
                                    g.DrawString(headers[i], fontHeader, brush, colX[i], y);
                                }
                                y += 25;
                                g.DrawLine(Pens.Black, 50, y, 800, y);
                                y += 10;

                                // Draw rows
                                while (rowIndex < dgv.Rows.Count)
                                {
                                    DataGridViewRow row = dgv.Rows[rowIndex];
                                    g.DrawString(row.Cells["id"].Value?.ToString(), fontBody, brush, colX[0], y);
                                    
                                    string schemeName = row.Cells["scheme"].Value?.ToString() ?? "";
                                    if (schemeName.Length > 35) schemeName = schemeName.Substring(0, 32) + "...";
                                    g.DrawString(schemeName, fontBody, brush, colX[1], y);
                                    
                                    g.DrawString(row.Cells["category"].Value?.ToString(), fontBody, brush, colX[2], y);
                                    g.DrawString(row.Cells["status"].Value?.ToString(), fontBody, brush, colX[3], y);
                                    g.DrawString(row.Cells["applied"].Value?.ToString(), fontBody, brush, colX[4], y);
                                    
                                    y += 25;
                                    rowIndex++;
                                    
                                    if (y > args.PageBounds.Height - 100 && rowIndex < dgv.Rows.Count)
                                    {
                                        args.HasMorePages = true;
                                        return;
                                    }
                                }
                                args.HasMorePages = false;
                            };
                            pd.Print();
                        }
                        MessageBox.Show("PDF Exported Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error exporting PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnWithdraw_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Select an application."); return; }
            var id = dgv.SelectedRows[0].Cells["id"].Value.ToString();
            if (MessageBox.Show("Withdraw this application?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    DBHelper.ExecuteNonQuery("DELETE FROM applications WHERE id=@id", new[] { new NpgsqlParameter("@id", int.Parse(id)) });
                    LoadApplications();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private Button MakeBtn(string text, Point loc, Color bg)
        {
            var btn = new Button { Text = text, Location = loc, Size = new Size(100, 32), BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8), Cursor = Cursors.Hand, Tag="IgnoreTheme" };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}