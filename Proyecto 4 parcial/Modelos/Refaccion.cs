using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("Refacciones")]
    //Representa un repuesto del inventario con categoría, precios, stock y mínimo de existencias.
    public class Refaccion
    {
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        //El valor del inventario se calcula con las existencias y el precio de compra.
        public decimal ValorInventario
        {
            get
            {
                return Stock * PrecioCompra;
            }
        }

        [Key]
        [Column("IdRefaccion")]
        public int Id { get; set; }

        [Column("IdCategoriaRefaccion")]
        public int CategoriaId { get; set; }

        [Column("NombreRefaccion")]
        public string Nombre { get; set; } = "";
        public string Marca { get; set; } = "";
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Stock { get; set; }
        public int StockMinimo { get; set; }
        public bool Activo { get; set; } = true;

        //Devuelve el nombre para mostrar el objeto en los controles del formulario.
        public override string ToString()
        {
            return Nombre;
        }
    }
}
