using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("UsuariosAplicacion")]
    //Representa una cuenta del acceso al programa, su contraseña de texto, su perfil y su relación opcional
    //con un mecánico.
    public class UsuarioAplicacion
    {
        [Key]
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = "";
        public string Clave { get; set; } = "";
        public string Perfil { get; set; } = "";
        public int? MecanicoId { get; set; }
        public bool Activo { get; set; } = true;
    }
}
