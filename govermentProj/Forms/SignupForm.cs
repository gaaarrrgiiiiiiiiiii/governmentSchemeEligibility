using govermentProj.Database;
using Npgsql;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace OfflineGovSchemeSystem.Forms
{
    public partial class SignupForm : Form
    {
        private TextBox txtName, txtEmail, txtPassword, txtAge, txtIncome;
        private ComboBox cmbGender, cmbCaste, cmbState;
        private Button btnRegister;

        public SignupForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "GovScheme - Register";
            this.Size = new Size(680, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(13, 17, 23);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Header
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(22, 27, 34)
            };
            this.Controls.Add(pnlHeader);

            var accent = new Panel { Size = new Size(600, 3), Location = new Point(0, 77), BackColor = Color.FromArgb(46, 160, 67) };
            pnlHeader.Controls.Add(accent);

            pnlHeader.Controls.Add(new Label
            {
                Text = "Create Account",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(230, 237, 243),
                AutoSize = true,
                Location = new Point(30, 15)
            });
            pnlHeader.Controls.Add(new Label
            {
                Text = "Register to access government schemes",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(139, 148, 158),
                AutoSize = true,
                Location = new Point(32, 48)
            });

            // Form fields in 2-column grid
            int col1 = 40, col2 = 340, row = 110, gap = 72;

            AddField("Full Name *", col1, row, out txtName);
            AddField("Email Address *", col2, row, out TextBox txtEmailTemp);
            txtEmail = txtEmailTemp;
            row += gap;

            AddField("Password *", col1, row, out txtPassword);
            txtPassword.PasswordChar = '●';
            AddField("Age *", col2, row, out txtAge);
            row += gap;

            AddField("Annual Income (₹)", col1, row, out txtIncome);

            AddLabel("Gender", col2, row);
            cmbGender = new ComboBox
            {
                Size = new Size(260, 36),
                Location = new Point(col2, row + 24),
                BackColor = Color.FromArgb(33, 38, 45),
                ForeColor = Color.FromArgb(230, 237, 243),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbGender.Items.AddRange(new[] { "Male", "Female", "Other", "Prefer not to say" });
            cmbGender.SelectedIndex = 0;
            this.Controls.Add(cmbGender);
            row += gap;

            AddLabel("Caste Category", col1, row);
            cmbCaste = new ComboBox
            {
                Size = new Size(260, 36),
                Location = new Point(col1, row + 24),
                BackColor = Color.FromArgb(33, 38, 45),
                ForeColor = Color.FromArgb(230, 237, 243),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbCaste.Items.AddRange(new[] { "General", "OBC", "SC", "ST", "EWS" });
            cmbCaste.SelectedIndex = 0;
            this.Controls.Add(cmbCaste);

            AddLabel("State", col2, row);
            cmbState = new ComboBox
            {
                Size = new Size(260, 36),
                Location = new Point(col2, row + 24),
                BackColor = Color.FromArgb(33, 38, 45),
                ForeColor = Color.FromArgb(230, 237, 243),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbState.Items.AddRange(new[] { "Tamil Nadu", "Karnataka", "Maharashtra", "Delhi", "Uttar Pradesh", "Gujarat", "Rajasthan", "Kerala", "West Bengal", "Telangana", "Andhra Pradesh", "All India" });
            cmbState.SelectedIndex = 0;
            this.Controls.Add(cmbState);
            row += gap + 20;

            btnRegister = new Button
            {
                Text = "Create Account",
                Size = new Size(580, 46),
                Location = new Point(40, row),
                BackColor = Color.FromArgb(46, 160, 67),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;
            this.Controls.Add(btnRegister);
            row += 60;

            var lnkBack = new LinkLabel
            {
                Text = "Already have an account? Sign In",
                Font = new Font("Segoe UI", 9),
                Location = new Point(225, row),
                AutoSize = true,
                LinkColor = Color.FromArgb(56, 139, 253)
            };
            lnkBack.LinkClicked += (s, e) => { new LoginForm().Show(); this.Close(); };
            this.Controls.Add(lnkBack);
        }

        private void AddField(string label, int x, int y, out TextBox txt)
        {
            AddLabel(label, x, y);
            txt = new TextBox
            {
                Size = new Size(260, 36),
                Location = new Point(x, y + 24),
                BackColor = Color.FromArgb(33, 38, 45),
                ForeColor = Color.FromArgb(230, 237, 243),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(txt);
        }

        private void AddLabel(string text, int x, int y)
        {
            this.Controls.Add(new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(139, 148, 158),
                AutoSize = true,
                Location = new Point(x, y)
            });
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text))
            {
                MessageBox.Show("Please fill all required fields (*).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var sql = @"INSERT INTO users (full_name, email, password_hash, role, age, income, gender, caste, state)
                            VALUES (@n, @e, @p, 'citizen', @a, @i, @g, @c, @s)";
                var prms = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@n", txtName.Text.Trim()),
                    new NpgsqlParameter("@e", txtEmail.Text.Trim()),
                    new NpgsqlParameter("@p", txtPassword.Text.Trim()),
                    new NpgsqlParameter("@a", int.Parse(txtAge.Text.Trim())),
                    new NpgsqlParameter("@i", string.IsNullOrWhiteSpace(txtIncome.Text) ? 0 : decimal.Parse(txtIncome.Text)),
                    new NpgsqlParameter("@g", cmbGender.SelectedItem.ToString()),
                    new NpgsqlParameter("@c", cmbCaste.SelectedItem.ToString()),
                    new NpgsqlParameter("@s", cmbState.SelectedItem.ToString())
                };
                DBHelper.ExecuteNonQuery(sql, prms);
                MessageBox.Show("Account created successfully! Please login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                new LoginForm().Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}