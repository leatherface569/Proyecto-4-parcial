namespace Proyecto_4_parcial.Modelos
{
    //Permite identificar una operación incompatible con el estado actual de una orden.
    public class EstadoOrdenException : ArgumentException
    {
        //Constructor que recibe el mensaje de la excepción.
        //Prepara una instancia del modelo; la información solo se guarda cuando la capa de datos realiza la
        //operación correspondiente.
        public EstadoOrdenException(string mensaje) : base(mensaje)
        {
        }
    }
}
