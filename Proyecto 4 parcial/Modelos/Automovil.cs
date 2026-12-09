using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    public class Automovil : Vehiculo
    {
        public int? NumeroPuertas { get; private set; }
        //Constructor de la clase Automovil.
        public Automovil() { Tipo = "Automóvil"; }
        [NotMapped]
        public override int? Caracteristica { get { return NumeroPuertas; } }
        //Metodo para validar y cambia el dato propio del tipo de vehículo.
        public override void CambiarCaracteristica(int? valor)
        {
            if (valor != null && (valor < 2 || valor > 5)) throw new ArgumentException("Escribe entre 2 y 5 puertas.");
            NumeroPuertas = valor;
        }
        //Metodo para describir la revisión que corresponde al tipo de vehículo.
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

    // Conserva el tipo de los automóviles registrados previamente en SQL Server.
    public class Sedan : Automovil
    {
        //Constructor de la clase Sedan.
        public Sedan() { Tipo = "Sedan"; }
    }
}
