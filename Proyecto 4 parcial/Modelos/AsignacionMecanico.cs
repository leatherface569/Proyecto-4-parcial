using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("AsignacionesMecanicos")]
    public class AsignacionMecanico
    {
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string NombreMecanico { get; set; }

        [Column("IdOrden")]
        public int OrdenId { get; set; }

        [Column("IdMecanico")]
        public int MecanicoId { get; set; }
        public DateTime FechaAsignacion { get; set; } = DateTime.Now;
        public decimal HorasTrabajadas { get; set; }
        public string ActividadRealizada { get; set; } = "";
    }
}
