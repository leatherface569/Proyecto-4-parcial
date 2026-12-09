using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("Mecanicos")]
    public class Mecanico
    {
        [Key]
        [Column("IdMecanico")]
        public int Id { get; set; }

        [Column("NombreCompleto")]
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Especialidad { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaContratacion { get; set; } = DateTime.Today;

        //Constructor de la clase Mecanico.
        public Mecanico()
        {
        }

        //Constructor de la clase Mecanico.
        public Mecanico(int id, string nombre, string telefono, string especialidad)
        {
            Id = id;
            Nombre = nombre;
            Telefono = telefono;
            Especialidad = especialidad;
        }

        //Devuelve el nombre para mostrar el objeto en los controles del formulario.
        public override string ToString()
        {
            return Nombre;
        }
    }
}
