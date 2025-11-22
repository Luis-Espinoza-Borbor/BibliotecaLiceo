using System;
using System.Windows.Forms;

namespace BibliotecaLiceo
{
    public partial class FormConfirmacion : Form
    {
        Libro libroActual;

        public FormConfirmacion(Libro libroRecibido)
        {
            InitializeComponent();
            libroActual = libroRecibido;
        }

        private void FormConfirmacion_Load(object sender, EventArgs e)
        {
            lblLibro.Text = libroActual.Titulo;

            string fechaHoy = DateTime.Now.ToString("dd/MM/yyyy");

            string fechaDev = DateTime.Now.AddDays(7).ToString("dd/MM/yyyy");

            lblFecha.Text = $"Fecha de Préstamo: {fechaHoy}\nFecha de Devolución: {fechaDev}";
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            libroActual.Stock = libroActual.Stock - 1;

            string comprobante = "==================================\n" +
                                 "   INSTITUTO LICEO CRISTIANO   \n" +
                                 "==================================\n\n" +
                                 "COMPROBANTE DE PRÉSTAMO\n\n" +
                                 $"Estudiante: Espinoza Borbor Luis Alberto\n" +
                                 $"Libro: {libroActual.Titulo}\n" +
                                 $"Fecha Límite: {DateTime.Now.AddDays(7):dd/MM/yyyy}\n\n" +
                                 "==================================\n" +
                                 "Guarde este mensaje como constancia.";

            MessageBox.Show(comprobante, "Préstamo Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}