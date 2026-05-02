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
        private Button btnRefresh, btnCertificate, btnWithdraw;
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

            btnRefresh = MakeBtn("↺ Refresh", new Point(20, 12), ThemeManager.SecondaryPanelColor);
            btnRefresh.Click += (s, e) => LoadApplications();
            
            btnCertificate = MakeBtn("🏅 View Certificate", new Point(130, 12), Color.SeaGreen);
            btnCertificate.Size = new Size(130, 32);
            btnCertificate.Click += BtnCertificate_Click;

            btnWithdraw = MakeBtn("❌ Withdraw", new Point(270, 12), Color.IndianRed);
            btnWithdraw.Click += BtnWithdraw_Click;
            
            pnlTool.Controls.AddRange(new Control[] { btnRefresh, btnCertificate, btnWithdraw });

            lblCount = new Label { Text = "Total Applications: 0", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = ThemeManager.SecondaryTextColor, AutoSize = true, Location = new Point(900, 20) };
            pnlTool.Controls.Add(lblCount);

            dgv = new DataGridView
            {
                Location = new Point(20, 76),
                Size = new Size(1040, 552),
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