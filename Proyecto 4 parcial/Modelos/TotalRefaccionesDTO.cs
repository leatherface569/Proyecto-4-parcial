namespace Proyecto_4_parcial.Modelos
{
    //Recibe el total de refacciones por orden; se usa como resultado de consulta, no como un catálogo
    //independiente.
    public class TotalRefaccionesDTO
    {
        public int IdOrden { get; set; }
        public decimal Total { get; set; }
    }
}
