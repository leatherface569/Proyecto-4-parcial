using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("OrdenRefacciones")]
    //Representa una refacción consumida por una orden y conserva la cantidad y el precio de esa operación.
    public class OrdenRefaccion
    {
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string NombreRefaccion { get; set; }

        [Key]
        [Column("IdOrdenRefaccion")]
        public int Id { get; set; }

        [Column("IdOrden")]
        public int OrdenId { get; set; }

        [Column("IdRefaccion")]
        public int RefaccionId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}
