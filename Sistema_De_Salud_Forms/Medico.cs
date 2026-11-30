using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_De_Salud_Forms
{
    public class Medico
    {
        //DEFINIR
        public string NombreCompleto { get; set; }

        //CONSTRUCOR
        public Medico(string nombreCompleto)
        {
            NombreCompleto = nombreCompleto;
        }

        //DEVOLVER VALORES DE NOMBRES AL FORMULARIO
        public override string ToString()
        {
            return NombreCompleto;
        }
    }
}
