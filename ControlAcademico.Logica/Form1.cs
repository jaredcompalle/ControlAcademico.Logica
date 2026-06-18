using System;
using System.Windows.Forms;
using ControlAcademico.Logica;

namespace ControlAcademico.Logica
{
    public partial class Form1 : Form
    {
        private GestorAcademico miControlador;

        public Form1()
        {
            InitializeComponent();
            miControlador = new GestorAcademico();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtMateria.Text;
            double nota = Convert.ToDouble(txtCalificacion.Text);
            int creditos = Convert.ToInt32(txtCreditos.Text);

            miControlador.AgregarMateria(new Materia(nombre, nota, creditos));

            ActualizarPantalla();
            LimpiarCamposIngreso();
        }

        private void btnPredecir_Click(object sender, EventArgs e)
        {
            double meta = Convert.ToDouble(txtMetaPromedio.Text);
            int creditosFaltantes = Convert.ToInt32(txtCreditosFaltantes.Text);

            double notaRequerida = miControlador.CalcularNotaNecesaria(meta, creditosFaltantes);

            lblPrediccion.Text = notaRequerida.ToString("F2");
        }

        private void ActualizarPantalla()
        {
            lstMaterias.Items.Clear();
            foreach (Materia m in miControlador.ListaMaterias)
            {
                lstMaterias.Items.Add($"{m.Nombre} | {m.Creditos} | {m.Calificacion}");
            }

            lblPromedio.Text = miControlador.CalcularPromedioPonderado().ToString("F2");
        }

        private void LimpiarCamposIngreso()
        {
            txtMateria.Clear();
            txtCalificacion.Clear();
            txtCreditos.Clear();
            txtMateria.Focus();
        }
    }
}