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
    public partial class FrmVentas : Form
    {

        // Variables globales para la matemática financiera
        private decimal subTotalVenta = 0;
        private decimal totalIVA = 0;
        private decimal totalPagar = 0;

        // Asumimos que al hacer Login, guardas el usuario aquí
        private Usuario usuarioActual = new Usuario() { UsuarioID = 1 }; // Dato temporal para pruebas

        public FrmVentas()
        {
            InitializeComponent();
        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            string documento = txtDocCliente.Text.Trim();

            // Si el cajero le da buscar sin escribir nada, no hacemos nada
            if (string.IsNullOrEmpty(documento)) return;

            // Buscamos al cliente en la base de datos
            Cliente objCliente = new CD_Cliente().ListarClientes().AsEnumerable()
                .Select(r => new Cliente
                {
                    ClienteID = r.Field<int>("ClienteID"),
                    Documento = r.Field<string>("Documento"),
                    NombreCompleto = r.Field<string>("NombreCompleto")
                }).FirstOrDefault(c => c.Documento == documento);

            if (objCliente != null)
            {
                // ¡Cliente encontrado! Cargamos sus datos
                txtIdCliente.Text = objCliente.ClienteID.ToString();
                txtNombreCliente.Text = objCliente.NombreCompleto;

                // Pasamos el cursor automáticamente al buscador de productos para agilizar la venta
                txtCodigoProd.Focus();
            }
            else
            {
                // CLIENTE NO ENCONTRADO: Le preguntamos al cajero si quiere agregarlo
                DialogResult respuesta = MessageBox.Show(
                    "El cliente con documento " + documento + " no está registrado.\n\n¿Desea registrarlo en este momento para continuar con la venta?",
                    "Cliente Nuevo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    // 1. Abrimos el formulario de mantenimiento de clientes (Modo Nuevo)
                    // Asumo que crearás un form llamado mtnCliente (similar a mtnProducto)
                    // Le pasamos el documento que el cajero ya había escrito para ahorrarle tiempo
                    mtnCliente frmNuevoCliente = new mtnCliente(0, documento);

                    // ShowDialog() pausa la venta hasta que termine de registrar al cliente
                    frmNuevoCliente.ShowDialog();

                    // 2. MAGIA: Una vez que cierra la ventana de registro, 
                    // simulamos que el cajero volvió a presionar el botón de "Buscar"
                    // para que cargue automáticamente al cliente que acaba de crear.
                    btnBuscarCliente_Click(sender, e);
                }
                else
                {
                    // Si dice que no quiere registrarlo, limpiamos los campos
                    txtIdCliente.Clear();
                    txtNombreCliente.Clear();
                    txtDocCliente.Focus();
                }
            }
        }

        private void btnBuscarProd_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigoProd.Text.Trim();
            Producto objProd = new CD_Producto().Listar().FirstOrDefault(p => p.CodigoBarras == codigo);

            if (objProd != null)
            {
                txtIdProducto.Text = objProd.ProductoID.ToString();
                txtNombreProd.Text = objProd.NombreProducto;
                txtPrecioProd.Text = objProd.PrecioVenta.ToString("0.00");
                txtStockProd.Text = objProd.StockActual.ToString();
                nudCantidad.Value = 1; // Reinicia la cantidad a 1 por defecto
                nudCantidad.Select(); // Pone el cursor en la cantidad
            }
            else
            {
                MessageBox.Show("Producto no existe o código incorrecto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                LimpiarCamposProducto();
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdProducto.Text))
            {
                MessageBox.Show("Debe buscar y seleccionar un producto primero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int stockActual = Convert.ToInt32(txtStockProd.Text);
            int cantidadDeseada = Convert.ToInt32(nudCantidad.Value);

            if (cantidadDeseada > stockActual)
            {
                MessageBox.Show($"¡Stock insuficiente! Solo hay {stockActual} unidades disponibles.", "Error de Inventario", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int idProd = Convert.ToInt32(txtIdProducto.Text);
            decimal precio = Convert.ToDecimal(txtPrecioProd.Text);
            decimal subTotalItem = precio * cantidadDeseada;

            // Revisar si el perfume ya está en el grid para sumar cantidades en vez de hacer otra fila
            bool existe = false;
            foreach (DataGridViewRow fila in dgvCarrito.Rows)
            {
                if (Convert.ToInt32(fila.Cells["IdProducto"].Value) == idProd)
                {
                    int cantidadPrevia = Convert.ToInt32(fila.Cells["Cantidad"].Value);

                    // Doble validación de stock al sumar
                    if ((cantidadPrevia + cantidadDeseada) > stockActual)
                    {
                        MessageBox.Show("La suma de cantidades supera el stock disponible.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    fila.Cells["Cantidad"].Value = cantidadPrevia + cantidadDeseada;
                    fila.Cells["SubTotal"].Value = (cantidadPrevia + cantidadDeseada) * precio;
                    existe = true;
                    break;
                }
            }

            if (!existe)
            {
                dgvCarrito.Rows.Add(new object[] { idProd, txtNombreProd.Text, precio, cantidadDeseada, subTotalItem });
            }

            CalcularMatematica();
            LimpiarCamposProducto();
        }

        // ====================================================================
        // 3. MATEMÁTICA FINANCIERA (Totales e Impuestos)
        // ====================================================================
        private void CalcularMatematica()
        {
            subTotalVenta = 0;

            // Sumar todos los items del carrito
            foreach (DataGridViewRow fila in dgvCarrito.Rows)
            {
                subTotalVenta += Convert.ToDecimal(fila.Cells["SubTotal"].Value);
            }

            // Cálculo del IVA (15%) y Total
            totalIVA = subTotalVenta * 0.15m;
            totalPagar = subTotalVenta + totalIVA;

            // Mostrar en pantalla
            lblSubTotal.Text = $"C$ {subTotalVenta:0.00}";
            lblIVA.Text = $"C$ {totalIVA:0.00}";
            lblTotal.Text = $"C$ {totalPagar:0.00}";
        }

        // Se ejecuta en automático cuando el vendedor digita cuánto pagó el cliente
        private void txtMontoPago_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMontoPago.Text))
                {
                    txtCambio.Text = "0.00";
                    return;
                }

                decimal dineroEntregado = Convert.ToDecimal(txtMontoPago.Text);
                decimal vuelto = dineroEntregado - totalPagar;

                // Solo muestra cambio si paga exacto o le sobra. Si le falta dinero, se queda en 0.
                txtCambio.Text = vuelto >= 0 ? vuelto.ToString("0.00") : "0.00";
            }
            catch
            {
                txtCambio.Text = "0.00";
            }
        }

        // ====================================================================
        // 4. REGISTRAR VENTA FINAL
        // ====================================================================


        private void btnRegistrarVenta_Click(object sender, EventArgs e)
        {
            if (dgvCarrito.Rows.Count == 0)
            {
                MessageBox.Show("El carrito está vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(txtIdCliente.Text))
            {
                MessageBox.Show("Debe seleccionar un cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar que el pago cubra el total
            decimal pago = string.IsNullOrWhiteSpace(txtMontoPago.Text) ? 0 : Convert.ToDecimal(txtMontoPago.Text);
            if (pago < totalPagar)
            {
                MessageBox.Show("El monto de pago es insuficiente.", "Fondos insuficientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Armamos la tabla de detalle para SQL
            DataTable detalleVenta = new DataTable();
            detalleVenta.Columns.Add("ProductoID", typeof(int));
            detalleVenta.Columns.Add("Cantidad", typeof(int));
            detalleVenta.Columns.Add("PrecioVenta", typeof(decimal));

            foreach (DataGridViewRow row in dgvCarrito.Rows)
            {
                detalleVenta.Rows.Add(
                    Convert.ToInt32(row.Cells["IdProducto"].Value),
                    Convert.ToInt32(row.Cells["Cantidad"].Value),
                    Convert.ToDecimal(row.Cells["Precio"].Value)
                );
            }

            Venta objVenta = new Venta()
            {
                UsuarioID = usuarioActual.UsuarioID,
                ClienteID = Convert.ToInt32(txtIdCliente.Text),
                TotalVenta = totalPagar
            };

            string mensaje = string.Empty;
            bool exito = new CD_Venta().RegistrarVenta(objVenta, detalleVenta, out mensaje);

            if (exito)
            {
                MessageBox.Show("Venta procesada con éxito.", "Venta Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvCarrito.Rows.Clear();
                CalcularMatematica();
                txtIdCliente.Clear(); txtDocCliente.Clear(); txtNombreCliente.Clear();
                txtMontoPago.Clear(); txtCambio.Clear();
            }
            else
            {
                MessageBox.Show("Error al registrar venta: " + mensaje, "Error DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método auxiliar para limpiar la zona de búsqueda
        private void LimpiarCamposProducto()
        {
            txtIdProducto.Clear();
            txtCodigoProd.Clear();
            txtNombreProd.Clear();
            txtPrecioProd.Clear();
            txtStockProd.Clear();
            nudCantidad.Value = 1;
            txtCodigoProd.Focus();
        }

        private void timerReloj_Tick(object sender, EventArgs e)
        {
            // Mostramos la fecha (Ej: 03/04/2026)
            lblFecha.Text = DateTime.Now.ToShortDateString();

            // Mostramos la hora en formato 12h con AM/PM (Ej: 12:36:31 AM)
            lblHora.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }
    }
}
    

