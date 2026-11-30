using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_De_Salud_Forms
{
    public class Cita
    {
        public string Codigo { get; set; }
        public Paciente Paciente { get; set; }
        public Medico Medico { get; set; }
        public string Caso { get; set; }
        public DateTime FechaCita { get; set; }
        public DateTime FechaRegistro { get; set; }

        public string GenerarRecibo()
        {
            string pacienteTexto = Paciente != null ? Paciente.ToString() : "Sin paciente";
            string medicoTexto = Medico != null ? Medico.ToString() : "Sin médico";

            return string.Join(Environment.NewLine,
                "====================================",
                "           RECIBO DE CITA           ",
                "====================================",
                $"Código:          {Codigo}",
                $"Registrada el:   {FechaRegistro:dd/MM/yyyy HH:mm:ss}",
                "------------------------------------",
                $"Paciente:        {pacienteTexto}",
                $"Médico:          {medicoTexto}",
                $"Caso:            {Caso}",
                $"Día programado:  {FechaCita:dd/MM/yyyy HH:mm}",
                "===================================="
            );
        }
    }
}
