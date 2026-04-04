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
using Perfumeria.CapaDatos;


namespace Perfumeria.CapaPresentacion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            // 1. Validar que no estén vacíos
            if (string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtClave.Text))
            {
                MessageBox.Show("Por favor, ingrese sus credenciales.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Intentar buscar al usuario en la Base de Datos
            // Usamos tu clase CD_Usuario (Capa Datos) para listar y buscar coincidencia
            Usuario objUsuario = new CD_Usuario().Listar()
                .FirstOrDefault(u => u.NombreUsuario == txtUsuario.Text && u.Clave == txtClave.Text && u.Estado == true);

            if (objUsuario != null)
            {
                // ¡ÉXITO! El usuario existe y está activo

                // 3. Instanciamos el Menú Principal pasando el objeto usuario encontrado
                FrmMenuPrincipal menu = new FrmMenuPrincipal(objUsuario);

                // 4. Mostramos el menú
                menu.Show();

                // 5. Ocultamos el login (no lo cerramos, solo lo ocultamos para que la App no finalice)
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos, o el usuario está inactivo.", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtClave.Clear();
                txtUsuario.Focus();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Bonus: Para que el usuario pueda dar "Enter" y loguearse rápido
        private void txtClave_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnIngresar_Click(sender, e);
            }
        } 

    }
}
