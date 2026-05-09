using govermentProj;
using govermentProj.Database;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace OfflineGovSchemeSystem.Forms
{
    public partial class EligibilityCheckerForm : Form
    {
        private NumericUpDown nudAge, nudIncome;
        private ComboBox cmbGender, cmbCaste, cmbState;
        private Button btnCheck;
        private DataGridView dgvResults;
        private Label lblResultHeader;

        public EligibilityCheckerForm()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Text = "GovScheme - Check Eligibility";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeManager.BackgroundColor;

            var pnlFilter = new Panel { Size = new Size(1100, 100), Dock = DockStyle.Top, BackColor = ThemeManager.PanelColor };
            this.Controls.Add(pnlFilter);

            pnlFilter.Controls.Add(MakeLabel("Age:", 20, 16));
            nudAge = new NumericUpDown { Size = new Size(120, 30), Location = new Point(20, 40), BackColor = ThemeManager.BackgroundColor, ForeColor = ThemeManager.ForegroundColor, Font = new Font("Segoe UI", 10), Minimum = 1, Maximum = 120, Value = Program.CurrentUser?.Age ?? 25 };
            pnlFilter.Controls.Add(nudAge);

            pnlFilter.Controls.Add(MakeLabel("Annual Income (₹):", 160, 16));
            nudIncome = new NumericUpDown { Size = new Size(180, 30), Location = new Point(160, 40), BackColor = ThemeManager.BackgroundColor, ForeColor = ThemeManager.ForegroundColor, Font = new Font("Segoe UI", 10), Maximum = 100000000, ThousandsSeparator = true, Value = Program.CurrentUser?.Income ?? 0 };
            pnlFilter.Controls.Add(nudIncome);

            pnlFilter.Controls.Add(MakeLabel("Gender:", 360, 16));
            cmbGender = MakeCombo(new Point(360, 40), new Size(140, 30), new[] { "Male", "Female", "Other" }, Program.CurrentUser?.Gender ?? "Male");
            pnlFilter.Controls.Add(cmbGender);

            pnlFilter.Controls.Add(MakeLabel("Caste:", 520, 16));
            cmbCaste = MakeCombo(new Point(520, 40), new Size(140, 30), new[] { "General", "OBC", "SC", "ST", "EWS" }, Program.CurrentUser?.Caste ?? "General");
            pnlFilter.Controls.Add(cmbCaste);

            pnlFilter.Controls.Add(MakeLabel("State:", 680, 16));
            cmbState = MakeCombo(new Point(680, 40), new Size(160, 30), new[] { "Tamil Nadu", "Karnataka", "Maharashtra", "Delhi", "Uttar Pradesh", "Gujarat", "Rajasthan", "Kerala", "West Bengal", "Telangana", "Andhra Pradesh", "All India" }, Program.CurrentUser?.State ?? "Tamil Nadu");
            pnlFilter.Controls.Add(cmbState);

            btnCheck = new Button { Text = "🔍 Check Eligible Schemes", Location = new Point(880, 38), Size = new Size(200, 34), Anchor = AnchorStyles.Top | AnchorStyles.Right, BackColor = ThemeManager.AccentColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand, Tag="IgnoreTheme" };
            btnCheck.FlatAppearance.BorderSize = 0;
            btnCheck.Click += BtnCheck_Click;
            pnlFilter.Controls.Add(btnCheck);

            lblResultHeader = new Label { Text = "Enter your details and click check to find eligible schemes.", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = ThemeManager.SecondaryTextColor, AutoSize = true, Location = new Point(20, 120) };
            this.Controls.Add(lblResultHeader);

            dgvResults = new DataGridView
            {
                Location = new Point(20, 158),
                Size = new Size(1060, 500),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "name", HeaderText = "Scheme Name" });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "category", HeaderText = "Category", Width = 120 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "benefits", HeaderText = "Benefits" });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "income_limit", HeaderText = "Income Limit", Width = 120 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "application_deadline", HeaderText = "Deadline", Width = 100 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "status", HeaderText = "Status", Width = 120 });
            this.Controls.Add(dgvResults);
            
            this.ResumeLayout(false);
        }

        private void BtnCheck_Click(object sender, EventArgs e)
        {
            dgvResults.Rows.Clear();
            int age = (int)nudAge.Value;
            decimal income = nudIncome.Value;
            string gender = cmbGender.SelectedItem.ToString();
            string caste = cmbCaste.SelectedItem.ToString();
            string state = cmbState.SelectedItem.ToString();

            try
            {
                var dt = DBHelper.ExecuteQuery("SELECT * FROM schemes WHERE active=true");
                int eligible = 0;
                foreach (DataRow row in dt.Rows)
                {
                    bool ageOk = age >= Convert.ToInt32(row["age_min"]) && age <= Convert.ToInt32(row["age_max"]);
                    bool incomeOk = Convert.ToDecimal(row["income_limit"]) == 0 || income <= Convert.ToDecimal(row["income_limit"]);
                    bool genderOk = row["gender"].ToString() == "All" || row["gender"].ToString() == gender;
                    bool casteOk = row["caste"].ToString() == "All" || row["caste"].ToString() == caste;
                    bool stateOk = row["state"].ToString() == "All" || row["state"].ToString() == "All India" || row["state"].ToString() == state || state == "All India";

                    bool isEligible = ageOk && incomeOk && genderOk && casteOk && stateOk;
                    string eligStatus = isEligible ? "✅ Eligible" : "❌ Not Eligible";
                    
                    if (isEligible) eligible++;

                    var dgvRow = dgvResults.Rows[dgvResults.Rows.Add(
                        row["name"], row["category"], row["benefits"],
                        Convert.ToDecimal(row["income_limit"]) == 0 ? "No Limit" : "₹" + row["income_limit"],
                        row["application_deadline"], eligStatus)];

                    dgvRow.DefaultCellStyle.ForeColor = isEligible
                        ? Color.SeaGreen
                        : ThemeManager.SecondaryTextColor;
                }
                lblResultHeader.Text = $"Results: {eligible} eligible scheme(s) found out of {dt.Rows.Count} total.";
                lblResultHeader.ForeColor = eligible > 0 ? Color.SeaGreen : ThemeManager.ForegroundColor;
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label { Text = text, Font = new Font("Segoe UI", 8), ForeColor = ThemeManager.SecondaryTextColor, AutoSize = true, Location = new Point(x, y) };
        }

        private ComboBox MakeCombo(Point loc, Size size, string[] items, string selected)
        {
            var cmb = new ComboBox { Location = loc, Size = size, BackColor = ThemeManager.BackgroundColor, ForeColor = ThemeManager.ForegroundColor, Font = new Font("Segoe UI", 9), DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmb.Items.AddRange(items);
            cmb.SelectedItem = selected;
            if (cmb.SelectedIndex < 0) cmb.SelectedIndex = 0;
            return cmb;
        }
    }
}