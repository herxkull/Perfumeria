using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perfumeria.CapaDatos
{
    public class CD_Proveedor : Conexion
    {
        // READ
        public List<Proveedor> Listar()
        {
            List<Proveedor> lista = new List<Proveedor>();
            try
            {
                SqlCommand comando = new SqlCommand("SELECT ProveedorID, NombreEmpresa, ContactoNombre, Telefono, Email FROM Proveedores", AbrirConexion());
                comando.CommandType = CommandType.Text;

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Proveedor()
                        {
                            ProveedorID = Convert.ToInt32(dr["ProveedorID"]),
                            NombreEmpresa = dr["NombreEmpresa"].ToString(),
                            ContactoNombre = dr["ContactoNombre"].ToString(),
                            Telefono = dr["Telefono"].ToString(),
                            Email = dr["Email"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
            finally { CerrarConexion(); }
            return lista;
        }

        // CREATE & UPDATE (Usando el Procedimiento Almacenado)
        public bool Guardar(Proveedor obj, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;
            try
            {
                SqlCommand comando = new SqlCommand("sp_GuardarProveedor", AbrirConexion());
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.AddWithValue("@ID", obj.ProveedorID); // Si es 0 inserta, si > 0 actualiza
                comando.Parameters.AddWithValue("@Nombre", obj.NombreEmpresa);
                comando.Parameters.AddWithValue("@Contacto", obj.ContactoNombre);
                comando.Parameters.AddWithValue("@Telefono", obj.Telefono);
                comando.Parameters.AddWithValue("@Email", obj.Email);

                respuesta = comando.ExecuteNonQuery() > 0;
            }
            catch (Exception ex) { respuesta = false; Mensaje = ex.Message; }
            finally { CerrarConexion(); }
            return respuesta;
        }

        // DELETE
        public bool Eliminar(int id, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;
            try
            {
                SqlCommand comando = new SqlCommand("DELETE FROM Proveedores WHERE ProveedorID = @ID", AbrirConexion());
                comando.Parameters.AddWithValue("@ID", id);
                respuesta = comando.ExecuteNonQuery() > 0;
            }
            catch (Exception ex) { respuesta = false; Mensaje = ex.Message; }
            finally { CerrarConexion(); }
            return respuesta;
        }
    }
}
