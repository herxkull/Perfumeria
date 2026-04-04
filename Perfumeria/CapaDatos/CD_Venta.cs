using Perfumeria.CapaModelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perfumeria.CapaDatos
{
    public class CD_Venta : Conexion
    {
        // Método transaccional para guardar toda la venta de una vez
        public bool RegistrarVenta(Venta objVenta, DataTable DetalleVenta, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;
            try
            {
                // Usamos un procedimiento almacenado diseñado para recibir la tabla de detalles (Type Table)
                // O ejecutamos la cabecera, obtenemos el ID, y hacemos un ciclo foreach para los detalles.
                // Por simplicidad, aquí asumimos el ciclo foreach basado en nuestra estructura inicial:

                SqlConnection con = AbrirConexion();
                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    // 1. Insertar Venta
                    SqlCommand cmdVenta = new SqlCommand("INSERT INTO Ventas (UsuarioID, ClienteID, TotalVenta) OUTPUT inserted.VentaID VALUES (@UsuarioID, @ClienteID, @Total)", con, transaccion);
                    cmdVenta.Parameters.AddWithValue("@UsuarioID", objVenta.UsuarioID);
                    cmdVenta.Parameters.AddWithValue("@ClienteID", objVenta.ClienteID);
                    cmdVenta.Parameters.AddWithValue("@Total", objVenta.TotalVenta);

                    int idVentaGenerado = (int)cmdVenta.ExecuteScalar();

                    // 2. Insertar Detalles (Iterando el DataGridView convertido a DataTable)
                    foreach (DataRow row in DetalleVenta.Rows)
                    {
                        SqlCommand cmdDetalle = new SqlCommand("INSERT INTO DetalleVentas (VentaID, ProductoID, Cantidad, PrecioUnitario) VALUES (@VentaID, @ProductoID, @Cantidad, @Precio)", con, transaccion);
                        cmdDetalle.Parameters.AddWithValue("@VentaID", idVentaGenerado);
                        cmdDetalle.Parameters.AddWithValue("@ProductoID", Convert.ToInt32(row["ProductoID"]));
                        cmdDetalle.Parameters.AddWithValue("@Cantidad", Convert.ToInt32(row["Cantidad"]));
                        cmdDetalle.Parameters.AddWithValue("@Precio", Convert.ToDecimal(row["PrecioVenta"]));
                        cmdDetalle.ExecuteNonQuery();
                    }

                    transaccion.Commit(); // Confirmar transacción
                    respuesta = true;
                }
                catch (Exception ex)
                {
                    transaccion.Rollback(); // Revertir si hay error
                    Mensaje = ex.Message;
                }
            }
            catch (Exception ex) { Mensaje = ex.Message; }
            finally { CerrarConexion(); }

            return respuesta;
        }
    }
}
