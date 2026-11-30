using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_De_Salud_Forms
{
    public class Medico
    {
        public string NombreCompleto { get; set; }

        public Medico(string nombreCompleto)
        {
            NombreCompleto = nombreCompleto;
        }

        public override string ToString()
        {
            return NombreCompleto;
        }
    }
}
