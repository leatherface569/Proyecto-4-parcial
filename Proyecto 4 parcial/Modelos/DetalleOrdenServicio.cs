using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("OrdenServicios")]
    public class DetalleOrdenServicio
    {
        [Column("IdServicio")]
        public int ServicioId { get; set; }

        [NotMapped]
        public string Nombre { get; set; }
        public int Cantidad { get; set; }

        [Column("PrecioAplicado")]
        public decimal Precio { get; set; }

        [NotMapped]
        public decimal Subtotal
        {
            get
            {
                return Cantidad * Precio - Descuento;
            }
        }

        [Column("IdOrden")]
        public int OrdenId { get; set; }
        public decimal Descuento { get; set; }
        public string Observaciones { get; set; }

        //Constructor de la clase DetalleOrdenServicio.
        public DetalleOrdenServicio()
        {
        }

        //Constructor de la clase DetalleOrdenServicio.
        public DetalleOrdenServicio(int servicioId, string nombre, int cantidad, decimal precio)
        {
            ServicioId = servicioId;
            Nombre = nombre;
            Cantidad = cantidad;
            Precio = precio;
        }
    }
}
