using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    //Representa una motocicleta y conserva su cilindrada como característica propia.
    public class Motocicleta : Vehiculo
    {
        public int? Cilindrada { get; private set; }

        //Constructor de la clase Motocicleta.
        //Prepara una instancia del modelo; la información solo se guarda cuando la capa de datos realiza la
        //operación correspondiente.
        public Motocicleta()
        {
            Tipo = "Motocicleta";
        }

        [NotMapped]
        public override int? Caracteristica
        {
            get
            {
                return Cilindrada;
            }
        }

        //Metodo para validar y cambiar el dato propio del tipo de vehículo.
        //Acepta una cilindrada mayor que cero o null si todavía no se captura; después asigna el dato a la
        //propiedad del modelo.
        public override void CambiarCaracteristica(int? valor)
        {
            if (valor != null && valor <= 0)
                throw new ArgumentException("La cilindrada debe ser mayor que cero.");
            Cilindrada = valor;
        }

        //Metodo para describir la revisión que corresponde al tipo de vehículo.
        //El override permite que cada tipo responda con su propia revisión al llamarlo mediante Vehiculo;
        //solamente devuelve texto y no modifica la base.
        public override string DescribirRevision()
        {
            string dato = "";
            if (Cilindrada != null)
            {
                dato = " Motor de " + Cilindrada + " cc.";
            }

            return "Motocicleta: revisar transmisión, tensión y lubricación de cadena cuando corresponda, frenos y neumáticos." + dato + " Consultar los intervalos del fabricante.";
        }
    }
}
