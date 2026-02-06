using MercaditoUTM.core.usecase;
using MercaditoUTM.core.Entities;
using System.Collections.Generic;

namespace MercaditoUTM.Application
{
    public class CrearProductos : ICrearProductos
    {
        private readonly List<Articulo> _productos;

        public CrearProductos(List<Articulo> productos)
        {
            _productos = productos;
        }

        public void CrearProducto(Articulo producto)
        {
            _productos.Add(producto);
            System.Console.WriteLine($"Producto '{producto.Nombre}' agregado. Stock actual: {producto.Stock}");
        }
    }
}
