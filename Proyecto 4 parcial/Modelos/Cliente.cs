using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("Clientes")]
    //Representa los datos del propietario y su estado activo dentro del taller.
    public class Cliente
    {
        [Key]
        [Column("IdCliente")]
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Correo { get; set; } = "";
        public bool Activo { get; set; } = true;
        public string Apellidos { get; set; } = "";
        public string Direccion { get; set; } = "";
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        //Constructor de la clase Cliente.
        //Prepara una instancia del modelo; la información solo se guarda cuando la capa de datos realiza la
        //operación correspondiente.
        public Cliente()
        {
        }

        //Constructor de la clase Cliente.
        //Prepara una instancia del modelo; la información solo se guarda cuando la capa de datos realiza la
        //operación correspondiente.
        public Cliente(int id, string nombre, string telefono, string correo)
        {
            Id = id;
            Nombre = nombre;
            Telefono = telefono;
            Correo = correo;
        }

        //Devuelve el nombre para mostrar el objeto en los controles del formulario.
        public override string ToString()
        {
            return Nombre + " " + Apellidos;
        }
    }
}
