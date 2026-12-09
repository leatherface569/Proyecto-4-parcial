using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("Mecanicos")]
    //Representa los datos de contacto, especialidad y estado de un mecánico.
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
        //Prepara una instancia del modelo; la información solo se guarda cuando la capa de datos realiza la
        //operación correspondiente.
        public Mecanico()
        {
        }

        //Constructor de la clase Mecanico.
        //Prepara una instancia del modelo; la información solo se guarda cuando la capa de datos realiza la
        //operación correspondiente.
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
