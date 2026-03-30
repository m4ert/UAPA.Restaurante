using System;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;

namespace Sistemarestaurante
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // 🔥 FORZAR ESPAÑOL EN TODA LA APP
            Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}