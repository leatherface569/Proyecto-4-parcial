using Microsoft.EntityFrameworkCore;
using Proyecto_4_parcial.Modelos;

namespace Proyecto_4_parcial.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Vehiculo> Vehiculos { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<Mecanico> Mecanicos { get; set; }
        public DbSet<OrdenServicio> Ordenes { get; set; }
        public DbSet<DetalleOrdenServicio> OrdenServicios { get; set; }
        public DbSet<HistorialEstadoOrden> HistorialEstados { get; set; }
        public DbSet<TotalRefaccionesDTO> TotalRefacciones { get; set; }
        public DbSet<UsuarioAplicacion> Usuarios { get; set; }
        public DbSet<AsignacionMecanico> Asignaciones { get; set; }
        public DbSet<CategoriaRefaccion> Categorias { get; set; }
        public DbSet<Refaccion> Refacciones { get; set; }
        public DbSet<OrdenRefaccion> OrdenRefacciones { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<FilaReporte> Reportes { get; set; }

        //Metodo para configurar la conexión con SQL Server.
        //UseSqlServer indica la instancia y la base que utiliza el programa; esta conexión usa la cuenta de
        //Windows. El puerto evita depender de SQL Browser para encontrar la instancia.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=ALDOOO\SQLEXPRESS03,1433;Database=BD_TallerMecanico;Trusted_Connection=true;TrustServerCertificate=true;");
        }

        //Metodo para configurar las relaciones, llaves y tipos de datos de las tablas.
        //Relaciona los modelos con sus columnas, llaves y tipos; también configura la herencia de los
        //vehículos en una sola tabla.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //El tipo guardado en SQL Server indica qué clase de vehículo debe crear Entity Framework.
            modelBuilder.Entity<Vehiculo>().HasDiscriminator(vehiculo => vehiculo.Tipo).HasValue<Automovil>("Automóvil").HasValue<Motocicleta>("Motocicleta").HasValue<Camioneta>("Camioneta");
            modelBuilder.Entity<AsignacionMecanico>().HasKey(asignacion => new { asignacion.OrdenId, asignacion.MecanicoId });
            modelBuilder.Entity<FilaReporte>().HasNoKey();
            //Estas tablas tienen triggers; se desactiva OUTPUT para poder guardar con Entity Framework.
            modelBuilder.Entity<Cliente>().ToTable(tabla => tabla.UseSqlOutputClause(false));
            modelBuilder.Entity<OrdenServicio>().ToTable(tabla => tabla.UseSqlOutputClause(false));
            modelBuilder.Entity<Refaccion>().ToTable(tabla => tabla.UseSqlOutputClause(false));
            modelBuilder.Entity<Refaccion>().Property(refaccion => refaccion.PrecioCompra).HasPrecision(10, 2);
            modelBuilder.Entity<Refaccion>().Property(refaccion => refaccion.PrecioVenta).HasPrecision(10, 2);
            modelBuilder.Entity<OrdenRefaccion>().Property(detalle => detalle.PrecioUnitario).HasPrecision(10, 2);
            modelBuilder.Entity<Pago>().Property(pago => pago.Importe).HasPrecision(10, 2);
            modelBuilder.Entity<AsignacionMecanico>().Property(asignacion => asignacion.HorasTrabajadas).HasPrecision(6, 2);
            modelBuilder.Entity<OrdenServicio>().Property(orden => orden.FechaAutorizacion).HasColumnType("datetime");
            modelBuilder.Entity<DetalleOrdenServicio>().HasKey(detalle => new { detalle.OrdenId, detalle.ServicioId });
            modelBuilder.Entity<TotalRefaccionesDTO>().HasNoKey();
            modelBuilder.Entity<Servicio>().Property(servicio => servicio.Precio).HasPrecision(10, 2);
            modelBuilder.Entity<DetalleOrdenServicio>().Property(detalle => detalle.Precio).HasPrecision(10, 2);
            modelBuilder.Entity<DetalleOrdenServicio>().Property(detalle => detalle.Descuento).HasPrecision(10, 2);
            modelBuilder.Entity<Cliente>().Property(cliente => cliente.FechaRegistro).HasColumnType("datetime");
            modelBuilder.Entity<Mecanico>().Property(mecanico => mecanico.FechaContratacion).HasColumnType("date");
            modelBuilder.Entity<OrdenServicio>().Property(orden => orden.Fecha).HasColumnType("datetime");
            modelBuilder.Entity<OrdenServicio>().Property(orden => orden.FechaEstimadaEntrega).HasColumnType("datetime");
            modelBuilder.Entity<OrdenServicio>().Property(orden => orden.FechaSalida).HasColumnType("datetime");
            modelBuilder.Entity<HistorialEstadoOrden>().Property(historial => historial.FechaCambio).HasColumnType("datetime");
        }
    }
}
