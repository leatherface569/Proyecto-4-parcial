using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("Servicios")]
    public class Servicio
    {
        [Key]
        [Column("IdServicio")]
        public int Id { get; set; }

        [Column("NombreServicio")]
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        [Column("PrecioBase")]
        public decimal Precio { get; set; }
        public bool Activo { get; set; } = true;
        public int DuracionEstimadaMinutos { get; set; }

        //Constructor de la clase Servicio.
        public Servicio()
        {
        }

        //Constructor de la clase Servicio.
        public Servicio(int id, string nombre, string descripcion, decimal precio)
        {
            Id = id;
            Nombre = nombre;
            Descripcion = descripcion;
            Precio = precio;
        }

        //Devuelve el nombre para mostrar el objeto en los controles del formulario.
        public override string ToString()
        {
            return Nombre;
        }
    }
}
