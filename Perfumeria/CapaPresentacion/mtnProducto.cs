using Perfumeria.CapaDatos;
using Perfumeria.CapaModelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Perfumeria.CapaPresentacion
{
    public partial class mtnProducto : Form
    {
        private int _idProducto = 0;
        public mtnProducto(int idProducto = 0)
        {
            InitializeComponent();
            _idProducto = idProducto;
        }

        private void mtnProducto_Load(object sender, EventArgs e)
        {
            CargarListasDesplegables();

            if (_idProducto > 0)
            {
                this.Text = "Editar Perfume";
                CargarDatosProducto();
            }
            else
            {
                this.Text = "Nuevo Perfume";
            }
        }

        private void CargarListasDesplegables()
        {
            cmbCategoria.DataSource = new CD_Categoria().Listar();
            cmbCategoria.DisplayMember = "NombreCategoria";
            cmbCategoria.ValueMember = "CategoriaID";

            cmbProveedor.DataSource = new CD_Proveedor().Listar();
            cmbProveedor.DisplayMember = "NombreEmpresa";
            cmbProveedor.ValueMember = "ProveedorID";
        }

        private void CargarDatosProducto()
        {
            Producto objProducto = new CD_Producto().Listar().FirstOrDefault(p => p.ProductoID == _idProducto);

            if (objProducto != null)
            {
                txtCodigo.Text = objProducto.CodigoBarras;
                txtNombre.Text = objProducto.NombreProducto;
                cmbCategoria.SelectedValue = objProducto.CategoriaID;
                cmbProveedor.SelectedValue = objProducto.ProveedorID;
                txtPrecio.Text = objProducto.PrecioVenta.ToString("0.00");
                txtStock.Text = objProducto.StockActual.ToString();
            }
            else
            {
                MessageBox.Show("No se encontró la información del producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        // ====================================================================
        // EVENTOS KEYPRESS: VALIDACIÓN DE ENTRADA
        // ====================================================================

        // Validación para el STOCK (Solo números enteros)
        private void txtStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Si la tecla presionada NO es un control (como la tecla de borrar) y NO es un dígito (0-9)...
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                // ...entonces "Handled = true" cancela la tecla, haciendo que no se escriba nada.
                e.Handled = true;
            }
        }

        // Validación para el PRECIO (Números y un solo punto o coma decimal)
        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 1. Permitir números, retroceso (borrar), el punto y la coma.
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.') && (e.KeyChar != ','))
            {
                e.Handled = true;
            }

            // 2. Controlar que SOLO exista un separador decimal (evita que escriban "15.5.3")
            // Si ya hay un punto o una coma en el texto actual, bloqueamos el segundo.
            TextBox txt = sender as TextBox;
            if ((e.KeyChar == '.' || e.KeyChar == ',') && (txt.Text.Contains(".") || txt.Text.Contains(",")))
            {
                e.Handled = true;
            }
        }

        // ====================================================================
        // BOTONES DE ACCIÓN
        // ====================================================================

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Reemplazamos la coma por punto en caso de que el usuario haya escrito coma, 
                // para que el Convert.ToDecimal no falle dependiendo del idioma de Windows
                string precioFormateado = txtPrecio.Text.Replace(",", ".");

                Producto obj = new Producto()
                {
                    ProductoID = _idProducto,
                    CodigoBarras = txtCodigo.Text,
                    NombreProducto = txtNombre.Text,
                    CategoriaID = Convert.ToInt32(cmbCategoria.SelectedValue),
                    ProveedorID = Convert.ToInt32(cmbProveedor.SelectedValue),
                    // Usamos System.Globalization para asegurar que entienda el punto como decimal
                    PrecioVenta = Convert.ToDecimal(precioFormateado, System.Globalization.CultureInfo.InvariantCulture),
                    StockActual = Convert.ToInt32(txtStock.Text)
                };

                string mensaje = string.Empty;
                bool exito = false;
                CD_Producto cdProducto = new CD_Producto();

                if (_idProducto == 0)
                {
                    exito = cdProducto.Registrar(obj, out mensaje);
                }
                else
                {
                    exito = cdProducto.Editar(obj, out mensaje);
                }

                if (exito)
                {
                    MessageBox.Show("Datos guardados exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo guardar: " + mensaje, "Error Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Asegúrese de ingresar solo números válidos.", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
