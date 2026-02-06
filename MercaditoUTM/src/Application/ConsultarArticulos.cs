using MercaditoUTM.core.Entities;
using MercaditoUTM.core.usecase;
using System.Collections.Generic;

namespace MercaditoUTM.Application
{
    public class ConsultarArticulos : IConsultarProductos
    {
        private readonly List<Articulo> _productos;

        public ConsultarArticulos(List<Articulo> productos)
        {
            _productos = productos;
        }

        public IEnumerable<Articulo> Execute()
        {
            return _productos;
        }
    }
}
