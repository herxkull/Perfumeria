using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perfumeria.CapaModelo
{

    public class Usuario
    {
        public int UsuarioID { get; set; }
        public string NombreUsuario { get; set; }

        // Almacena el Hash de la contraseña, no la palabra real
        public string PasswordHash { get; set; }

        public string Clave { get; set; }
        // Define si es 'Admin' o 'Vendedor'
        public string Rol { get; set; }

        public bool Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}