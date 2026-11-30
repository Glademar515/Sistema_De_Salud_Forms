using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_De_Salud_Forms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var formPacientes = new RegistrarPacientes();
            var formCitas = new Citas_y_Búsqueda();

            formCitas.Show();
            Application.Run(formPacientes);
        }
    }
}