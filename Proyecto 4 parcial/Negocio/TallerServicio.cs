using Proyecto_4_parcial.Datos;
using Proyecto_4_parcial.Modelos;

namespace Proyecto_4_parcial.Negocio
{
    public class TallerServicio
    {
        //La interfaz permite usar los métodos de datos desde la capa de negocio.
        private ITallerDatos datos = new TallerDatos();

        //Metodo para consultar clientes.
        public List<Cliente> ObtenerClientes()
        {
            ValidarPermiso("Recepcion");
            return datos.MostrarClientes();
        }

        //Metodo para consultar vehículos.
        public List<Vehiculo> ObtenerVehiculos()
        {
            ValidarPermiso("Recepcion");
            return datos.MostrarVehiculos();
        }

        // Cada validación lanza una excepción si la información es incorrecta.
        public void GuardarCliente(Cliente cliente)
        {
            ValidarPermiso("Recepcion");
            if (cliente == null)
            {
                throw new ArgumentException("No se recibieron los datos del cliente.");
            }
            ValidarNombre(cliente.Nombre);
            if (string.IsNullOrWhiteSpace(cliente.Apellidos)) throw new ArgumentException("Escribe los apellidos.");
            if (string.IsNullOrWhiteSpace(cliente.Direccion)) throw new ArgumentException("Escribe la dirección.");
            ValidarTelefono(cliente.Telefono);
            ValidarCorreo(cliente.Correo);
            if (cliente.Nombre.Length > 50 || cliente.Apellidos.Length > 80 || cliente.Direccion.Length > 150 || cliente.Correo.Length > 100)
                throw new ArgumentException("Revisa la longitud de los datos del cliente.");
            ValidarTelefonoDuplicado(cliente);
            datos.GuardarCliente(cliente);
        }

        //Metodo para validar y guardar los datos del registro de vehículo.
        public void GuardarVehiculo(Vehiculo vehiculo)
        {
            ValidarPermiso("Recepcion");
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
            if (vehiculo.Marca.Length > 40 || vehiculo.Modelo.Length > 40)
                throw new ArgumentException("La marca y el modelo admiten hasta 40 caracteres.");
            ValidarAnio(vehiculo.Anio);
            ValidarKilometraje(vehiculo.Kilometraje);
            ValidarPlacaDuplicada(vehiculo);
            ValidarSerieDuplicada(vehiculo);
            datos.GuardarVehiculo(vehiculo);
        }

        //Metodo para comprobar que se capture el nombre del cliente.
        private void ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("Escribe el nombre del cliente.");
            }
        }

        //Metodo para comprobar que el teléfono tenga diez dígitos.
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

        //Metodo para comprobar que se capture un correo y que tenga el formato esperado.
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

        //Metodo para revisar que el teléfono no esté registrado en otro cliente activo.
        private void ValidarTelefonoDuplicado(Cliente cliente)
        {
            foreach (Cliente registrado in datos.MostrarClientes())
            {
                if (registrado.Id != cliente.Id && registrado.Telefono == cliente.Telefono)
                {
                    throw new RegistroDuplicadoException("El teléfono ya está registrado.");
                }
            }
        }

        //Metodo para comprobar que el propietario sea un cliente activo registrado.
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

        //Metodo para comprobar que se haya seleccionado un tipo de vehículo permitido.
        private void ValidarTipo(string tipo)
        {
            if (tipo != "Automóvil" && tipo != "Sedan" && tipo != "Motocicleta" && tipo != "Camioneta")
            {
                throw new ArgumentException("Selecciona el tipo de vehículo.");
            }
        }

        //Metodo para comprobar que el número de serie tenga 17 caracteres.
        private void ValidarNumeroSerie(string serie)
        {
            if (string.IsNullOrWhiteSpace(serie) || serie.Length != 17)
            {
                throw new ArgumentException("El número de serie debe tener 17 caracteres.");
            }
        }

        //Metodo para validar la longitud de la placa y los caracteres permitidos.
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

        //Metodo para comprobar que se capture la marca del vehículo.
        private void ValidarMarca(string marca)
        {
            if (string.IsNullOrWhiteSpace(marca))
            {
                throw new ArgumentException("Escribe la marca.");
            }
        }

        //Metodo para comprobar que se capture el modelo del vehículo.
        private void ValidarModelo(string modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo))
            {
                throw new ArgumentException("Escribe el modelo.");
            }
        }

        //Metodo para comprobar que el año esté dentro del rango permitido.
        private void ValidarAnio(int anio)
        {
            if (anio < 1900 || anio > DateTime.Today.Year + 1)
            {
                throw new ArgumentException("El año está fuera de rango.");
            }
        }

        //Metodo para impedir registrar un kilometraje negativo.
        private void ValidarKilometraje(int kilometraje)
        {
            if (kilometraje < 0)
            {
                throw new ArgumentException("El kilometraje no puede ser negativo.");
            }
        }

        //Metodo para revisar que la placa no esté registrada en otro vehículo activo.
        private void ValidarPlacaDuplicada(Vehiculo vehiculo)
        {
            foreach (Vehiculo registrado in datos.MostrarVehiculos())
            {
                if (registrado.Id != vehiculo.Id && registrado.Placa.ToLower() == vehiculo.Placa.ToLower())
                {
                    throw new RegistroDuplicadoException("La placa ya está registrada.");
                }
            }
        }

        //Metodo para revisar que la serie no esté registrada en otro vehículo activo.
        private void ValidarSerieDuplicada(Vehiculo vehiculo)
        {
            foreach (Vehiculo registrado in datos.MostrarVehiculos())
            {
                if (registrado.Id != vehiculo.Id && registrado.NumeroSerie.ToLower() == vehiculo.NumeroSerie.ToLower())
                {
                    throw new RegistroDuplicadoException("La serie ya está registrada.");
                }
            }
        }

        //Metodo para revisar las reglas antes de dar de baja el registro de cliente.
        public void EliminarCliente(int id)
        {
            ValidarPermiso("Recepcion");
            ValidarSeleccion(id, "cliente");
            ValidarClienteSinVehiculos(id);
            datos.EliminarCliente(id);
        }

        //Metodo para comprobar que el cliente no tenga vehículos activos antes de darlo de baja.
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

        //Metodo para revisar las reglas antes de dar de baja el registro de vehículo.
        public void EliminarVehiculo(int id)
        {
            ValidarPermiso("Recepcion");
            ValidarSeleccion(id, "vehículo");
            foreach (OrdenServicio orden in datos.MostrarOrdenes())
            {
                if (orden.VehiculoId == id && !OrdenCerrada(orden.Estado))
                    throw new ArgumentException("El vehículo tiene órdenes sin terminar.");
            }
            datos.EliminarVehiculo(id);
        }
        //Metodo para comprobar que se haya seleccionado un registro de la tabla.
        private void ValidarSeleccion(int id, string registro)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Selecciona un " + registro + " en la tabla.");
            }
        }

        //Metodo para consultar cliente.
        public Cliente ObtenerCliente(int id)
        {
            ValidarPermiso("Recepcion");
            ValidarSeleccion(id, "cliente");
            return datos.ObtenerCliente(id);
        }

        //Metodo para consultar vehículo.
        public Vehiculo ObtenerVehiculo(int id)
        {
            ValidarPermiso("Recepcion");
            ValidarSeleccion(id, "vehículo");
            return datos.ObtenerVehiculo(id);
        }


        //Metodo para consultar servicios.
        public List<Servicio> ObtenerServicios() {
            ValidarPermiso("Recepcion,Mecanico"); return datos.MostrarServicios(); }
        //Metodo para consultar mecánicos.
        public List<Mecanico> ObtenerMecanicos() {
            ValidarPermiso("Recepcion"); return datos.MostrarMecanicos(); }
        //Metodo para consultar órdenes.
        public List<OrdenServicio> ObtenerOrdenes() {
            ValidarPermiso("Recepcion"); return datos.MostrarOrdenes(); }

        //Metodo para consultar servicio.
        public Servicio ObtenerServicio(int id)
        {
            ValidarPermiso("Recepcion,Mecanico");
            ValidarSeleccion(id, "servicio");
            return datos.ObtenerServicio(id);
        }

        //Metodo para consultar mecánico.
        public Mecanico ObtenerMecanico(int id)
        {
            ValidarPermiso("Recepcion");
            ValidarSeleccion(id, "mecánico");
            return datos.ObtenerMecanico(id);
        }

        //Metodo para consultar orden.
        public OrdenServicio ObtenerOrden(int id)
        {
            ValidarPermiso("Recepcion");
            ValidarSeleccion(id, "orden");
            return datos.ObtenerOrden(id);
        }

        //Metodo para validar y guardar los datos del registro de servicio.
        public void GuardarServicio(Servicio servicio)
        {
            ValidarPermiso("");
            if (servicio == null) throw new ArgumentException("No se recibieron los datos del servicio.");
            if (string.IsNullOrWhiteSpace(servicio.Nombre)) throw new ArgumentException("Escribe el nombre del servicio.");
            if (string.IsNullOrWhiteSpace(servicio.Descripcion)) throw new ArgumentException("Escribe la descripción del servicio.");
            if (servicio.Precio <= 0) throw new ArgumentException("El precio debe ser mayor que cero.");
            foreach (Servicio registrado in datos.MostrarServicios())
            {
                if (registrado.Id != servicio.Id && registrado.Nombre.ToLower() == servicio.Nombre.Trim().ToLower())
                    throw new RegistroDuplicadoException("El servicio ya está registrado.");
            }
            if (servicio.DuracionEstimadaMinutos <= 0) throw new ArgumentException("La duración debe ser mayor que cero.");
            if (servicio.Nombre.Length > 80 || servicio.Descripcion.Length > 200) throw new ArgumentException("Revisa la longitud de los datos del servicio.");
            datos.GuardarServicio(servicio);
        }

        //Metodo para validar y guardar los datos del registro de mecánico.
        public void GuardarMecanico(Mecanico mecanico)
        {
            ValidarPermiso("");
            if (mecanico == null) throw new ArgumentException("No se recibieron los datos del mecánico.");
            if (string.IsNullOrWhiteSpace(mecanico.Nombre)) throw new ArgumentException("Escribe el nombre del mecánico.");
            ValidarTelefono(mecanico.Telefono);
            if (string.IsNullOrWhiteSpace(mecanico.Especialidad)) throw new ArgumentException("Escribe la especialidad.");
            foreach (Mecanico registrado in datos.MostrarMecanicos())
            {
                if (registrado.Id != mecanico.Id && registrado.Telefono == mecanico.Telefono)
                    throw new RegistroDuplicadoException("El teléfono ya está registrado.");
            }
            if (mecanico.FechaContratacion.Date > DateTime.Today) throw new ArgumentException("La contratación no puede ser futura.");
            if (mecanico.Nombre.Length > 100 || mecanico.Especialidad.Length > 60) throw new ArgumentException("Revisa la longitud de los datos del mecánico.");
            datos.GuardarMecanico(mecanico);
        }

        //Metodo para revisar las reglas antes de dar de baja el registro de servicio.
        public void EliminarServicio(int id)
        {
            ValidarPermiso("");
            ValidarSeleccion(id, "servicio");
            foreach (OrdenServicio orden in datos.MostrarOrdenes())
            {
                if (!OrdenCerrada(orden.Estado))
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

        //Metodo para revisar las reglas antes de dar de baja el registro de mecánico.
        public void EliminarMecanico(int id)
        {
            ValidarPermiso("");
            ValidarSeleccion(id, "mecánico");
            foreach (OrdenServicio orden in datos.MostrarOrdenes())
            {
                if (orden.MecanicoId == id && !OrdenCerrada(orden.Estado))
                    throw new ArgumentException("El mecánico tiene órdenes sin terminar.");
            }
            datos.EliminarMecanico(id);
        }

        //Metodo para validar y guardar los datos del registro de orden.
        public void GuardarOrden(OrdenServicio orden)
        {
            ValidarPermiso("Recepcion");
            if (orden == null) throw new ArgumentException("No se recibieron los datos de la orden.");
            if (orden.Id != 0)
            {
                OrdenServicio registrada = ObtenerOrden(orden.Id);
                if (OrdenCerrada(registrada.Estado)) throw new EstadoOrdenException("Una orden terminada no se puede modificar.");
                if (registrada.Estado == "En reparacion" && (!orden.Autorizada || string.IsNullOrWhiteSpace(orden.Diagnostico)))
                    throw new EstadoOrdenException("Una orden en reparación debe conservar su diagnóstico y autorización.");
                orden.Estado = registrada.Estado;
            }
            else orden.Estado = "Recibida";
            ObtenerCliente(orden.ClienteId);
            Vehiculo vehiculo = ObtenerVehiculo(orden.VehiculoId);
            if (vehiculo.ClienteId != orden.ClienteId) throw new ArgumentException("El vehículo no pertenece al cliente.");
            ObtenerMecanico(orden.MecanicoId);
            if (orden.KilometrajeIngreso < 0) throw new ArgumentException("El kilometraje no puede ser negativo.");
            if (orden.FechaEstimadaEntrega < orden.Fecha) throw new ArgumentException("La entrega no puede ser anterior al ingreso.");
            if (orden.Descripcion != null && orden.Descripcion.Length > 200) throw new ArgumentException("El motivo de ingreso admite hasta 200 caracteres.");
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
                if (servicios.Contains(detalle.ServicioId)) throw new RegistroDuplicadoException("No repitas el mismo servicio; cambia su cantidad.");
                if (detalle.Descuento < 0 || detalle.Descuento > detalle.Cantidad * detalle.Precio)
                    throw new ArgumentException("El descuento no es válido.");
                servicios.Add(detalle.ServicioId);
            }
            if (orden.Diagnostico != null && orden.Diagnostico.Length > 200) throw new ArgumentException("El diagnóstico admite hasta 200 caracteres.");
            datos.GuardarOrden(orden, usuario.NombreUsuario);
        }

        //Metodo para obtener los cambios de estado registrados para la orden.
        public List<HistorialEstadoOrden> HistorialOrden(int id)
        {
            ValidarPermiso("Recepcion");
            ObtenerOrden(id);
            return datos.HistorialOrden(id);
        }

        //Metodo para indicar si la orden está terminada, entregada o cancelada.
        public bool OrdenCerrada(string estado)
        {
            return estado == "Terminada" || estado == "Entregada" || estado == "Cancelada";
        }

        //Metodo para cambiar el estado de la orden respetando las transiciones permitidas.
        public void CambiarEstadoOrden(int id, string estado)
        {
            ValidarPermiso("Recepcion");
            OrdenServicio orden = ObtenerOrden(id);
            bool permitido = false;
            if (orden.Estado == "Recibida" && estado == "En revision") permitido = true;
            if (orden.Estado == "En revision" && estado == "En reparacion") permitido = true;
            if (orden.Estado == "En reparacion" && estado == "Terminada") permitido = true;
            if (orden.Estado == "Terminada" && estado == "Entregada") permitido = true;
            if (!OrdenCerrada(orden.Estado) && estado == "Cancelada") permitido = true;
            if (estado == "En reparacion" && (!orden.Autorizada || string.IsNullOrWhiteSpace(orden.Diagnostico)))
                throw new EstadoOrdenException("Registra el diagnóstico y la autorización del cliente antes de iniciar la reparación.");
            if (!permitido) throw new EstadoOrdenException("Selecciona el siguiente estado de la orden o cancela una orden abierta.");
            datos.CambiarEstadoOrden(id, orden.Estado, estado, usuario.NombreUsuario);
        }
        private UsuarioAplicacion usuario;
        //Constructor de la clase TallerServicio.
        public TallerServicio() { }
        //Constructor de la clase TallerServicio.
        public TallerServicio(UsuarioAplicacion sesion)
        {
            if (sesion == null) throw new UnauthorizedAccessException("Inicia sesión.");
            usuario = new SeguridadServicio().RevisarSesion(sesion);
        }

        public UsuarioAplicacion UsuarioActual { get { return usuario; } }

        //Metodo para revisar la sesión y comprueba si el perfil tiene permiso para la operación.
        public void ValidarPermiso(string perfiles)
        {
            if (usuario == null) throw new UnauthorizedAccessException("Inicia sesión para usar el taller.");
            usuario = new SeguridadServicio().RevisarSesion(usuario);
            if (usuario.Perfil == "Administrador") return;
            if (!("," + perfiles + ",").Contains("," + usuario.Perfil + ",")) throw new UnauthorizedAccessException("Tu perfil no tiene permiso para esta opción.");
        }

        //Metodo para buscar clientes.
        public List<Cliente> BuscarClientes(string texto)
        {
            ValidarPermiso("Recepcion");
            if (string.IsNullOrWhiteSpace(texto)) throw new ArgumentException("Escribe nombre, teléfono, correo o ID.");
            return datos.BuscarClientes(texto.Trim());
        }

        //Metodo para obtener los vehículos del cliente, incluyendo los dados de baja.
        public List<Vehiculo> HistorialVehiculosCliente(int id)
        {
            ValidarPermiso("Recepcion");
            return datos.HistorialVehiculosCliente(id);
        }

        //Metodo para obtener las órdenes de los vehículos del cliente con sus detalles.
        public List<OrdenServicio> HistorialOrdenesCliente(int id)
        {
            ValidarPermiso("Recepcion");
            return datos.HistorialOrdenesCliente(id);
        }

        //Metodo para consultar las órdenes abiertas en las que participa el mecánico.
        public List<OrdenServicio> CargaMecanico(int id)
        {
            ValidarPermiso("Recepcion,Mecanico");
            if (usuario.Perfil == "Mecanico" && usuario.MecanicoId != id) throw new UnauthorizedAccessException("Solo puedes consultar tus órdenes.");
            return datos.CargaMecanico(id);
        }

        //Metodo para consultar la actividad y las horas del mecánico en una orden.
        public AsignacionMecanico ObtenerAsignacion(int ordenId, int mecanicoId)
        {
            ValidarPermiso("Recepcion,Mecanico");
            if (usuario.Perfil == "Mecanico" && usuario.MecanicoId != mecanicoId) throw new UnauthorizedAccessException("Solo puedes consultar tu trabajo.");
            return datos.ObtenerAsignacion(ordenId, mecanicoId);
        }

        //Metodo para asignar el mecánico a una orden abierta o actualiza su actividad.
        public void AsignarMecanico(int ordenId, int mecanicoId, string actividad)
        {
            ValidarPermiso("Recepcion");
            ObtenerMecanico(mecanicoId);
            if (string.IsNullOrWhiteSpace(actividad) || actividad.Length > 200) throw new ArgumentException("Escribe la actividad, hasta 200 caracteres.");
            datos.AsignarMecanico(ordenId, mecanicoId, actividad.Trim());
        }

        //Metodo para guardar el diagnóstico, las horas y la actividad del mecánico asignado.
        public void GuardarTrabajo(int ordenId, int mecanicoId, string diagnostico, decimal horas, string actividad)
        {
            ValidarPermiso("Mecanico");
            if (usuario.Perfil == "Mecanico" && usuario.MecanicoId != mecanicoId) throw new UnauthorizedAccessException("Solo puedes registrar tu trabajo.");
            if (string.IsNullOrWhiteSpace(diagnostico) || diagnostico.Length > 200 || string.IsNullOrWhiteSpace(actividad) || actividad.Length > 200) throw new ArgumentException("Escribe diagnóstico y actividad de hasta 200 caracteres.");
            if (horas < 0 || horas > 9999) throw new ArgumentException("Escribe las horas acumuladas entre 0 y 9999.");
            datos.GuardarTrabajo(ordenId, mecanicoId, diagnostico.Trim(), horas, actividad.Trim());
        }

        //Metodo para consultar categorías.
        public List<CategoriaRefaccion> ObtenerCategorias()
        {
            ValidarPermiso("Almacen,Recepcion");
            return datos.ObtenerCategorias();
        }

        //Metodo para consultar refacciones.
        public List<Refaccion> ObtenerRefacciones()
        {
            ValidarPermiso("Almacen,Recepcion");
            return datos.ObtenerRefacciones();
        }

        //Metodo para validar y guardar los datos del registro de categoría.
        public void GuardarCategoria(CategoriaRefaccion categoria)
        {
            ValidarPermiso("Almacen");
            if (categoria == null || string.IsNullOrWhiteSpace(categoria.Nombre) || categoria.Nombre.Length > 60 || string.IsNullOrWhiteSpace(categoria.Descripcion) || categoria.Descripcion.Length > 200) throw new ArgumentException("Escribe nombre y descripción válidos para la categoría.");
            datos.GuardarCategoria(categoria);
        }

        //Metodo para validar y guardar los datos del registro de refacción.
        public void GuardarRefaccion(Refaccion refaccion)
        {
            ValidarPermiso("Almacen");
            if (refaccion == null || string.IsNullOrWhiteSpace(refaccion.Nombre) || refaccion.Nombre.Length > 100 || string.IsNullOrWhiteSpace(refaccion.Marca) || refaccion.Marca.Length > 40) throw new ArgumentException("Escribe nombre y marca de la refacción.");
            if (refaccion.PrecioCompra < 0 || refaccion.PrecioVenta < 0 || refaccion.StockMinimo < 0) throw new ArgumentException("Los precios y el stock mínimo no pueden ser negativos.");
            datos.GuardarRefaccion(refaccion);
        }

        //Metodo para revisar las reglas antes de dar de baja el registro de refacción.
        public void EliminarRefaccion(int id)
        {
            ValidarPermiso("Almacen");
            datos.EliminarRefaccion(id);
        }

        //Metodo para registrar una entrada o salida de inventario mediante el procedimiento de SQL Server.
        public void RegistrarMovimiento(int id, int cantidad, string motivo)
        {
            ValidarPermiso("Almacen");
            if (cantidad == 0 || string.IsNullOrWhiteSpace(motivo) || motivo.Length > 200) throw new ArgumentException("Escribe cantidad y motivo del movimiento.");
            datos.RegistrarMovimiento(id, cantidad, motivo.Trim());
        }

        //Metodo para agregar una refacción a la orden y descuenta las existencias mediante SQL Server.
        public void AgregarRefaccionOrden(int ordenId, int refaccionId, int cantidad)
        {
            ValidarPermiso("Almacen");
            if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser mayor que cero.");
            datos.AgregarRefaccionOrden(ordenId, refaccionId, cantidad);
        }

        //Metodo para registrar el pago mediante SQL Server, que valida el saldo pendiente.
        public void RegistrarPago(int ordenId, decimal importe)
        {
            ValidarPermiso("Recepcion");
            if (importe <= 0) throw new ArgumentException("El importe debe ser mayor que cero.");
            datos.RegistrarPago(ordenId, importe);
        }

        //Metodo para obtener las refacciones utilizadas en la orden con sus nombres y precios.
        public List<OrdenRefaccion> RefaccionesOrden(int id)
        {
            ValidarPermiso("Almacen,Recepcion");
            return datos.RefaccionesOrden(id);
        }

        //Metodo para obtener los mecánicos asignados a la orden y las actividades realizadas.
        public List<AsignacionMecanico> MecanicosOrden(int id)
        {
            ValidarPermiso("Recepcion");
            ObtenerOrden(id);
            return datos.MecanicosOrden(id);
        }

        //Metodo para obtener los pagos registrados para la orden.
        public List<Pago> PagosOrden(int id)
        {
            ValidarPermiso("Recepcion");
            return datos.PagosOrden(id);
        }

        //Metodo para ejecutar la consulta del reporte seleccionado.
        public List<FilaReporte> ConsultarReporte(string tipo, int id)
        {
            ValidarPermiso("Recepcion,Almacen");
            if (usuario.Perfil == "Almacen" && tipo != "Stock bajo") throw new UnauthorizedAccessException("Almacén solo puede consultar el reporte de stock bajo.");
            if (tipo == "Historial por vehículo" && id <= 0) throw new ArgumentException("Escribe el ID del vehículo.");
            return datos.ConsultarReporte(tipo, id);
        }


        //Metodo para consultar cuántas órdenes abiertas tiene cada mecánico.
        public List<FilaReporte> DisponibilidadMecanicos()
        {
            ValidarPermiso("Recepcion");
            return datos.DisponibilidadMecanicos();
        }

        //Metodo para obtener el mecánico relacionado con el usuario que inició sesión.
        public Mecanico ObtenerMiMecanico()
        {
            ValidarPermiso("Mecanico");
            if (usuario.MecanicoId == null) throw new ArgumentException("Tu usuario no está relacionado con un mecánico.");
            return datos.ObtenerMecanico(usuario.MecanicoId.Value);
        }

    }
}
