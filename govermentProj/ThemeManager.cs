using System.Drawing;
using System.Windows.Forms;

namespace govermentProj
{
    public static class ThemeManager
    {
        public static bool IsDarkMode { get; set; } = true;
        
        // Additional settings
        public static float FontScale { get; set; } = 1.0f;
        public static bool NotificationsEnabled { get; set; } = true;

        public static Color BackgroundColor => IsDarkMode ? Color.FromArgb(18, 18, 18) : Color.White;
        public static Color ForegroundColor => IsDarkMode ? Color.White : Color.Black;
        public static Color PanelColor => IsDarkMode ? Color.FromArgb(43, 43, 43) : Color.FromArgb(240, 240, 240);
        public static Color SecondaryPanelColor => IsDarkMode ? Color.FromArgb(30, 30, 30) : Color.FromArgb(250, 250, 250);
        public static Color AccentColor => IsDarkMode ? Color.FromArgb(163, 230, 53) : Color.SteelBlue; // Lime Green
        public static Color SecondaryTextColor => IsDarkMode ? Color.LightGray : Color.DimGray;
        public static Color BorderColor => IsDarkMode ? Color.FromArgb(70, 70, 70) : Color.LightGray;

        // Apply theme recursively
        public static void ApplyTheme(Control control)
        {
            if (control is Form form)
            {
                form.BackColor = BackgroundColor;
                form.ForeColor = ForegroundColor;
            }
            
            foreach (Control child in control.Controls)
            {
                ApplyThemeToControl(child);
            }
        }

        private static void ApplyThemeToControl(Control control)
        {
            // Don't override explicitly styled specific controls
            if (control.Tag != null && control.Tag.ToString().StartsWith("IgnoreTheme"))
                return;

            if (control is Panel panel)
            {
                if (panel.BackColor != AccentColor && panel.BackColor != Color.DarkSlateGray)
                {
                    // Basic panel color
                    panel.BackColor = PanelColor;
                    panel.ForeColor = ForegroundColor;
                }
            }
            else if (control is Button button)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                
                // Allow buttons to keep semantic colors if explicitly set, else use accent
                if (button.BackColor != Color.SeaGreen && button.BackColor != Color.IndianRed && button.BackColor != Color.Orange)
                {
                    button.BackColor = AccentColor;
                    button.ForeColor = IsDarkMode ? Color.Black : Color.White;
                }
            }
            else if (control is Label label)
            {
                // Preserve specific colors for badges/status
                if (label.ForeColor != Color.SeaGreen && label.ForeColor != Color.IndianRed && label.ForeColor != Color.Orange && label.ForeColor != Color.White)
                {
                    label.ForeColor = ForegroundColor;
                }
            }
            else if (control is TextBox || control is ComboBox || control is ListBox || control is NumericUpDown)
            {
                control.BackColor = IsDarkMode ? Color.FromArgb(60, 60, 60) : Color.White;
                control.ForeColor = ForegroundColor;
            }
            else if (control is DataGridView dgv)
            {
                dgv.BackgroundColor = BackgroundColor;
                dgv.DefaultCellStyle.BackColor = PanelColor;
                dgv.DefaultCellStyle.ForeColor = ForegroundColor;
                dgv.DefaultCellStyle.SelectionBackColor = AccentColor;
                dgv.DefaultCellStyle.SelectionForeColor = IsDarkMode ? Color.Black : Color.White;
                
                dgv.ColumnHeadersDefaultCellStyle.BackColor = AccentColor;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = IsDarkMode ? Color.Black : Color.White;
                dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = AccentColor;
                dgv.EnableHeadersVisualStyles = false;
                
                dgv.GridColor = BorderColor;
                dgv.RowHeadersVisible = false;
                dgv.AlternatingRowsDefaultCellStyle.BackColor = SecondaryPanelColor;
            }

            // Apply font scale dynamically if requested (can be dangerous for complex layouts)
            if (FontScale != 1.0f)
            {
                control.Font = new Font(control.Font.FontFamily, control.Font.Size * FontScale, control.Font.Style);
            }

            foreach (Control child in control.Controls)
            {
                ApplyThemeToControl(child);
            }
        }
    }
}
