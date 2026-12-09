using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("OrdenServicios")]
    //Representa un servicio incluido en una orden con cantidad, precio aplicado y descuento.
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
        //Prepara una instancia del modelo; la información solo se guarda cuando la capa de datos realiza la
        //operación correspondiente.
        public DetalleOrdenServicio()
        {
        }

        //Constructor de la clase DetalleOrdenServicio.
        //Prepara una instancia del modelo; la información solo se guarda cuando la capa de datos realiza la
        //operación correspondiente.
        public DetalleOrdenServicio(int servicioId, string nombre, int cantidad, decimal precio)
        {
            ServicioId = servicioId;
            Nombre = nombre;
            Cantidad = cantidad;
            Precio = precio;
        }
    }
}
