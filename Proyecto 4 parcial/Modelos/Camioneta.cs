using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    public class Camioneta : Vehiculo
    {
        public int? CapacidadCargaKg { get; private set; }

        //Constructor de la clase Camioneta.
        public Camioneta()
        {
            Tipo = "Camioneta";
        }

        [NotMapped]
        public override int? Caracteristica
        {
            get
            {
                return CapacidadCargaKg;
            }
        }

        //Metodo para validar y cambia el dato propio del tipo de vehículo.
        public override void CambiarCaracteristica(int? valor)
        {
            if (valor != null && valor <= 0)
                throw new ArgumentException("La capacidad de carga debe ser mayor que cero.");
            CapacidadCargaKg = valor;
        }

        //Metodo para describir la revisión que corresponde al tipo de vehículo.
        public override string DescribirRevision()
        {
            string dato = "";
            if (CapacidadCargaKg != null)
            {
                dato = " Capacidad de carga registrada: " + CapacidadCargaKg + " kg.";
            }

            return "Camioneta: revisar suspensión de carga, frenos, transmisión y presión de neumáticos según el peso transportado." + dato + " Consultar los límites e intervalos del fabricante.";
        }
    }
}
