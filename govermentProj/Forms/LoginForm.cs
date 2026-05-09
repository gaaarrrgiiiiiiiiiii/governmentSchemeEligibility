using govermentProj;
using govermentProj.Database;
using govermentProj.Forms;
using govermentProj.Models;
using Npgsql;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace OfflineGovSchemeSystem.Forms
{
    public partial class LoginForm : Form
    {
        private Panel pnlLeft, pnlRight;
        private Label lblTitle, lblSubtitle, lblEmail, lblPassword;
        private TextBox txtEmail, txtPassword;
        private Button btnLogin, btnTogglePass;
        private LinkLabel lnkSignup, lnkAdmin;
        private PictureBox picLogo;
        private bool isAdminMode = false;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Text = "GovernS - Login";
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(13, 17, 23);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Left branding panel
            pnlLeft = new Panel
            {
                Size = new Size(350, 550),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(22, 27, 34)
            };
            this.Controls.Add(pnlLeft);

            // Right content panel
            pnlRight = new Panel
            {
                Size = new Size(550, 550),
                Location = new Point(350, 0),
                BackColor = Color.FromArgb(13, 17, 23)
            };
            this.Controls.Add(pnlRight);

            // Add accent border to left panel
            var accent = new Panel { Dock = DockStyle.Right, Width = 1, BackColor = Color.FromArgb(48, 54, 61) };
            pnlLeft.Controls.Add(accent);
            
            // Branding Logo Placeholder
            picLogo = new PictureBox
            {
                Size = new Size(100, 100),
                Location = new Point(125, 120),
                BackColor = Color.FromArgb(46, 160, 67, 30),
                SizeMode = PictureBoxSizeMode.CenterImage
            };
            StyleRoundPanel(picLogo, 100);
            pnlLeft.Controls.Add(picLogo);
            
            var logoIcon = new Label
            {
                Text = "GS",
                Font = new Font("Segoe UI", 30, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 160, 67),
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(22, 22)
            };
            picLogo.Controls.Add(logoIcon);

            pnlLeft.Controls.Add(new Label
            {
                Text = "GovernS",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(230, 237, 243),
                AutoSize = true,
                Location = new Point(70, 240)
            });

            pnlLeft.Controls.Add(new Label
            {
                Text = "Citizen Services Portal",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(139, 148, 158),
                AutoSize = true,
                Location = new Point(90, 290)
            });

            // Right side Login Form
            lblTitle = new Label
            {
                Text = "Welcome Back",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(230, 237, 243),
                AutoSize = true,
                Location = new Point(100, 80)
            };
            pnlRight.Controls.Add(lblTitle);

            lblSubtitle = new Label
            {
                Text = "Sign in to continue to your dashboard",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(139, 148, 158),
                AutoSize = true,
                Location = new Point(105, 125)
            };
            pnlRight.Controls.Add(lblSubtitle);

            lblEmail = MakeLabel("Email Address", 105, 180, pnlRight);
            txtEmail = MakeTextBox(105, 205, 340, pnlRight);

            lblPassword = MakeLabel("Password", 105, 260, pnlRight);
            txtPassword = MakeTextBox(105, 285, 300, pnlRight);
            txtPassword.PasswordChar = '●';

            btnTogglePass = new Button
            {
                Text = "👁",
                Size = new Size(40, 26),
                Location = new Point(405, 285),
                BackColor = Color.FromArgb(33, 38, 45),
                ForeColor = Color.FromArgb(139, 148, 158),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12),
                Cursor = Cursors.Hand
            };
            btnTogglePass.FlatAppearance.BorderColor = Color.FromArgb(139, 148, 158);
            btnTogglePass.Click += (s, e) => {
                txtPassword.PasswordChar = txtPassword.PasswordChar == '\0' ? '●' : '\0';
                btnTogglePass.ForeColor = txtPassword.PasswordChar == '\0' ? Color.FromArgb(56, 139, 253) : Color.FromArgb(139, 148, 158);
            };
            pnlRight.Controls.Add(btnTogglePass);

            chkRemember = new CheckBox
            {
                Text = "Remember me",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(139, 148, 158),
                Location = new Point(105, 340),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            pnlRight.Controls.Add(chkRemember);

            var lnkForgot = new LinkLabel
            {
                Text = "Forgot password?",
                Font = new Font("Segoe UI", 9),
                LinkColor = Color.FromArgb(56, 139, 253),
                Location = new Point(335, 342),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            pnlRight.Controls.Add(lnkForgot);

            btnLogin = new Button
            {
                Text = "Sign In",
                Size = new Size(340, 46),
                Location = new Point(105, 390),
                BackColor = Color.FromArgb(46, 160, 67),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            pnlRight.Controls.Add(btnLogin);

            pnlRight.Controls.Add(MakeLabel("Don't have an account?", 160, 460, pnlRight));

            lnkSignup = new LinkLabel
            {
                Text = "Create an account",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                LinkColor = Color.FromArgb(56, 139, 253),
                Location = new Point(290, 460),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lnkSignup.LinkClicked += (s, e) => { new SignupForm().Show(); this.Hide(); };
            pnlRight.Controls.Add(lnkSignup);

            lnkAdmin = new LinkLabel
            {
                Text = "Login as an admin",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                LinkColor = Color.FromArgb(139, 148, 158),
                Location = new Point(220, 490),
                AutoSize = true,
                Cursor = Cursors.Hand,
                Tag = "IgnoreTheme"
            };
            lnkAdmin.LinkClicked += (s, e) => {
                isAdminMode = !isAdminMode;
                if (isAdminMode)
                {
                    lblTitle.Text = "Admin Portal";
                    lblSubtitle.Text = "Sign in to manage schemes and applications";
                    lnkAdmin.Text = "Login as a citizen";
                    btnLogin.Text = "Admin Sign In";
                    btnLogin.BackColor = Color.FromArgb(31, 111, 235); // Blue for admin
                }
                else
                {
                    lblTitle.Text = "Welcome Back";
                    lblSubtitle.Text = "Sign in to continue to your dashboard";
                    lnkAdmin.Text = "Login as an admin";
                    btnLogin.Text = "Sign In";
                    btnLogin.BackColor = Color.FromArgb(46, 160, 67); // Green for citizen
                }
            };
            pnlRight.Controls.Add(lnkAdmin);

            this.ResumeLayout(false);
        }

        private void LoginForm_Load_1(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private CheckBox chkRemember;

        public LoginForm()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }

        

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter email and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var sql = "SELECT id, full_name, email, role, age, income, gender, caste, state FROM users WHERE email=@e AND password_hash=@p";
                var prms = new NpgsqlParameter[] {
                    new NpgsqlParameter("@e", txtEmail.Text.Trim()),
                    new NpgsqlParameter("@p", txtPassword.Text.Trim())
                };
                var dt = DBHelper.ExecuteQuery(sql, prms);
                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    Program.CurrentUser = new User
                    {
                        Id = Convert.ToInt32(row["id"]),
                        FullName = row["full_name"].ToString(),
                        Email = row["email"].ToString(),
                        Role = row["role"].ToString(),
                        Age = Convert.ToInt32(row["age"]),
                        Income = Convert.ToDecimal(row["income"]),
                        Gender = row["gender"].ToString(),
                        Caste = row["caste"].ToString(),
                        State = row["state"].ToString()
                    };
                    if (Program.CurrentUser.Role == "admin")
                    {
                        if (!isAdminMode) 
                        {
                            MessageBox.Show("Please use the 'Login as an admin' link for admin access.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        new AdminDashboardForm().Show();
                    }
                    else
                    {
                        if (isAdminMode) 
                        {
                            MessageBox.Show("Please use the Citizen login for citizen access.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        new DashboardForm().Show();
                    }
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Label MakeLabel(string text, int x, int y, Control parent)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(139, 148, 158),
                AutoSize = true,
                Location = new Point(x, y)
            };
            parent.Controls.Add(lbl);
            return lbl;
        }

        private TextBox MakeTextBox(int x, int y, int w, Control parent)
        {
            var txt = new TextBox
            {
                Size = new Size(w, 40),
                Location = new Point(x, y),
                BackColor = Color.FromArgb(33, 38, 45),
                ForeColor = Color.FromArgb(230, 237, 243),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            parent.Controls.Add(txt);
            return txt;
        }

        private void StyleRoundPanel(Control ctrl, int radius)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, ctrl.Width, ctrl.Height);
            ctrl.Region = new Region(path);
        }
    }
}