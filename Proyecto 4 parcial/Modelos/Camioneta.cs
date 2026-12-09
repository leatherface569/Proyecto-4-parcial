using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    //Representa una camioneta y conserva su capacidad de carga como característica propia.
    public class Camioneta : Vehiculo
    {
        public int? CapacidadCargaKg { get; private set; }

        //Constructor de la clase Camioneta.
        //Prepara una instancia del modelo; la información solo se guarda cuando la capa de datos realiza la
        //operación correspondiente.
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

        //Metodo para validar y cambiar el dato propio del tipo de vehículo.
        //Acepta una capacidad de carga positiva o null si no se captura; después conserva el valor en el
        //modelo.
        public override void CambiarCaracteristica(int? valor)
        {
            if (valor != null && valor <= 0)
                throw new ArgumentException("La capacidad de carga debe ser mayor que cero.");
            CapacidadCargaKg = valor;
        }

        //Metodo para describir la revisión que corresponde al tipo de vehículo.
        //El override permite que cada tipo responda con su propia revisión al llamarlo mediante Vehiculo;
        //solamente devuelve texto y no modifica la base.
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
