using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    public class Motocicleta : Vehiculo
    {
        public int? Cilindrada { get; private set; }

        //Constructor de la clase Motocicleta.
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

        //Metodo para validar y cambia el dato propio del tipo de vehículo.
        public override void CambiarCaracteristica(int? valor)
        {
            if (valor != null && valor <= 0)
                throw new ArgumentException("La cilindrada debe ser mayor que cero.");
            Cilindrada = valor;
        }

        //Metodo para describir la revisión que corresponde al tipo de vehículo.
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
