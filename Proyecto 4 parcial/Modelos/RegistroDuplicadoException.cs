namespace Proyecto_4_parcial.Modelos
{
    public class RegistroDuplicadoException : ArgumentException
    {
        //Constructor que recibe el mensaje de la excepción.
        public RegistroDuplicadoException(string mensaje) : base(mensaje)
        {
        }
    }
}
