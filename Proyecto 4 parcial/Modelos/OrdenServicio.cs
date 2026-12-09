using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("OrdenesServicio")]
    //Relaciona el vehículo, su responsable, fechas y estado; también mantiene los servicios de la captura.
    public class OrdenServicio
    {
        [Key]
        [Column("IdOrden")]
        public int Id { get; set; }

        [NotMapped]
        public int ClienteId { get; set; }

        [NotMapped]
        public string NombreCliente { get; set; }

        [NotMapped]
        public string NombreMecanico { get; set; }

        [NotMapped]
        public string DatosVehiculo { get; set; }

        [Column("IdVehiculo")]
        public int VehiculoId { get; set; }

        [Column("IdMecanicoResponsable")]
        public int MecanicoId { get; set; }

        [Column("FechaIngreso")]
        public DateTime Fecha { get; set; }

        [Column("DescripcionFalla")]
        public string Descripcion { get; set; }

        [ConcurrencyCheck]
        public string Estado { get; set; } = "Recibida";

        private List<DetalleOrdenServicio> servicios = new List<DetalleOrdenServicio>();
        [NotMapped]
        //La lista se consulta desde fuera, pero se modifica con los métodos de la orden.
        public IReadOnlyList<DetalleOrdenServicio> Servicios
        {
            get
            {
                return servicios.AsReadOnly();
            }
        }

        //Metodo para agregar un servicio válido a la orden y evita que se repita.
        //Valida cantidad, precio y descuento antes de agregar el detalle; rechaza el servicio si ya está en
        //la lista.
        public void AgregarServicio(DetalleOrdenServicio detalle)
        {
            if (detalle == null || detalle.Cantidad <= 0 || detalle.Precio <= 0 || detalle.Descuento < 0 || detalle.Descuento > detalle.Cantidad * detalle.Precio)
                throw new ArgumentException("Revisa la cantidad, precio y descuento del servicio.");
            foreach (DetalleOrdenServicio registrado in servicios)
                if (registrado.ServicioId == detalle.ServicioId)
                    throw new RegistroDuplicadoException("El servicio ya está en la orden.");
            servicios.Add(detalle);
        }

        //Metodo para limpiar la lista interna antes de volver a cargar los servicios de la orden.
        //Vacía los detalles en memoria; por sí solo este método no elimina registros de SQL Server.
        public void LimpiarServicios()
        {
            servicios.Clear();
        }

        [NotMapped]
        public decimal Total
        {
            get
            {
                decimal total = TotalRefacciones;
                foreach (DetalleOrdenServicio detalle in Servicios)
                {
                    total += detalle.Subtotal;
                }

                return total;
            }
        }

        public bool Autorizada { get; set; }
        public DateTime? FechaAutorizacion { get; set; }
        public DateTime FechaEstimadaEntrega { get; set; } = DateTime.Today;
        public DateTime? FechaSalida { get; set; }
        public int KilometrajeIngreso { get; set; }
        public string Diagnostico { get; set; }
        public string Observaciones { get; set; }

        [NotMapped]
        public decimal TotalRefacciones { get; set; }

        //Constructor de la clase OrdenServicio.
        //Prepara una instancia del modelo; la información solo se guarda cuando la capa de datos realiza la
        //operación correspondiente.
        public OrdenServicio()
        {
        }

        //Constructor de la clase OrdenServicio.
        //Prepara una instancia del modelo; la información solo se guarda cuando la capa de datos realiza la
        //operación correspondiente.
        public OrdenServicio(int id, int clienteId, int vehiculoId, int mecanicoId, DateTime fecha, string descripcion, List<DetalleOrdenServicio> servicios)
        {
            Id = id;
            ClienteId = clienteId;
            VehiculoId = vehiculoId;
            MecanicoId = mecanicoId;
            Fecha = fecha;
            Descripcion = descripcion;
            if (servicios != null)
                foreach (DetalleOrdenServicio detalle in servicios)
                    AgregarServicio(detalle);
        }
    }
}
