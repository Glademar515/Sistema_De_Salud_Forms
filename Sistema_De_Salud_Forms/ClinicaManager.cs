using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_De_Salud_Forms
{
    public class ClinicaManager
    {
        private static ClinicaManager PRIVinstancia;

        public List<Paciente> Pacientes { get; private set; }

        private ClinicaManager()
        {
            Pacientes = new List<Paciente>();
        }

        public static ClinicaManager ObtenerInstancia()
        {
            if (PRIVinstancia == null)
            {
                PRIVinstancia = new ClinicaManager();
            }
            return PRIVinstancia;
        }
    }
}
