using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perfumeria.CapaModelo
{
    public class Producto
    {
        // Identificador único autoincrementable en BD
        public int ProductoID { get; set; }

        // Código de barras para escáner o búsqueda rápida
        public string CodigoBarras { get; set; }

        // Nombre descriptivo del artículo
        public string NombreProducto { get; set; }

        // Detalle adicional del producto
        public string Descripcion { get; set; }

        // Relación con la tabla Categorías
        public int CategoriaID { get; set; }

        // Relación con la tabla Proveedores
        public int ProveedorID { get; set; }

        // Precio al que se ofrece al público
        public decimal PrecioVenta { get; set; }

        // Cantidad física disponible en bodega
        public int StockActual { get; set; }

        // Límite mínimo para disparar alertas de reabastecimiento
        public int StockMinimo { get; set; }
    }
}
