using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Perfumeria.CapaModelo;


namespace Perfumeria.CapaPresentacion
{
    public partial class FrmMenuPrincipal : Form
    {
        // Variable global para almacenar toda la info del usuario conectado
        private Usuario _usuarioLogueado;

        // Modificamos el constructor para que obligatoriamente pida un Usuario
        public FrmMenuPrincipal(Usuario objUsuario)
        {
            InitializeComponent();
            _usuarioLogueado = objUsuario;
        }

        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {
            // 1. Imprimir la información en la barra de estado inferior
            lblUsuarioActual.Text = $"Usuario: {_usuarioLogueado.NombreUsuario}";
            lblRolActual.Text = $"Rol: {_usuarioLogueado.Rol}";

            // 2. CONTROL DE ACCESO (Escalabilidad)
            // Si NO es Admin, le quitamos el acceso a las entrañas del sistema
            if (_usuarioLogueado.Rol != "Admin")
            {
                // El empleado solo debería poder vender, registrar clientes (si lo pones en el menú de ventas) y cerrar sesión.
                menuMantenimiento.Visible = false;
                menuCompras.Visible = false;
                menuReportes.Visible = false;
            }
        }

        // ====================================================================
        // EVENTOS PARA EL MENÚ MANTENIMIENTO
        // ====================================================================

        private void menuProductos_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmProductos());
        }

        private void menuCategorias_Click(object sender, EventArgs e)
        {
            // Si aún no creas FrmCategorias, puedes dejarlo vacío o comentar la línea
            // AbrirFormularioHijo(new FrmCategorias()); 
        }

        private void menuClientes_Click(object sender, EventArgs e)
        {
            // Aquí abrirías el catálogo de clientes
            // AbrirFormularioHijo(new FrmCatalogoClientes());
        }

        private void menuProveedores_Click(object sender, EventArgs e)
        {
            // AbrirFormularioHijo(new FrmProveedores());
        }

        // ====================================================================
        // EVENTOS PARA VENTAS Y COMPRAS
        // ====================================================================

        private void menuRegistrarVenta_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmVentas());
        }

        private void menuRegistrarCompra_Click(object sender, EventArgs e)
        {
            // AbrirFormularioHijo(new FrmCompras());
        }

        // ====================================================================
        // EVENTOS PARA REPORTES
        // ====================================================================

        private void menuReporteVentas_Click(object sender, EventArgs e)
        {
            // AbrirFormularioHijo(new FrmReporteVentas());
        }



        // ====================================================================
        // EVENTO: CERRAR SESIÓN
        // ====================================================================
        private void menuCerrarSesion_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea salir del sistema?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close(); // Esto desencadenará el evento FormClosing
            }
        }

        // Evento que se dispara al intentar cerrar el MDI (por el botón o la 'X')
        private void FrmMenuPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Volvemos a mostrar el formulario de Login que estaba oculto
            Form frmLogin = Application.OpenForms["FrmLogin"];
            if (frmLogin != null)
            {
                frmLogin.Show();
            }
        }

        private void AbrirFormularioHijo(Form formularioHijo)
        {
            // 1. Buscamos si el formulario ya está abierto
            Form formularioAbierto = Application.OpenForms[formularioHijo.Name];

            if (formularioAbierto == null)
            {
                // 2. Si no está abierto, lo configuramos y mostramos
                formularioHijo.MdiParent = this; // Importante para que se quede dentro del MDI
                formularioHijo.Show();
            }
            else
            {
                // 3. Si ya existe, solo lo traemos al frente para que el usuario lo vea
                formularioAbierto.BringToFront();
            }
        }

    }
}

