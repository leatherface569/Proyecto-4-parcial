using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("MovimientosInventario")]
    public class MovimientoInventario
    {
        [Key]
        [Column("IdMovimiento")]
        public int Id { get; set; }
        [Column("IdRefaccion")]
        public int RefaccionId { get; set; }
        [Column("IdOrden")]
        public int? OrdenId { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public int Cantidad { get; set; }
        public string Motivo { get; set; } = "";
    }
}
