using System;
using System.Linq;
using System.Windows.Forms;

namespace Sistema_De_Salud_Forms
{
    public partial class Citas_y_Búsqueda : Form
    {
        public Citas_y_Búsqueda()
        {
            InitializeComponent();
            ConfigurarEventos();
            CargarDatosIniciales();
        }

        // --- Configuración y carga ---

        private void ConfigurarEventos()
        {
            cmbPacientes.Enter += (s, e) => CargarPacientes();
            cmbPacientes.DropDown += (s, e) => CargarPacientes();

            cmbMedicos.Enter += (s, e) => CargarMedicos();
            cmbMedicos.DropDown += (s, e) => CargarMedicos();
        }

        private void CargarDatosIniciales()
        {
            CargarPacientes();
            CargarMedicos();
            RefrescarTablaCitas();
        }

        private void CargarPacientes()
        {
            var manager = ClinicaManager.ObtenerInstancia();
            var seleccionado = cmbPacientes.SelectedItem as Paciente;

            cmbPacientes.DataSource = null;
            cmbPacientes.Items.Clear();

            foreach (var p in manager.Pacientes)
            {
                cmbPacientes.Items.Add(p);
            }

            if (seleccionado == null)
                return;

            foreach (var item in cmbPacientes.Items)
            {
                if (item is Paciente p && p.Dni == seleccionado.Dni)
                {
                    cmbPacientes.SelectedItem = item;
                    break;
                }
            }
        }

        private void CargarMedicos()
        {
            var manager = ClinicaManager.ObtenerInstancia();
            var seleccionado = cmbMedicos.SelectedItem as Medico;

            cmbMedicos.DataSource = null;
            cmbMedicos.Items.Clear();

            foreach (var m in manager.Medicos)
            {
                cmbMedicos.Items.Add(m);
            }

            if (seleccionado == null)
                return;

            foreach (var item in cmbMedicos.Items)
            {
                if (item is Medico m && m.NombreCompleto == seleccionado.NombreCompleto)
                {
                    cmbMedicos.SelectedItem = item;
                    break;
                }
            }
        }

        private void RefrescarTablaCitas()
        {
            var manager = ClinicaManager.ObtenerInstancia();

            dgvCitas.DataSource = null;
            if (manager.Citas.Count > 0)
            {
                dgvCitas.DataSource = manager.Citas.ToList();
            }
        }

        // --- Acciones de botones ---

        private void btnRegistrarCita_Click_1(object sender, EventArgs e)
        {
            CargarPacientes();
            CargarMedicos();

            var paciente = cmbPacientes.SelectedItem as Paciente;
            var medico = cmbMedicos.SelectedItem as Medico;
            string caso = txtCaso.Text.Trim();

            if (paciente == null)
            {
                MessageBox.Show("Selecciona un paciente.");
                return;
            }

            if (medico == null)
            {
                MessageBox.Show("Selecciona un médico.");
                return;
            }

            if (string.IsNullOrWhiteSpace(caso))
            {
                MessageBox.Show("Ingresa el caso de la cita.");
                return;
            }

            var manager = ClinicaManager.ObtenerInstancia();

            var nuevaCita = new Cita
            {
                Codigo = manager.GenerarCodigoCita(),
                Paciente = paciente,
                Medico = medico,
                Caso = caso,
                FechaCita = dtpFechaCita.Value,
                FechaRegistro = DateTime.Now
            };

            manager.Citas.Add(nuevaCita);
            RefrescarTablaCitas();

            txtRecibo.Text = nuevaCita.GenerarRecibo();
            LimpiarCampoCaso();
        }

        private void btnBuscarCita_Click_1(object sender, EventArgs e)
        {
            string codigoBuscado = txtBuscarCita.Text.Trim();

            if (string.IsNullOrWhiteSpace(codigoBuscado))
            {
                MessageBox.Show("Escribe un código de cita para buscar.");
                return;
            }

            var manager = ClinicaManager.ObtenerInstancia();
            Cita encontrada = manager.BuscarCitaPorCodigo(codigoBuscado);

            if (encontrada == null)
            {
                MessageBox.Show("No se encontró ninguna cita con ese código.");
                return;
            }

            txtRecibo.Text = encontrada.GenerarRecibo();
        }

        private void LimpiarCampoCaso()
        {
            txtCaso.Clear();
            txtCaso.Focus();
        }
    }
}