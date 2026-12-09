namespace Proyecto_4_parcial.Modelos
{
    //Permite identificar un intento de registrar información que ya existe, como una placa o un teléfono.
    public class RegistroDuplicadoException : ArgumentException
    {
        //Constructor que recibe el mensaje de la excepción.
        //Prepara una instancia del modelo; la información solo se guarda cuando la capa de datos realiza la
        //operación correspondiente.
        public RegistroDuplicadoException(string mensaje) : base(mensaje)
        {
        }
    }
}
