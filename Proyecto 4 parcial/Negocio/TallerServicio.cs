using Proyecto_4_parcial.Datos;
using Proyecto_4_parcial.Modelos;

namespace Proyecto_4_parcial.Negocio
{
    public class TallerServicio
    {
        //La clase de datos permite consultar y guardar la información del taller.
        private TallerDatos datos = new TallerDatos();
        //Metodo para consultar clientes.
        //Comprueba el permiso del usuario y solicita la información a TallerDatos para devolverla al
        //formulario.
        public List<Cliente> ObtenerClientes()
        {
            ValidarPermiso("Recepcion");
            return datos.MostrarClientes();
        }

        //Metodo para consultar vehículos.
        //Comprueba el permiso del usuario y solicita la información a TallerDatos para devolverla al
        //formulario.
        public List<Vehiculo> ObtenerVehiculos()
        {
            ValidarPermiso("Recepcion");
            return datos.MostrarVehiculos();
        }

        //Cada validación lanza una excepción si la información es incorrecta.
        //Revisa los permisos y los datos antes de enviarlos a TallerDatos; una excepción detiene la
        //operación cuando encuentra un problema.
        public void GuardarCliente(Cliente cliente)
        {
            ValidarPermiso("Recepcion");
            if (cliente == null)
            {
                throw new ArgumentException("No se recibieron los datos del cliente.");
            }

            ValidarNombre(cliente.Nombre);
            ValidarTexto(cliente.Apellidos, "los apellidos", 80);
            ValidarTexto(cliente.Direccion, "la dirección", 150);
            ValidarTelefono(cliente.Telefono);
            ValidarCorreo(cliente.Correo);
            ValidarLongitud(cliente.Correo, "correo", 100);
            ValidarTelefonoDuplicado(cliente);
            datos.GuardarCliente(cliente);
        }

        //Metodo para validar y guardar los datos del registro de vehículo.
        //Revisa los permisos y los datos antes de enviarlos a TallerDatos; una excepción detiene la
        //operación cuando encuentra un problema.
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
            ValidarAnio(vehiculo.Anio);
            ValidarKilometraje(vehiculo.Kilometraje);
            ValidarPlacaDuplicada(vehiculo);
            ValidarSerieDuplicada(vehiculo);
            datos.GuardarVehiculo(vehiculo);
        }

        //Metodo para comprobar un texto obligatorio y su longitud máxima.
        //Cuando está vacío o supera el límite, lanza una excepción para detener el guardado y explicar qué
        //campo revisar.
        private void ValidarTexto(string texto, string campo, int maximo)
        {
            if (string.IsNullOrWhiteSpace(texto))
                throw new ArgumentException("Escribe " + campo + ".");
            ValidarLongitud(texto, campo, maximo);
        }

        //Metodo para revisar la longitud de un texto que puede ser opcional.
        //Permite que el texto sea null, pero impide superar el tamaño indicado para el campo.
        private void ValidarLongitud(string texto, string campo, int maximo)
        {
            if (texto != null && texto.Length > maximo)
                throw new ArgumentException("El campo " + campo + " admite hasta " + maximo + " caracteres.");
        }

        //Metodo para comprobar que una cantidad o importe sea mayor que cero.
        //Se reutiliza para cantidades, precios e importes; cero y los números negativos se rechazan.
        private void ValidarPositivo(decimal numero, string campo)
        {
            if (numero <= 0)
                throw new ArgumentException("El campo " + campo + " debe ser mayor que cero.");
        }

        //Metodo para comprobar que se capture el nombre del cliente.
        //Reutiliza la validación de texto para exigir el nombre del cliente y limitarlo a 50 caracteres.
        private void ValidarNombre(string nombre)
        {
            ValidarTexto(nombre, "el nombre del cliente", 50);
        }

        //Metodo para comprobar que el teléfono tenga diez dígitos.
        //Primero exige diez caracteres y después revisa que cada uno sea un dígito.
        private void ValidarTelefono(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono) || telefono.Length != 10)
            {
                throw new ArgumentException("El teléfono debe tener 10 dígitos.");
            }

            foreach (char numero in telefono)
            {
                if (char.IsDigit(numero) == false)
                {
                    throw new ArgumentException("El teléfono solo puede contener números.");
                }
            }
        }

        //Metodo para comprobar que se capture un correo y que tenga el formato esperado.
        //Exige una dirección no vacía y comprueba que contenga @ y punto; no verifica si la cuenta existe.
        private void ValidarCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
            {
                throw new ArgumentException("El correo es obligatorio.");
            }

            if (correo.Contains("@") == false || correo.Contains(".") == false)
            {
                throw new ArgumentException("El correo no es válido.");
            }
        }

        //Metodo para revisar que el teléfono no esté registrado en otro cliente activo.
        //Compara con los clientes activos y excluye el mismo Id para permitir modificar su registro.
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
        //Busca el Id entre los clientes activos para evitar asociar un vehículo con un propietario
        //inexistente.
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
        //El switch acepta automóvil, motocicleta o camioneta; cualquier otro texto produce una excepción.
        private void ValidarTipo(string tipo)
        {
            switch (tipo)
            {
                case "Automóvil":
                case "Motocicleta":
                case "Camioneta":
                    return;
                default:
                    throw new ArgumentException("Selecciona el tipo de vehículo.");
            }
        }

        //Metodo para comprobar que el número de serie tenga 17 caracteres.
        //Revisa que la serie no esté vacía y tenga exactamente 17 caracteres antes de guardarla.
        private void ValidarNumeroSerie(string serie)
        {
            if (string.IsNullOrWhiteSpace(serie) || serie.Length != 17)
            {
                throw new ArgumentException("El número de serie debe tener 17 caracteres.");
            }
        }

        //Metodo para validar la longitud de la placa y los caracteres permitidos.
        //Comprueba su longitud y recorre los caracteres para aceptar únicamente letras, números o guiones.
        private void ValidarPlaca(string placa)
        {
            if (string.IsNullOrWhiteSpace(placa) || placa.Length < 5 || placa.Length > 10)
            {
                throw new ArgumentException("La placa debe tener entre 5 y 10 caracteres.");
            }

            string permitidos = "abcdefghijklmnopqrstuvwxyz0123456789-";
            foreach (char caracter in placa.ToLower())
            {
                if (permitidos.Contains(caracter.ToString()) == false)
                {
                    throw new ArgumentException("La placa solo admite letras, números o guiones.");
                }
            }
        }

        //Metodo para comprobar que se capture la marca del vehículo.
        private void ValidarMarca(string marca)
        {
            ValidarTexto(marca, "la marca", 40);
        }

        //Metodo para comprobar que se capture el modelo del vehículo.
        private void ValidarModelo(string modelo)
        {
            ValidarTexto(modelo, "el modelo", 40);
        }

        //Metodo para comprobar que el año esté dentro del rango permitido.
        //Acepta años desde 1900 hasta el año siguiente al actual; fuera de ese intervalo rechaza el dato.
        private void ValidarAnio(int anio)
        {
            if (anio < 1900 || anio > DateTime.Today.Year + 1)
            {
                throw new ArgumentException("El año está fuera de rango.");
            }
        }

        //Metodo para impedir registrar un kilometraje negativo.
        //Permite cero o una cantidad positiva, porque un vehículo no puede tener un kilometraje negativo.
        private void ValidarKilometraje(int kilometraje)
        {
            if (kilometraje < 0)
            {
                throw new ArgumentException("El kilometraje no puede ser negativo.");
            }
        }

        //Metodo para revisar que la placa no esté registrada en otro vehículo activo.
        //Excluye el vehículo que se está editando y compara las placas sin distinguir mayúsculas de
        //minúsculas.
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
        //Excluye el mismo vehículo y rechaza una serie que ya utiliza otro registro activo.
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
        //Se consulta antes de la baja del cliente para conservar la relación con sus vehículos activos.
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
                if (orden.VehiculoId == id && OrdenCerrada(orden.Estado) == false)
                    throw new ArgumentException("El vehículo tiene órdenes sin terminar.");
            }

            datos.EliminarVehiculo(id);
        }

        //Metodo para comprobar que se haya seleccionado un registro de la tabla.
        //Rechaza un Id igual o menor que cero para pedir que se seleccione un registro de la tabla.
        private void ValidarSeleccion(int id, string registro)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Selecciona un " + registro + " en la tabla.");
            }
        }

        //Metodo para consultar cliente.
        //Comprueba el permiso del usuario y solicita la información a TallerDatos para devolverla al
        //formulario.
        public Cliente ObtenerCliente(int id)
        {
            ValidarPermiso("Recepcion");
            ValidarSeleccion(id, "cliente");
            return datos.ObtenerCliente(id);
        }

        //Metodo para consultar vehículo.
        //Comprueba el permiso del usuario y solicita la información a TallerDatos para devolverla al
        //formulario.
        public Vehiculo ObtenerVehiculo(int id)
        {
            ValidarPermiso("Recepcion");
            ValidarSeleccion(id, "vehículo");
            return datos.ObtenerVehiculo(id);
        }

        //Metodo para consultar servicios.
        //Comprueba el permiso del usuario y solicita la información a TallerDatos para devolverla al
        //formulario.
        public List<Servicio> ObtenerServicios()
        {
            ValidarPermiso("Recepcion,Mecanico");
            return datos.MostrarServicios();
        }

        //Metodo para consultar mecánicos.
        //Comprueba el permiso del usuario y solicita la información a TallerDatos para devolverla al
        //formulario.
        public List<Mecanico> ObtenerMecanicos()
        {
            ValidarPermiso("Recepcion");
            return datos.MostrarMecanicos();
        }

        //Metodo para consultar órdenes.
        //Comprueba el permiso del usuario y solicita la información a TallerDatos para devolverla al
        //formulario.
        public List<OrdenServicio> ObtenerOrdenes()
        {
            ValidarPermiso("Recepcion");
            return datos.MostrarOrdenes();
        }

        //Metodo para consultar servicio.
        //Comprueba el permiso del usuario y solicita la información a TallerDatos para devolverla al
        //formulario.
        public Servicio ObtenerServicio(int id)
        {
            ValidarPermiso("Recepcion,Mecanico");
            ValidarSeleccion(id, "servicio");
            return datos.ObtenerServicio(id);
        }

        //Metodo para consultar mecánico.
        //Comprueba el permiso del usuario y solicita la información a TallerDatos para devolverla al
        //formulario.
        public Mecanico ObtenerMecanico(int id)
        {
            ValidarPermiso("Recepcion");
            ValidarSeleccion(id, "mecánico");
            return datos.ObtenerMecanico(id);
        }

        //Metodo para consultar orden.
        //Comprueba el permiso del usuario y solicita la información a TallerDatos para devolverla al
        //formulario.
        public OrdenServicio ObtenerOrden(int id)
        {
            ValidarPermiso("Recepcion");
            ValidarSeleccion(id, "orden");
            return datos.ObtenerOrden(id);
        }

        //Metodo para validar y guardar los datos del registro de servicio.
        //Revisa los permisos y los datos antes de enviarlos a TallerDatos; una excepción detiene la
        //operación cuando encuentra un problema.
        public void GuardarServicio(Servicio servicio)
        {
            ValidarPermiso("");
            if (servicio == null)
                throw new ArgumentException("No se recibieron los datos del servicio.");
            ValidarTexto(servicio.Nombre, "el nombre del servicio", 80);
            ValidarTexto(servicio.Descripcion, "la descripción del servicio", 200);
            ValidarPositivo(servicio.Precio, "precio");
            ValidarPositivo(servicio.DuracionEstimadaMinutos, "duración");
            ValidarServicioDuplicado(servicio);
            datos.GuardarServicio(servicio);
        }

        //Metodo para comprobar que no se repita el nombre de un servicio activo.
        //Permite editar el mismo servicio, pero impide usar el nombre de otro servicio activo.
        private void ValidarServicioDuplicado(Servicio servicio)
        {
            foreach (Servicio registrado in datos.MostrarServicios())
            {
                if (registrado.Id != servicio.Id && registrado.Nombre.ToLower() == servicio.Nombre.Trim().ToLower())
                    throw new RegistroDuplicadoException("El servicio ya está registrado.");
            }
        }

        //Metodo para validar y guardar los datos del registro de mecánico.
        //Revisa los permisos y los datos antes de enviarlos a TallerDatos; una excepción detiene la
        //operación cuando encuentra un problema.
        public void GuardarMecanico(Mecanico mecanico)
        {
            ValidarPermiso("");
            if (mecanico == null)
                throw new ArgumentException("No se recibieron los datos del mecánico.");
            ValidarTexto(mecanico.Nombre, "el nombre del mecánico", 100);
            ValidarTelefono(mecanico.Telefono);
            ValidarTexto(mecanico.Especialidad, "la especialidad", 60);
            ValidarTelefonoMecanico(mecanico);
            if (mecanico.FechaContratacion.Date > DateTime.Today)
                throw new ArgumentException("La contratación no puede ser futura.");
            datos.GuardarMecanico(mecanico);
        }

        //Metodo para comprobar que el teléfono no pertenezca a otro mecánico activo.
        //Compara los teléfonos de los mecánicos activos y omite el registro que se está modificando.
        private void ValidarTelefonoMecanico(Mecanico mecanico)
        {
            foreach (Mecanico registrado in datos.MostrarMecanicos())
            {
                if (registrado.Id != mecanico.Id && registrado.Telefono == mecanico.Telefono)
                    throw new RegistroDuplicadoException("El teléfono ya está registrado.");
            }
        }

        //Metodo para revisar las reglas antes de dar de baja el registro de servicio.
        public void EliminarServicio(int id)
        {
            ValidarPermiso("");
            ValidarSeleccion(id, "servicio");
            foreach (OrdenServicio orden in datos.MostrarOrdenes())
            {
                if (OrdenCerrada(orden.Estado) == false)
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
                if (orden.MecanicoId == id && OrdenCerrada(orden.Estado) == false)
                    throw new ArgumentException("El mecánico tiene órdenes sin terminar.");
            }

            datos.EliminarMecanico(id);
        }

        //Metodo para validar y guardar los datos del registro de orden.
        //Valida los datos, el estado y los servicios antes de guardar la orden.
        public void GuardarOrden(OrdenServicio orden)
        {
            ValidarPermiso("Recepcion");
            if (orden == null)
                throw new ArgumentException("No se recibieron los datos de la orden.");
            PrepararEstadoOrden(orden);
            ValidarDatosOrden(orden);
            ValidarServiciosOrden(orden);
            datos.GuardarOrden(orden, usuario.NombreUsuario);
        }

        //Metodo para conservar el estado y las condiciones de una orden existente.
        //Las órdenes nuevas comienzan en Recibida; las existentes conservan su estado y se rechazan si ya
        //están cerradas.
        private void PrepararEstadoOrden(OrdenServicio orden)
        {
            if (orden.Id == 0)
            {
                orden.Estado = "Recibida";
                return;
            }

            OrdenServicio registrada = ObtenerOrden(orden.Id);
            if (OrdenCerrada(registrada.Estado))
                throw new EstadoOrdenException("Una orden terminada no se puede modificar.");
            if (registrada.Estado == "En reparacion" && (orden.Autorizada == false || string.IsNullOrWhiteSpace(orden.Diagnostico)))
                throw new EstadoOrdenException("Una orden en reparación debe conservar su diagnóstico y autorización.");
            orden.Estado = registrada.Estado;
        }

        //Metodo para revisar propietario, vehículo, fechas y textos de la orden.
        //Comprueba que el vehículo pertenezca al cliente y después revisa al responsable, el kilometraje,
        //las fechas y los textos.
        private void ValidarDatosOrden(OrdenServicio orden)
        {
            ObtenerCliente(orden.ClienteId);
            Vehiculo vehiculo = ObtenerVehiculo(orden.VehiculoId);
            if (vehiculo.ClienteId != orden.ClienteId)
                throw new ArgumentException("El vehículo no pertenece al cliente.");
            ObtenerMecanico(orden.MecanicoId);
            ValidarKilometraje(orden.KilometrajeIngreso);
            ValidarFechasOrden(orden);
            ValidarTexto(orden.Descripcion, "el motivo de ingreso", 200);
            ValidarLongitud(orden.Diagnostico, "diagnóstico", 200);
        }

        //Metodo para impedir fechas incompatibles en la orden.
        //Impide que el ingreso sea futuro o que la entrega estimada quede antes del ingreso.
        private void ValidarFechasOrden(OrdenServicio orden)
        {
            if (orden.FechaEstimadaEntrega < orden.Fecha)
                throw new ArgumentException("La entrega no puede ser anterior al ingreso.");
            if (orden.Fecha.Date > DateTime.Today)
                throw new ArgumentException("La fecha no puede ser futura.");
        }

        //Metodo para revisar los servicios de la orden y evitar que se repitan.
        //Exige por lo menos un servicio y reúne sus identificadores para detectar servicios repetidos.
        private void ValidarServiciosOrden(OrdenServicio orden)
        {
            if (orden.Servicios.Count == 0)
                throw new ArgumentException("Agrega al menos un servicio.");
            List<int> servicios = new List<int>();
            foreach (DetalleOrdenServicio detalle in orden.Servicios)
            {
                ValidarDetalleOrden(detalle);
                if (servicios.Contains(detalle.ServicioId))
                    throw new RegistroDuplicadoException("No repitas el mismo servicio; cambia su cantidad.");
                servicios.Add(detalle.ServicioId);
            }
        }

        //Metodo para comprobar cantidad, precio y descuento de cada servicio.
        //Comprueba que el servicio exista y que su cantidad, precio y descuento tengan valores válidos.
        private void ValidarDetalleOrden(DetalleOrdenServicio detalle)
        {
            if (detalle == null)
                throw new ArgumentException("El detalle del servicio está vacío.");
            ObtenerServicio(detalle.ServicioId);
            ValidarPositivo(detalle.Cantidad, "cantidad");
            ValidarPositivo(detalle.Precio, "precio");
            if (detalle.Descuento < 0 || detalle.Descuento > detalle.Cantidad * detalle.Precio)
                throw new ArgumentException("El descuento no es válido.");
        }

        //Metodo para obtener los cambios de estado registrados para la orden.
        public List<HistorialEstadoOrden> HistorialOrden(int id)
        {
            ValidarPermiso("Recepcion");
            ObtenerOrden(id);
            return datos.HistorialOrden(id);
        }

        //Metodo para indicar si la orden está terminada, entregada o cancelada.
        //Devuelve true para Terminada, Entregada y Cancelada; ese resultado se utiliza para impedir
        //modificaciones normales.
        public bool OrdenCerrada(string estado)
        {
            switch (estado)
            {
                case "Terminada":
                case "Entregada":
                case "Cancelada":
                    return true;
                default:
                    return false;
            }
        }

        //Metodo para cambiar el estado de la orden respetando las transiciones permitidas.
        //El switch comprueba el siguiente estado y exige diagnóstico y autorización para iniciar la
        //reparación.
        public void CambiarEstadoOrden(int id, string estado)
        {
            ValidarPermiso("Recepcion");
            OrdenServicio orden = ObtenerOrden(id);
            bool permitido;
            switch (orden.Estado)
            {
                case "Recibida":
                    permitido = estado == "En revision" || estado == "Cancelada";
                    break;
                case "En revision":
                    permitido = estado == "En reparacion" || estado == "Cancelada";
                    break;
                case "En reparacion":
                    permitido = estado == "Terminada" || estado == "Cancelada";
                    break;
                case "Terminada":
                    permitido = estado == "Entregada";
                    break;
                default:
                    permitido = false;
                    break;
            }

            if (estado == "En reparacion" && (orden.Autorizada == false || string.IsNullOrWhiteSpace(orden.Diagnostico)))
                throw new EstadoOrdenException("Registra el diagnóstico y la autorización del cliente antes de iniciar la reparación.");
            if (permitido == false)
                throw new EstadoOrdenException("Selecciona el siguiente estado de la orden o cancela una orden abierta.");
            if (estado == "Entregada")
                ValidarPagoCompleto(orden);

            datos.CambiarEstadoOrden(id, orden.Estado, estado, usuario.NombreUsuario);
        }

        //Metodo para impedir la entrega mientras todavía falte dinero por pagar.
        private void ValidarPagoCompleto(OrdenServicio orden)
        {
            decimal pagado = 0;
            foreach (Pago pago in datos.PagosOrden(orden.Id))
                pagado += pago.Importe;

            decimal saldo = orden.Total - pagado;
            if (saldo > 0)
                throw new EstadoOrdenException("No puedes entregar la orden. Tiene un saldo pendiente de " + saldo.ToString("C2") + ".");
        }

        private UsuarioAplicacion usuario;
        //Constructor de la clase TallerServicio.
        public TallerServicio()
        {
        }

        //Constructor de la clase TallerServicio.
        public TallerServicio(UsuarioAplicacion sesion)
        {
            if (sesion == null)
                throw new UnauthorizedAccessException("Inicia sesión.");
            usuario = new SeguridadServicio().RevisarSesion(sesion);
        }

        public UsuarioAplicacion UsuarioActual
        {
            get
            {
                return usuario;
            }
        }

        //Metodo para revisar la sesión y comprueba si el perfil tiene permiso para la operación.
        //Consulta de nuevo la sesión; el administrador tiene acceso y los demás perfiles se comparan con
        //los permitidos.
        public void ValidarPermiso(string perfiles)
        {
            usuario = new SeguridadServicio().RevisarSesion(usuario);
            switch (usuario.Perfil)
            {
                case "Administrador":
                    return;
                case "Recepcion":
                case "Mecanico":
                case "Almacen":
                    foreach (string perfil in perfiles.Split(','))
                    {
                        if (perfil == usuario.Perfil)
                            return;
                    }

                    break;
            }

            throw new UnauthorizedAccessException("Tu perfil no tiene permiso para esta opción.");
        }

        //Metodo para buscar clientes.
        public List<Cliente> BuscarClientes(string texto)
        {
            ValidarPermiso("Recepcion");
            if (string.IsNullOrWhiteSpace(texto))
                throw new ArgumentException("Escribe nombre, teléfono, correo o ID.");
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
        //Permite consultar el trabajo según el perfil; un mecánico solo puede consultar sus propias
        //asignaciones.
        public List<OrdenServicio> CargaMecanico(int id, bool incluirCerradas = false)
        {
            ValidarPermiso("Recepcion,Mecanico");
            if (usuario.Perfil == "Mecanico" && usuario.MecanicoId != id)
                throw new UnauthorizedAccessException("Solo puedes consultar tus órdenes.");
            return datos.CargaMecanico(id, incluirCerradas);
        }

        //Metodo para consultar la actividad y las horas del mecánico en una orden.
        //Comprueba el permiso del usuario y solicita la información a TallerDatos para devolverla al
        //formulario.
        public AsignacionMecanico ObtenerAsignacion(int ordenId, int mecanicoId)
        {
            ValidarPermiso("Recepcion,Mecanico");
            if (usuario.Perfil == "Mecanico" && usuario.MecanicoId != mecanicoId)
                throw new UnauthorizedAccessException("Solo puedes consultar tu trabajo.");
            return datos.ObtenerAsignacion(ordenId, mecanicoId);
        }

        //Metodo para asignar el mecánico a una orden abierta o actualiza su actividad.
        //Comprueba el permiso, el mecánico y la actividad antes de solicitar su asignación.
        public void AsignarMecanico(int ordenId, int mecanicoId, string actividad)
        {
            ValidarPermiso("Recepcion");
            ObtenerMecanico(mecanicoId);
            ValidarTexto(actividad, "la actividad", 200);
            datos.AsignarMecanico(ordenId, mecanicoId, actividad.Trim());
        }

        //Metodo para guardar el diagnóstico, las horas y la actividad del mecánico asignado.
        //Revisa los permisos y los datos antes de enviarlos a TallerDatos; una excepción detiene la
        //operación cuando encuentra un problema.
        public void GuardarTrabajo(int ordenId, int mecanicoId, string diagnostico, decimal horas, string actividad)
        {
            ValidarPermiso("Mecanico");
            if (usuario.Perfil == "Mecanico" && usuario.MecanicoId != mecanicoId)
                throw new UnauthorizedAccessException("Solo puedes registrar tu trabajo.");
            ValidarTexto(diagnostico, "el diagnóstico", 200);
            ValidarTexto(actividad, "la actividad", 200);
            if (horas < 0 || horas > 9999)
                throw new ArgumentException("Escribe las horas acumuladas entre 0 y 9999.");
            datos.GuardarTrabajo(ordenId, mecanicoId, diagnostico.Trim(), horas, actividad.Trim());
        }

        //Metodo para consultar categorías.
        //Comprueba el permiso del usuario y solicita la información a TallerDatos para devolverla al
        //formulario.
        public List<CategoriaRefaccion> ObtenerCategorias()
        {
            ValidarPermiso("Almacen,Recepcion");
            return datos.ObtenerCategorias();
        }

        //Metodo para consultar refacciones.
        //Comprueba el permiso del usuario y solicita la información a TallerDatos para devolverla al
        //formulario.
        public List<Refaccion> ObtenerRefacciones()
        {
            ValidarPermiso("Almacen,Recepcion");
            return datos.ObtenerRefacciones();
        }

        //Metodo para validar y guardar los datos del registro de categoría.
        //Revisa los permisos y los datos antes de enviarlos a TallerDatos; una excepción detiene la
        //operación cuando encuentra un problema.
        public void GuardarCategoria(CategoriaRefaccion categoria)
        {
            ValidarPermiso("Almacen");
            if (categoria == null)
                throw new ArgumentException("No se recibieron los datos de la categoría.");
            ValidarTexto(categoria.Nombre, "el nombre de la categoría", 60);
            ValidarTexto(categoria.Descripcion, "la descripción de la categoría", 200);
            datos.GuardarCategoria(categoria);
        }

        //Metodo para validar y guardar los datos del registro de refacción.
        //Revisa los permisos y los datos antes de enviarlos a TallerDatos; una excepción detiene la
        //operación cuando encuentra un problema.
        public void GuardarRefaccion(Refaccion refaccion)
        {
            ValidarPermiso("Almacen");
            if (refaccion == null)
                throw new ArgumentException("No se recibieron los datos de la refacción.");
            ValidarTexto(refaccion.Nombre, "el nombre de la refacción", 100);
            ValidarTexto(refaccion.Marca, "la marca de la refacción", 40);
            if (refaccion.PrecioCompra < 0 || refaccion.PrecioVenta < 0 || refaccion.StockMinimo < 0)
                throw new ArgumentException("Los precios y el stock mínimo no pueden ser negativos.");
            datos.GuardarRefaccion(refaccion);
        }

        //Metodo para revisar las reglas antes de dar de baja el registro de refacción.
        public void EliminarRefaccion(int id)
        {
            ValidarPermiso("Almacen");
            datos.EliminarRefaccion(id);
        }

        //Metodo para registrar una entrada o salida de inventario mediante el procedimiento de SQL Server.
        //Revisa la cantidad y el motivo antes de solicitar el movimiento de inventario.
        public void RegistrarMovimiento(int id, int cantidad, string motivo)
        {
            ValidarPermiso("Almacen");
            if (cantidad == 0 || string.IsNullOrWhiteSpace(motivo) || motivo.Length > 200)
                throw new ArgumentException("Escribe cantidad y motivo del movimiento.");
            datos.RegistrarMovimiento(id, cantidad, motivo.Trim());
        }

        //Metodo para agregar una refacción a la orden y descuenta las existencias mediante SQL Server.
        public void AgregarRefaccionOrden(int ordenId, int refaccionId, int cantidad)
        {
            ValidarPermiso("Almacen");
            ValidarPositivo(cantidad, "cantidad");
            datos.AgregarRefaccionOrden(ordenId, refaccionId, cantidad);
        }

        //Metodo para registrar el pago mediante SQL Server, que valida el saldo pendiente.
        //Exige un importe positivo antes de enviar el pago al procedimiento de SQL Server.
        public void RegistrarPago(int ordenId, decimal importe)
        {
            ValidarPermiso("Recepcion");
            ValidarPositivo(importe, "importe");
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
            if (usuario.Perfil == "Almacen" && tipo != "Stock bajo")
                throw new UnauthorizedAccessException("Almacén solo puede consultar el reporte de stock bajo.");
            if (tipo == "Historial por vehículo" && id <= 0)
                throw new ArgumentException("Escribe el ID del vehículo.");
            return datos.ConsultarReporte(tipo, id);
        }

        //Metodo para consultar cuántas órdenes abiertas tiene cada mecánico.
        public List<FilaReporte> DisponibilidadMecanicos()
        {
            ValidarPermiso("Recepcion");
            return datos.DisponibilidadMecanicos();
        }

        //Metodo para obtener el mecánico relacionado con el usuario que inició sesión.
        //Obtiene la ficha relacionada con la cuenta conectada para mostrar únicamente el trabajo de ese
        //mecánico.
        public Mecanico ObtenerMiMecanico()
        {
            ValidarPermiso("Mecanico");
            if (usuario.MecanicoId == null)
                throw new ArgumentException("Tu usuario no está relacionado con un mecánico.");
            return datos.ObtenerMecanico(usuario.MecanicoId.Value);
        }
    }
}
