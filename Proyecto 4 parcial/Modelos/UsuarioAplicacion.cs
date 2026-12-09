using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("UsuariosAplicacion")]
    public class UsuarioAplicacion
    {
        [NotMapped]
        public Guid TokenSesion { get; set; }
        [Key]
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = "";
        public byte[] ClaveHash { get; set; }
        public byte[] Sal { get; set; }
        public string Perfil { get; set; } = "";
        public int? MecanicoId { get; set; }
        public bool Activo { get; set; } = true;
    }
}
