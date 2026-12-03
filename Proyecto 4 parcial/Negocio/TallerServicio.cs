using Proyecto_4_parcial.Datos;
using Proyecto_4_parcial.Modelos;

namespace Proyecto_4_parcial.Negocio
{
    public class TallerServicio
    {
        private TallerDatos datos = new TallerDatos();

        public List<Cliente> ObtenerClientes()
        {
            return datos.MostrarClientes();
        }

        public List<Vehiculo> ObtenerVehiculos()
        {
            return datos.MostrarVehiculos();
        }

        // Cada validación lanza una excepción si la información es incorrecta.
        public void GuardarCliente(Cliente cliente)
        {
            if (cliente == null)
            {
                throw new ArgumentException("No se recibieron los datos del cliente.");
            }
            ValidarNombre(cliente.Nombre);
            ValidarTelefono(cliente.Telefono);
            ValidarCorreo(cliente.Correo);
            ValidarTelefonoDuplicado(cliente);
            datos.GuardarCliente(cliente);
        }

        public void GuardarVehiculo(Vehiculo vehiculo)
        {
            if (vehiculo == null)
            {
                throw new ArgumentException("No se recibieron los datos del vehículo.");
            }
            ValidarPropietario(vehiculo.ClienteId);
            ValidarTipo(vehiculo.Tipo);
            ValidarNumeroSerie(vehiculo.NumeroSerie);
            ValidarPlaca(vehiculo.Placa);
            ValidarMarca(vehiculo.Marca);
            ValidarModelo(vehiculo.Modelo);
            ValidarAnio(vehiculo.Anio);
            ValidarKilometraje(vehiculo.Kilometraje);
            ValidarPlacaDuplicada(vehiculo);
            ValidarSerieDuplicada(vehiculo);
            datos.GuardarVehiculo(vehiculo);
        }

        private void ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("Escribe el nombre del cliente.");
            }
        }

        private void ValidarTelefono(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono) || telefono.Length != 10)
            {
                throw new ArgumentException("El teléfono debe tener 10 dígitos.");
            }
            foreach (char numero in telefono)
            {
                if (!char.IsDigit(numero))
                {
                    throw new ArgumentException("El teléfono solo puede contener números.");
                }
            }
        }

        private void ValidarCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
            {
                throw new ArgumentException("El correo es obligatorio.");
            }
            if (!correo.Contains("@") || !correo.Contains("."))
            {
                throw new ArgumentException("El correo no es válido.");
            }
        }

        private void ValidarTelefonoDuplicado(Cliente cliente)
        {
            foreach (Cliente registrado in datos.MostrarClientes())
            {
                if (registrado.Id != cliente.Id && registrado.Telefono == cliente.Telefono)
                {
                    throw new ArgumentException("El teléfono ya está registrado.");
                }
            }
        }

        private void ValidarPropietario(int clienteId)
        {
            foreach (Cliente cliente in datos.MostrarClientes())
            {
                if (cliente.Id == clienteId)
                {
                    return;
                }
            }
            throw new ArgumentException("Selecciona un propietario registrado.");
        }

        private void ValidarTipo(string tipo)
        {
            if (tipo != "Automóvil" && tipo != "Motocicleta" && tipo != "Camioneta")
            {
                throw new ArgumentException("Selecciona el tipo de vehículo.");
            }
        }

        private void ValidarNumeroSerie(string serie)
        {
            if (string.IsNullOrWhiteSpace(serie) || serie.Length != 17)
            {
                throw new ArgumentException("El número de serie debe tener 17 caracteres.");
            }
        }

        private void ValidarPlaca(string placa)
        {
            if (string.IsNullOrWhiteSpace(placa) || placa.Length < 5 || placa.Length > 10)
            {
                throw new ArgumentException("La placa debe tener entre 5 y 10 caracteres.");
            }
            string permitidos = "abcdefghijklmnopqrstuvwxyz0123456789-";
            foreach (char caracter in placa.ToLower())
            {
                if (!permitidos.Contains(caracter.ToString()))
                {
                    throw new ArgumentException("La placa solo admite letras, números o guiones.");
                }
            }
        }

        private void ValidarMarca(string marca)
        {
            if (string.IsNullOrWhiteSpace(marca))
            {
                throw new ArgumentException("Escribe la marca.");
            }
        }

        private void ValidarModelo(string modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo))
            {
                throw new ArgumentException("Escribe el modelo.");
            }
        }

        private void ValidarAnio(int anio)
        {
            if (anio < 1900 || anio > DateTime.Today.Year + 1)
            {
                throw new ArgumentException("El año está fuera de rango.");
            }
        }

        private void ValidarKilometraje(int kilometraje)
        {
            if (kilometraje < 0)
            {
                throw new ArgumentException("El kilometraje no puede ser negativo.");
            }
        }

        private void ValidarPlacaDuplicada(Vehiculo vehiculo)
        {
            foreach (Vehiculo registrado in datos.MostrarVehiculos())
            {
                if (registrado.Id != vehiculo.Id && registrado.Placa.ToLower() == vehiculo.Placa.ToLower())
                {
                    throw new ArgumentException("La placa ya está registrada.");
                }
            }
        }

        private void ValidarSerieDuplicada(Vehiculo vehiculo)
        {
            foreach (Vehiculo registrado in datos.MostrarVehiculos())
            {
                if (registrado.Id != vehiculo.Id && registrado.NumeroSerie.ToLower() == vehiculo.NumeroSerie.ToLower())
                {
                    throw new ArgumentException("La serie ya está registrada.");
                }
            }
        }

        public void EliminarCliente(int id)
        {
            ValidarSeleccion(id, "cliente");
            ValidarClienteSinVehiculos(id);
            datos.EliminarCliente(id);
        }

        private void ValidarClienteSinVehiculos(int clienteId)
        {
            foreach (Vehiculo vehiculo in datos.MostrarVehiculos())
            {
                if (vehiculo.ClienteId == clienteId)
                {
                    throw new ArgumentException("Primero da de baja los vehículos de este cliente.");
                }
            }
        }

        public void EliminarVehiculo(int id)
        {
            ValidarSeleccion(id, "vehículo");
            foreach (OrdenServicio orden in datos.MostrarOrdenes())
            {
                if (orden.VehiculoId == id && orden.Estado != "Terminado")
                    throw new ArgumentException("El vehículo tiene órdenes sin terminar.");
            }
            datos.EliminarVehiculo(id);
        }
        private void ValidarSeleccion(int id, string registro)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Selecciona un " + registro + " en la tabla.");
            }
        }

        public Cliente ObtenerCliente(int id)
        {
            ValidarSeleccion(id, "cliente");
            return datos.ObtenerCliente(id);
        }

        public Vehiculo ObtenerVehiculo(int id)
        {
            ValidarSeleccion(id, "vehículo");
            return datos.ObtenerVehiculo(id);
        }


        public List<Servicio> ObtenerServicios() { return datos.MostrarServicios(); }
        public List<Mecanico> ObtenerMecanicos() { return datos.MostrarMecanicos(); }
        public List<OrdenServicio> ObtenerOrdenes() { return datos.MostrarOrdenes(); }

        public Servicio ObtenerServicio(int id)
        {
            ValidarSeleccion(id, "servicio");
            return datos.ObtenerServicio(id);
        }

        public Mecanico ObtenerMecanico(int id)
        {
            ValidarSeleccion(id, "mecánico");
            return datos.ObtenerMecanico(id);
        }

        public OrdenServicio ObtenerOrden(int id)
        {
            ValidarSeleccion(id, "orden");
            return datos.ObtenerOrden(id);
        }

        public void GuardarServicio(Servicio servicio)
        {
            if (servicio == null) throw new ArgumentException("No se recibieron los datos del servicio.");
            if (string.IsNullOrWhiteSpace(servicio.Nombre)) throw new ArgumentException("Escribe el nombre del servicio.");
            if (string.IsNullOrWhiteSpace(servicio.Descripcion)) throw new ArgumentException("Escribe la descripción del servicio.");
            if (servicio.Precio <= 0) throw new ArgumentException("El precio debe ser mayor que cero.");
            foreach (Servicio registrado in datos.MostrarServicios())
            {
                if (registrado.Id != servicio.Id && registrado.Nombre.ToLower() == servicio.Nombre.Trim().ToLower())
                    throw new ArgumentException("El servicio ya está registrado.");
            }
            datos.GuardarServicio(servicio);
        }

        public void GuardarMecanico(Mecanico mecanico)
        {
            if (mecanico == null) throw new ArgumentException("No se recibieron los datos del mecánico.");
            if (string.IsNullOrWhiteSpace(mecanico.Nombre)) throw new ArgumentException("Escribe el nombre del mecánico.");
            ValidarTelefono(mecanico.Telefono);
            if (string.IsNullOrWhiteSpace(mecanico.Especialidad)) throw new ArgumentException("Escribe la especialidad.");
            foreach (Mecanico registrado in datos.MostrarMecanicos())
            {
                if (registrado.Id != mecanico.Id && registrado.Telefono == mecanico.Telefono)
                    throw new ArgumentException("El teléfono ya está registrado.");
            }
            datos.GuardarMecanico(mecanico);
        }

        public void EliminarServicio(int id)
        {
            ValidarSeleccion(id, "servicio");
            foreach (OrdenServicio orden in datos.MostrarOrdenes())
            {
                if (orden.Estado != "Terminado")
                {
                    foreach (DetalleOrdenServicio detalle in orden.Servicios)
                    {
                        if (detalle.ServicioId == id)
                            throw new ArgumentException("El servicio está en una orden sin terminar.");
                    }
                }
            }
            datos.EliminarServicio(id);
        }

        public void EliminarMecanico(int id)
        {
            ValidarSeleccion(id, "mecánico");
            foreach (OrdenServicio orden in datos.MostrarOrdenes())
            {
                if (orden.MecanicoId == id && orden.Estado != "Terminado")
                    throw new ArgumentException("El mecánico tiene órdenes sin terminar.");
            }
            datos.EliminarMecanico(id);
        }

        public void GuardarOrden(OrdenServicio orden)
        {
            if (orden == null) throw new ArgumentException("No se recibieron los datos de la orden.");
            if (orden.Id != 0)
            {
                OrdenServicio registrada = ObtenerOrden(orden.Id);
                if (registrada.Estado == "Terminado") throw new ArgumentException("Una orden terminada no se puede modificar.");
                orden.Estado = registrada.Estado;
            }
            else orden.Estado = "Pendiente";
            ObtenerCliente(orden.ClienteId);
            Vehiculo vehiculo = ObtenerVehiculo(orden.VehiculoId);
            if (vehiculo.ClienteId != orden.ClienteId) throw new ArgumentException("El vehículo no pertenece al cliente.");
            ObtenerMecanico(orden.MecanicoId);
            if (orden.Fecha.Date > DateTime.Today) throw new ArgumentException("La fecha no puede ser futura.");
            if (string.IsNullOrWhiteSpace(orden.Descripcion)) throw new ArgumentException("Escribe el motivo de ingreso.");
            if (orden.Servicios == null || orden.Servicios.Count == 0) throw new ArgumentException("Agrega al menos un servicio.");
            List<int> servicios = new List<int>();
            foreach (DetalleOrdenServicio detalle in orden.Servicios)
            {
                if (detalle == null) throw new ArgumentException("El detalle del servicio está vacío.");
                ObtenerServicio(detalle.ServicioId);
                if (detalle.Cantidad <= 0) throw new ArgumentException("La cantidad debe ser mayor que cero.");
                if (detalle.Precio <= 0) throw new ArgumentException("El precio debe ser mayor que cero.");
                if (servicios.Contains(detalle.ServicioId)) throw new ArgumentException("No repitas el mismo servicio; cambia su cantidad.");
                servicios.Add(detalle.ServicioId);
            }
            datos.GuardarOrden(orden);
        }

        public void CambiarEstadoOrden(int id, string estado)
        {
            OrdenServicio orden = ObtenerOrden(id);
            if (orden.Estado == "Pendiente" && estado == "En proceso")
            {
                orden.Estado = estado;
                return;
            }
            if (orden.Estado == "En proceso" && estado == "Terminado")
            {
                orden.Estado = estado;
                return;
            }
            throw new ArgumentException("El orden de los estados es: Pendiente, En proceso y Terminado.");
        }

    }
}
