using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("CategoriasRefaccion")]
    //Representa la clasificación utilizada para agrupar las refacciones del inventario.
    public class CategoriaRefaccion
    {
        [Key]
        [Column("IdCategoriaRefaccion")]
        public int Id { get; set; }

        [Column("NombreCategoria")]
        public string Nombre { get; set; } = "";
        public string Descripcion { get; set; } = "";

        //Devuelve el nombre para mostrar el objeto en los controles del formulario.
        public override string ToString()
        {
            return Nombre;
        }
    }
}
