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
        //Busca un usuario activo y compara la contraseña de texto; si coincide, conserva esa cuenta como
        //sesión abierta.
        public UsuarioAplicacion Autenticar(string nombre, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(clave))
                throw new ArgumentException("Escribe el usuario y la contraseña.");
            using (AppDbContext context = new AppDbContext())
            {
                UsuarioAplicacion usuario = context.Usuarios.FirstOrDefault(u => u.NombreUsuario == nombre.Trim() && u.Activo);
                if (usuario == null)
                    throw new ArgumentException("Usuario o contraseña incorrectos.");
                if (usuario.Clave != clave)
                {
                    throw new ArgumentException("Usuario o contraseña incorrectos.");
                }

                usuarioConectado = usuario;
                idUsuario = usuario.Id;
                return usuario;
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
