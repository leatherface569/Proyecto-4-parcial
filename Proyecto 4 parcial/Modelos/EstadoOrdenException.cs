namespace Proyecto_4_parcial.Modelos
{
    public class EstadoOrdenException : ArgumentException
    {
        //Constructor que recibe el mensaje de la excepción.
        public EstadoOrdenException(string mensaje) : base(mensaje)
        {
        }
    }
}
