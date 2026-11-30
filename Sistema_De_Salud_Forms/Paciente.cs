using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_De_Salud_Forms
{
    public class Paciente
    {
        //DEFINIR
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public int Edad { get; set; }
        public string Dni { get; set; }
        public string Telefono { get; set; }

        public string NombreCompleto => $"{Nombre} {Apellidos}".Trim();

        public Paciente() { }

        //CONSTRUCTOR
        public Paciente(string nombre, string apellidos, int edad, string dni, string telefono)
        {
            Nombre = nombre;
            Apellidos = apellidos;
            Edad = edad;
            Dni = dni;
            Telefono = telefono;
        }

        public override string ToString()
        {
            return NombreCompleto;
        }
    }
}