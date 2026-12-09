using Proyecto_4_parcial.Data;
using Proyecto_4_parcial.Modelos;
using System.Security.Cryptography;

namespace Proyecto_4_parcial.Negocio
{
    public class SeguridadServicio
    {
        //Guarda el usuario que inició sesión y su identificador original.
        private static UsuarioAplicacion usuarioConectado;
        private static int idUsuario;

        //Metodo para consultar un usuario existente y comprobar su contraseña.
        public UsuarioAplicacion Autenticar(string nombre, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(clave))
                throw new ArgumentException("Escribe el usuario y la contraseña.");

            using (AppDbContext context = new AppDbContext())
            {
                UsuarioAplicacion usuario = context.Usuarios.FirstOrDefault(u => u.NombreUsuario == nombre.Trim() && u.Activo);
                if (usuario == null)
                    throw new ArgumentException("Usuario o contraseña incorrectos.");

                ValidarClave(usuario, clave);
                usuarioConectado = usuario;
                idUsuario = usuario.Id;
                return usuario;
            }
        }

        //Metodo para comparar la contraseña con la que ya está guardada en la base.
        private void ValidarClave(UsuarioAplicacion usuario, string clave)
        {
            //Se conserva el cálculo original para que funcionen las contraseñas existentes.
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(clave, usuario.Sal, 600000, HashAlgorithmName.SHA256, 32);
            if (!CryptographicOperations.FixedTimeEquals(hash, usuario.ClaveHash))
                throw new ArgumentException("Usuario o contraseña incorrectos.");
        }

        //Metodo para comprobar que sea la sesión abierta y actualizar sus permisos.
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
