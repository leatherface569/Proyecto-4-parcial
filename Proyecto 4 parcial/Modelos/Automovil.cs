using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    //Representa un automóvil y controla su número de puertas mediante los métodos del modelo.
    public class Automovil : Vehiculo
    {
        public int? NumeroPuertas { get; private set; }

        //Constructor de la clase Automovil.
        //Prepara una instancia del modelo; la información solo se guarda cuando la capa de datos realiza la
        //operación correspondiente.
        public Automovil()
        {
            Tipo = "Automóvil";
        }

        [NotMapped]
        public override int? Caracteristica
        {
            get
            {
                return NumeroPuertas;
            }
        }

        //Metodo para validar y cambiar el dato propio del tipo de vehículo.
        //Acepta entre 2 y 5 puertas; null permite dejar ese dato sin capturar. El private set obliga a
        //cambiarlo mediante este método.
        public override void CambiarCaracteristica(int? valor)
        {
            if (valor != null && (valor < 2 || valor > 5))
                throw new ArgumentException("Escribe entre 2 y 5 puertas.");
            NumeroPuertas = valor;
        }

        //Metodo para describir la revisión que corresponde al tipo de vehículo.
        //El override permite que cada tipo responda con su propia revisión al llamarlo mediante Vehiculo;
        //solamente devuelve texto y no modifica la base.
        public override string DescribirRevision()
        {
            string dato = "";
            if (NumeroPuertas != null)
            {
                dato = " Revisar también los cierres de sus " + NumeroPuertas + " puertas.";
            }

            return "Automóvil: revisar frenos, dirección, suspensión y niveles de líquidos." + dato + " Consultar los intervalos del fabricante.";
        }
    }

}
