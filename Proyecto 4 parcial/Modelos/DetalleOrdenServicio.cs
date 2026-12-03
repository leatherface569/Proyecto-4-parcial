namespace Proyecto_4_parcial.Modelos
{
    public class DetalleOrdenServicio
    {
        public int ServicioId { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Subtotal { get { return Cantidad * Precio; } }

        public DetalleOrdenServicio() { }
        public DetalleOrdenServicio(int servicioId, string nombre, int cantidad, decimal precio)
        {
            ServicioId = servicioId;
            Nombre = nombre;
            Cantidad = cantidad;
            Precio = precio;
        }
    }
}
