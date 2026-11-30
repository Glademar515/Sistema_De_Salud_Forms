using System;
using System.Collections.Generic;
using System.Linq;

namespace Sistema_De_Salud_Forms
{
    public class ClinicaManager
    {
        private static ClinicaManager _instancia;
        private int PRIVcontadorCitas = 0;

        public List<Paciente> Pacientes { get; private set; }
        public List<Medico> Medicos { get; private set; }
        public List<Cita> Citas { get; private set; }

        private ClinicaManager()
        {
            Pacientes = new List<Paciente>();
            Citas = new List<Cita>();
            Medicos = new List<Medico>
            {
                new Medico("Dr. Carlos Ramos"),
                new Medico("Dra. Lucía Caminos"),
                new Medico("Dr. Jorge Mendoza")
            };
        }

        //LLAMAR UNICA INSTANCIA
        public static ClinicaManager ObtenerInstancia()
        {
            if (_instancia == null)
            {
                _instancia = new ClinicaManager();
            }
            return _instancia;
        }

        //GENERAR CODIGO DE CITA
        public string GenerarCodigoCita()
        {
            PRIVcontadorCitas++;
            return $"CIT-{PRIVcontadorCitas:000}";
        }

        public Cita BuscarCitaPorCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return null;

            return Citas.FirstOrDefault(c =>
                string.Equals(c.Codigo, codigo.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }
}