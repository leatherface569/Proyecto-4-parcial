using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Proyecto_4_parcial.Data;
using Proyecto_4_parcial.Modelos;

namespace Proyecto_4_parcial.Datos
{
    public class TallerDatos : ITallerDatos
    {
        //Metodo para obtener la lista de clientes.
        //Consulta mediante AppDbContext y devuelve una lista de objetos que la capa de presentación puede
        //recorrer.
        public List<Cliente> MostrarClientes()
        {
            using (AppDbContext context = new AppDbContext())
            {
                return context.Clientes.Where(registro => registro.Activo).OrderBy(registro => registro.Id).ToList();
            }
        }

        //Metodo para consultar cliente.
        //Busca el registro solicitado en SQL Server y devuelve el modelo; si no existe o está inactivo,
        //lanza una excepción.
        public Cliente ObtenerCliente(int id)
        {
            using (AppDbContext context = new AppDbContext())
            {
                Cliente registro = context.Clientes.FirstOrDefault(registro => registro.Id == id && registro.Activo);
                if (registro == null)
                    throw new ArgumentException("El registro no existe o fue dado de baja.");
                return registro;
            }
        }

        //Metodo para guardar cliente.
        //Agrega el registro cuando su Id es cero; si ya tiene Id, busca el existente y actualiza sus datos
        //antes de guardar.
        public void GuardarCliente(Cliente registro)
        {
            using (AppDbContext context = new AppDbContext())
            {
                if (registro.Id == 0)
                    context.Clientes.Add(registro);
                else
                {
                    Cliente guardado = context.Clientes.FirstOrDefault(dato => dato.Id == registro.Id && dato.Activo);
                    if (guardado == null)
                        throw new ArgumentException("El registro no existe o fue dado de baja.");
                    guardado.Nombre = registro.Nombre;
                    guardado.Apellidos = registro.Apellidos;
                    guardado.Telefono = registro.Telefono;
                    guardado.Correo = registro.Correo;
                    guardado.Direccion = registro.Direccion;
                }

                context.SaveChanges();
            }
        }

        //Metodo para dar de baja cliente.
        //Cambia el estado activo del registro para conservarlo en la base y mantener sus relaciones
        //históricas.
        public void EliminarCliente(int id)
        {
            using (AppDbContext context = new AppDbContext())
            {
                Cliente registro = context.Clientes.FirstOrDefault(registro => registro.Id == id && registro.Activo);
                if (registro == null)
                    throw new ArgumentException("El registro no existe o fue dado de baja.");
                registro.Activo = false;
                context.SaveChanges();
            }
        }

        //Metodo para obtener la lista de vehículos.
        //Consulta mediante AppDbContext y devuelve una lista de objetos que la capa de presentación puede
        //recorrer.
        public List<Vehiculo> MostrarVehiculos()
        {
            using (AppDbContext context = new AppDbContext())
            {
                return context.Vehiculos.Where(registro => registro.Activo).OrderBy(registro => registro.Id).ToList();
            }
        }

        //Metodo para consultar vehículo.
        //Busca el registro solicitado en SQL Server y devuelve el modelo; si no existe o está inactivo,
        //lanza una excepción.
        public Vehiculo ObtenerVehiculo(int id)
        {
            using (AppDbContext context = new AppDbContext())
            {
                Vehiculo registro = context.Vehiculos.FirstOrDefault(registro => registro.Id == id && registro.Activo);
                if (registro == null)
                    throw new ArgumentException("El registro no existe o fue dado de baja.");
                return registro;
            }
        }

        //Metodo para guardar vehículo.
        //Agrega el registro cuando su Id es cero; si ya tiene Id, busca el existente y actualiza sus datos
        //antes de guardar.
        public void GuardarVehiculo(Vehiculo registro)
        {
            using (AppDbContext context = new AppDbContext())
            {
                if (registro.Id == 0)
                    context.Vehiculos.Add(registro);
                else
                {
                    Vehiculo guardado = context.Vehiculos.FirstOrDefault(dato => dato.Id == registro.Id && dato.Activo);
                    if (guardado == null)
                        throw new ArgumentException("El registro no existe o fue dado de baja.");
                    //Al cambiar el tipo se conserva el Id del vehículo y sus relaciones con las órdenes.
                    if (guardado.Tipo != registro.Tipo)
                    {
                        int? puertas = null;
                        int? cilindrada = null;
                        int? carga = null;
                        if (registro is Automovil)
                        {
                            puertas = registro.Caracteristica;
                        }
                        else if (registro is Motocicleta)
                        {
                            cilindrada = registro.Caracteristica;
                        }
                        else if (registro is Camioneta)
                        {
                            carga = registro.Caracteristica;
                        }

                        context.Database.ExecuteSqlInterpolated($@"UPDATE dbo.Vehiculos SET
                            IdCliente={registro.ClienteId}, TipoVehiculo={registro.Tipo},
                            NumeroSerie={registro.NumeroSerie}, Placa={registro.Placa}, Marca={registro.Marca},
                            Modelo={registro.Modelo}, Anio={registro.Anio}, Kilometraje={registro.Kilometraje},
                            NumeroPuertas={puertas}, Cilindrada={cilindrada}, CapacidadCargaKg={carga}
                            WHERE IdVehiculo={registro.Id} AND Activo=1");
                        return;
                    }

                    guardado.ActualizarDatos(registro.ClienteId, registro.NumeroSerie, registro.Placa, registro.Marca, registro.Modelo, registro.Anio, registro.Kilometraje);
                    guardado.CambiarCaracteristica(registro.Caracteristica);
                }

                context.SaveChanges();
            }
        }

        //Metodo para dar de baja vehículo.
        //Cambia el estado activo del registro para conservarlo en la base y mantener sus relaciones
        //históricas.
        public void EliminarVehiculo(int id)
        {
            using (AppDbContext context = new AppDbContext())
            {
                Vehiculo registro = context.Vehiculos.FirstOrDefault(registro => registro.Id == id && registro.Activo);
                if (registro == null)
                    throw new ArgumentException("El registro no existe o fue dado de baja.");
                registro.Activo = false;
                context.SaveChanges();
            }
        }

        //Metodo para obtener la lista de servicios.
        //Consulta mediante AppDbContext y devuelve una lista de objetos que la capa de presentación puede
        //recorrer.
        public List<Servicio> MostrarServicios()
        {
            using (AppDbContext context = new AppDbContext())
            {
                return context.Servicios.Where(registro => registro.Activo).OrderBy(registro => registro.Id).ToList();
            }
        }

        //Metodo para consultar servicio.
        //Busca el registro solicitado en SQL Server y devuelve el modelo; si no existe o está inactivo,
        //lanza una excepción.
        public Servicio ObtenerServicio(int id)
        {
            using (AppDbContext context = new AppDbContext())
            {
                Servicio registro = context.Servicios.FirstOrDefault(registro => registro.Id == id && registro.Activo);
                if (registro == null)
                    throw new ArgumentException("El registro no existe o fue dado de baja.");
                return registro;
            }
        }

        //Metodo para guardar servicio.
        //Agrega el registro cuando su Id es cero; si ya tiene Id, busca el existente y actualiza sus datos
        //antes de guardar.
        public void GuardarServicio(Servicio registro)
        {
            using (AppDbContext context = new AppDbContext())
            {
                if (registro.Id == 0)
                    context.Servicios.Add(registro);
                else
                {
                    Servicio guardado = context.Servicios.FirstOrDefault(dato => dato.Id == registro.Id && dato.Activo);
                    if (guardado == null)
                        throw new ArgumentException("El registro no existe o fue dado de baja.");
                    guardado.Nombre = registro.Nombre;
                    guardado.Descripcion = registro.Descripcion;
                    guardado.Precio = registro.Precio;
                    guardado.DuracionEstimadaMinutos = registro.DuracionEstimadaMinutos;
                }

                context.SaveChanges();
            }
        }

        //Metodo para dar de baja servicio.
        //Cambia el estado activo del registro para conservarlo en la base y mantener sus relaciones
        //históricas.
        public void EliminarServicio(int id)
        {
            using (AppDbContext context = new AppDbContext())
            {
                Servicio registro = context.Servicios.FirstOrDefault(registro => registro.Id == id && registro.Activo);
                if (registro == null)
                    throw new ArgumentException("El registro no existe o fue dado de baja.");
                registro.Activo = false;
                context.SaveChanges();
            }
        }

        //Metodo para obtener la lista de mecánicos.
        //Consulta mediante AppDbContext y devuelve una lista de objetos que la capa de presentación puede
        //recorrer.
        public List<Mecanico> MostrarMecanicos()
        {
            using (AppDbContext context = new AppDbContext())
            {
                return context.Mecanicos.Where(registro => registro.Activo).OrderBy(registro => registro.Id).ToList();
            }
        }

        //Metodo para consultar mecánico.
        //Busca el registro solicitado en SQL Server y devuelve el modelo; si no existe o está inactivo,
        //lanza una excepción.
        public Mecanico ObtenerMecanico(int id)
        {
            using (AppDbContext context = new AppDbContext())
            {
                Mecanico registro = context.Mecanicos.FirstOrDefault(registro => registro.Id == id && registro.Activo);
                if (registro == null)
                    throw new ArgumentException("El registro no existe o fue dado de baja.");
                return registro;
            }
        }

        //Metodo para guardar mecánico.
        //Agrega el registro cuando su Id es cero; si ya tiene Id, busca el existente y actualiza sus datos
        //antes de guardar.
        public void GuardarMecanico(Mecanico registro)
        {
            using (AppDbContext context = new AppDbContext())
            {
                if (registro.Id == 0)
                    context.Mecanicos.Add(registro);
                else
                {
                    Mecanico guardado = context.Mecanicos.FirstOrDefault(dato => dato.Id == registro.Id && dato.Activo);
                    if (guardado == null)
                        throw new ArgumentException("El registro no existe o fue dado de baja.");
                    guardado.Nombre = registro.Nombre;
                    guardado.Telefono = registro.Telefono;
                    guardado.Especialidad = registro.Especialidad;
                    registro.FechaContratacion = guardado.FechaContratacion;
                }

                context.SaveChanges();
            }
        }

        //Metodo para dar de baja mecánico.
        //Cambia el estado activo del registro para conservarlo en la base y mantener sus relaciones
        //históricas.
        public void EliminarMecanico(int id)
        {
            using (AppDbContext context = new AppDbContext())
            {
                Mecanico registro = context.Mecanicos.FirstOrDefault(registro => registro.Id == id && registro.Activo);
                if (registro == null)
                    throw new ArgumentException("El registro no existe o fue dado de baja.");
                registro.Activo = false;
                context.SaveChanges();
            }
        }

        //Metodo para obtener los cambios de estado registrados para la orden.
        public List<HistorialEstadoOrden> HistorialOrden(int id)
        {
            using (AppDbContext context = new AppDbContext())
                return context.HistorialEstados.Where(historial => historial.OrdenId == id).OrderBy(historial => historial.FechaCambio).ThenBy(historial => historial.Id).ToList();
        }

        //Metodo para obtener la lista de órdenes.
        //Consulta mediante AppDbContext y devuelve una lista de objetos que la capa de presentación puede
        //recorrer.
        public List<OrdenServicio> MostrarOrdenes()
        {
            using (AppDbContext context = new AppDbContext())
            {
                List<OrdenServicio> ordenes = context.Ordenes.OrderBy(orden => orden.Id).ToList();
                CargarDetalles(context, ordenes);
                return ordenes;
            }
        }

        //Metodo para consultar orden.
        //Busca el registro solicitado en SQL Server y devuelve el modelo; si no existe, lanza una
        //excepción.
        public OrdenServicio ObtenerOrden(int id)
        {
            using (AppDbContext context = new AppDbContext())
            {
                OrdenServicio orden = context.Ordenes.FirstOrDefault(orden => orden.Id == id);
                if (orden == null)
                    throw new ArgumentException("La orden no existe.");
                List<OrdenServicio> ordenes = new List<OrdenServicio>();
                ordenes.Add(orden);
                CargarDetalles(context, ordenes);
                return orden;
            }
        }

        //Metodo para cargar los servicios, los nombres y el total de refacciones de las órdenes.
        //Completa los datos de las órdenes con nombres, servicios y totales para que el formulario pueda
        //mostrarlos.
        private void CargarDetalles(AppDbContext context, List<OrdenServicio> ordenes)
        {
            List<int> ids = new List<int>();
            foreach (OrdenServicio orden in ordenes)
                ids.Add(orden.Id);
            List<DetalleOrdenServicio> detalles = context.OrdenServicios.Where(detalle => ids.Contains(detalle.OrdenId)).ToList();
            List<Servicio> servicios = context.Servicios.ToList();
            List<Vehiculo> vehiculos = context.Vehiculos.ToList();
            List<Cliente> clientes = context.Clientes.ToList();
            List<Mecanico> mecanicos = context.Mecanicos.ToList();
            List<TotalRefaccionesDTO> refacciones = context.TotalRefacciones.FromSqlRaw("SELECT IdOrden, SUM(Cantidad * PrecioUnitario) AS Total FROM dbo.OrdenRefacciones GROUP BY IdOrden").ToList();
            foreach (OrdenServicio orden in ordenes)
            {
                foreach (Vehiculo vehiculo in vehiculos)
                {
                    if (vehiculo.Id == orden.VehiculoId)
                    {
                        orden.ClienteId = vehiculo.ClienteId;
                        orden.DatosVehiculo = vehiculo.Placa + " · " + vehiculo.Marca + " " + vehiculo.Modelo;
                    }
                }

                foreach (Cliente cliente in clientes)
                {
                    if (cliente.Id == orden.ClienteId)
                        orden.NombreCliente = cliente.Nombre + " " + cliente.Apellidos;
                }

                foreach (Mecanico mecanico in mecanicos)
                {
                    if (mecanico.Id == orden.MecanicoId)
                        orden.NombreMecanico = mecanico.Nombre;
                }

                orden.LimpiarServicios();
                foreach (DetalleOrdenServicio detalle in detalles)
                {
                    if (detalle.OrdenId == orden.Id)
                    {
                        foreach (Servicio servicio in servicios)
                        {
                            if (servicio.Id == detalle.ServicioId)
                                detalle.Nombre = servicio.Nombre;
                        }

                        orden.AgregarServicio(detalle);
                    }
                }

                foreach (TotalRefaccionesDTO refaccion in refacciones)
                {
                    if (refaccion.IdOrden == orden.Id)
                        orden.TotalRefacciones = refaccion.Total;
                }
            }
        }

        //Metodo para guardar orden.
        //Guarda cabecera, servicios y asignación del responsable dentro de una transacción para evitar
        //cambios parciales.
        public void GuardarOrden(OrdenServicio orden, string usuario)
        {
            using (AppDbContext context = new AppDbContext())
            //Los cambios se confirman juntos; una excepción impide guardar una operación incompleta.
            using (var transaccion = context.Database.BeginTransaction())
            {
                bool nueva = orden.Id == 0;
                if (nueva)
                {
                    if (orden.Autorizada)
                    {
                        orden.FechaAutorizacion = DateTime.Now;
                    }
                    else
                    {
                        orden.FechaAutorizacion = null;
                    }

                    //El procedimiento crea la orden, el responsable y el estado inicial juntos.
                    //El selector captura una fecha sin hora; para hoy se utiliza el final del día.
                    if (orden.FechaEstimadaEntrega.Date == DateTime.Today && orden.FechaEstimadaEntrega < DateTime.Now)
                    {
                        orden.FechaEstimadaEntrega = DateTime.Today.AddDays(1).AddSeconds(-1);
                    }
                    SqlParameter idOrden = new SqlParameter("@IdOrden", System.Data.SqlDbType.Int);
                    idOrden.Direction = System.Data.ParameterDirection.Output;
                    context.Database.ExecuteSqlRaw(
                        "EXEC dbo.sp_RegistrarOrden @IdVehiculo={0}, @IdMecanico={1}, @Kilometraje={2}, @Falla={3}, @FechaEstimada={4}, @IdOrden={5} OUTPUT",
                        orden.VehiculoId, orden.MecanicoId, orden.KilometrajeIngreso, orden.Descripcion,
                        orden.FechaEstimadaEntrega, idOrden);
                    orden.Id = Convert.ToInt32(idOrden.Value);
                    OrdenServicio creada = context.Ordenes.First(dato => dato.Id == orden.Id);
                    creada.Fecha = orden.Fecha;
                    creada.Diagnostico = orden.Diagnostico;
                    creada.Autorizada = orden.Autorizada;
                    creada.FechaAutorizacion = orden.FechaAutorizacion;
                    creada.Observaciones = orden.Observaciones;
                    HistorialEstadoOrden inicial = context.HistorialEstados.First(dato => dato.OrdenId == orden.Id);
                    inicial.UsuarioCambio = usuario;
                }
                else
                {
                    OrdenServicio guardada = context.Ordenes.FirstOrDefault(dato => dato.Id == orden.Id);
                    if (guardada == null)
                        throw new ArgumentException("La orden no existe.");
                    if (guardada.Estado == "Terminada" || guardada.Estado == "Entregada" || guardada.Estado == "Cancelada")
                        throw new ArgumentException("No se puede modificar una orden cerrada.");
                    guardada.VehiculoId = orden.VehiculoId;
                    guardada.MecanicoId = orden.MecanicoId;
                    guardada.Fecha = orden.Fecha;
                    guardada.FechaEstimadaEntrega = orden.FechaEstimadaEntrega;
                    guardada.KilometrajeIngreso = orden.KilometrajeIngreso;
                    guardada.Descripcion = orden.Descripcion;
                    guardada.Diagnostico = orden.Diagnostico;
                    guardada.Autorizada = orden.Autorizada;
                    if (orden.Autorizada && guardada.FechaAutorizacion == null)
                        guardada.FechaAutorizacion = DateTime.Now;
                    if (orden.Autorizada == false)
                        guardada.FechaAutorizacion = null;
                    List<DetalleOrdenServicio> anteriores = context.OrdenServicios.Where(detalle => detalle.OrdenId == orden.Id).ToList();
                    context.OrdenServicios.RemoveRange(anteriores);
                }

                context.SaveChanges();
                foreach (DetalleOrdenServicio detalle in orden.Servicios)
                {
                    detalle.OrdenId = orden.Id;
                    context.OrdenServicios.Add(detalle);
                }


                if (context.Asignaciones.Any(a => a.OrdenId == orden.Id && a.MecanicoId == orden.MecanicoId) == false)
                {
                    AsignacionMecanico asignacion = new AsignacionMecanico();
                    asignacion.OrdenId = orden.Id;
                    asignacion.MecanicoId = orden.MecanicoId;
                    asignacion.ActividadRealizada = "Responsable de la orden";
                    context.Asignaciones.Add(asignacion);
                }

                context.SaveChanges();
                transaccion.Commit();
            }
        }

        //Metodo para cambiar el estado de la orden respetando las transiciones permitidas.
        //Comprueba el estado anterior y aplica el cambio con una transacción para conservar la consistencia
        //del historial.
        public void CambiarEstadoOrden(int id, string estadoAnterior, string estadoNuevo, string usuario)
        {
            using (AppDbContext context = new AppDbContext())
            //Los cambios se confirman juntos; una excepción impide guardar una operación incompleta.
            using (var transaccion = context.Database.BeginTransaction())
            {
                OrdenServicio orden = context.Ordenes.FirstOrDefault(o => o.Id == id);
                if (orden == null || orden.Estado != estadoAnterior)
                    throw new ArgumentException("Vuelve a consultar el estado de la orden.");
                if (estadoNuevo == "Cancelada")
                    context.Database.ExecuteSqlRaw("EXEC dbo.sp_CancelarOrden @IdOrden={0}", id);
                else
                    context.Database.ExecuteSqlRaw("EXEC dbo.sp_CambiarEstadoOrden @IdOrden={0}, @EstadoNuevo={1}", id, estadoNuevo);
                HistorialEstadoOrden historial = context.HistorialEstados.Where(h => h.OrdenId == id).OrderByDescending(h => h.Id).First();
                historial.UsuarioCambio = usuario;
                context.SaveChanges();
                transaccion.Commit();
            }
        }

        //Metodo para buscar clientes.
        public List<Cliente> BuscarClientes(string texto)
        {
            using (AppDbContext context = new AppDbContext())
            {
                int id = 0;
                int.TryParse(texto, out id);
                return context.Clientes.Where(c => c.Activo && (c.Id == id || c.Nombre.Contains(texto) || c.Apellidos.Contains(texto) || c.Telefono.Contains(texto) || c.Correo.Contains(texto))).OrderBy(c => c.Id).ToList();
            }
        }

        //Metodo para obtener los vehículos del cliente, incluyendo los dados de baja.
        public List<Vehiculo> HistorialVehiculosCliente(int id)
        {
            using (AppDbContext context = new AppDbContext())
                return context.Vehiculos.Where(v => v.ClienteId == id).OrderBy(v => v.Id).ToList();
        }

        //Metodo para obtener las órdenes de los vehículos del cliente con sus detalles.
        public List<OrdenServicio> HistorialOrdenesCliente(int id)
        {
            using (AppDbContext context = new AppDbContext())
            {
                List<int> vehiculos = context.Vehiculos.Where(v => v.ClienteId == id).Select(v => v.Id).ToList();
                List<OrdenServicio> ordenes = context.Ordenes.Where(o => vehiculos.Contains(o.VehiculoId)).OrderBy(o => o.Id).ToList();
                CargarDetalles(context, ordenes);
                return ordenes;
            }
        }

        //Metodo para consultar las órdenes abiertas en las que participa el mecánico.
        //Incluye las órdenes del responsable o de sus asignaciones y excluye las terminadas, entregadas y
        //canceladas, salvo que se solicite incluir también el historial de órdenes cerradas.
        public List<OrdenServicio> CargaMecanico(int id, bool incluirCerradas = false)
        {
            using (AppDbContext context = new AppDbContext())
            {
                List<int> asignadas = context.Asignaciones.Where(a => a.MecanicoId == id).Select(a => a.OrdenId).ToList();
                List<OrdenServicio> ordenes = context.Ordenes.Where(o => (o.MecanicoId == id || asignadas.Contains(o.Id)) && (incluirCerradas || (o.Estado != "Terminada" && o.Estado != "Entregada" && o.Estado != "Cancelada"))).OrderBy(o => o.Id).ToList();
                CargarDetalles(context, ordenes);
                return ordenes;
            }
        }

        //Metodo para asignar el mecánico a una orden abierta o actualiza su actividad.
        //Exige una orden abierta; crea la asignación si no existe o actualiza la actividad si ya estaba
        //registrada.
        public void AsignarMecanico(int ordenId, int mecanicoId, string actividad)
        {
            using (AppDbContext context = new AppDbContext())
            {
                OrdenServicio orden = context.Ordenes.FirstOrDefault(o => o.Id == ordenId);
                if (orden == null || orden.Estado == "Terminada" || orden.Estado == "Entregada" || orden.Estado == "Cancelada")
                    throw new ArgumentException("Selecciona una orden abierta.");
                AsignacionMecanico asignacion = context.Asignaciones.FirstOrDefault(a => a.OrdenId == ordenId && a.MecanicoId == mecanicoId);
                if (asignacion == null)
                {
                    asignacion = new AsignacionMecanico();
                    asignacion.OrdenId = ordenId;
                    asignacion.MecanicoId = mecanicoId;
                    context.Asignaciones.Add(asignacion);
                }

                asignacion.ActividadRealizada = actividad;
                context.SaveChanges();
            }
        }

        //Metodo para consultar la actividad y las horas del mecánico en una orden.
        public AsignacionMecanico ObtenerAsignacion(int ordenId, int mecanicoId)
        {
            using (AppDbContext context = new AppDbContext())
                return context.Asignaciones.FirstOrDefault(a => a.OrdenId == ordenId && a.MecanicoId == mecanicoId);
        }

        //Metodo para guardar el diagnóstico, las horas y la actividad del mecánico asignado.
        public void GuardarTrabajo(int ordenId, int mecanicoId, string diagnostico, decimal horas, string actividad)
        {
            using (AppDbContext context = new AppDbContext())
            //Los cambios se confirman juntos; una excepción impide guardar una operación incompleta.
            using (var transaccion = context.Database.BeginTransaction())
            {
                OrdenServicio orden = context.Ordenes.FirstOrDefault(o => o.Id == ordenId);
                if (orden == null || orden.Estado == "Terminada" || orden.Estado == "Entregada" || orden.Estado == "Cancelada")
                    throw new ArgumentException("La orden ya no admite cambios.");
                AsignacionMecanico asignacion = context.Asignaciones.FirstOrDefault(a => a.OrdenId == ordenId && a.MecanicoId == mecanicoId);
                if (asignacion == null)
                    throw new ArgumentException("La orden no está asignada a este mecánico.");
                orden.Diagnostico = diagnostico;
                asignacion.HorasTrabajadas = horas;
                asignacion.ActividadRealizada = actividad;
                context.SaveChanges();
                transaccion.Commit();
            }
        }

        //Metodo para consultar categorías.
        public List<CategoriaRefaccion> ObtenerCategorias()
        {
            using (AppDbContext context = new AppDbContext())
                return context.Categorias.OrderBy(c => c.Nombre).ToList();
        }

        //Metodo para consultar refacciones.
        public List<Refaccion> ObtenerRefacciones()
        {
            using (AppDbContext context = new AppDbContext())
                return context.Refacciones.Where(r => r.Activo).OrderBy(r => r.Id).ToList();
        }

        //Metodo para guardar categoría.
        //Agrega el registro cuando su Id es cero; si ya tiene Id, busca el existente y actualiza sus datos
        //antes de guardar.
        public void GuardarCategoria(CategoriaRefaccion categoria)
        {
            using (AppDbContext context = new AppDbContext())
            {
                if (context.Categorias.Any(c => c.Nombre == categoria.Nombre && c.Id != categoria.Id))
                    throw new ArgumentException("La categoría ya existe.");
                if (categoria.Id == 0)
                    context.Categorias.Add(categoria);
                else
                {
                    CategoriaRefaccion guardada = context.Categorias.Find(categoria.Id);
                    if (guardada == null)
                        throw new ArgumentException("La categoría no existe.");
                    guardada.Nombre = categoria.Nombre;
                    guardada.Descripcion = categoria.Descripcion;
                }

                context.SaveChanges();
            }
        }

        //Metodo para guardar refacción.
        //Agrega el registro cuando su Id es cero; si ya tiene Id, busca el existente y actualiza sus datos
        //antes de guardar.
        public void GuardarRefaccion(Refaccion refaccion)
        {
            using (AppDbContext context = new AppDbContext())
            {
                if (context.Categorias.Any(c => c.Id == refaccion.CategoriaId) == false)
                    throw new ArgumentException("Selecciona una categoría registrada.");
                if (refaccion.Id == 0)
                {
                    refaccion.Stock = 0;
                    context.Refacciones.Add(refaccion);
                }
                else
                {
                    Refaccion guardada = context.Refacciones.FirstOrDefault(r => r.Id == refaccion.Id && r.Activo);
                    if (guardada == null)
                        throw new ArgumentException("La refacción no existe.");
                    guardada.Nombre = refaccion.Nombre;
                    guardada.Marca = refaccion.Marca;
                    guardada.CategoriaId = refaccion.CategoriaId;
                    guardada.PrecioCompra = refaccion.PrecioCompra;
                    guardada.PrecioVenta = refaccion.PrecioVenta;
                    guardada.StockMinimo = refaccion.StockMinimo;
                }

                context.SaveChanges();
            }
        }

        //Metodo para dar de baja refacción.
        //Cambia el estado activo del registro para conservarlo en la base y mantener sus relaciones
        //históricas.
        public void EliminarRefaccion(int id)
        {
            using (AppDbContext context = new AppDbContext())
            {
                Refaccion refaccion = context.Refacciones.FirstOrDefault(r => r.Id == id && r.Activo);
                if (refaccion == null)
                    throw new ArgumentException("La refacción no existe.");
                if (refaccion.Stock != 0)
                    throw new ArgumentException("Registra la salida de las existencias antes de darla de baja.");
                refaccion.Activo = false;
                context.SaveChanges();
            }
        }

        //Metodo para registrar una entrada o salida de inventario mediante el procedimiento de SQL Server.
        //Ejecuta el procedimiento con una cantidad positiva para entrada o negativa para salida y conserva
        //el motivo.
        public void RegistrarMovimiento(int id, int cantidad, string motivo)
        {
            using (AppDbContext context = new AppDbContext())
                context.Database.ExecuteSqlRaw("EXEC dbo.sp_RegistrarMovimiento @IdRefaccion={0}, @Cantidad={1}, @Motivo={2}", id, cantidad, motivo);
        }

        //Metodo para agregar una refacción a la orden y descuenta las existencias mediante SQL Server.
        public void AgregarRefaccionOrden(int ordenId, int refaccionId, int cantidad)
        {
            using (AppDbContext context = new AppDbContext())
                context.Database.ExecuteSqlRaw("EXEC dbo.sp_AgregarRefaccion @IdOrden={0}, @IdRefaccion={1}, @Cantidad={2}", ordenId, refaccionId, cantidad);
        }

        //Metodo para registrar el pago mediante SQL Server, que valida el saldo pendiente.
        //Ejecuta sp_RegistrarPago con el Id de la orden y el importe para que SQL Server valide y guarde el
        //abono.
        public void RegistrarPago(int ordenId, decimal importe)
        {
            using (AppDbContext context = new AppDbContext())
                context.Database.ExecuteSqlRaw("EXEC dbo.sp_RegistrarPago @IdOrden={0}, @Importe={1}", ordenId, importe);
        }

        //Metodo para obtener las refacciones utilizadas en la orden con sus nombres y precios.
        public List<OrdenRefaccion> RefaccionesOrden(int id)
        {
            using (AppDbContext context = new AppDbContext())
            {
                List<OrdenRefaccion> detalles = context.OrdenRefacciones.Where(r => r.OrdenId == id).ToList();
                List<Refaccion> refacciones = context.Refacciones.ToList();
                foreach (OrdenRefaccion detalle in detalles)
                    foreach (Refaccion refaccion in refacciones)
                        if (refaccion.Id == detalle.RefaccionId)
                            detalle.NombreRefaccion = refaccion.Nombre;
                return detalles;
            }
        }

        //Metodo para obtener los mecánicos asignados a la orden y las actividades realizadas.
        public List<AsignacionMecanico> MecanicosOrden(int id)
        {
            using (AppDbContext context = new AppDbContext())
            {
                List<AsignacionMecanico> asignaciones = context.Asignaciones.Where(a => a.OrdenId == id).ToList();
                List<Mecanico> mecanicos = context.Mecanicos.ToList();
                foreach (AsignacionMecanico asignacion in asignaciones)
                    foreach (Mecanico mecanico in mecanicos)
                        if (mecanico.Id == asignacion.MecanicoId)
                            asignacion.NombreMecanico = mecanico.Nombre;
                return asignaciones;
            }
        }

        //Metodo para obtener los pagos registrados para la orden.
        public List<Pago> PagosOrden(int id)
        {
            using (AppDbContext context = new AppDbContext())
                return context.Pagos.Where(p => p.OrdenId == id).OrderBy(p => p.Id).ToList();
        }

        //Metodo para ejecutar la consulta del reporte seleccionado.
        public List<FilaReporte> ConsultarReporte(string tipo, int id)
        {
            string sql;
            switch (tipo)
            {
                case "Historial por vehículo":
                    sql = "SELECT IdOrden Id, Cliente Nombre, Placa Detalle, 1 Cantidad, COALESCE(TotalOrden,0) Importe, CAST(0 AS decimal(10,2)) Saldo, Estado, FechaIngreso Fecha FROM dbo.vw_ResumenOrdenes WHERE IdVehiculo={0} ORDER BY FechaIngreso DESC";
                    break;
                case "Órdenes activas":
                    sql = "SELECT IdOrden Id, Cliente Nombre, CONCAT(Placa,N' - ',Mecanico) Detalle, 1 Cantidad, COALESCE(TotalOrden,0) Importe, CAST(0 AS decimal(10,2)) Saldo, Estado, FechaIngreso Fecha FROM dbo.vw_ResumenOrdenes WHERE Estado NOT IN (N'Terminada',N'Entregada',N'Cancelada') ORDER BY IdOrden";
                    break;
                case "Stock bajo":
                    sql = "SELECT IdRefaccion Id, NombreRefaccion Nombre, NombreCategoria Detalle, Stock Cantidad, CAST(0 AS decimal(10,2)) Importe, CAST(0 AS decimal(10,2)) Saldo, EstadoInventario Estado, CAST(NULL AS datetime) Fecha FROM dbo.vw_InventarioRefacciones WHERE Stock<=StockMinimo ORDER BY Stock";
                    break;
                case "Servicios frecuentes":
                    sql = "SELECT s.IdServicio Id, s.NombreServicio Nombre, s.Descripcion Detalle, SUM(d.Cantidad) Cantidad, SUM(d.Cantidad*d.PrecioAplicado-d.Descuento) Importe, CAST(0 AS decimal(10,2)) Saldo, N'' Estado, CAST(NULL AS datetime) Fecha FROM dbo.Servicios s JOIN dbo.OrdenServicios d ON d.IdServicio=s.IdServicio JOIN dbo.OrdenesServicio o ON o.IdOrden=d.IdOrden WHERE o.Estado<>N'Cancelada' GROUP BY s.IdServicio,s.NombreServicio,s.Descripcion ORDER BY SUM(d.Cantidad) DESC";
                    break;
                case "Productividad de mecánicos":
                    sql = "SELECT p.IdMecanico Id, p.NombreCompleto Nombre, CONCAT(N'Servicios: ',p.Servicios) Detalle, p.Ordenes Cantidad, CAST(p.Horas AS decimal(18,2)) Importe, CAST(p.ImporteAsociado AS decimal(18,2)) Saldo, N'' Estado, CAST(NULL AS datetime) Fecha FROM dbo.vw_ProductividadMecanicos p ORDER BY p.Ordenes DESC";
                    break;
                case "Clientes con mayor facturación":
                    sql = "SELECT c.IdCliente Id, CONCAT(c.Nombre,N' ',c.Apellidos) Nombre, c.Correo Detalle, COUNT(o.IdOrden) Cantidad, COALESCE(SUM(o.TotalOrden),0) Importe, CAST(0 AS decimal(10,2)) Saldo, N'' Estado, CAST(NULL AS datetime) Fecha FROM dbo.Clientes c JOIN dbo.Vehiculos v ON v.IdCliente=c.IdCliente JOIN dbo.vw_ResumenOrdenes o ON o.IdVehiculo=v.IdVehiculo WHERE o.Estado<>N'Cancelada' GROUP BY c.IdCliente,c.Nombre,c.Apellidos,c.Correo ORDER BY SUM(o.TotalOrden) DESC";
                    break;
                case "Saldos pendientes":
                    sql = "SELECT IdOrden Id, Cliente Nombre, Placa Detalle, 1 Cantidad, COALESCE(TotalOrden,0) Importe, dbo.fn_SaldoOrden(IdOrden) Saldo, Estado, FechaIngreso Fecha FROM dbo.vw_ResumenOrdenes WHERE Estado<>N'Cancelada' AND dbo.fn_SaldoOrden(IdOrden)>0 ORDER BY IdOrden";
                    break;
                default:
                    throw new ArgumentException("Selecciona un reporte.");
            }

            using (AppDbContext context = new AppDbContext())
                return context.Reportes.FromSqlRaw(sql, id).ToList();
        }

        //Metodo para consultar cuántas órdenes abiertas tiene cada mecánico.
        public List<FilaReporte> DisponibilidadMecanicos()
        {
            using (AppDbContext context = new AppDbContext())
            {
                return context.Reportes.FromSqlRaw(@"SELECT m.IdMecanico Id, m.NombreCompleto Nombre, m.Especialidad Detalle,
                    COUNT(DISTINCT o.IdOrden) Cantidad, CAST(0 AS decimal(10,2)) Importe, CAST(0 AS decimal(10,2)) Saldo,
                    CASE WHEN COUNT(DISTINCT o.IdOrden)=0 THEN N'Disponible' ELSE N'Ocupado' END Estado, CAST(NULL AS datetime) Fecha
                    FROM dbo.Mecanicos m LEFT JOIN dbo.OrdenesServicio o ON
                    (o.IdMecanicoResponsable=m.IdMecanico OR EXISTS(SELECT 1 FROM dbo.AsignacionesMecanicos a WHERE a.IdOrden=o.IdOrden AND a.IdMecanico=m.IdMecanico))
                    AND o.Estado NOT IN (N'Terminada',N'Entregada',N'Cancelada') WHERE m.Activo=1
                    GROUP BY m.IdMecanico,m.NombreCompleto,m.Especialidad").ToList();
            }
        }
    }
}
