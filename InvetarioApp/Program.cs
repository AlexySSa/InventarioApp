using InventarioApp.Forms;   // si tu carpeta se llama "forms" (todo minúscula)
using InventarioApp.Forms;
using RepoDb;                // <- importante
using System;
using System.Windows.Forms;

namespace InventarioApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Inicializar RepoDb para SQL Server
            GlobalConfiguration
                .Setup()
                .UseSqlServer();

            // Iniciar la app WinForms
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}
