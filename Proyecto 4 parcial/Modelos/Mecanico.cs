namespace Proyecto_4_parcial.Modelos
{
    public class Mecanico
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Especialidad { get; set; }
        public bool Activo { get; set; } = true;

        public Mecanico() { }
        public Mecanico(int id, string nombre, string telefono, string especialidad)
        {
            Id = id;
            Nombre = nombre;
            Telefono = telefono;
            Especialidad = especialidad;
        }
        public override string ToString() { return Nombre; }
    }
}
