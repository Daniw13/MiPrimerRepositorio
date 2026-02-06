namespace MercaditoUTM.core.Entities
{
    public class Articulo
    {
        public string? Nombre { get; set; }
        public decimal Precio { get; set; }
        public string? Sku { get; set; }
        public int Stock { get; set; }
        public string? Marca { get; set; }
    }
}