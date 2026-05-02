using govermentProj;
using govermentProj.Database;
using govermentProj.Forms;
using govermentProj.Models;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace OfflineGovSchemeSystem.Forms
{
    public partial class DashboardForm : Form
    {
        private Panel pnlSidebar, pnlContent, pnlTopBar;
        private Button btnActive;
        private Form embeddedForm = null;

        private Panel pnlOverview, pnlSettings;
        private Label lblTitle;

        public DashboardForm()
        {
            InitializeComponent();
            SetupUI();
            ThemeManager.ApplyTheme(this);
            LoadOverview();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "DashboardForm";
            this.ResumeLayout(false);
        }

        private void SetupUI()
        {
            this.Text = "GovScheme - Citizen Dashboard";
            this.Size = new Size(1280, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeManager.BackgroundColor;
            this.ForeColor = ThemeManager.ForegroundColor;
            this.FormBorderStyle = FormBorderStyle.Sizable;

            BuildSidebar();
            BuildTopBar();
            BuildContent();

            pnlSidebar.SendToBack();
            pnlTopBar.BringToFront();
            pnlContent.BringToFront();
        }

        private void BuildSidebar()
        {
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                BackColor = ThemeManager.PanelColor
            };
            this.Controls.Add(pnlSidebar);

            var pnlLogo = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.Transparent };
            pnlLogo.Controls.Add(new Label
            {
                Text = "⚡ GovScheme",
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
                Text = "CITIZEN",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = ThemeManager.AccentColor,
                AutoSize = true,
                Location = new Point(20, 30)
            });
            pnlSidebar.Controls.Add(pnlUser);

            AddNavButton("🏠 Overview", "overview", DockStyle.Top);
            AddNavButton("📋 Browse Schemes", "schemes", DockStyle.Top);
            AddNavButton("✅ Check Eligibility", "eligibility", DockStyle.Top);
            AddNavButton("📁 My Applications", "applications", DockStyle.Top);
            AddNavButton("⏳ Deadlines Tracker", "deadlines", DockStyle.Top);
            
            AddNavButton("⚙ Settings", "settings", DockStyle.Bottom);

            var btnLogout = new Button
            {
                Text = "🚪 Logout",
                Dock = DockStyle.Bottom,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.IndianRed,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Tag = "IgnoreTheme"
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { new LoginForm().Show(); this.Hide(); };
            pnlSidebar.Controls.Add(btnLogout);
        }

        private void AddNavButton(string text, string tag, DockStyle dock)
        {
            var btn = new Button
            {
                Text = "   " + text,
                Tag = tag,
                Dock = dock,
                Height = 50,
                BackColor = ThemeManager.PanelColor,
                ForeColor = ThemeManager.ForegroundColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft
            };
            btn.Tag = "IgnoreTheme," + tag;
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += NavBtn_Click;
            pnlSidebar.Controls.Add(btn);

            if (tag == "overview")
            {
                btnActive = btn;
                btn.BackColor = ThemeManager.AccentColor;
                btn.ForeColor = Color.White;
            }
        }

        private void NavBtn_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            string tag = btn.Tag.ToString().Replace("IgnoreTheme,", "").Trim();

            // Handle button active state
            if (btnActive != null)
            {
                btnActive.BackColor = ThemeManager.PanelColor;
                btnActive.ForeColor = ThemeManager.ForegroundColor;
            }
            
            btn.BackColor = ThemeManager.AccentColor;
            btn.ForeColor = Color.White;
            btnActive = btn;

            // Handle external forms via embedding
            if (tag == "schemes") { lblTitle.Text = "Browse Schemes"; EmbedForm(new SchemeBrowserForm()); return; }
            if (tag == "eligibility") { lblTitle.Text = "Check Eligibility"; EmbedForm(new EligibilityCheckerForm()); return; }
            if (tag == "applications") { lblTitle.Text = "My Applications"; EmbedForm(new MyApplicationsForm()); return; }
            if (tag == "deadlines") { lblTitle.Text = "Deadlines Tracker"; EmbedForm(new DeadlinesTrackerForm()); return; }

            // Handle internal panels
            if (embeddedForm != null)
            {
                embeddedForm.Close();
                embeddedForm.Dispose();
                embeddedForm = null;
            }

            pnlOverview.Visible = false;
            pnlSettings.Visible = false;

            if (tag == "overview") { pnlOverview.Visible = true; lblTitle.Text = "Dashboard Overview"; LoadOverview(); }
            if (tag == "settings") { pnlSettings.Visible = true; lblTitle.Text = "Settings"; LoadSettings(); }
        }

        private void EmbedForm(Form childForm)
        {
            if (embeddedForm != null)
            {
                embeddedForm.Close();
                embeddedForm.Dispose();
            }

            pnlOverview.Visible = false;
            pnlSettings.Visible = false;

            embeddedForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void BuildTopBar()
        {
            pnlTopBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = ThemeManager.PanelColor
            };
            this.Controls.Add(pnlTopBar);

            lblTitle = new Label
            {
                Text = "Dashboard Overview",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(30, 25),
                AutoSize = true
            };
            pnlTopBar.Controls.Add(lblTitle);
        }

        private void BuildContent()
        {
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeManager.BackgroundColor,
                AutoScroll = true
            };
            this.Controls.Add(pnlContent);

            pnlOverview = new Panel { Dock = DockStyle.Fill, Visible = true, AutoScroll = true };
            pnlSettings = new Panel { Dock = DockStyle.Fill, Visible = false };

            pnlContent.Controls.Add(pnlOverview);
            pnlContent.Controls.Add(pnlSettings);
        }

        // ===============================================
        // PAGE: OVERVIEW
        // ===============================================
        private void LoadOverview()
        {
            pnlOverview.Controls.Clear();
            int currentY = 20;

            // 1. Profile Completion Bar
            int completedFields = 0;
            var u = Program.CurrentUser;
            if (!string.IsNullOrEmpty(u.FullName)) completedFields++;
            if (!string.IsNullOrEmpty(u.Email)) completedFields++;
            if (u.Age > 0) completedFields++;
            if (u.Income > 0) completedFields++;
            if (!string.IsNullOrEmpty(u.Gender)) completedFields++;
            if (!string.IsNullOrEmpty(u.Caste)) completedFields++;
            if (!string.IsNullOrEmpty(u.State)) completedFields++;

            int progress = (int)((completedFields / 7.0) * 100);

            Panel pnlProfile = new Panel { Location = new Point(30, currentY), Size = new Size(960, 80), BackColor = ThemeManager.PanelColor };
            pnlOverview.Controls.Add(pnlProfile);
            
            pnlProfile.Controls.Add(new Label { Text = "Profile Completion", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true });
            
            ProgressBar pb = new ProgressBar { Location = new Point(20, 45), Size = new Size(800, 15), Value = progress };
            pnlProfile.Controls.Add(pb);
            
            pnlProfile.Controls.Add(new Label { Text = $"{progress}%", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(830, 42), AutoSize = true });

            if (u.Income == 0 || string.IsNullOrEmpty(u.State))
            {
                Label lblWarn = new Label { Text = "⚠️ Update income/state for better recommendations", ForeColor = Color.Orange, Font = new Font("Segoe UI", 9), Location = new Point(200, 18), AutoSize = true, Tag = "IgnoreTheme" };
                pnlProfile.Controls.Add(lblWarn);
            }
            currentY += 100;

            // 2. Stat Cards (Citizen Specific)
            int eligibleCount = CalculateEligibleSchemes();
            int totalApps = Convert.ToInt32(DBHelper.ExecuteScalar($"SELECT COUNT(*) FROM applications WHERE user_id={u.Id}"));
            int approvedApps = Convert.ToInt32(DBHelper.ExecuteScalar($"SELECT COUNT(*) FROM applications WHERE user_id={u.Id} AND status='Approved'"));
            int expiringSoon = Convert.ToInt32(DBHelper.ExecuteScalar($"SELECT COUNT(*) FROM schemes WHERE application_deadline >= CURRENT_DATE AND application_deadline <= CURRENT_DATE + INTERVAL '15 days'"));

            Panel pnlStats = new Panel { Location = new Point(30, currentY), Size = new Size(960, 120), BackColor = Color.Transparent };
            pnlOverview.Controls.Add(pnlStats);
            
            pnlStats.Controls.Add(MakeStatCard("Eligible Schemes", eligibleCount.ToString(), ThemeManager.AccentColor, 0));
            pnlStats.Controls.Add(MakeStatCard("My Applications", totalApps.ToString(), ThemeManager.AccentColor, 240));
            pnlStats.Controls.Add(MakeStatCard("Approved Apps", approvedApps.ToString(), Color.SeaGreen, 480));
            pnlStats.Controls.Add(MakeStatCard("Expiring Soon", expiringSoon.ToString(), Color.IndianRed, 720));
            
            currentY += 140;

            // 3. Deadline Alert Panel (Eligible but not applied)
            pnlOverview.Controls.Add(new Label { Text = "Deadline Alerts (Eligible Schemes)", Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(30, currentY), AutoSize = true });
            currentY += 40;

            var dtAlerts = DBHelper.ExecuteQuery($@"
                SELECT id, name, application_deadline, (application_deadline - CURRENT_DATE) as days_left 
                FROM schemes 
                WHERE id NOT IN (SELECT scheme_id FROM applications WHERE user_id={u.Id})
                AND active = true AND application_deadline >= CURRENT_DATE
                ORDER BY application_deadline ASC LIMIT 3");

            foreach (DataRow row in dtAlerts.Rows)
            {
                int daysLeft = Convert.ToInt32(row["days_left"]);
                Color badgeColor = daysLeft <= 15 ? Color.IndianRed : (daysLeft <= 30 ? Color.Orange : Color.SeaGreen);

                Panel alert = new Panel { Location = new Point(30, currentY), Size = new Size(960, 60), BackColor = ThemeManager.SecondaryPanelColor };
                
                Panel strip = new Panel { Location = new Point(0,0), Size = new Size(5, 60), BackColor = badgeColor };
                alert.Controls.Add(strip);

                alert.Controls.Add(new Label { Text = row["name"].ToString(), Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true });
                
                Label lblBadge = new Label { Text = $"{daysLeft} Days Left", ForeColor = Color.White, BackColor = badgeColor, Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(700, 20), AutoSize = true, Padding = new Padding(5), Tag="IgnoreTheme" };
                alert.Controls.Add(lblBadge);

                Button btnApply = new Button { Text = "Apply Now", Location = new Point(830, 15), Size = new Size(100, 30), BackColor = ThemeManager.AccentColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Tag="IgnoreTheme" };
                btnApply.FlatAppearance.BorderSize = 0;
                btnApply.Click += (s, e) => { new SchemeBrowserForm().Show(); };
                alert.Controls.Add(btnApply);

                pnlOverview.Controls.Add(alert);
                currentY += 70;
            }

            // 4. Enhanced Application Cards
            currentY += 20;
            pnlOverview.Controls.Add(new Label { Text = "Recent Applications", Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(30, currentY), AutoSize = true });
            currentY += 40;

            var dtApps = DBHelper.ExecuteQuery($@"
                SELECT a.id, s.name, a.status, s.scheme_type, s.category, s.benefits, a.applied_at, s.duration, s.disbursement_mode, s.helpline
                FROM applications a
                JOIN schemes s ON a.scheme_id = s.id
                WHERE a.user_id = {u.Id}
                ORDER BY a.applied_at DESC LIMIT 3");

            if (dtApps.Rows.Count == 0)
            {
                pnlOverview.Controls.Add(new Label { Text = "No applications submitted yet.", Font = new Font("Segoe UI", 10), Location = new Point(30, currentY), AutoSize = true, ForeColor = ThemeManager.SecondaryTextColor });
            }

            foreach (DataRow row in dtApps.Rows)
            {
                Panel card = new Panel { Location = new Point(30, currentY), Size = new Size(960, 120), BackColor = ThemeManager.PanelColor };
                
                card.Controls.Add(new Label { Text = row["name"].ToString(), Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true });
                
                string status = row["status"].ToString();
                Color sc = status == "Approved" ? Color.SeaGreen : (status == "Rejected" ? Color.IndianRed : Color.Orange);
                card.Controls.Add(new Label { Text = status, ForeColor = Color.White, BackColor = sc, Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(850, 15), AutoSize = true, Padding = new Padding(5), Tag="IgnoreTheme" });

                card.Controls.Add(new Label { Text = $"Type: {row["scheme_type"]} | Category: {row["category"]}", Font = new Font("Segoe UI", 9), Location = new Point(20, 50), AutoSize = true, ForeColor = ThemeManager.SecondaryTextColor });
                card.Controls.Add(new Label { Text = $"Applied On: {Convert.ToDateTime(row["applied_at"]).ToShortDateString()}", Font = new Font("Segoe UI", 9), Location = new Point(20, 75), AutoSize = true, ForeColor = ThemeManager.SecondaryTextColor });
                
                card.Controls.Add(new Label { Text = $"Disbursement: {row["disbursement_mode"]}", Font = new Font("Segoe UI", 9), Location = new Point(400, 50), AutoSize = true });
                card.Controls.Add(new Label { Text = $"Helpline: {row["helpline"]}", Font = new Font("Segoe UI", 9), Location = new Point(400, 75), AutoSize = true });

                pnlOverview.Controls.Add(card);
                currentY += 130;
            }

            ThemeManager.ApplyTheme(pnlOverview);
        }

        private int CalculateEligibleSchemes()
        {
            var u = Program.CurrentUser;
            int count = 0;
            var dt = DBHelper.ExecuteQuery("SELECT * FROM schemes WHERE active=true");
            foreach (DataRow row in dt.Rows)
            {
                bool eligible = true;
                if (u.Age < Convert.ToInt32(row["age_min"]) || u.Age > Convert.ToInt32(row["age_max"])) eligible = false;
                if (u.Income > Convert.ToDecimal(row["income_limit"]) && Convert.ToDecimal(row["income_limit"]) > 0) eligible = false;
                if (row["gender"].ToString() != "All" && u.Gender != row["gender"].ToString()) eligible = false;
                if (row["caste"].ToString() != "All" && u.Caste != row["caste"].ToString()) eligible = false;
                if (eligible) count++;
            }
            return count;
        }

        private Panel MakeStatCard(string title, string value, Color accentColor, int x)
        {
            Panel card = new Panel { Location = new Point(x, 0), Size = new Size(220, 100), BackColor = ThemeManager.PanelColor };
            card.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 10), ForeColor = ThemeManager.SecondaryTextColor, Location = new Point(20, 20), AutoSize = true });
            card.Controls.Add(new Label { Text = value, Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = accentColor, Location = new Point(20, 45), AutoSize = true, Tag="IgnoreTheme" });
            return card;
        }

        // ===============================================
        // PAGE: SETTINGS
        // ===============================================
        private void LoadSettings()
        {
            pnlSettings.Controls.Clear();
            int currentY = 30;

            pnlSettings.Controls.Add(new Label { Text = "Appearance", Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(30, currentY), AutoSize = true });
            currentY += 40;

            CheckBox chkTheme = new CheckBox { Text = "Enable Dark Mode", Font = new Font("Segoe UI", 11), Location = new Point(30, currentY), AutoSize = true, Checked = ThemeManager.IsDarkMode };
            chkTheme.CheckedChanged += (s, e) => {
                ThemeManager.IsDarkMode = chkTheme.Checked;
                ThemeManager.ApplyTheme(this);
            };
            pnlSettings.Controls.Add(chkTheme);
            currentY += 50;

            pnlSettings.Controls.Add(new Label { Text = "Notifications", Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(30, currentY), AutoSize = true });
            currentY += 40;

            CheckBox chkNotif = new CheckBox { Text = "Enable Deadline & Status Alerts", Font = new Font("Segoe UI", 11), Location = new Point(30, currentY), AutoSize = true, Checked = ThemeManager.NotificationsEnabled };
            chkNotif.CheckedChanged += (s, e) => { ThemeManager.NotificationsEnabled = chkNotif.Checked; };
            pnlSettings.Controls.Add(chkNotif);

            ThemeManager.ApplyTheme(pnlSettings);
        }
    }
}