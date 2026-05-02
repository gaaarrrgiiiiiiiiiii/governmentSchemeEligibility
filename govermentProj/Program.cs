using govermentProj.Forms;
using OfflineGovSchemeSystem.Forms;
using System;
using System.Windows.Forms;

namespace govermentProj
{
    static class Program
    {
        public static Models.User CurrentUser { get; set; }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}