using govermentProj;
using govermentProj.Database;
using govermentProj.Forms;
using govermentProj.Models;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using govermentProj.UI;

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
            this.Text = "GovernS - Citizen Dashboard";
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
                BackColor = ThemeManager.BackgroundColor // Use main background for a seamless look
            };
            this.Controls.Add(pnlSidebar);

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

            // User Info
            var pnlUser = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.Transparent };
            pnlUser.Controls.Add(new Label { Text = Program.CurrentUser.FullName, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = ThemeManager.ForegroundColor, AutoSize = true, Location = new Point(20, 5) });
            pnlUser.Controls.Add(new Label { Text = "CITIZEN", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = ThemeManager.SecondaryTextColor, AutoSize = true, Location = new Point(20, 28) });
            pnlSidebar.Controls.Add(pnlUser);

            AddNavButton("⏳ Deadlines Tracker", "deadlines", DockStyle.Top);
            AddNavButton("📁 My Applications", "applications", DockStyle.Top);
            AddNavButton("✅ Check Eligibility", "eligibility", DockStyle.Top);
            AddNavButton("📋 Browse Schemes", "schemes", DockStyle.Top);
            AddNavButton("🏠 Overview", "overview", DockStyle.Top);
            
            pnlUser.BringToFront();
            pnlLogo.BringToFront();

            AddNavButton("⚙ Settings", "settings", DockStyle.Bottom);

            var pnlLogoutWrapper = new Panel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(15, 5, 15, 5) };
            var btnLogout = new RoundedButton
            {
                Text = "🚪 Logout",
                Dock = DockStyle.Fill,
                BackColor = ThemeManager.PanelColor,
                ForeColor = Color.IndianRed,
                BorderRadius = 20,
                Tag = "IgnoreTheme"
            };
            btnLogout.Click += (s, e) => { new LoginForm().Show(); this.Hide(); };
            pnlLogoutWrapper.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(pnlLogoutWrapper);
        }

        private void AddNavButton(string text, string tag, DockStyle dock)
        {
            var pnlWrapper = new Panel { Dock = dock, Height = 60, Padding = new Padding(15, 5, 15, 5) };
            var btn = new RoundedButton
            {
                Text = text,
                Tag = tag,
                Dock = DockStyle.Fill,
                BackColor = ThemeManager.PanelColor,
                ForeColor = ThemeManager.ForegroundColor,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BorderRadius = 25,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            btn.Tag = "IgnoreTheme," + tag;
            btn.Click += NavBtn_Click;
            pnlWrapper.Controls.Add(btn);
            pnlSidebar.Controls.Add(pnlWrapper);

            if (tag == "overview")
            {
                btnActive = btn;
                btn.BackColor = ThemeManager.AccentColor;
                btn.ForeColor = ThemeManager.IsDarkMode ? Color.Black : Color.White;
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
            
            btn.BackColor = ThemeManager.AccentColor;
            btn.ForeColor = ThemeManager.IsDarkMode ? Color.Black : Color.White;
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
                BackColor = ThemeManager.BackgroundColor,
                Tag = "IgnoreTheme"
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
                AutoScroll = true,
                Tag = "IgnoreTheme"
            };
            this.Controls.Add(pnlContent);

            pnlOverview = new Panel { Dock = DockStyle.Fill, Visible = true, AutoScroll = true, BackColor = Color.Transparent, Tag = "IgnoreTheme" };
            pnlSettings = new Panel { Dock = DockStyle.Fill, Visible = false, BackColor = Color.Transparent, Tag = "IgnoreTheme" };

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

            RoundedPanel pnlProfile = new RoundedPanel { Location = new Point(30, currentY), Size = new Size(960, 80), BackColor = ThemeManager.PanelColor, BorderRadius = 30 };
            pnlOverview.Controls.Add(pnlProfile);
            
            pnlProfile.Controls.Add(new Label { Text = "Profile Completion", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true, BackColor = Color.Transparent });
            
            RoundedPanel pbTrack = new RoundedPanel { Location = new Point(20, 45), Size = new Size(800, 15), BackColor = Color.FromArgb(40, 40, 40), BorderRadius = 7, Tag = "IgnoreTheme" };
            pnlProfile.Controls.Add(pbTrack);
            
            int fillWidth = (int)((progress / 100.0) * 800);
            if (fillWidth > 0)
            {
                RoundedPanel pbFill = new RoundedPanel { Location = new Point(0, 0), Size = new Size(fillWidth, 15), BackColor = ThemeManager.AccentColor, BorderRadius = 7, Tag = "IgnoreTheme" };
                pbTrack.Controls.Add(pbFill);
            }
            
            pnlProfile.Controls.Add(new Label { Text = $"{progress}%", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(830, 42), AutoSize = true, BackColor = Color.Transparent });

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

            Panel pnlStats = new Panel { Location = new Point(30, currentY), Size = new Size(960, 120), BackColor = Color.Transparent, Tag = "IgnoreTheme" };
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

                RoundedPanel alert = new RoundedPanel { Location = new Point(30, currentY), Size = new Size(960, 80), BackColor = ThemeManager.PanelColor, BorderRadius = 25 };
                
                RoundedPanel strip = new RoundedPanel { Location = new Point(0,0), Size = new Size(8, 80), BackColor = badgeColor, BorderRadius = 5 };
                alert.Controls.Add(strip);

                alert.Controls.Add(new Label { Text = row["name"].ToString(), Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(25, 25), AutoSize = true, BackColor = Color.Transparent });
                
                RoundedPanel pnlBadge = new RoundedPanel { Location = new Point(660, 20), Size = new Size(130, 40), BackColor = badgeColor, BorderRadius = 20, Tag = "IgnoreTheme" };
                Label lblBadge = new Label { Text = $"{daysLeft} Days Left", ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill, BackColor = Color.Transparent };
                pnlBadge.Controls.Add(lblBadge);
                alert.Controls.Add(pnlBadge);

                RoundedButton btnApply = new RoundedButton { Text = "Apply Now", Location = new Point(810, 20), Size = new Size(120, 40), BackColor = ThemeManager.AccentColor, ForeColor = ThemeManager.IsDarkMode ? Color.Black : Color.White, BorderRadius = 20, Tag="IgnoreTheme" };
                btnApply.Click += (s, e) => { new SchemeBrowserForm().Show(); };
                alert.Controls.Add(btnApply);

                pnlOverview.Controls.Add(alert);
                currentY += 100;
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
                RoundedPanel card = new RoundedPanel { Location = new Point(30, currentY), Size = new Size(960, 120), BackColor = ThemeManager.PanelColor, BorderRadius = 30 };
                
                card.Controls.Add(new Label { Text = row["name"].ToString(), Font = new Font("Segoe UI", 13, FontStyle.Bold), Location = new Point(25, 20), AutoSize = true, BackColor = Color.Transparent });
                
                string status = row["status"].ToString();
                Color sc = status == "Approved" ? Color.SeaGreen : (status == "Rejected" ? Color.IndianRed : Color.Orange);
                card.Controls.Add(new Label { Text = status, ForeColor = Color.White, BackColor = sc, Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(850, 20), AutoSize = true, Padding = new Padding(8), Tag="IgnoreTheme" });

                card.Controls.Add(new Label { Text = $"Type: {row["scheme_type"]} | Category: {row["category"]}", Font = new Font("Segoe UI", 10), Location = new Point(25, 55), AutoSize = true, ForeColor = ThemeManager.SecondaryTextColor, BackColor = Color.Transparent });
                card.Controls.Add(new Label { Text = $"Applied On: {Convert.ToDateTime(row["applied_at"]).ToShortDateString()}", Font = new Font("Segoe UI", 10), Location = new Point(25, 80), AutoSize = true, ForeColor = ThemeManager.SecondaryTextColor, BackColor = Color.Transparent });
                
                card.Controls.Add(new Label { Text = $"Disbursement: {row["disbursement_mode"]}", Font = new Font("Segoe UI", 10), Location = new Point(450, 55), AutoSize = true, BackColor = Color.Transparent });
                card.Controls.Add(new Label { Text = $"Helpline: {row["helpline"]}", Font = new Font("Segoe UI", 10), Location = new Point(450, 80), AutoSize = true, BackColor = Color.Transparent });

                pnlOverview.Controls.Add(card);
                currentY += 140;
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
            RoundedPanel card = new RoundedPanel { Location = new Point(x, 0), Size = new Size(225, 110), BackColor = ThemeManager.PanelColor, BorderRadius = 25 };
            card.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 11), ForeColor = ThemeManager.SecondaryTextColor, Location = new Point(20, 20), AutoSize = true, BackColor = Color.Transparent });
            card.Controls.Add(new Label { Text = value, Font = new Font("Segoe UI", 28, FontStyle.Bold), ForeColor = accentColor, Location = new Point(20, 45), AutoSize = true, Tag="IgnoreTheme", BackColor = Color.Transparent });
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