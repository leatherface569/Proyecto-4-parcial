using Proyecto_4_parcial.Data;
using Proyecto_4_parcial.Modelos;

namespace Proyecto_4_parcial.Negocio
{
    public class SeguridadServicio
    {
        //Guarda el usuario que inició sesión y su identificador original.
        private static UsuarioAplicacion usuarioConectado;
        private static int idUsuario;
        //Metodo para consultar un usuario existente y comprobar su contraseña.
        //Las cuentas Demo usan la contraseña definida aquí; las cuentas nuevas usan la que se guardó al
        //registrarlas. El estado y el perfil se consultan en la base para conservar sus permisos.
        public UsuarioAplicacion Autenticar(string nombre, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(clave))
                throw new ArgumentException("Escribe el usuario y la contraseña.");
            CrearUsuariosIniciales();

            using (AppDbContext context = new AppDbContext())
            {
                UsuarioAplicacion usuario = context.Usuarios.FirstOrDefault(u => u.NombreUsuario == nombre.Trim() && u.Activo);
                if (usuario == null)
                    throw new ArgumentException("Usuario o contraseña incorrectos.");
                string claveGuardada = ObtenerClaveDemo(usuario.NombreUsuario);
                if (claveGuardada == null)
                    claveGuardada = usuario.Clave;

                if (claveGuardada != clave)
                {
                    throw new ArgumentException("Usuario o contraseña incorrectos.");
                }

                usuarioConectado = usuario;
                idUsuario = usuario.Id;
                return usuario;
            }
        }

        //Metodo para conservar las cuatro contraseñas Demo en un solo lugar del código.
        private string ObtenerClaveDemo(string nombre)
        {
            switch (nombre)
            {
                case "DemoAdministrador":
                    return "12345678";
                case "DemoRecepcion":
                    return "Recepcion#2026";
                case "DemoMecanico":
                    return "Mecanico#2026";
                case "DemoAlmacen":
                    return "Almacen#2026";
                default:
                    return null;
            }
        }

        //Metodo para recuperar las cuentas Demo que falten sin duplicar ni modificar las existentes.
        public void CrearUsuariosIniciales()
        {
            using (AppDbContext context = new AppDbContext())
            {
                CrearUsuarioInicial(context, "DemoAdministrador", "Administrador");
                CrearUsuarioInicial(context, "DemoRecepcion", "Recepcion");
                CrearUsuarioInicial(context, "DemoMecanico", "Mecanico");
                CrearUsuarioInicial(context, "DemoAlmacen", "Almacen");
                context.SaveChanges();
            }
        }

        //Metodo para agregar una cuenta inicial solo cuando no existe y asignarle un mecánico si aplica.
        private void CrearUsuarioInicial(AppDbContext context, string nombre, string perfil)
        {
            if (context.Usuarios.Any(u => u.NombreUsuario == nombre))
                return;

            UsuarioAplicacion usuario = new UsuarioAplicacion();
            usuario.NombreUsuario = nombre;
            usuario.Clave = ObtenerClaveDemo(nombre);
            usuario.Perfil = perfil;

            if (perfil == "Mecanico")
            {
                Mecanico mecanico = context.Mecanicos.Where(m => m.Activo).OrderBy(m => m.Id).FirstOrDefault();
                if (mecanico == null)
                    throw new ArgumentException("Registra un mecánico activo para crear DemoMecanico.");

                usuario.MecanicoId = mecanico.Id;
            }

            context.Usuarios.Add(usuario);
        }

        //Metodo para registrar una cuenta desde el administrador y conservarla al cerrar el programa.
        public void RegistrarUsuario(UsuarioAplicacion sesion, string nombre, string clave, string perfil, int mecanicoId)
        {
            UsuarioAplicacion administrador = RevisarSesion(sesion);
            if (administrador.Perfil != "Administrador")
                throw new UnauthorizedAccessException("Solo el administrador puede crear usuarios.");
            if (string.IsNullOrWhiteSpace(nombre) || nombre.Trim().Length > 50)
                throw new ArgumentException("Escribe un usuario de 1 a 50 caracteres.");
            if (string.IsNullOrWhiteSpace(clave) || clave.Length < 8 || clave.Length > 128)
                throw new ArgumentException("La contraseña debe tener entre 8 y 128 caracteres.");

            switch (perfil)
            {
                case "Administrador":
                case "Recepcion":
                case "Mecanico":
                case "Almacen":
                    break;
                default:
                    throw new ArgumentException("Selecciona un perfil válido.");
            }

            using (AppDbContext context = new AppDbContext())
            {
                if (context.Usuarios.Any(u => u.NombreUsuario == nombre.Trim()))
                    throw new ArgumentException("Ese nombre de usuario ya existe.");

                UsuarioAplicacion usuario = new UsuarioAplicacion();
                usuario.NombreUsuario = nombre.Trim();
                usuario.Clave = clave;
                usuario.Perfil = perfil;

                if (perfil == "Mecanico")
                {
                    if (context.Mecanicos.Any(m => m.Id == mecanicoId && m.Activo) == false)
                        throw new ArgumentException("Selecciona un mecánico activo.");

                    usuario.MecanicoId = mecanicoId;
                }

                context.Usuarios.Add(usuario);
                context.SaveChanges();
            }
        }

        //Metodo para comprobar que sea la sesión abierta y actualizar sus permisos.
        //Comprueba que sea la cuenta autenticada y vuelve a consultar su estado y perfil para aplicar los
        //permisos actuales.
        public UsuarioAplicacion RevisarSesion(UsuarioAplicacion sesion)
        {
            if (sesion == null || sesion != usuarioConectado || sesion.Id != idUsuario)
                throw new UnauthorizedAccessException("Inicia sesión para usar el taller.");
            using (AppDbContext context = new AppDbContext())
            {
                UsuarioAplicacion registro = context.Usuarios.FirstOrDefault(u => u.Id == idUsuario && u.Activo);
                if (registro == null)
                {
                    CerrarSesion(sesion);
                    throw new UnauthorizedAccessException("Tu usuario ya no está activo. Inicia sesión otra vez.");
                }

                sesion.NombreUsuario = registro.NombreUsuario;
                sesion.Perfil = registro.Perfil;
                sesion.MecanicoId = registro.MecanicoId;
                sesion.Activo = registro.Activo;
                return sesion;
            }
        }

        //Metodo para cerrar el acceso del usuario conectado.
        //Borra la referencia de la sesión y su Id para impedir que se sigan usando después de salir.
        public void CerrarSesion(UsuarioAplicacion usuario)
        {
            if (usuario == usuarioConectado)
            {
                usuarioConectado = null;
                idUsuario = 0;
            }
        }
    }
}
