using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Personal_Diary_Application
{
    class Theme
    {
        public static bool IsDarkMode { get; private set; } = false;

        public static void ApplyDarkMode(Control control)
        {
            control.BackColor = Color.FromArgb(30, 30, 30);

            if (control.ForeColor != Color.Red)
                control.ForeColor = Color.White;

            foreach (Control child in control.Controls)
                ApplyDarkMode(child);

            IsDarkMode = true;
        }

        public static void ApplyLightMode(Control control)
        {
            control.BackColor = SystemColors.Control;

            if (control.ForeColor != Color.Red)
                control.ForeColor = SystemColors.ControlText;

            foreach (Control child in control.Controls)
                ApplyLightMode(child);

            IsDarkMode = false;
        }

        public static void ToggleTheme(Control control)
        {
            if (IsDarkMode)
                ApplyLightMode(control);
            else
                ApplyDarkMode(control);
        }

        public static void LoadTheme(Control control)
        {
            if (Properties.Settings.Default.DarkModeEnabled)
                ApplyDarkMode(control);
            else
                ApplyLightMode(control);
        }

        public static void SavePreference()
        {
            Properties.Settings.Default.DarkModeEnabled = IsDarkMode;
            Properties.Settings.Default.Save();
        }
    }
}
