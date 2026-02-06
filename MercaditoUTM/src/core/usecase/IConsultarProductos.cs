
using MercaditoUTM.core.Entities;
using System.Collections.Generic;

namespace MercaditoUTM.core.usecase
{
    public interface IConsultarProductos
    {
        IEnumerable<Articulo> Execute();
    }
}
