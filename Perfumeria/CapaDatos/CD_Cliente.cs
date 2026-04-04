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
  
        // Heredamos de la clase Conexion (que también debería estar en esta capa)
        public class CD_Cliente : Conexion
        {
            // Método para Registrar o Editar un Cliente
            public bool GuardarCliente(Cliente objCliente)
            {
                bool respuesta = false;
                try
                {
                    SqlCommand comando = new SqlCommand("sp_GuardarCliente", AbrirConexion());
                    comando.CommandType = CommandType.StoredProcedure;

                    // Pasamos los parámetros
                    // Si el ClienteID es 0, el SP hará un INSERT. Si es > 0, hará un UPDATE.
                    comando.Parameters.AddWithValue("@ID", objCliente.ClienteID);
                    comando.Parameters.AddWithValue("@Documento", objCliente.Documento);
                    comando.Parameters.AddWithValue("@NombreCompleto", objCliente.NombreCompleto);
                    comando.Parameters.AddWithValue("@Correo", objCliente.Correo);
                    comando.Parameters.AddWithValue("@Telefono", objCliente.Telefono);
                    comando.Parameters.AddWithValue("@Estado", objCliente.Estado);

                    respuesta = comando.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al guardar cliente: " + ex.Message);
                    respuesta = false;
                }
                finally
                {
                    CerrarConexion();
                }
                return respuesta;
            }

            // Método para listar todos los clientes (Ideal para un DataGridView o ComboBox)
            public DataTable ListarClientes()
            {
                DataTable tabla = new DataTable();
                try
                {
                    // Como es una consulta sencilla, podemos hacerla directa o usar un SP
                    string query = "SELECT ClienteID, Documento, NombreCompleto, Correo, Telefono, Estado FROM Clientes";
                    SqlCommand comando = new SqlCommand(query, AbrirConexion());
                    comando.CommandType = CommandType.Text;

                    SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                    adaptador.Fill(tabla);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al listar clientes: " + ex.Message);
                }
                finally
                {
                    CerrarConexion();
                }
                return tabla;
            }
        }
    }

