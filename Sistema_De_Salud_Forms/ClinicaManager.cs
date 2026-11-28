using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_De_Salud_Forms
{
    using System.Collections.Generic;

    public class ClinicaManager
    {
        private static ClinicaManager _instancia;

        public List<Paciente> Pacientes { get; private set; }
        public List<Medico> Medicos { get; private set; }

        private ClinicaManager()
        {
            Pacientes = new List<Paciente>();

            var dermatologia = new EspecialidadesMedico("Dermatología");
            var traumatologia = new EspecialidadesMedico("Traumatología");
            var psiquiatria = new EspecialidadesMedico("Psiquiatría");
            var quirurgica = new EspecialidadesMedico("Quirúrgica");
            var medicina = new EspecialidadesMedico("Medicina");

            Medicos = new List<Medico>
        {
            new Medico { Nombre = "Dr. Carlos Mendoza", Especialidad = dermatologia },
            new Medico { Nombre = "Dra. Valeria Ríos", Especialidad = traumatologia },
            new Medico { Nombre = "Dr. Jorge Paredes", Especialidad = psiquiatria },
            new Medico { Nombre = "Dra. Elena Torres", Especialidad = quirurgica },
            new Medico { Nombre = "Dr. Luis Salazar", Especialidad = medicina }
        };
        }

        public static ClinicaManager ObtenerInstancia()
        {
            if (_instancia == null)
            {
                _instancia = new ClinicaManager();
            }
            return _instancia;
        }
    }
}
