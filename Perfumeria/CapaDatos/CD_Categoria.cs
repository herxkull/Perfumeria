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
    public class CD_Categoria : Conexion
    {
        // READ: Listar todas las categorías
        public List<Categoria> Listar()
        {
            List<Categoria> lista = new List<Categoria>();
            try
            {
                SqlCommand comando = new SqlCommand("SELECT CategoriaID, NombreCategoria, Descripcion FROM Categorias", AbrirConexion());
                comando.CommandType = CommandType.Text;

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Categoria()
                        {
                            CategoriaID = Convert.ToInt32(dr["CategoriaID"]),
                            NombreCategoria = dr["NombreCategoria"].ToString(),
                            Descripcion = dr["Descripcion"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
            finally { CerrarConexion(); }
            return lista;
        }

        public bool Guardar(Categoria obj, out string Mensaje)
        {
            bool resultado = false;
            Mensaje = string.Empty;

            try
            {
                using (SqlConnection oconexion = AbrirConexion())
                {
                    SqlCommand cmd;
                    if (obj.CategoriaID == 0)
                    {
                        // INSERTAR
                        string query = "INSERT INTO Categoria (NombreCategoria, Descripcion, Estado) VALUES (@nombre, @desc, @estado)";
                        cmd = new SqlCommand(query, oconexion);
                    }
                    else
                    {
                        // ACTUALIZAR
                        string query = "UPDATE Categoria SET NombreCategoria = @nombre, Descripcion = @desc, Estado = @estado WHERE CategoriaID = @id";
                        cmd = new SqlCommand(query, oconexion);
                        cmd.Parameters.AddWithValue("@id", obj.CategoriaID);
                    }

                    cmd.Parameters.AddWithValue("@nombre", obj.NombreCategoria);
                    cmd.Parameters.AddWithValue("@desc", obj.Descripcion);
                    cmd.Parameters.AddWithValue("@estado", obj.Estado);
                    cmd.CommandType = CommandType.Text;

                    int filas = cmd.ExecuteNonQuery();
                    if (filas > 0) resultado = true;
                }
            }
            catch (Exception ex)
            {
                resultado = false;
                Mensaje = ex.Message;
            }
            return resultado;
        }
 


        /*
        // CREATE: Agregar nueva categoría
        public bool Registrar(Categoria obj, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;
            try
            {
                SqlCommand comando = new SqlCommand("INSERT INTO Categorias (NombreCategoria, Descripcion) VALUES (@Nombre, @Desc)", AbrirConexion());
                comando.Parameters.AddWithValue("@Nombre", obj.NombreCategoria);
                comando.Parameters.AddWithValue("@Desc", obj.Descripcion);
                respuesta = comando.ExecuteNonQuery() > 0;
            }
            catch (Exception ex) { respuesta = false; Mensaje = ex.Message; }
            finally { CerrarConexion(); }
            return respuesta;
        }

        */
    }
}
