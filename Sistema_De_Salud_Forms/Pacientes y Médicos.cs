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
    public partial class Pacientes_y_Médicos : Form
    {
        public Pacientes_y_Médicos()
        {
            InitializeComponent();
        }
        private void Pacientes_y_Médicos_Load(object sender, EventArgs e)
        {
            var manager = ClinicaManager.ObtenerInstancia();
            cmbMedicos.DataSource = manager.Medicos;
            cmbMedicos.DisplayMember = "InfoCompleta";
        }

        private void cmbMedicos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMedicos.SelectedItem is Medico medico)
            {
                lblMedicoSeleccionado.Text = $"Médico elegido: {medico.InfoCompleta}";
            }
        }
    }
}
