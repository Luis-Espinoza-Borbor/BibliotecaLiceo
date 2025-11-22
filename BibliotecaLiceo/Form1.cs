using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BibliotecaLiceo
{
    public partial class Form1 : Form
    {
        List<Libro> inventario = Libro.GenerarCatalogo();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ActualizarGrid();
        }

        private void ActualizarGrid()
        {
            dgvLibros.DataSource = null;
            dgvLibros.DataSource = inventario;

            if (dgvLibros.Columns["Id"] != null)
            {
                dgvLibros.Columns["Id"].Visible = false;
            }

            dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnSolicitar_Click(object sender, EventArgs e)
        {

            if (dgvLibros.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione un libro del listado.",
                                "Selección requerida",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            Libro libroSeleccionado = (Libro)dgvLibros.SelectedRows[0].DataBoundItem;

            if (libroSeleccionado.Stock <= 0)
            {
                MessageBox.Show($"El libro '{libroSeleccionado.Titulo}' no está disponible momentáneamente.",
                                "Stock Agotado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            FormConfirmacion formConf = new FormConfirmacion(libroSeleccionado);

            if (formConf.ShowDialog() == DialogResult.OK)
            {
                ActualizarGrid();
            }
        }
    }
}