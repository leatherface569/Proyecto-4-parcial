using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("Pagos")]
    public class Pago
    {
        [Key]
        [Column("IdPago")]
        public int Id { get; set; }

        [Column("IdOrden")]
        public int OrdenId { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public decimal Importe { get; set; }
    }
}
