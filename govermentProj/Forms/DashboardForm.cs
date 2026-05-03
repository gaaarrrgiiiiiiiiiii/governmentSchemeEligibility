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
                Width = 260,
                BackColor = ThemeManager.PanelColor
            };
            this.Controls.Add(pnlSidebar);

            // Bottom Area (White/Dark Panel)
            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 220, BackColor = ThemeManager.PanelColor };
            pnlSidebar.Controls.Add(pnlBottom);

            // Logo (Bottom-most)
            var pnlLogo = new Panel { Dock = DockStyle.Bottom, Height = 80, BackColor = Color.Transparent };
            pnlLogo.Controls.Add(new Label { Text = "⚡ GovScheme", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = ThemeManager.ForegroundColor, AutoSize = true, Location = new Point(20, 25) });
            pnlBottom.Controls.Add(pnlLogo); pnlLogo.BringToFront();

            // Logout (Above Logo)
            var btnLogout = new Button { Text = "   🚪 Logout", Dock = DockStyle.Bottom, Height = 45, FlatStyle = FlatStyle.Flat, ForeColor = Color.IndianRed, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand, TextAlign = ContentAlignment.MiddleLeft, Tag = "IgnoreTheme" };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { new LoginForm().Show(); this.Hide(); };
            pnlBottom.Controls.Add(btnLogout); btnLogout.BringToFront();

            // Settings (Above Logout)
            var btnSettings = new Button { Text = "   ⚙ Settings", Tag = "IgnoreTheme,settings", Dock = DockStyle.Bottom, Height = 45, FlatStyle = FlatStyle.Flat, ForeColor = ThemeManager.ForegroundColor, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand, TextAlign = ContentAlignment.MiddleLeft };
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.Click += NavBtn_Click;
            pnlBottom.Controls.Add(btnSettings); btnSettings.BringToFront();

            // User Info (Top of bottom area)
            var pnlUser = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.Transparent };
            pnlUser.Controls.Add(new Label { Text = Program.CurrentUser.FullName, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = ThemeManager.ForegroundColor, AutoSize = true, Location = new Point(20, 5) });
            pnlUser.Controls.Add(new Label { Text = "CITIZEN", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = ThemeManager.SecondaryTextColor, AutoSize = true, Location = new Point(20, 28) });
            pnlBottom.Controls.Add(pnlUser); pnlUser.BringToFront();

            // Top Area (Blue Nav Menu)
            var pnlNav = new Panel { Dock = DockStyle.Fill, BackColor = ThemeManager.AccentColor };
            pnlSidebar.Controls.Add(pnlNav); pnlNav.BringToFront();

            AddNavButton(pnlNav, "🏠 Overview", "overview");
            AddNavButton(pnlNav, "📋 Browse Schemes", "schemes");
            AddNavButton(pnlNav, "✅ Check Eligibility", "eligibility");
            AddNavButton(pnlNav, "📁 My Applications", "applications");
            AddNavButton(pnlNav, "⏳ Deadlines Tracker", "deadlines");
        }

        private void AddNavButton(Panel parent, string text, string tag)
        {
            var btn = new Button
            {
                Text = "   " + text,
                Tag = tag,
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft
            };
            btn.Tag = "IgnoreTheme," + tag;
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += NavBtn_Click;
            parent.Controls.Add(btn);
            btn.BringToFront();

            if (tag == "overview")
            {
                btnActive = btn;
                btn.BackColor = Color.FromArgb(40, 0, 0, 0);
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
                if (btnActive.Tag.ToString().Contains("settings"))
                {
                    btnActive.BackColor = Color.Transparent;
                    btnActive.ForeColor = ThemeManager.ForegroundColor;
                }
                else
                {
                    btnActive.BackColor = Color.Transparent;
                    btnActive.ForeColor = Color.White;
                }
            }
            
            if (tag == "settings")
            {
                btn.BackColor = ThemeManager.SecondaryPanelColor;
                btn.ForeColor = ThemeManager.ForegroundColor;
            }
            else
            {
                btn.BackColor = Color.FromArgb(40, 0, 0, 0);
                btn.ForeColor = Color.White;
            }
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
                BackColor = ThemeManager.BackgroundColor
            };
            this.Controls.Add(pnlTopBar);

            Panel pnlBorder = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = ThemeManager.BorderColor };
            pnlTopBar.Controls.Add(pnlBorder);

            lblTitle = new Label
            {
                Text = "Dashboard Overview",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                Location = new Point(30, 20),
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
            int currentY = 30;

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

            Panel pnlProfile = new Panel { Location = new Point(40, currentY), Size = new Size(960, 100), BackColor = ThemeManager.PanelColor };
            pnlOverview.Controls.Add(pnlProfile);
            
            pnlProfile.Controls.Add(new Label { Text = "Profile Completion", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(25, 20), AutoSize = true });
            
            Panel pnlProgressBg = new Panel { Location = new Point(25, 55), Size = new Size(800, 12), BackColor = ThemeManager.SecondaryPanelColor };
            Panel pnlProgressFill = new Panel { Location = new Point(0, 0), Size = new Size((int)(800 * (progress/100.0)), 12), BackColor = ThemeManager.AccentColor };
            pnlProgressBg.Controls.Add(pnlProgressFill);
            pnlProfile.Controls.Add(pnlProgressBg);
            
            pnlProfile.Controls.Add(new Label { Text = $"{progress}%", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = ThemeManager.AccentColor, Location = new Point(840, 48), AutoSize = true, Tag="IgnoreTheme" });

            if (u.Income == 0 || string.IsNullOrEmpty(u.State))
            {
                Label lblWarn = new Label { Text = "⚠️ Update income/state for better recommendations", ForeColor = Color.Orange, Font = new Font("Segoe UI", 9), Location = new Point(200, 23), AutoSize = true, Tag = "IgnoreTheme" };
                pnlProfile.Controls.Add(lblWarn);
            }
            currentY += 130;

            // 2. Stat Cards (Citizen Specific)
            int eligibleCount = CalculateEligibleSchemes();
            int totalApps = Convert.ToInt32(DBHelper.ExecuteScalar($"SELECT COUNT(*) FROM applications WHERE user_id={u.Id}"));
            int approvedApps = Convert.ToInt32(DBHelper.ExecuteScalar($"SELECT COUNT(*) FROM applications WHERE user_id={u.Id} AND status='Approved'"));
            int expiringSoon = Convert.ToInt32(DBHelper.ExecuteScalar($"SELECT COUNT(*) FROM schemes WHERE application_deadline >= CURRENT_DATE AND application_deadline <= CURRENT_DATE + INTERVAL '15 days'"));

            Panel pnlStats = new Panel { Location = new Point(40, currentY), Size = new Size(960, 140), BackColor = Color.Transparent };
            pnlOverview.Controls.Add(pnlStats);
            
            pnlStats.Controls.Add(MakeStatCard("Eligible Schemes", eligibleCount.ToString(), ThemeManager.AccentColor, 0));
            pnlStats.Controls.Add(MakeStatCard("My Applications", totalApps.ToString(), ThemeManager.AccentColor, 245));
            pnlStats.Controls.Add(MakeStatCard("Approved Apps", approvedApps.ToString(), Color.SeaGreen, 490));
            pnlStats.Controls.Add(MakeStatCard("Expiring Soon", expiringSoon.ToString(), Color.IndianRed, 735));
            
            currentY += 160;

            // 3. Deadline Alert Panel (Eligible but not applied)
            pnlOverview.Controls.Add(new Label { Text = "Deadline Alerts", Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(40, currentY), AutoSize = true });
            currentY += 45;

            var dtAlerts = DBHelper.ExecuteQuery($@"
                SELECT id, name, application_deadline, (application_deadline - CURRENT_DATE) as days_left 
                FROM schemes 
                WHERE id NOT IN (SELECT scheme_id FROM applications WHERE user_id={u.Id})
                AND active = true AND application_deadline >= CURRENT_DATE
                ORDER BY application_deadline ASC LIMIT 3");

            if (dtAlerts.Rows.Count == 0)
            {
                pnlOverview.Controls.Add(new Label { Text = "No upcoming deadlines for eligible schemes.", Font = new Font("Segoe UI", 11), Location = new Point(40, currentY), AutoSize = true, ForeColor = ThemeManager.SecondaryTextColor });
                currentY += 40;
            }

            foreach (DataRow row in dtAlerts.Rows)
            {
                int daysLeft = Convert.ToInt32(row["days_left"]);
                Color badgeColor = daysLeft <= 15 ? Color.IndianRed : (daysLeft <= 30 ? Color.Orange : Color.SeaGreen);

                Panel alert = new Panel { Location = new Point(40, currentY), Size = new Size(960, 70), BackColor = ThemeManager.PanelColor };
                
                Panel strip = new Panel { Location = new Point(0,0), Size = new Size(6, 70), BackColor = badgeColor };
                alert.Controls.Add(strip);

                alert.Controls.Add(new Label { Text = row["name"].ToString(), Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(25, 22), AutoSize = true });
                
                Label lblBadge = new Label { Text = $"{daysLeft} Days Left", ForeColor = Color.White, BackColor = badgeColor, Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(700, 22), AutoSize = true, Padding = new Padding(6), Tag="IgnoreTheme" };
                alert.Controls.Add(lblBadge);

                Button btnApply = new Button { Text = "Apply Now", Location = new Point(830, 18), Size = new Size(110, 35), BackColor = ThemeManager.AccentColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font=new Font("Segoe UI", 10, FontStyle.Bold), Tag="IgnoreTheme", Cursor = Cursors.Hand };
                btnApply.FlatAppearance.BorderSize = 0;
                btnApply.Click += (s, e) => { new SchemeBrowserForm().Show(); };
                alert.Controls.Add(btnApply);

                pnlOverview.Controls.Add(alert);
                currentY += 85;
            }

            // 4. Enhanced Application Cards
            currentY += 30;
            pnlOverview.Controls.Add(new Label { Text = "Recent Applications", Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(40, currentY), AutoSize = true });
            currentY += 45;

            var dtApps = DBHelper.ExecuteQuery($@"
                SELECT a.id, s.name, a.status, s.scheme_type, s.category, s.benefits, a.applied_at, s.duration, s.disbursement_mode, s.helpline
                FROM applications a
                JOIN schemes s ON a.scheme_id = s.id
                WHERE a.user_id = {u.Id}
                ORDER BY a.applied_at DESC LIMIT 3");

            if (dtApps.Rows.Count == 0)
            {
                pnlOverview.Controls.Add(new Label { Text = "No applications submitted yet.", Font = new Font("Segoe UI", 11), Location = new Point(40, currentY), AutoSize = true, ForeColor = ThemeManager.SecondaryTextColor });
            }

            foreach (DataRow row in dtApps.Rows)
            {
                Panel card = new Panel { Location = new Point(40, currentY), Size = new Size(960, 130), BackColor = ThemeManager.PanelColor };
                
                card.Controls.Add(new Label { Text = row["name"].ToString(), Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(25, 20), AutoSize = true });
                
                string status = row["status"].ToString();
                Color sc = status == "Approved" ? Color.SeaGreen : (status == "Rejected" ? Color.IndianRed : Color.Orange);
                card.Controls.Add(new Label { Text = status.ToUpper(), ForeColor = Color.White, BackColor = sc, Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(840, 20), AutoSize = true, Padding = new Padding(8, 4, 8, 4), Tag="IgnoreTheme" });

                card.Controls.Add(new Label { Text = $"Type: {row["scheme_type"]}  •  Category: {row["category"]}", Font = new Font("Segoe UI", 10), Location = new Point(25, 55), AutoSize = true, ForeColor = ThemeManager.SecondaryTextColor });
                card.Controls.Add(new Label { Text = $"Applied On: {Convert.ToDateTime(row["applied_at"]).ToString("dd MMM yyyy")}", Font = new Font("Segoe UI", 10), Location = new Point(25, 85), AutoSize = true, ForeColor = ThemeManager.SecondaryTextColor });
                
                card.Controls.Add(new Label { Text = $"Disbursement: {row["disbursement_mode"]}", Font = new Font("Segoe UI", 10), Location = new Point(400, 55), AutoSize = true });
                card.Controls.Add(new Label { Text = $"Helpline: {row["helpline"]}", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(400, 85), AutoSize = true, ForeColor = ThemeManager.AccentColor });

                pnlOverview.Controls.Add(card);
                currentY += 150;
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
            Panel card = new Panel { Location = new Point(x, 0), Size = new Size(225, 120), BackColor = ThemeManager.PanelColor };
            
            Panel strip = new Panel { Location = new Point(0, 0), Size = new Size(225, 4), BackColor = accentColor };
            card.Controls.Add(strip);

            card.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = ThemeManager.SecondaryTextColor, Location = new Point(20, 25), AutoSize = true });
            card.Controls.Add(new Label { Text = value, Font = new Font("Segoe UI", 32, FontStyle.Bold), ForeColor = ThemeManager.ForegroundColor, Location = new Point(15, 55), AutoSize = true, Tag="IgnoreTheme" });
            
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