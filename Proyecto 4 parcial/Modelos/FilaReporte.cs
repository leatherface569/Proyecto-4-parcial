using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    //Recibe las columnas de las consultas de reportes para poder mostrarlas en el formulario.
    public class FilaReporte
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Detalle { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal Importe { get; set; }
        public decimal Saldo { get; set; }
        public string Estado { get; set; } = "";
        public DateTime? Fecha { get; set; }
    }
}
