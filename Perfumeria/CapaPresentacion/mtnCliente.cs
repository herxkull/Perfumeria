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
using Perfumeria.CapaDatos;

namespace Perfumeria.CapaPresentacion
{
    public partial class mtnCliente : Form
    {
        // Variable para saber si editamos (>0) o creamos nuevo (0)
        private int _idCliente = 0;
        // Constructor adaptado para recibir el ID y el Documento preescrito
        public mtnCliente(int idCliente = 0, string documentoPreescrito = "")
        {
            InitializeComponent();

            _idCliente = idCliente;

            // Si Ventas nos mandó una cédula, la pegamos automáticamente
            if (!string.IsNullOrEmpty(documentoPreescrito))
            {
                txtDocumento.Text = documentoPreescrito;
            }
        }

        private void mtnCliente_Load(object sender, EventArgs e)
        {
            // Llenamos el ComboBox de Estado (1 = Activo, 0 = Inactivo)
            cmbEstado.Items.Add("Activo");
            cmbEstado.Items.Add("Inactivo");
            cmbEstado.SelectedIndex = 0; // Por defecto lo ponemos en "Activo"

            if (_idCliente > 0)
            {
                this.Text = "Editar Cliente";
                CargarDatosCliente();
            }
            else
            {
                this.Text = "Nuevo Cliente";
            }
        }
        // ====================================================================
        // MÉTODO: PRECARGAR DATOS AL EDITAR
        // ====================================================================
        private void CargarDatosCliente()
        {
            // La capa de datos de cliente nos devuelve un DataTable
            DataTable dtClientes = new CD_Cliente().ListarClientes();

            // Filtramos la tabla para buscar solo el ID que queremos
            DataRow[] filaEncontrada = dtClientes.Select("ClienteID = " + _idCliente);

            if (filaEncontrada.Length > 0)
            {
                txtDocumento.Text = filaEncontrada[0]["Documento"].ToString();
                txtNombre.Text = filaEncontrada[0]["NombreCompleto"].ToString();
                txtCorreo.Text = filaEncontrada[0]["Correo"].ToString();
                txtTelefono.Text = filaEncontrada[0]["Telefono"].ToString();

                // Revisamos si en la base de datos es TRUE (Activo) o FALSE (Inactivo)
                bool estado = Convert.ToBoolean(filaEncontrada[0]["Estado"]);
                cmbEstado.SelectedIndex = estado ? 0 : 1;
            }
            else
            {
                MessageBox.Show("No se encontraron los datos de este cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        // ====================================================================
        // BOTÓN: GUARDAR
        // ====================================================================
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtDocumento.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("La Cédula/Documento y el Nombre son obligatorios.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Empaquetamos los datos en la Entidad
            Cliente obj = new Cliente()
            {
                ClienteID = _idCliente,
                Documento = txtDocumento.Text.Trim(),
                NombreCompleto = txtNombre.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Estado = cmbEstado.SelectedIndex == 0 ? true : false
            };

            // Enviamos a SQL
            bool exito = new CD_Cliente().GuardarCliente(obj);

            if (exito)
            {
                MessageBox.Show("Cliente guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Al cerrarse, FrmVentas retomará el control
            }
            else
            {
                MessageBox.Show("Hubo un error al guardar. Verifique que el documento no esté registrado ya para otra persona.", "Error DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
