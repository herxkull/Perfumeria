using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Perfumeria.CapaModelo;

namespace Perfumeria.CapaDatos
{
    public class CD_Producto : Conexion
    {
        // READ: Listar con JOIN para obtener nombres en lugar de IDs
        public List<Producto> Listar()
        {
            List<Producto> lista = new List<Producto>();
            try
            {
                string query = @"SELECT p.ProductoID, p.CodigoBarras, p.NombreProducto, p.Descripcion, 
                                        c.CategoriaID, c.NombreCategoria, 
                                        pr.ProveedorID, pr.NombreEmpresa, 
                                        p.PrecioVenta, p.StockActual, p.StockMinimo 
                                 FROM Productos p
                                 INNER JOIN Categorias c ON p.CategoriaID = c.CategoriaID
                                 INNER JOIN Proveedores pr ON p.ProveedorID = pr.ProveedorID";

                SqlCommand comando = new SqlCommand(query, AbrirConexion());
                comando.CommandType = CommandType.Text;

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Producto()
                        {
                            ProductoID = Convert.ToInt32(dr["ProductoID"]),
                            CodigoBarras = dr["CodigoBarras"].ToString(),
                            NombreProducto = dr["NombreProducto"].ToString(),
                            Descripcion = dr["Descripcion"].ToString(),
                            // Así vinculamos las llaves foráneas en la Capa Modelo
                            CategoriaID = Convert.ToInt32(dr["CategoriaID"]),
                            ProveedorID = Convert.ToInt32(dr["ProveedorID"]),
                            PrecioVenta = Convert.ToDecimal(dr["PrecioVenta"]),
                            StockActual = Convert.ToInt32(dr["StockActual"]),
                            StockMinimo = Convert.ToInt32(dr["StockMinimo"])
                        });
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
            finally { CerrarConexion(); }
            return lista;
        }

        // CREATE: Usando el SP que creamos previamente
        public bool Registrar(Producto obj, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;
            try
            {
                SqlCommand comando = new SqlCommand("sp_RegistrarProducto", AbrirConexion());
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.AddWithValue("@Nombre", obj.NombreProducto);
                comando.Parameters.AddWithValue("@CatID", obj.CategoriaID);
                comando.Parameters.AddWithValue("@ProvID", obj.ProveedorID);
                comando.Parameters.AddWithValue("@Precio", obj.PrecioVenta);
                comando.Parameters.AddWithValue("@StockInicial", obj.StockActual);

                respuesta = comando.ExecuteNonQuery() > 0;
            }
            catch (Exception ex) { respuesta = false; Mensaje = ex.Message; }
            finally { CerrarConexion(); }
            return respuesta;
        }

        // UPDATE: Editar un producto existente
        public bool Editar(Producto obj, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;
            try
            {
                string query = @"UPDATE Productos SET 
                                 NombreProducto = @Nombre, 
                                 CategoriaID = @CatID, 
                                 ProveedorID = @ProvID, 
                                 PrecioVenta = @Precio 
                                 WHERE ProductoID = @ID";

                SqlCommand comando = new SqlCommand(query, AbrirConexion());
                comando.Parameters.AddWithValue("@Nombre", obj.NombreProducto);
                comando.Parameters.AddWithValue("@CatID", obj.CategoriaID);
                comando.Parameters.AddWithValue("@ProvID", obj.ProveedorID);
                comando.Parameters.AddWithValue("@Precio", obj.PrecioVenta);
                comando.Parameters.AddWithValue("@ID", obj.ProductoID);

                respuesta = comando.ExecuteNonQuery() > 0;
            }
            catch (Exception ex) { respuesta = false; Mensaje = ex.Message; }
            finally { CerrarConexion(); }
            return respuesta;
        }

        // DELETE: Eliminar producto (Nota: fallará si el producto ya tiene ventas registradas por la llave foránea)
        public bool Eliminar(int id, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;
            try
            {
                SqlCommand comando = new SqlCommand("DELETE FROM Productos WHERE ProductoID = @ID", AbrirConexion());
                comando.Parameters.AddWithValue("@ID", id);
                respuesta = comando.ExecuteNonQuery() > 0;
            }
            catch (Exception ex) { respuesta = false; Mensaje = ex.Message; }
            finally { CerrarConexion(); }
            return respuesta;
        }
    }
}
