using Proyecto_4_parcial.Modelos;

namespace Proyecto_4_parcial.Datos
{
    public class TallerDatos
    {
        private List<Cliente> clientes = new List<Cliente>();
        private List<Vehiculo> vehiculos = new List<Vehiculo>();
        private int siguienteCliente = 1;
        private int siguienteVehiculo = 1;

        public List<Cliente> MostrarClientes()
        {
            List<Cliente> lista = new List<Cliente>();
            foreach (Cliente cliente in clientes)
            {
                if (cliente.Activo) lista.Add(cliente);
            }
            return lista;
        }

        public List<Vehiculo> MostrarVehiculos()
        {
            List<Vehiculo> lista = new List<Vehiculo>();
            foreach (Vehiculo vehiculo in vehiculos)
            {
                if (vehiculo.Activo) lista.Add(vehiculo);
            }
            return lista;
        }

        public void GuardarCliente(Cliente cliente)
        {
            if (cliente == null)
            {
                throw new ArgumentException("No se recibieron los datos del cliente.");
            }
            if (cliente.Id == 0)
            {
                cliente.Id = siguienteCliente++;
                clientes.Add(cliente);
            }
            else
            {
                int posicion = BuscarPosicionCliente(cliente.Id);
                clientes[posicion] = cliente;
            }
        }

        public void GuardarVehiculo(Vehiculo vehiculo)
        {
            if (vehiculo == null)
            {
                throw new ArgumentException("No se recibieron los datos del vehículo.");
            }
            if (vehiculo.Id == 0)
            {
                vehiculo.Id = siguienteVehiculo++;
                vehiculos.Add(vehiculo);
            }
            else
            {
                int posicion = BuscarPosicionVehiculo(vehiculo.Id);
                vehiculos[posicion] = vehiculo;
            }
        }

        private int BuscarPosicionCliente(int id)
        {
            for (int i = 0; i < clientes.Count; i++)
            {
                if (clientes[i].Id == id && clientes[i].Activo) return i;
            }
            throw new ArgumentException("El cliente no existe o ya fue dado de baja.");
        }

        private int BuscarPosicionVehiculo(int id)
        {
            for (int i = 0; i < vehiculos.Count; i++)
            {
                if (vehiculos[i].Id == id && vehiculos[i].Activo) return i;
            }
            throw new ArgumentException("El vehículo no existe o ya fue dado de baja.");
        }

        public Cliente ObtenerCliente(int id)
        {
            return clientes[BuscarPosicionCliente(id)];
        }

        public Vehiculo ObtenerVehiculo(int id)
        {
            return vehiculos[BuscarPosicionVehiculo(id)];
        }

        public void EliminarCliente(int id)
        {
            Cliente cliente = ObtenerCliente(id);
            cliente.Activo = false;
        }

        public void EliminarVehiculo(int id)
        {
            Vehiculo vehiculo = ObtenerVehiculo(id);
            vehiculo.Activo = false;
        }

        private List<Servicio> servicios = new List<Servicio>();
        private int siguienteServicio = 1;

        public List<Servicio> MostrarServicios()
        {
            List<Servicio> lista = new List<Servicio>();
            foreach (Servicio registro in servicios)
            {
                if (registro.Activo) lista.Add(registro);
            }
            return lista;
        }

        public void GuardarServicio(Servicio registro)
        {
            if (registro.Id == 0)
            {
                registro.Id = siguienteServicio++;
                servicios.Add(registro);
            }
            else
            {
                int posicion = BuscarPosicionServicio(registro.Id);
                servicios[posicion] = registro;
            }
        }

        private int BuscarPosicionServicio(int id)
        {
            for (int i = 0; i < servicios.Count; i++)
            {
                if (servicios[i].Id == id && servicios[i].Activo) return i;
            }
            throw new ArgumentException("El registro no existe o ya fue dado de baja.");
        }

        public Servicio ObtenerServicio(int id)
        {
            return servicios[BuscarPosicionServicio(id)];
        }

        public void EliminarServicio(int id)
        {
            Servicio registro = ObtenerServicio(id);
            registro.Activo = false;
        }


        private List<Mecanico> mecanicos = new List<Mecanico>();
        private int siguienteMecanico = 1;

        public List<Mecanico> MostrarMecanicos()
        {
            List<Mecanico> lista = new List<Mecanico>();
            foreach (Mecanico registro in mecanicos)
            {
                if (registro.Activo) lista.Add(registro);
            }
            return lista;
        }

        public void GuardarMecanico(Mecanico registro)
        {
            if (registro.Id == 0)
            {
                registro.Id = siguienteMecanico++;
                mecanicos.Add(registro);
            }
            else
            {
                int posicion = BuscarPosicionMecanico(registro.Id);
                mecanicos[posicion] = registro;
            }
        }

        private int BuscarPosicionMecanico(int id)
        {
            for (int i = 0; i < mecanicos.Count; i++)
            {
                if (mecanicos[i].Id == id && mecanicos[i].Activo) return i;
            }
            throw new ArgumentException("El registro no existe o ya fue dado de baja.");
        }

        public Mecanico ObtenerMecanico(int id)
        {
            return mecanicos[BuscarPosicionMecanico(id)];
        }

        public void EliminarMecanico(int id)
        {
            Mecanico registro = ObtenerMecanico(id);
            registro.Activo = false;
        }


        private List<OrdenServicio> ordenes = new List<OrdenServicio>();
        private int siguienteOrden = 1;

        public List<OrdenServicio> MostrarOrdenes()
        {
            List<OrdenServicio> lista = new List<OrdenServicio>();
            foreach (OrdenServicio orden in ordenes) lista.Add(orden);
            return lista;
        }

        public OrdenServicio ObtenerOrden(int id)
        {
            foreach (OrdenServicio orden in ordenes)
            {
                if (orden.Id == id) return orden;
            }
            throw new ArgumentException("La orden no existe.");
        }

        public void GuardarOrden(OrdenServicio orden)
        {
            if (orden.Id == 0)
            {
                orden.Id = siguienteOrden++;
                ordenes.Add(orden);
            }
            else
            {
                for (int i = 0; i < ordenes.Count; i++)
                {
                    if (ordenes[i].Id == orden.Id)
                    {
                        ordenes[i] = orden;
                        return;
                    }
                }
                throw new ArgumentException("La orden no existe.");
            }
        }

    }
}
