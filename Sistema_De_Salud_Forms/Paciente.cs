using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_De_Salud_Forms
{
    public class Paciente
    {
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public int Edad { get; set; }
        public string Dni { get; set; }
        public string Telefono { get; set; }

        public Paciente(string nombre, string apellidos, int edad, string dni, string telefono)
        {
            Nombre = nombre;
            Apellidos = apellidos;
            Edad = edad;
            Dni = dni;
            Telefono = telefono;
        }
    }
}
