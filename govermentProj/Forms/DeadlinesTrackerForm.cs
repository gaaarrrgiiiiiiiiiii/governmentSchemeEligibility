using govermentProj;
using govermentProj.Database;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace OfflineGovSchemeSystem.Forms
{
    public partial class DeadlinesTrackerForm : Form
    {
        private DataGridView dgvDeadlines;
        private Label lblWarning;

        public DeadlinesTrackerForm()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
            LoadDeadlines();
            CheckForUrgentDeadlines();
        }

        private void InitializeComponent()
        {
            this.Text = "GovScheme - Deadlines Tracker";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeManager.BackgroundColor;

            lblWarning = new Label 
            { 
                Text = "", 
                Font = new Font("Segoe UI", 10, FontStyle.Bold), 
                ForeColor = Color.IndianRed, 
                AutoSize = true, 
                Location = new Point(20, 18),
                Tag = "IgnoreTheme",
                Visible = false
            };
            this.Controls.Add(lblWarning);

            dgvDeadlines = new DataGridView
            {
                Location = new Point(20, 58),
                Size = new Size(940, 472),
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvDeadlines.Columns.Add(new DataGridViewTextBoxColumn { Name = "id", HeaderText = "ID", Visible = false });
            dgvDeadlines.Columns.Add(new DataGridViewTextBoxColumn { Name = "name", HeaderText = "Scheme Name", Width = 300 });
            dgvDeadlines.Columns.Add(new DataGridViewTextBoxColumn { Name = "deadline", HeaderText = "Application Deadline", Width = 150 });
            dgvDeadlines.Columns.Add(new DataGridViewTextBoxColumn { Name = "days_left", HeaderText = "Days Remaining", Width = 150 });
            dgvDeadlines.Columns.Add(new DataGridViewTextBoxColumn { Name = "status", HeaderText = "Urgency", Width = 150 });

            this.Controls.Add(dgvDeadlines);
        }

        private void LoadDeadlines()
        {
            dgvDeadlines.Rows.Clear();
            var sql = @"
                SELECT id, name, application_deadline, 
                       (application_deadline - CURRENT_DATE) as days_left
                FROM schemes 
                WHERE active = true AND application_deadline >= CURRENT_DATE
                ORDER BY application_deadline ASC";

            try
            {
                var dt = DBHelper.ExecuteQuery(sql);
                foreach (DataRow row in dt.Rows)
                {
                    int daysLeft = Convert.ToInt32(row["days_left"]);
                    string urgency = daysLeft <= 7 ? "🔴 URGENT" : (daysLeft <= 15 ? "🟠 SOON" : "🟢 PLENTY OF TIME");
                    
                    int ri = dgvDeadlines.Rows.Add(row["id"], row["name"], Convert.ToDateTime(row["application_deadline"]).ToShortDateString(), $"{daysLeft} Days", urgency);
                    
                    if (daysLeft <= 7) dgvDeadlines.Rows[ri].DefaultCellStyle.ForeColor = Color.IndianRed;
                    else if (daysLeft <= 15) dgvDeadlines.Rows[ri].DefaultCellStyle.ForeColor = Color.Orange;
                    else dgvDeadlines.Rows[ri].DefaultCellStyle.ForeColor = Color.SeaGreen;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void CheckForUrgentDeadlines()
        {
            if (!ThemeManager.NotificationsEnabled) return;

            int urgentCount = 0;
            foreach (DataGridViewRow row in dgvDeadlines.Rows)
            {
                if (row.Cells["status"].Value.ToString().Contains("URGENT")) urgentCount++;
            }

            if (urgentCount > 0)
            {
                lblWarning.Text = $"⚠️ WARNING: You have {urgentCount} scheme(s) with deadlines in 7 days or less!";
                lblWarning.Visible = true;
                MessageBox.Show($"You have {urgentCount} urgent deadline(s) approaching. Please review them.", "Urgent Deadline Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
