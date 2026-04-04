using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perfumeria.CapaDatos
{
  
        public class Conexion
        {
            // 1. Cadena de conexión (ConnectionString)
            // Reemplaza 'TU_SERVIDOR' por el nombre de tu instancia de SQL (ej: .\SQLEXPRESS)
            private string cadena = "Server=HEROE\\SQLEXPRESS; Database=SistemaInventario; Integrated Security=True";

            // Objeto de conexión
            protected SqlConnection conectar = new SqlConnection();

            // 2. Método para abrir la conexión
            // Este método intenta conectar y retorna el objeto 'conectar'
            public SqlConnection AbrirConexion()
            {
                try
                {
                    conectar.ConnectionString = cadena;

                    // Solo abrimos si está cerrada
                    if (conectar.State == ConnectionState.Closed)
                    {
                        conectar.Open();
                    }
                }
                catch (Exception ex)
                {
                    // Documentación: Si hay error (servidor apagado, nombre mal escrito), se captura aquí
                    Console.WriteLine("Error al abrir la conexión: " + ex.Message);
                }
                return conectar;
            }

            // 3. Método para cerrar la conexión
            // Es vital cerrar el puente para no saturar el servidor de base de datos
            public void CerrarConexion()
            {
                try
                {
                    if (conectar.State == ConnectionState.Open)
                    {
                        conectar.Close();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al cerrar la conexión: " + ex.Message);
                }
            }
        }
    }

