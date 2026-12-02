using System;
using System.Windows.Forms;
using Purupuru.ThreeLayer.Common;

namespace Purupuru.ThreeLayer.Screens
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            AppSettings settings;
            try
            {
                settings = AppSettings.Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Startup", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new CustomerListForm(settings));
        }
    }
}
