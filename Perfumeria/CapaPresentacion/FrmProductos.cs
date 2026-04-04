using ClosedXML.Excel;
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
    public partial class FrmProductos : Form
    {
        private List<Producto> _listaProductosOriginal;

        public FrmProductos()
        {
            InitializeComponent();
        }

        // Se ejecuta al abrir el formulario
        private void FrmProductos_Load(object sender, EventArgs e)
        {
            CargarGrid();
        }

        private void CargarGrid()
        {
            // Guardamos los datos en nuestra lista global
            _listaProductosOriginal = new CD_Producto().Listar();

            // Asignamos esa lista al Grid
            dgvProductos.DataSource = _listaProductosOriginal;

            if (dgvProductos.Columns.Count > 0)
            {
                dgvProductos.Columns["ProductoID"].Visible = false;
                dgvProductos.Columns["CategoriaID"].Visible = false;
                dgvProductos.Columns["ProveedorID"].Visible = false;

                dgvProductos.Columns["PrecioVenta"].DefaultCellStyle.Format = "C2";
            }

            // Llamamos a nuestro nuevo método para contar
            ActualizarConteo();
        }

        // Nuevo método para el Label
        private void ActualizarConteo()
        {
            if (dgvProductos.Rows.Count > 0)
            {
                lblTotalProductos.Text = $"Total de productos en vista: {dgvProductos.Rows.Count}";
            }
            else
            {
                lblTotalProductos.Text = "Total de productos: 0";
            }
        }
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            mtnProducto frmMantenimiento = new mtnProducto(0);

            // ShowDialog pausa este form hasta que el usuario cierre la ventana de mantenimiento
            frmMantenimiento.ShowDialog();

            // Cuando se cierra mtnProducto, refrescamos la tabla para ver el nuevo producto
            CargarGrid();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            // Validamos que el usuario haya seleccionado una fila en el DataGridView
            if (dgvProductos.SelectedRows.Count > 0)
            {
                // Extraemos el ID del producto de la fila seleccionada
                int idSeleccionado = Convert.ToInt32(dgvProductos.CurrentRow.Cells["ProductoID"].Value);

                // Abrimos el form pasándole el ID real (mayor a 0 indica Editar)
                mtnProducto frmMantenimiento = new mtnProducto(idSeleccionado);
                frmMantenimiento.ShowDialog();

                CargarGrid(); // Refrescamos al terminar
            }
            else
            {
                MessageBox.Show("Por favor, seleccione toda la fila del producto que desea editar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count > 0)
            {
                DialogResult respuesta = MessageBox.Show("¿Está seguro de eliminar este producto del inventario?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    int idSeleccionado = Convert.ToInt32(dgvProductos.CurrentRow.Cells["ProductoID"].Value);
                    string mensaje;

                    bool exito = new CD_Producto().Eliminar(idSeleccionado, out mensaje);

                    if (exito)
                    {
                        MessageBox.Show("Producto eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarGrid();
                    }
                    else
                    {
                        MessageBox.Show("No se puede eliminar: " + mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione el producto que desea eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGenerarExcel_Click(object sender, EventArgs e)
        {
            if (dgvProductos.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos en el inventario para exportar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Usamos SaveFileDialog para que el usuario elija dónde guardar el Excel
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel Workbook|*.xlsx";
                sfd.Title = "Guardar Reporte de Inventario";
                sfd.FileName = "Inventario_Perfumeria_" + DateTime.Now.ToString("yyyyMMdd");

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (XLWorkbook workbook = new XLWorkbook())
                    {
                        // Creamos una hoja de cálculo
                        var worksheet = workbook.Worksheets.Add("Inventario");

                        // 1. Escribimos los encabezados (saltando las columnas ocultas si lo deseas)
                        for (int i = 0; i < dgvProductos.Columns.Count; i++)
                        {
                            worksheet.Cell(1, i + 1).Value = dgvProductos.Columns[i].HeaderText;
                        }

                        // 2. Escribimos el contenido
                        for (int i = 0; i < dgvProductos.Rows.Count; i++)
                        {
                            for (int j = 0; j < dgvProductos.Columns.Count; j++)
                            {
                                // Agregamos un apóstrofe al inicio para que Excel trate códigos de barras como texto y no los redondee
                                worksheet.Cell(i + 2, j + 1).Value = "'" + dgvProductos.Rows[i].Cells[j].Value?.ToString();
                            }
                        }

                        // Ajustamos las columnas para que se vean bien
                        worksheet.Columns().AdjustToContents();

                        // Guardamos el archivo en la ruta elegida
                        workbook.SaveAs(sfd.FileName);
                        MessageBox.Show("¡Inventario exportado a Excel correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al exportar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            // Evitamos errores si la lista aún no ha cargado
            if (_listaProductosOriginal == null) return;

            string filtro = txtBuscar.Text.Trim().ToLower();

            // Si la caja de búsqueda está vacía, mostramos la lista completa
            if (string.IsNullOrEmpty(filtro))
            {
                dgvProductos.DataSource = _listaProductosOriginal;
            }
            else
            {
                // Usamos LINQ para filtrar en memoria (Súper rápido)
                // Busca coincidencias tanto en el nombre del perfume como en su código de barras
                var listaFiltrada = _listaProductosOriginal
                    .Where(p => p.NombreProducto.ToLower().Contains(filtro) ||
                                p.CodigoBarras.ToLower().Contains(filtro))
                    .ToList();

                dgvProductos.DataSource = listaFiltrada;
            }

            // Actualizamos el label porque ahora hay menos productos a la vista
            ActualizarConteo();
        }

        private void dgvProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // e.RowIndex >= 0 asegura que el usuario hizo clic en un dato válido y no en los títulos de las columnas
            if (e.RowIndex >= 0)
            {
                // Reutilizamos toda la lógica que ya habías programado en tu botón Editar!
                btnEditar_Click(sender, e);
            }
        }

        private void dgvProductos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Validamos que estemos dibujando una fila válida
            if (e.RowIndex >= 0 && dgvProductos.Rows.Count > 0)
            {
                try
                {
                    // Obtenemos los valores de Stock actual y mínimo de esa fila
                    int stockActual = Convert.ToInt32(dgvProductos.Rows[e.RowIndex].Cells["StockActual"].Value);
                    int stockMinimo = Convert.ToInt32(dgvProductos.Rows[e.RowIndex].Cells["StockMinimo"].Value);

                    // Si el stock es crítico, pintamos el fondo de la celda de rojo claro (LightCoral)
                    if (stockActual <= stockMinimo)
                    {
                        dgvProductos.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                        // Opcional: Cambiar la letra a blanco o negrita para que resalte más
                        // dgvProductos.Rows[e.RowIndex].DefaultCellStyle.ForeColor = System.Drawing.Color.White;
                    }
                    else
                    {
                        // Si está bien, lo dejamos blanco para que no se quede pegado el color al hacer búsquedas
                        dgvProductos.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.White;
                    }
                }
                catch
                {
                    // Un bloque catch vacío aquí previene que la app se caiga si la tabla se está redibujando en un mal momento
                }
            }
        }
    }
}
    
    
