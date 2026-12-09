using Proyecto_4_parcial.Modelos;

namespace Proyecto_4_parcial.Datos
{
    public interface ITallerDatos
    {
        //Metodo para obtener la lista de clientes.
        List<Cliente> MostrarClientes();
        //Metodo para consultar cliente.
        Cliente ObtenerCliente(int id);
        //Metodo para guardar cliente.
        void GuardarCliente(Cliente registro);
        //Metodo para dar de baja cliente.
        void EliminarCliente(int id);
        //Metodo para obtener la lista de vehículos.
        List<Vehiculo> MostrarVehiculos();
        //Metodo para consultar vehículo.
        Vehiculo ObtenerVehiculo(int id);
        //Metodo para guardar vehículo.
        void GuardarVehiculo(Vehiculo registro);
        //Metodo para dar de baja vehículo.
        void EliminarVehiculo(int id);
        //Metodo para obtener la lista de servicios.
        List<Servicio> MostrarServicios();
        //Metodo para consultar servicio.
        Servicio ObtenerServicio(int id);
        //Metodo para guardar servicio.
        void GuardarServicio(Servicio registro);
        //Metodo para dar de baja servicio.
        void EliminarServicio(int id);
        //Metodo para obtener la lista de mecánicos.
        List<Mecanico> MostrarMecanicos();
        //Metodo para consultar mecánico.
        Mecanico ObtenerMecanico(int id);
        //Metodo para guardar mecánico.
        void GuardarMecanico(Mecanico registro);
        //Metodo para dar de baja mecánico.
        void EliminarMecanico(int id);
        //Metodo para obtener los cambios de estado registrados para la orden.
        List<HistorialEstadoOrden> HistorialOrden(int id);
        //Metodo para obtener la lista de órdenes.
        List<OrdenServicio> MostrarOrdenes();
        //Metodo para consultar orden.
        OrdenServicio ObtenerOrden(int id);
        //Metodo para guardar orden.
        void GuardarOrden(OrdenServicio orden, string usuario);
        //Metodo para cambiar el estado de la orden respetando las transiciones permitidas.
        void CambiarEstadoOrden(int id, string estadoAnterior, string estadoNuevo, string usuario);
        //Metodo para buscar clientes.
        List<Cliente> BuscarClientes(string texto);
        //Metodo para obtener los vehículos del cliente, incluyendo los dados de baja.
        List<Vehiculo> HistorialVehiculosCliente(int id);
        //Metodo para obtener las órdenes de los vehículos del cliente con sus detalles.
        List<OrdenServicio> HistorialOrdenesCliente(int id);
        //Metodo para consultar las órdenes abiertas en las que participa el mecánico.
        List<OrdenServicio> CargaMecanico(int id);
        //Metodo para asignar el mecánico a una orden abierta o actualiza su actividad.
        void AsignarMecanico(int ordenId, int mecanicoId, string actividad);
        //Metodo para consultar la actividad y las horas del mecánico en una orden.
        AsignacionMecanico ObtenerAsignacion(int ordenId, int mecanicoId);
        //Metodo para guardar el diagnóstico, las horas y la actividad del mecánico asignado.
        void GuardarTrabajo(int ordenId, int mecanicoId, string diagnostico, decimal horas, string actividad);
        //Metodo para consultar categorías.
        List<CategoriaRefaccion> ObtenerCategorias();
        //Metodo para consultar refacciones.
        List<Refaccion> ObtenerRefacciones();
        //Metodo para guardar categoría.
        void GuardarCategoria(CategoriaRefaccion categoria);
        //Metodo para guardar refacción.
        void GuardarRefaccion(Refaccion refaccion);
        //Metodo para dar de baja refacción.
        void EliminarRefaccion(int id);
        //Metodo para registrar una entrada o salida de inventario mediante el procedimiento de SQL Server.
        void RegistrarMovimiento(int id, int cantidad, string motivo);
        //Metodo para agregar una refacción a la orden y descuenta las existencias mediante SQL Server.
        void AgregarRefaccionOrden(int ordenId, int refaccionId, int cantidad);
        //Metodo para registrar el pago mediante SQL Server, que valida el saldo pendiente.
        void RegistrarPago(int ordenId, decimal importe);
        //Metodo para obtener las refacciones utilizadas en la orden con sus nombres y precios.
        List<OrdenRefaccion> RefaccionesOrden(int id);
        //Metodo para obtener los mecánicos asignados a la orden y las actividades realizadas.
        List<AsignacionMecanico> MecanicosOrden(int id);
        //Metodo para obtener los pagos registrados para la orden.
        List<Pago> PagosOrden(int id);
        //Metodo para ejecutar la consulta del reporte seleccionado.
        List<FilaReporte> ConsultarReporte(string tipo, int id);
        //Metodo para consultar cuántas órdenes abiertas tiene cada mecánico.
        List<FilaReporte> DisponibilidadMecanicos();
    }
}
