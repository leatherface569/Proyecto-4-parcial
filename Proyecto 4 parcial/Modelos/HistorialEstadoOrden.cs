using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("HistorialEstadosOrden")]
    //Representa un cambio de estado e identifica la orden, los estados, la fecha y el usuario del cambio.
    public class HistorialEstadoOrden
    {
        [Key]
        [Column("IdHistorial")]
        public int Id { get; set; }

        [Column("IdOrden")]
        public int OrdenId { get; set; }
        public string EstadoAnterior { get; set; }
        public string EstadoNuevo { get; set; }
        public DateTime FechaCambio { get; set; } = DateTime.Now;
        public string UsuarioCambio { get; set; } = Environment.UserName;
        public string Observaciones { get; set; }
    }
}
