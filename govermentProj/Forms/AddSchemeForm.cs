using govermentProj;
using govermentProj.Database;
using Npgsql;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace OfflineGovSchemeSystem.Forms
{
    public partial class AddSchemeForm : Form
    {
        private TextBox txtName, txtCategory, txtMinistry, txtSchemeType, txtDesc, txtBenefits;
        private NumericUpDown nudIncome, nudAgeMin, nudAgeMax;
        private ComboBox cmbGender, cmbCaste, cmbState;
        private DateTimePicker dtpStart, dtpEnd;
        private Button btnSave;

        public AddSchemeForm()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }

        private void InitializeComponent()
        {
            this.Text = "GovScheme - Add New Scheme";
            this.Size = new Size(600, 750);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel pnl = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = ThemeManager.BackgroundColor };
            this.Controls.Add(pnl);

            int y = 20;

            pnl.Controls.Add(MakeLabel("Scheme Name:", 20, y));
            txtName = MakeTextBox(150, y); pnl.Controls.Add(txtName); y += 40;

            pnl.Controls.Add(MakeLabel("Category:", 20, y));
            txtCategory = MakeTextBox(150, y); pnl.Controls.Add(txtCategory); y += 40;

            pnl.Controls.Add(MakeLabel("Scheme Type:", 20, y));
            txtSchemeType = MakeTextBox(150, y); txtSchemeType.Text = "Public"; pnl.Controls.Add(txtSchemeType); y += 40;

            pnl.Controls.Add(MakeLabel("Ministry/Dept:", 20, y));
            txtMinistry = MakeTextBox(150, y); pnl.Controls.Add(txtMinistry); y += 40;

            pnl.Controls.Add(MakeLabel("Description:", 20, y));
            txtDesc = MakeTextBox(150, y, true); pnl.Controls.Add(txtDesc); y += 80;

            pnl.Controls.Add(MakeLabel("Benefits:", 20, y));
            txtBenefits = MakeTextBox(150, y, true); pnl.Controls.Add(txtBenefits); y += 80;

            pnl.Controls.Add(MakeLabel("Income Limit (₹):", 20, y));
            nudIncome = new NumericUpDown { Location = new Point(150, y), Size = new Size(150, 30), Maximum = 10000000, Font = new Font("Segoe UI", 10), BackColor = ThemeManager.BackgroundColor, ForeColor = ThemeManager.ForegroundColor };
            pnl.Controls.Add(nudIncome); y += 40;

            pnl.Controls.Add(MakeLabel("Age Range:", 20, y));
            nudAgeMin = new NumericUpDown { Location = new Point(150, y), Size = new Size(60, 30), Font = new Font("Segoe UI", 10), BackColor = ThemeManager.BackgroundColor, ForeColor = ThemeManager.ForegroundColor };
            nudAgeMax = new NumericUpDown { Location = new Point(230, y), Size = new Size(60, 30), Font = new Font("Segoe UI", 10), Value = 100, BackColor = ThemeManager.BackgroundColor, ForeColor = ThemeManager.ForegroundColor };
            pnl.Controls.Add(nudAgeMin); 
            pnl.Controls.Add(new Label{Text="-", Location=new Point(215, y+5), AutoSize=true, ForeColor=ThemeManager.ForegroundColor}); 
            pnl.Controls.Add(nudAgeMax); y += 40;

            pnl.Controls.Add(MakeLabel("Gender:", 20, y));
            cmbGender = new ComboBox { Location = new Point(150, y), Size = new Size(150, 30), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10), BackColor = ThemeManager.BackgroundColor, ForeColor = ThemeManager.ForegroundColor };
            cmbGender.Items.AddRange(new[] { "All", "Male", "Female" }); cmbGender.SelectedIndex = 0;
            pnl.Controls.Add(cmbGender); y += 40;

            pnl.Controls.Add(MakeLabel("Caste:", 20, y));
            cmbCaste = new ComboBox { Location = new Point(150, y), Size = new Size(150, 30), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10), BackColor = ThemeManager.BackgroundColor, ForeColor = ThemeManager.ForegroundColor };
            cmbCaste.Items.AddRange(new[] { "All", "General", "OBC", "SC", "ST", "EWS" }); cmbCaste.SelectedIndex = 0;
            pnl.Controls.Add(cmbCaste); y += 40;

            pnl.Controls.Add(MakeLabel("State:", 20, y));
            cmbState = new ComboBox { Location = new Point(150, y), Size = new Size(150, 30), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10), BackColor = ThemeManager.BackgroundColor, ForeColor = ThemeManager.ForegroundColor };
            cmbState.Items.AddRange(new[] { "All India", "Tamil Nadu", "Maharashtra", "Delhi", "Uttar Pradesh", "Gujarat", "Karnataka" }); cmbState.SelectedIndex = 0;
            pnl.Controls.Add(cmbState); y += 40;

            pnl.Controls.Add(MakeLabel("App Start:", 20, y));
            dtpStart = new DateTimePicker { Location = new Point(150, y), Size = new Size(150, 30), Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short };
            pnl.Controls.Add(dtpStart); y += 40;

            pnl.Controls.Add(MakeLabel("App Deadline:", 20, y));
            dtpEnd = new DateTimePicker { Location = new Point(150, y), Size = new Size(150, 30), Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddMonths(1) };
            pnl.Controls.Add(dtpEnd); y += 50;

            btnSave = new Button { Text = "Save Scheme", Location = new Point(150, y), Size = new Size(200, 40), BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), Tag="IgnoreTheme" };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            pnl.Controls.Add(btnSave);
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label { Text = text, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = ThemeManager.ForegroundColor };
        }

        private TextBox MakeTextBox(int x, int y, bool multiline = false)
        {
            return new TextBox { Location = new Point(x, y), Size = new Size(350, multiline ? 60 : 30), Multiline = multiline, Font = new Font("Segoe UI", 10), BackColor = ThemeManager.BackgroundColor, ForeColor = ThemeManager.ForegroundColor };
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                MessageBox.Show("Name and Category are required.");
                return;
            }

            try
            {
                var sql = @"INSERT INTO schemes (
                    name, category, scheme_type, ministry, description, benefits, 
                    income_limit, age_min, age_max, gender, caste, state, 
                    application_start, application_deadline, deadline
                ) VALUES (
                    @name, @cat, @type, @min, @desc, @ben, 
                    @inc, @amin, @amax, @gen, @caste, @state, 
                    @dstart, @dend, @dend
                )";

                DBHelper.ExecuteNonQuery(sql, new[] {
                    new NpgsqlParameter("@name", txtName.Text),
                    new NpgsqlParameter("@cat", txtCategory.Text),
                    new NpgsqlParameter("@type", txtSchemeType.Text),
                    new NpgsqlParameter("@min", txtMinistry.Text),
                    new NpgsqlParameter("@desc", txtDesc.Text),
                    new NpgsqlParameter("@ben", txtBenefits.Text),
                    new NpgsqlParameter("@inc", nudIncome.Value),
                    new NpgsqlParameter("@amin", (int)nudAgeMin.Value),
                    new NpgsqlParameter("@amax", (int)nudAgeMax.Value),
                    new NpgsqlParameter("@gen", cmbGender.SelectedItem.ToString()),
                    new NpgsqlParameter("@caste", cmbCaste.SelectedItem.ToString()),
                    new NpgsqlParameter("@state", cmbState.SelectedItem.ToString()),
                    new NpgsqlParameter("@dstart", dtpStart.Value),
                    new NpgsqlParameter("@dend", dtpEnd.Value)
                });

                MessageBox.Show("Scheme added successfully!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
