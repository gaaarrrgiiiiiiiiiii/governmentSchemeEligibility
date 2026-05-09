using govermentProj;
using govermentProj.Database;
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace OfflineGovSchemeSystem.Forms
{
    public partial class SchemeBrowserForm : Form
    {
        private DataGridView dgvSchemes;
        private TextBox txtSearch;
        private ComboBox cmbCategory;
        private Button btnSearch, btnApply, btnRefresh;
        private TextBox txtDetails;
        private Panel pnlDetail;

        public SchemeBrowserForm()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
            LoadSchemes();
        }

        private void InitializeComponent()
        {
            this.Text = "GovScheme - Browse Schemes";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeManager.BackgroundColor;

            var pnlFilter = new Panel { Size = new Size(1100, 56), Dock = DockStyle.Top, BackColor = ThemeManager.PanelColor };
            this.Controls.Add(pnlFilter);

            pnlFilter.Controls.Add(new Label { Text = "Search:", Font = new Font("Segoe UI", 9), ForeColor = ThemeManager.SecondaryTextColor, AutoSize = true, Location = new Point(16, 18) });

            txtSearch = new TextBox { Size = new Size(280, 30), Location = new Point(72, 13), BackColor = ThemeManager.BackgroundColor, ForeColor = ThemeManager.ForegroundColor, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10) };
            pnlFilter.Controls.Add(txtSearch);

            pnlFilter.Controls.Add(new Label { Text = "Category:", Font = new Font("Segoe UI", 9), ForeColor = ThemeManager.SecondaryTextColor, AutoSize = true, Location = new Point(370, 18) });

            cmbCategory = new ComboBox { Size = new Size(160, 30), Location = new Point(436, 13), BackColor = ThemeManager.BackgroundColor, ForeColor = ThemeManager.ForegroundColor, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbCategory.Items.AddRange(new[] { "All", "Agriculture", "Health", "Housing", "Education", "Women & Child", "Business", "Pension", "Employment" });
            cmbCategory.SelectedIndex = 0;
            pnlFilter.Controls.Add(cmbCategory);

            btnSearch = MakeButton("🔍 Search", new Point(730, 13), new Size(110, 32), ThemeManager.AccentColor);
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Click += (s, e) => LoadSchemes();
            pnlFilter.Controls.Add(btnSearch);

            btnRefresh = MakeButton("↺ Refresh", new Point(850, 13), new Size(110, 32), ThemeManager.SecondaryPanelColor);
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Click += (s, e) => { txtSearch.Text = ""; cmbCategory.SelectedIndex = 0; LoadSchemes(); };
            pnlFilter.Controls.Add(btnRefresh);

            btnApply = MakeButton("✅ Apply", new Point(970, 13), new Size(110, 32), Color.SeaGreen);
            btnApply.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnApply.Click += BtnApply_Click;
            pnlFilter.Controls.Add(btnApply);

            dgvSchemes = new DataGridView { Location = new Point(20, 76), Size = new Size(640, 604), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoGenerateColumns = false };
            dgvSchemes.Columns.Add(new DataGridViewTextBoxColumn { Name = "id", HeaderText = "ID", Width = 40, DataPropertyName = "id" });
            dgvSchemes.Columns.Add(new DataGridViewTextBoxColumn { Name = "name", HeaderText = "Scheme Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, DataPropertyName = "name" });
            dgvSchemes.Columns.Add(new DataGridViewTextBoxColumn { Name = "category", HeaderText = "Category", Width = 100, DataPropertyName = "category" });
            dgvSchemes.Columns.Add(new DataGridViewTextBoxColumn { Name = "benefits", HeaderText = "Benefits", Width = 120, DataPropertyName = "benefits" });
            dgvSchemes.Columns.Add(new DataGridViewTextBoxColumn { Name = "application_deadline", HeaderText = "Deadline", Width = 100, DataPropertyName = "application_deadline" });
            dgvSchemes.SelectionChanged += DgvSchemes_SelectionChanged;
            this.Controls.Add(dgvSchemes);

            pnlDetail = new Panel { Size = new Size(400, 604), Location = new Point(680, 76), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right, BackColor = ThemeManager.PanelColor };
            this.Controls.Add(pnlDetail);
            pnlDetail.Controls.Add(new Label { Text = "Scheme Details", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = ThemeManager.ForegroundColor, AutoSize = true, Location = new Point(20, 20) });

            txtDetails = new TextBox
            {
                Text = "Select a scheme to view details.",
                Font = new Font("Segoe UI", 9),
                ForeColor = ThemeManager.ForegroundColor,
                BackColor = ThemeManager.PanelColor,
                Size = new Size(360, 510),
                Location = new Point(20, 54),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BorderStyle = BorderStyle.None
            };
            pnlDetail.Controls.Add(txtDetails);
        }

        private void LoadSchemes()
        {
            var sql = "SELECT id, name, category, benefits, application_deadline::text FROM schemes WHERE active=true";
            var paramList = new System.Collections.Generic.List<NpgsqlParameter>();

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                sql += " AND (LOWER(name) LIKE @q OR LOWER(description) LIKE @q)";
                paramList.Add(new NpgsqlParameter("@q", "%" + txtSearch.Text.ToLower() + "%"));
            }
            if (cmbCategory.SelectedItem.ToString() != "All")
            {
                sql += " AND category=@cat";
                paramList.Add(new NpgsqlParameter("@cat", cmbCategory.SelectedItem.ToString()));
            }
            try
            {
                var dt = DBHelper.ExecuteQuery(sql, paramList.ToArray());
                dgvSchemes.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void DgvSchemes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSchemes.SelectedRows.Count == 0) return;
            var idStr = dgvSchemes.SelectedRows[0].Cells["id"].Value.ToString();
            if (string.IsNullOrEmpty(idStr)) return;
            
            try
            {
                int id = int.Parse(idStr);
                var dt = DBHelper.ExecuteQuery("SELECT * FROM schemes WHERE id=@id", new[] { new NpgsqlParameter("@id", id) });
                if (dt.Rows.Count == 0) return;
                var r = dt.Rows[0];
                
                txtDetails.Text =
                    $"Name: {r["name"]}\r\n" +
                    $"Type: {r["scheme_type"]}  |  Category: {r["category"]}\r\n" +
                    $"Sponsoring Body: {r["sponsoring_body"]}\r\n" +
                    $"Ministry: {r["ministry"]}\r\n\r\n" +
                    $"Description:\r\n{r["description"]}\r\n\r\n" +
                    $"Benefits: {r["benefits"]}\r\n" +
                    $"Income Limit: ₹{r["income_limit"]}\r\n" +
                    $"Age: {r["age_min"]}–{r["age_max"]} yrs\r\n" +
                    $"Gender: {r["gender"]}  |  Caste: {r["caste"]}  |  State: {r["state"]}\r\n\r\n" +
                    $"Application Start: {r["application_start"]}\r\n" +
                    $"Application Deadline: {r["application_deadline"]}\r\n" +
                    $"Duration: {r["duration"]}\r\n" +
                    $"Disbursement Mode: {r["disbursement_mode"]}\r\n" +
                    $"Renewal Required: {r["renewal_required"]}\r\n" +
                    $"Max Applicants: {r["max_applicants"]}\r\n\r\n" +
                    $"How To Apply:\r\n{r["how_to_apply"]}\r\n\r\n" +
                    $"Documents Required:\r\n{r["documents_required"]}\r\n\r\n" +
                    $"Official Website: {r["official_website"]}\r\n" +
                    $"Helpline: {r["helpline"]}";

                // Record Scheme View
                DBHelper.ExecuteNonQuery("INSERT INTO scheme_views (user_id, scheme_id) VALUES (@u, @s)",
                    new[] { new NpgsqlParameter("@u", Program.CurrentUser.Id), new NpgsqlParameter("@s", id) });
            }
            catch { }
        }

        private void BtnApply_Click(object sender, EventArgs e)
        {
            if (dgvSchemes.SelectedRows.Count == 0) { MessageBox.Show("Select a scheme first."); return; }
            var schemeId = (int)dgvSchemes.SelectedRows[0].Cells["id"].Value;
            var schemeName = dgvSchemes.SelectedRows[0].Cells["name"].Value.ToString();
            var confirm = MessageBox.Show($"Apply for:\n{schemeName}?", "Confirm Application", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
            try
            {
                var chk = DBHelper.ExecuteScalar("SELECT COUNT(*) FROM applications WHERE user_id=@u AND scheme_id=@s",
                    new[] { new NpgsqlParameter("@u", Program.CurrentUser.Id), new NpgsqlParameter("@s", schemeId) });
                if (Convert.ToInt32(chk) > 0) { MessageBox.Show("You have already applied for this scheme."); return; }

                DBHelper.ExecuteNonQuery("INSERT INTO applications (user_id, scheme_id, status) VALUES (@u, @s, 'Pending')",
                    new[] { new NpgsqlParameter("@u", Program.CurrentUser.Id), new NpgsqlParameter("@s", schemeId) });
                MessageBox.Show("Application submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private Button MakeButton(string text, Point loc, Size size, Color bg)
        {
            var btn = new Button { Text = text, Location = loc, Size = size, BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Cursor = Cursors.Hand, Tag="IgnoreTheme" };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}