using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_De_Salud_Forms
{
    public class Medico
    {
        public string Nombre { get; set; }
        public EspecialidadesMedico Especialidad { get; set; }
        public string InfoCompleta => $"{Nombre} - {Especialidad?.Nombre}";
    }
}
