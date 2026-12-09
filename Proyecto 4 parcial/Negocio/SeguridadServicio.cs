using Microsoft.EntityFrameworkCore;
using Proyecto_4_parcial.Data;
using Proyecto_4_parcial.Modelos;
using System.Security.Cryptography;

namespace Proyecto_4_parcial.Negocio
{
    public class SeguridadServicio
    {
        //Relaciona el identificador de cada sesión con el usuario que inició el acceso.
        private static Dictionary<Guid, int> sesiones = new Dictionary<Guid, int>();

        //Metodo para generar el identificador de la sesión y lo relaciona con el usuario.
        private UsuarioAplicacion AbrirSesion(UsuarioAplicacion usuario)
        {
            usuario.TokenSesion = Guid.NewGuid();
            lock (sesiones) { sesiones[usuario.TokenSesion] = usuario.Id; }
            return usuario;
        }

        //Metodo para eliminar la sesión para impedir que se siga utilizando.
        public void CerrarSesion(UsuarioAplicacion usuario)
        {
            if (usuario != null)
            {
                lock (sesiones) { sesiones.Remove(usuario.TokenSesion); }
            }
        }
        //Metodo para preparar los complementos necesarios y crea las cuentas de demostración que falten.
        public void CrearUsuariosIniciales()
        {
            using (AppDbContext context = new AppDbContext())
            {
                context.Database.ExecuteSqlRaw(@"IF OBJECT_ID(N'dbo.UsuariosAplicacion',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UsuariosAplicacion (
        Id INT IDENTITY PRIMARY KEY,
        NombreUsuario NVARCHAR(50) NOT NULL UNIQUE,
        ClaveHash VARBINARY(32) NOT NULL,
        Sal VARBINARY(32) NOT NULL,
        Perfil NVARCHAR(20) NOT NULL CHECK (Perfil IN (N'Administrador',N'Recepcion',N'Mecanico',N'Almacen')),
        MecanicoId INT NULL REFERENCES dbo.Mecanicos(IdMecanico),
        Activo BIT NOT NULL DEFAULT 1,
        CHECK ((Perfil=N'Mecanico' AND MecanicoId IS NOT NULL) OR (Perfil<>N'Mecanico' AND MecanicoId IS NULL))
    );
END;
IF COL_LENGTH('dbo.OrdenesServicio','Autorizada') IS NULL
    ALTER TABLE dbo.OrdenesServicio ADD Autorizada BIT NOT NULL CONSTRAINT DF_OrdenAutorizada DEFAULT 0;
IF COL_LENGTH('dbo.OrdenesServicio','FechaAutorizacion') IS NULL
    ALTER TABLE dbo.OrdenesServicio ADD FechaAutorizacion DATETIME NULL;");
                CrearUsuarioInicial(context, "DemoAdministrador", "12345678", "Administrador");
                CrearUsuarioInicial(context, "DemoRecepcion", "Recepcion#2026", "Recepcion");
                CrearUsuarioInicial(context, "DemoMecanico", "Mecanico#2026", "Mecanico");
                CrearUsuarioInicial(context, "DemoAlmacen", "Almacen#2026", "Almacen");
                context.SaveChanges();
            }
        }

        //Metodo para agregar una cuenta de demostración solamente si todavía no existe.
        private void CrearUsuarioInicial(AppDbContext context, string nombre, string clave, string perfil)
        {
            if (context.Usuarios.Any(u => u.NombreUsuario == nombre)) return;
            UsuarioAplicacion usuario = new UsuarioAplicacion();
            usuario.NombreUsuario = nombre;
            usuario.Perfil = perfil;
            if (perfil == "Mecanico")
            {
                usuario.MecanicoId = context.Mecanicos.Where(m => m.Activo).OrderBy(m => m.Id)
                    .Select(m => (int?)m.Id).FirstOrDefault();
                if (usuario.MecanicoId == null) throw new ArgumentException("Registra un mecánico activo para crear DemoMecanico.");
            }
            AsignarClave(usuario, clave);
            context.Usuarios.Add(usuario);
        }

        //Metodo para busca el usuario activo y comprueba que la contraseña coincida.
        public UsuarioAplicacion Autenticar(string nombre, string clave)
        {
            using (AppDbContext context = new AppDbContext())
            {
                UsuarioAplicacion usuario = context.Usuarios.FirstOrDefault(u => u.NombreUsuario == nombre.Trim() && u.Activo);
                if (usuario == null) throw new ArgumentException("Usuario o contraseña incorrectos.");
                byte[] hash = Rfc2898DeriveBytes.Pbkdf2(clave, usuario.Sal, 600000, HashAlgorithmName.SHA256, 32);
                if (!CryptographicOperations.FixedTimeEquals(hash, usuario.ClaveHash))
                {
                    throw new ArgumentException("Usuario o contraseña incorrectos.");
                }
                return AbrirSesion(usuario);
            }
        }

        //Metodo para validar el nombre de usuario y la longitud de la contraseña.
        private void ValidarClave(string nombre, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombre) || nombre.Trim().Length > 50) throw new ArgumentException("Escribe un usuario de hasta 50 caracteres.");
            if (string.IsNullOrWhiteSpace(clave) || clave.Length < 8 || clave.Length > 128) throw new ArgumentException("La contraseña debe tener entre 8 y 128 caracteres y no estar vacía.");
        }

        //Metodo para generar una sal y el hash de la contraseña para guardar su comprobación.
        private void AsignarClave(UsuarioAplicacion usuario, string clave)
        {
            //La sal es un valor aleatorio que se utiliza al calcular el hash de la contraseña.
            usuario.Sal = RandomNumberGenerator.GetBytes(32);
            usuario.ClaveHash = Rfc2898DeriveBytes.Pbkdf2(clave, usuario.Sal, 600000, HashAlgorithmName.SHA256, 32);
        }

        //Metodo para comprobar que la sesión siga abierta y que el usuario continúe activo.
        public UsuarioAplicacion RevisarSesion(UsuarioAplicacion sesion)
        {
            if (sesion == null || sesion.TokenSesion == Guid.Empty) throw new UnauthorizedAccessException("Inicia sesión.");
            int id;
            lock (sesiones)
            {
                if (!sesiones.TryGetValue(sesion.TokenSesion, out id) || id != sesion.Id) throw new UnauthorizedAccessException("Tu sesión terminó. Inicia sesión otra vez.");
            }
            using (AppDbContext context = new AppDbContext())
            {
                UsuarioAplicacion usuario = context.Usuarios.FirstOrDefault(u => u.Id == id && u.Activo);
                if (usuario == null) throw new UnauthorizedAccessException("Tu sesión no es válida. Inicia sesión otra vez.");
                usuario.TokenSesion = sesion.TokenSesion;
                return usuario;
            }
        }

        //Metodo para permitir al administrador consultar las cuentas registradas.
        public List<UsuarioAplicacion> ObtenerUsuarios(UsuarioAplicacion sesion)
        {
            if (sesion == null || RevisarSesion(sesion).Perfil != "Administrador") throw new UnauthorizedAccessException("Solo el administrador puede consultar usuarios.");
            using (AppDbContext context = new AppDbContext()) return context.Usuarios.OrderBy(u => u.Id).ToList();
        }

        //Metodo para validar y guarda una cuenta respetando los permisos del administrador.
        public void GuardarUsuario(UsuarioAplicacion sesion, UsuarioAplicacion usuario, string clave)
        {
            if (sesion == null || RevisarSesion(sesion).Perfil != "Administrador") throw new UnauthorizedAccessException("Solo el administrador puede administrar usuarios.");
            if (usuario.Perfil != "Administrador" && usuario.Perfil != "Recepcion" && usuario.Perfil != "Mecanico" && usuario.Perfil != "Almacen") throw new ArgumentException("Selecciona un perfil.");
            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario) || usuario.NombreUsuario.Length > 50) throw new ArgumentException("Escribe un nombre de usuario válido.");
            using (AppDbContext context = new AppDbContext())
            {
                if (context.Usuarios.Any(u => u.NombreUsuario == usuario.NombreUsuario && u.Id != usuario.Id)) throw new ArgumentException("Ese usuario ya existe.");
                if (usuario.Perfil == "Mecanico")
                {
                    if (usuario.MecanicoId == null) throw new ArgumentException("Relaciona el perfil con un mecánico.");
                    if (usuario.Activo && !context.Mecanicos.Any(m => m.Id == usuario.MecanicoId && m.Activo)) throw new ArgumentException("Relaciona el perfil con un mecánico activo.");
                }
                else usuario.MecanicoId = null;
                if (usuario.Id == sesion.Id && (!usuario.Activo || usuario.Perfil != "Administrador")) throw new ArgumentException("No puedes quitar tu propio acceso de administrador.");
                UsuarioAplicacion guardado;
                if (usuario.Id == 0)
                {
                    ValidarClave(usuario.NombreUsuario, clave);
                    guardado = usuario;
                    AsignarClave(guardado, clave);
                    context.Usuarios.Add(guardado);
                }
                else
                {
                    guardado = context.Usuarios.FirstOrDefault(u => u.Id == usuario.Id);
                    if (guardado == null) throw new ArgumentException("El usuario no existe.");
                    guardado.NombreUsuario = usuario.NombreUsuario.Trim();
                    guardado.Perfil = usuario.Perfil;
                    guardado.MecanicoId = usuario.MecanicoId;
                    guardado.Activo = usuario.Activo;
                    if (!string.IsNullOrEmpty(clave))
                    {
                        ValidarClave(usuario.NombreUsuario, clave);
                        AsignarClave(guardado, clave);
                    }
                }
                context.SaveChanges();
            }
        }
    }
}
