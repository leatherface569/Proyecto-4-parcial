namespace Proyecto_4_parcial.Modelos
{
    public class OrdenServicio
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int VehiculoId { get; set; }
        public int MecanicoId { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public List<DetalleOrdenServicio> Servicios { get; set; } = new List<DetalleOrdenServicio>();
        public decimal Total
        {
            get
            {
                decimal total = 0;
                foreach (DetalleOrdenServicio detalle in Servicios)
                {
                    total += detalle.Subtotal;
                }
                return total;
            }
        }

        public OrdenServicio() { }
        public OrdenServicio(int id, int clienteId, int vehiculoId, int mecanicoId,
            DateTime fecha, string descripcion, List<DetalleOrdenServicio> servicios)
        {
            Id = id;
            ClienteId = clienteId;
            VehiculoId = vehiculoId;
            MecanicoId = mecanicoId;
            Fecha = fecha;
            Descripcion = descripcion;
            Servicios = servicios;
        }
    }
}
