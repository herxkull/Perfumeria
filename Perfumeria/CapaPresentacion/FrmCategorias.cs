using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Perfumeria.CapaModelo;
using Perfumeria.CapaDatos;

namespace Perfumeria.CapaPresentacion
{
    public partial class FrmCategorias : Form
    {
        public FrmCategorias()
        {
            InitializeComponent();
        }

        private void FrmCategorias_Load(object sender, EventArgs e)
        {
            // Llenamos el combo de estado
            cmbEstado.Items.Add("Activo");
            cmbEstado.Items.Add("Inactivo");
            cmbEstado.SelectedIndex = 0;

            ListarCategorias();
        }

        private void ListarCategorias()
        {
            // Cargamos el grid con lo que devuelva la Capa de Datos
            dgvCategorias.DataSource = new CD_Categoria().Listar();

            // Ocultamos el ID para que el usuario no vea números técnicos
            if (dgvCategorias.Columns.Count > 0)
                dgvCategorias.Columns["CategoriaID"].Visible = false;
        }

        // ====================================================================
        // EVENTO: SELECCIONAR FILA PARA EDITAR
        // ====================================================================
        private void dgvCategorias_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Al hacer doble clic, pasamos los datos del grid a las cajas de texto
                txtId.Text = dgvCategorias.Rows[e.RowIndex].Cells["CategoriaID"].Value.ToString();
                txtNombre.Text = dgvCategorias.Rows[e.RowIndex].Cells["NombreCategoria"].Value.ToString();
                txtDescripcion.Text = dgvCategorias.Rows[e.RowIndex].Cells["Descripcion"].Value.ToString();

                // Si el estado en BD es "Activo" seleccionamos índice 0, sino 1
                // (Asumiendo que tu modelo tiene una propiedad Estado o similar)
            }
        }

        // ====================================================================
        // BOTÓN: GUARDAR (Crear o Editar)
        // ====================================================================
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre de la categoría es obligatorio.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Categoria obj = new Categoria()
            {
                // Si txtId está vacío es 0 (Nuevo), si tiene número es Editar
                CategoriaID = string.IsNullOrEmpty(txtId.Text) ? 0 : Convert.ToInt32(txtId.Text),
                NombreCategoria = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim()
            };

            string mensaje = string.Empty;
            // Llamamos al método de la Capa de Datos (que ya deberías tener en CD_Categoria)
            bool resultado = new CD_Categoria().Guardar(obj, out mensaje);

            if (resultado)
            {
                MessageBox.Show("Categoría guardada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                ListarCategorias();
            }
            else
            {
                MessageBox.Show("Error: " + mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Limpiar()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            cmbEstado.SelectedIndex = 0;
            txtNombre.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

