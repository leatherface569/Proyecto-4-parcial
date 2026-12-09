using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_4_parcial.Modelos
{
    [Table("Vehiculos")]
    //Reúne los datos comunes de los vehículos; sus clases hijas completan la característica y la revisión
    //de cada tipo.
    public abstract class Vehiculo
    {
        [Key, Column("IdVehiculo")]
        public int Id { get; set; }

        [Column("IdCliente")]
        public int ClienteId { get; private set; }

        [Column("TipoVehiculo")]
        public string Tipo { get; protected set; }
        public string NumeroSerie { get; private set; } = "";
        public string Placa { get; private set; } = "";
        public string Marca { get; private set; } = "";
        public string Modelo { get; private set; } = "";
        public int Anio { get; private set; } = DateTime.Today.Year;
        public int Kilometraje { get; private set; }
        public bool Activo { get; set; } = true;

        //Constructor de la clase Vehiculo.
        //Prepara una instancia del modelo; la información solo se guarda cuando la capa de datos realiza la
        //operación correspondiente.
        protected Vehiculo()
        {
        }

        //Metodo para validar y actualiza los datos comunes del vehículo.
        public void ActualizarDatos(int clienteId, string serie, string placa, string marca, string modelo, int anio, int kilometraje)
        {
            if (clienteId <= 0)
                throw new ArgumentException("Selecciona un propietario.");
            if (string.IsNullOrWhiteSpace(serie) || serie.Trim().Length != 17)
                throw new ArgumentException("La serie debe tener 17 caracteres.");
            if (string.IsNullOrWhiteSpace(placa) || placa.Trim().Length < 5 || placa.Trim().Length > 10)
                throw new ArgumentException("La placa debe tener entre 5 y 10 caracteres.");
            if (string.IsNullOrWhiteSpace(marca) || marca.Trim().Length > 40 || string.IsNullOrWhiteSpace(modelo) || modelo.Trim().Length > 40)
                throw new ArgumentException("Escribe marca y modelo de hasta 40 caracteres.");
            if (anio < 1900 || anio > DateTime.Today.Year + 1 || kilometraje < 0)
                throw new ArgumentException("Revisa el año y el kilometraje.");
            ClienteId = clienteId;
            NumeroSerie = serie.Trim();
            Placa = placa.Trim();
            Marca = marca.Trim();
            Modelo = modelo.Trim();
            Anio = anio;
            Kilometraje = kilometraje;
        }

        [NotMapped]
        public abstract int? Caracteristica { get; }

        //Metodo para validar y cambiar el dato propio del tipo de vehículo.
        public abstract void CambiarCaracteristica(int? valor);
        //Metodo para describir la revisión que corresponde al tipo de vehículo.
        public abstract string DescribirRevision();
        //Metodo para crear el tipo de vehículo seleccionado y asigna sus datos.
        public static Vehiculo Crear(int id, int clienteId, string tipo, string serie, string placa, string marca, string modelo, int anio, int kilometraje, int? caracteristica = null)
        {
            Vehiculo vehiculo;
            switch (tipo)
            {
                case "Automóvil":
                    vehiculo = new Automovil();
                    break;
                case "Motocicleta":
                    vehiculo = new Motocicleta();
                    break;
                case "Camioneta":
                    vehiculo = new Camioneta();
                    break;
                default:
                    throw new ArgumentException("Selecciona un tipo de vehículo.");
            }

            vehiculo.Id = id;
            vehiculo.ActualizarDatos(clienteId, serie, placa, marca, modelo, anio, kilometraje);
            vehiculo.CambiarCaracteristica(caracteristica);
            return vehiculo;
        }
    }
}
