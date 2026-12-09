using Proyecto_4_parcial.Modelos;

namespace Proyecto_4_parcial.Datos
{
    public interface ITallerDatos
    {
        //Metodo para obtener la lista de clientes.
        List<Cliente> MostrarClientes();

        //Metodo para obtener la lista de vehículos.
        List<Vehiculo> MostrarVehiculos();

        //Metodo para guardar cliente.
        void GuardarCliente(Cliente cliente);

        //Metodo para guardar vehículo.
        void GuardarVehiculo(Vehiculo vehiculo);
    }
}
