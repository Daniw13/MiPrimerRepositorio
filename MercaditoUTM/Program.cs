using MercaditoUTM.Application;
using MercaditoUTM.core.usecase;
using MercaditoUTM.core.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;

// Main entry point of the application
public class Program
{
    public static void Main(string[] args)
    {
        // Shared in-memory product list
        var inventario = new List<Articulo>
        {
            new Articulo { Nombre = "Laptop Gamer", Precio = 1200.50m, Sku = "LG-001", Stock = 10, Marca = "TechBrand" },
            new Articulo { Nombre = "Teclado Mecánico", Precio = 80.00m, Sku = "TM-002", Stock = 50, Marca = "KeyPro" },
            new Articulo { Nombre = "Mouse Inalámbrico", Precio = 25.99m, Sku = "MI-003", Stock = 120, Marca = "ClickFast" }
        };

        // Instantiate use cases
        IConsultarProductos consultarProductosUseCase = new ConsultarArticulos(inventario);
        ICrearProductos crearProductosUseCase = new CrearProductos(inventario);

        bool salir = false;
        while (!salir)
        {
            Console.WriteLine("\n--- Mercadito UTM ---");
            Console.WriteLine("1. Listar productos");
            Console.WriteLine("2. Crear producto");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("\n--- Inventario Actual ---");
                    DisplayArticulos(consultarProductosUseCase.Execute());
                    break;
                case "2":
                    CrearNuevoProducto(crearProductosUseCase);
                    break;
                case "3":
                    salir = true;
                    Console.WriteLine("\n--- Fin de la aplicación ---");
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    break;
            }
        }
    }

    private static void CrearNuevoProducto(ICrearProductos crearProductosUseCase)
    {
        try
        {
            Console.WriteLine("\n--- Crear Nuevo Producto ---");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Precio: ");
            decimal precio = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("SKU: ");
            string sku = Console.ReadLine();

            Console.Write("Stock: ");
            int stock = int.Parse(Console.ReadLine());

            Console.Write("Marca: ");
            string marca = Console.ReadLine();

            var nuevoArticulo = new Articulo
            {
                Nombre = nombre,
                Precio = precio,
                Sku = sku,
                Stock = stock,
                Marca = marca
            };

            crearProductosUseCase.CrearProducto(nuevoArticulo);
            Console.WriteLine("\n¡Producto creado exitosamente!");
        }
        catch (FormatException)
        {
            Console.WriteLine("\nError: El formato de entrada para Precio o Stock es incorrecto. Intente de nuevo.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nOcurrió un error inesperado: {ex.Message}");
        }
    }

    private static void DisplayArticulos(IEnumerable<Articulo> articulos)
    {
        int contador = 1;
        if (!articulos.Any())
        {
            Console.WriteLine("No hay artículos para mostrar.");
            return;
        }

        foreach (var articulo in articulos)
        {
            Console.WriteLine($"\n--- Artículo #{contador++} ---");
            Console.WriteLine($"  Nombre: {articulo.Nombre}");
            Console.WriteLine($"  Marca:  {articulo.Marca}");
            Console.WriteLine($"  SKU:    {articulo.Sku}");
            Console.WriteLine($"  Precio: ${articulo.Precio.ToString(CultureInfo.InvariantCulture)}");
            Console.WriteLine($"  Stock:  {articulo.Stock} unidades");
        }
    }
}
