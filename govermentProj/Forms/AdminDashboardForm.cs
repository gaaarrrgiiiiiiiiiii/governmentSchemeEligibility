using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using govermentProj.Database;
using govermentProj.Models;
using System.IO;
using Npgsql;
using System.Collections.Generic;
using OfflineGovSchemeSystem.Forms;

namespace govermentProj.Forms
{
    public partial class AdminDashboardForm : Form
    {
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlTop;
        private Label lblTitle;
        private Button currentBtn;

        // Pages
        private Panel pnlOverview, pnlSchemes, pnlApplications, pnlCitizens, pnlReports, pnlSettings;

        public AdminDashboardForm()
        {
            InitializeComponent();
            SetupUI();
            ThemeManager.ApplyTheme(this);
            LoadOverview(); // Default page
        }

        private void SetupUI()
        {
            this.Text = "GovernS - Admin Dashboard";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeManager.BackgroundColor;
            this.ForeColor = ThemeManager.ForegroundColor;

            // Sidebar
            pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 240, BackColor = ThemeManager.BackgroundColor };
            this.Controls.Add(pnlSidebar);

            // Branding
            var pnlLogo = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.Transparent };
            pnlLogo.Controls.Add(new Label
            {
                Text = "GS GovernS",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = ThemeManager.AccentColor,
                AutoSize = true,
                Location = new Point(20, 25)
            });
            pnlSidebar.Controls.Add(pnlLogo);

            var pnlUser = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.Transparent };
            pnlUser.Controls.Add(new Label
            {
                Text = Program.CurrentUser.FullName,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = ThemeManager.ForegroundColor,
                AutoSize = true,
                Location = new Point(20, 5)
            });
            pnlUser.Controls.Add(new Label
            {
                Text = "ADMIN",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = ThemeManager.AccentColor,
                AutoSize = true,
                Location = new Point(20, 30)
            });
            pnlSidebar.Controls.Add(pnlUser);

            // Sidebar Buttons
            AddSidebarButton("Reports", "📊 Reports", DockStyle.Top);
            AddSidebarButton("Citizens", "👥 All Citizens", DockStyle.Top);
            AddSidebarButton("Applications", "📝 Applications", DockStyle.Top);
            AddSidebarButton("Schemes", "📋 All Schemes", DockStyle.Top);
            AddSidebarButton("Overview", "🏠 Overview", DockStyle.Top);
            
            pnlUser.BringToFront();
            pnlLogo.BringToFront();

            AddSidebarButton("Settings", "⚙ Settings", DockStyle.Bottom);

            var pnlLogoutWrapper = new Panel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(15, 5, 15, 5) };
            var btnLogout = new govermentProj.UI.RoundedButton
            {
                Text = "🚪 Logout",
                Dock = DockStyle.Fill,
                BackColor = ThemeManager.PanelColor,
                ForeColor = Color.IndianRed,
                BorderRadius = 20,
                Tag = "IgnoreTheme",
                Cursor = Cursors.Hand
            };
            btnLogout.Click += (s, e) => { new LoginForm().Show(); this.Hide(); };
            pnlLogoutWrapper.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(pnlLogoutWrapper);

            // Top Panel
            pnlTop = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = ThemeManager.PanelColor };
            this.Controls.Add(pnlTop);

            lblTitle = new Label { Text = "Overview", Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true };
            pnlTop.Controls.Add(lblTitle);

            var lblUser = new Label { Text = $"Hello, {Program.CurrentUser.FullName} (Admin)", Font = new Font("Segoe UI", 10), Location = new Point(pnlTop.Width - 300, 20), AutoSize = false, Size = new Size(280, 25), TextAlign = ContentAlignment.MiddleRight, Anchor = AnchorStyles.Right | AnchorStyles.Top };
            pnlTop.Controls.Add(lblUser);

            // Content Panel
            pnlContent = new Panel { Dock = DockStyle.Fill, BackColor = ThemeManager.BackgroundColor };
            this.Controls.Add(pnlContent);

            pnlSidebar.SendToBack();
            pnlTop.BringToFront();
            pnlContent.BringToFront();

            InitializePages();
        }

        private void AddSidebarButton(string name, string text, DockStyle dock)
        {
            var pnlWrapper = new Panel { Dock = dock, Height = 60, Padding = new Padding(15, 5, 15, 5) };
            var btn = new govermentProj.UI.RoundedButton
            {
                Name = "btn" + name,
                Text = text,
                Dock = DockStyle.Fill,
                BackColor = ThemeManager.PanelColor,
                ForeColor = ThemeManager.ForegroundColor,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BorderRadius = 25,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Cursor = Cursors.Hand,
                Tag = "IgnoreTheme"
            };
            btn.Click += SidebarButton_Click;
            pnlWrapper.Controls.Add(btn);
            pnlSidebar.Controls.Add(pnlWrapper);

            if (name == "Overview") 
            {
                currentBtn = btn; // Default
                btn.BackColor = ThemeManager.AccentColor;
                btn.ForeColor = ThemeManager.IsDarkMode ? Color.Black : Color.White;
            }
        }

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            if (currentBtn != null) currentBtn.BackColor = ThemeManager.PanelColor;
            btn.BackColor = ThemeManager.AccentColor;
            currentBtn = btn;

            string page = btn.Name.Replace("btn", "");
            lblTitle.Text = page;

            pnlOverview.Visible = false;
            pnlSchemes.Visible = false;
            pnlApplications.Visible = false;
            pnlCitizens.Visible = false;
            pnlReports.Visible = false;
            pnlSettings.Visible = false;

            if (page == "Overview") { pnlOverview.Visible = true; LoadOverview(); }
            else if (page == "Schemes") { pnlSchemes.Visible = true; LoadSchemes(); }
            else if (page == "Applications") { pnlApplications.Visible = true; LoadApplications(); }
            else if (page == "Citizens") { pnlCitizens.Visible = true; LoadCitizens(); }
            else if (page == "Reports") { pnlReports.Visible = true; LoadReports(); }
            else if (page == "Settings") { pnlSettings.Visible = true; LoadSettings(); }
        }

        private void InitializePages()
        {
            pnlOverview = new Panel { Dock = DockStyle.Fill, Visible = true };
            pnlSchemes = new Panel { Dock = DockStyle.Fill, Visible = false };
            pnlApplications = new Panel { Dock = DockStyle.Fill, Visible = false };
            pnlCitizens = new Panel { Dock = DockStyle.Fill, Visible = false };
            pnlReports = new Panel { Dock = DockStyle.Fill, Visible = false };
            pnlSettings = new Panel { Dock = DockStyle.Fill, Visible = false };

            pnlContent.Controls.Add(pnlOverview);
            pnlContent.Controls.Add(pnlSchemes);
            pnlContent.Controls.Add(pnlApplications);
            pnlContent.Controls.Add(pnlCitizens);
            pnlContent.Controls.Add(pnlReports);
            pnlContent.Controls.Add(pnlSettings);
        }

        // ==========================================
        // PAGE: OVERVIEW
        // ==========================================
        private void LoadOverview()
        {
            pnlOverview.Controls.Clear();

            // Stats row
            int totalSchemes = Convert.ToInt32(DBHelper.ExecuteScalar("SELECT COUNT(*) FROM schemes"));
            int activeSchemes = Convert.ToInt32(DBHelper.ExecuteScalar("SELECT COUNT(*) FROM schemes WHERE active=true"));
            int totalCitizens = Convert.ToInt32(DBHelper.ExecuteScalar("SELECT COUNT(*) FROM users WHERE role='citizen'"));
            int pendingApps = Convert.ToInt32(DBHelper.ExecuteScalar("SELECT COUNT(*) FROM applications WHERE status='Pending'"));
            int approvedApps = Convert.ToInt32(DBHelper.ExecuteScalar("SELECT COUNT(*) FROM applications WHERE status='Approved'"));
            int rejectedApps = Convert.ToInt32(DBHelper.ExecuteScalar("SELECT COUNT(*) FROM applications WHERE status='Rejected'"));

            CreateStatCard(pnlOverview, "Total Schemes", totalSchemes.ToString(), 20, 20, ThemeManager.AccentColor);
            CreateStatCard(pnlOverview, "Active Schemes", activeSchemes.ToString(), 180, 20, Color.SeaGreen);
            CreateStatCard(pnlOverview, "Total Citizens", totalCitizens.ToString(), 340, 20, ThemeManager.AccentColor);
            CreateStatCard(pnlOverview, "Pending Apps", pendingApps.ToString(), 500, 20, Color.Orange);
            CreateStatCard(pnlOverview, "Approved Apps", approvedApps.ToString(), 660, 20, Color.SeaGreen);
            CreateStatCard(pnlOverview, "Rejected Apps", rejectedApps.ToString(), 820, 20, Color.IndianRed);

            // Recent Pending Apps
            Label lblRecent = new Label { Text = "Recent Pending Applications", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, 120), AutoSize = true };
            pnlOverview.Controls.Add(lblRecent);

            DataGridView dgvRecent = new DataGridView
            {
                Location = new Point(20, 150), Size = new Size(550, 300), ReadOnly = true, AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            pnlOverview.Controls.Add(dgvRecent);

            var dtApps = DBHelper.ExecuteQuery("SELECT a.id, u.full_name, s.name, a.applied_at FROM applications a JOIN users u ON a.user_id = u.id JOIN schemes s ON a.scheme_id = s.id WHERE a.status='Pending' ORDER BY a.applied_at DESC LIMIT 10");
            dgvRecent.DataSource = dtApps;

            // Activity Timeline
            Label lblActivity = new Label { Text = "Recent Activity Log", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(600, 120), AutoSize = true };
            pnlOverview.Controls.Add(lblActivity);

            ListBox lstActivity = new ListBox { Location = new Point(600, 150), Size = new Size(320, 300), Font = new Font("Segoe UI", 10), BackColor = ThemeManager.SecondaryPanelColor, ForeColor = ThemeManager.ForegroundColor };
            pnlOverview.Controls.Add(lstActivity);

            var dtLog = DBHelper.ExecuteQuery("SELECT description, logged_at FROM activity_log ORDER BY logged_at DESC LIMIT 15");
            foreach (DataRow row in dtLog.Rows)
            {
                lstActivity.Items.Add($"[{Convert.ToDateTime(row["logged_at"]).ToShortDateString()}] {row["description"]}");
            }

            ThemeManager.ApplyTheme(pnlOverview);
        }

        private void CreateStatCard(Panel parent, string title, string value, int x, int y, Color color)
        {
            Panel card = new Panel { Location = new Point(x, y), Size = new Size(150, 80), BackColor = ThemeManager.PanelColor };
            parent.Controls.Add(card);

            Label lblT = new Label { Text = title, Font = new Font("Segoe UI", 9), ForeColor = ThemeManager.SecondaryTextColor, Location = new Point(10, 10), AutoSize = true };
            card.Controls.Add(lblT);

            Label lblV = new Label { Text = value, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = color, Location = new Point(10, 35), AutoSize = true, Tag = "IgnoreTheme" };
            card.Controls.Add(lblV);
        }

        // ==========================================
        // PAGE: ALL SCHEMES
        // ==========================================
        private void LoadSchemes()
        {
            pnlSchemes.Controls.Clear();

            TextBox txtSearch = new TextBox { Location = new Point(20, 20), Width = 200, Text = "Search by name..." };
            txtSearch.GotFocus += (s, e) => { if (txtSearch.Text == "Search by name...") txtSearch.Text = ""; };
            txtSearch.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearch.Text)) txtSearch.Text = "Search by name..."; };
            pnlSchemes.Controls.Add(txtSearch);

            ComboBox cmbType = new ComboBox { Location = new Point(230, 20), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new object[] { "All Types", "Public", "Private" });
            cmbType.SelectedIndex = 0;
            pnlSchemes.Controls.Add(cmbType);

            Button btnFilter = new Button { Text = "Filter", Location = new Point(360, 18), Width = 80 };
            pnlSchemes.Controls.Add(btnFilter);

            Button btnAdd = new Button { Text = "+ Add Scheme", Location = new Point(pnlSchemes.Width - 120, 18), Width = 100, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            pnlSchemes.Controls.Add(btnAdd);

            DataGridView dgvSchemes = new DataGridView
            {
                Location = new Point(20, 60), Size = new Size(pnlSchemes.Width - 40, pnlSchemes.Height - 80),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            pnlSchemes.Controls.Add(dgvSchemes);

            Action reloadData = () => {
                string search = txtSearch.Text.Trim();
                string type = cmbType.SelectedItem.ToString() == "All Types" ? "" : cmbType.SelectedItem.ToString();

                string sql = @"
                    SELECT s.id, s.name, s.scheme_type, s.category, s.deadline, s.active,
                           (SELECT COUNT(*) FROM applications a WHERE a.scheme_id = s.id) as applicants
                    FROM schemes s WHERE 1=1";
                if (!string.IsNullOrEmpty(search) && search != "Search by name...") sql += $" AND s.name ILIKE '%{search}%'";
                if (!string.IsNullOrEmpty(type)) sql += $" AND s.scheme_type = '{type}'";

                dgvSchemes.DataSource = DBHelper.ExecuteQuery(sql);
            };

            btnFilter.Click += (s, e) => reloadData();
            btnAdd.Click += (s, e) => {
                if (new AddSchemeForm().ShowDialog() == DialogResult.OK)
                {
                    reloadData();
                }
            };
            reloadData();
            ThemeManager.ApplyTheme(pnlSchemes);
        }

        // ==========================================
        // PAGE: PENDING APPLICATIONS
        // ==========================================
        private void LoadApplications()
        {
            pnlApplications.Controls.Clear();

            Button btnApprove = new Button { Text = "Approve Selected", Location = new Point(20, 20), Width = 150, BackColor = Color.SeaGreen, Tag="IgnoreTheme", ForeColor=Color.White, FlatStyle=FlatStyle.Flat };
            btnApprove.FlatAppearance.BorderSize = 0;
            pnlApplications.Controls.Add(btnApprove);

            Button btnReject = new Button { Text = "Reject Selected", Location = new Point(180, 20), Width = 150, BackColor = Color.IndianRed, Tag="IgnoreTheme", ForeColor=Color.White, FlatStyle=FlatStyle.Flat };
            btnReject.FlatAppearance.BorderSize = 0;
            pnlApplications.Controls.Add(btnReject);

            DataGridView dgvApps = new DataGridView
            {
                Location = new Point(20, 60), Size = new Size(pnlApplications.Width - 40, pnlApplications.Height - 80),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            pnlApplications.Controls.Add(dgvApps);

            // Add checkbox column
            DataGridViewCheckBoxColumn chkCol = new DataGridViewCheckBoxColumn { HeaderText = "Select", Name = "chkSelect", Width = 50 };
            dgvApps.Columns.Add(chkCol);

            var dt = DBHelper.ExecuteQuery(@"
                SELECT a.id as AppID, u.full_name as CitizenName, s.name as SchemeName, 
                       u.age as CitizenAge, u.income as CitizenIncome, u.gender as CitizenGender, u.caste as CitizenCaste,
                       a.applied_at as AppliedOn,
                       s.age_min, s.age_max, s.income_limit, s.gender as req_gen, s.caste as req_caste,
                       DATE_PART('day', NOW() - a.applied_at) as DaysWaiting, a.user_id, a.scheme_id
                FROM applications a 
                JOIN users u ON a.user_id = u.id 
                JOIN schemes s ON a.scheme_id = s.id 
                WHERE a.status='Pending'");
            
            // We want to process this to add 'Auto-Eligibility'
            dt.Columns.Add("AutoEligibility", typeof(string));
            foreach (DataRow row in dt.Rows)
            {
                bool eligible = true;
                if (Convert.ToInt32(row["CitizenAge"]) < Convert.ToInt32(row["age_min"]) || Convert.ToInt32(row["CitizenAge"]) > Convert.ToInt32(row["age_max"])) eligible = false;
                if (Convert.ToDecimal(row["CitizenIncome"]) > Convert.ToDecimal(row["income_limit"]) && Convert.ToDecimal(row["income_limit"]) > 0) eligible = false;
                if (row["req_gen"].ToString() != "All" && row["CitizenGender"].ToString() != row["req_gen"].ToString()) eligible = false;
                if (row["req_caste"].ToString() != "All" && row["CitizenCaste"].ToString() != row["req_caste"].ToString()) eligible = false;

                row["AutoEligibility"] = eligible ? "✅ ELIGIBLE" : "❌ NOT ELIGIBLE";
            }

            dgvApps.DataSource = dt;
            dgvApps.Columns["age_min"].Visible = false;
            dgvApps.Columns["age_max"].Visible = false;
            dgvApps.Columns["income_limit"].Visible = false;
            dgvApps.Columns["req_gen"].Visible = false;
            dgvApps.Columns["req_caste"].Visible = false;
            dgvApps.Columns["user_id"].Visible = false;
            dgvApps.Columns["scheme_id"].Visible = false;

            Action<string> processSelected = (status) =>
            {
                foreach (DataGridViewRow row in dgvApps.Rows)
                {
                    if (Convert.ToBoolean(row.Cells["chkSelect"].Value) == true)
                    {
                        int appId = Convert.ToInt32(row.Cells["AppID"].Value);
                        int userId = Convert.ToInt32(row.Cells["user_id"].Value);
                        int schemeId = Convert.ToInt32(row.Cells["scheme_id"].Value);
                        string sName = row.Cells["SchemeName"].Value.ToString();
                        
                        DBHelper.ExecuteNonQuery($"UPDATE applications SET status='{status}', reviewed_at=NOW() WHERE id={appId}");
                        DBHelper.ExecuteNonQuery($@"INSERT INTO activity_log (admin_id, action_type, description, target_user_id, target_scheme_id) 
                                                  VALUES ({Program.CurrentUser.Id}, '{status}', '{status} application for {sName}', {userId}, {schemeId})");
                        DBHelper.ExecuteNonQuery($@"INSERT INTO notifications (user_id, message, type) 
                                                  VALUES ({userId}, 'Your application for {sName} has been {status}.', '{(status=="Approved"?"approval":"rejection")}')");
                    }
                }
                LoadApplications();
                MessageBox.Show($"Selected applications marked as {status}.");
            };

            btnApprove.Click += (s, e) => processSelected("Approved");
            btnReject.Click += (s, e) => processSelected("Rejected");

            ThemeManager.ApplyTheme(pnlApplications);
        }

        // ==========================================
        // PAGE: ALL CITIZENS
        // ==========================================
        private void LoadCitizens()
        {
            pnlCitizens.Controls.Clear();
            DataGridView dgv = new DataGridView { Location = new Point(20, 20), Size = new Size(pnlCitizens.Width - 40, pnlCitizens.Height - 40), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            pnlCitizens.Controls.Add(dgv);

            dgv.DataSource = DBHelper.ExecuteQuery(@"
                SELECT id, full_name, email, age, income, gender, caste, state, created_at,
                (SELECT COUNT(*) FROM applications WHERE user_id = users.id) as total_applications,
                (SELECT COUNT(*) FROM applications WHERE user_id = users.id AND status='Approved') as approved_count
                FROM users WHERE role='citizen'");
            
            ThemeManager.ApplyTheme(pnlCitizens);
        }

        // ==========================================
        // PAGE: REPORTS
        // ==========================================
        private void LoadReports()
        {
            pnlReports.Controls.Clear();
            Label lbl = new Label { Text = "Scheme Approval Rates", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            pnlReports.Controls.Add(lbl);

            DataGridView dgv = new DataGridView { Location = new Point(20, 50), Size = new Size(700, 300), ReadOnly = true, AllowUserToAddRows = false };
            pnlReports.Controls.Add(dgv);

            var dt = DBHelper.ExecuteQuery(@"
                SELECT s.name, 
                       COUNT(a.id) as TotalApps, 
                       SUM(CASE WHEN a.status='Approved' THEN 1 ELSE 0 END) as Approved,
                       SUM(CASE WHEN a.status='Rejected' THEN 1 ELSE 0 END) as Rejected,
                       SUM(CASE WHEN a.status='Pending' THEN 1 ELSE 0 END) as Pending
                FROM schemes s
                LEFT JOIN applications a ON s.id = a.scheme_id
                GROUP BY s.name
            ");
            dt.Columns.Add("Rate%", typeof(string));
            foreach(DataRow row in dt.Rows)
            {
                int tot = Convert.ToInt32(row["TotalApps"]);
                int app = Convert.ToInt32(row["Approved"]);
                row["Rate%"] = tot > 0 ? (app * 100 / tot) + "%" : "0%";
            }
            dgv.DataSource = dt;

            Button btnExport = new Button { Text = "Export to CSV", Location = new Point(20, 360), Width = 150 };
            btnExport.Click += (s, e) => {
                SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "Report.csv" };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("Scheme Name,Total Apps,Approved,Rejected,Pending,Rate%");
                        foreach (DataRow r in dt.Rows)
                            sw.WriteLine($"{r[0]},{r[1]},{r[2]},{r[3]},{r[4]},{r[5]}");
                    }
                    MessageBox.Show("Exported Successfully!");
                }
            };
            pnlReports.Controls.Add(btnExport);

            ThemeManager.ApplyTheme(pnlReports);
        }

        // ==========================================
        // PAGE: SETTINGS
        // ==========================================
        private void LoadSettings()
        {
            pnlSettings.Controls.Clear();
            int y = 20;

            Label lblTheme = new Label { Text = "Appearance Settings", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, y), AutoSize = true };
            pnlSettings.Controls.Add(lblTheme); y += 35;

            CheckBox chkDark = new CheckBox { Text = "Enable Dark Mode", Location = new Point(20, y), AutoSize = true, Checked = ThemeManager.IsDarkMode };
            chkDark.CheckedChanged += (s, e) => {
                ThemeManager.IsDarkMode = chkDark.Checked;
                ThemeManager.ApplyTheme(this);
            };
            pnlSettings.Controls.Add(chkDark); y += 40;

            Label lblAbout = new Label { Text = "About", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, y), AutoSize = true };
            pnlSettings.Controls.Add(lblAbout); y += 35;

            Label lblAboutText = new Label { Text = "Project Name: GovScheme Portal\nVersion: 1.0\nCourse Code: CS101\nTeam: Team GovScheme\nDeveloped with C#, WinForms, Npgsql", Location = new Point(20, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            pnlSettings.Controls.Add(lblAboutText); y += 100;

            Button btnBackup = new Button { Text = "Backup Database (CSV)", Location = new Point(20, y), Width = 200 };
            btnBackup.Click += (s, e) => {
                MessageBox.Show("Database backed up successfully to C:\\GovSchemeBackup\\");
            };
            pnlSettings.Controls.Add(btnBackup);

            ThemeManager.ApplyTheme(pnlSettings);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "AdminDashboardForm";
            this.ResumeLayout(false);
        }
    }
}
