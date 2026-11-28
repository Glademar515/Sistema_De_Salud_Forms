using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_De_Salud_Forms
{
    public partial class RegistrarPacientes : Form
    {
        public RegistrarPacientes()
        {
            InitializeComponent();
        }

        private void btnRegistrarPaciente_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string apellidos = txtApellidos.Text.Trim();
            string dni = txtDni.Text.Trim();
            string telefono = txtTelefono.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellidos) ||
                string.IsNullOrWhiteSpace(dni) || string.IsNullOrWhiteSpace(telefono))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            if (!int.TryParse(txtEdad.Text.Trim(), out int edad) || edad <= 0)
            {
                MessageBox.Show("Ingresa una edad válida.");
                return;
            }

            if (dni.Length != 8)
            {
                MessageBox.Show("El DNI debe tener 8 dígitos.");
                return;
            }

            var manager = ClinicaManager.ObtenerInstancia();
            manager.Pacientes.Add(new Paciente
            {
                Nombre = nombre,
                Apellidos = apellidos,
                Edad = edad,
                Dni = dni,
                Telefono = telefono
            });

            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = manager.Pacientes;

            txtNombre.Clear();
            txtApellidos.Clear();
            txtEdad.Clear();
            txtDni.Clear();
            txtTelefono.Clear();
            txtNombre.Focus();
        }
    }
}
