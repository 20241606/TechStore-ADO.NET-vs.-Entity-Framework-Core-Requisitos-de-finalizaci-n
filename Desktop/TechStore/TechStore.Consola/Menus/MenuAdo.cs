public class MenuAdo
{
    private static ProductoRepositorioAdo repositorio =
    new ProductoRepositorioAdo();
    public static void Mostrar()
    {
        int opcion = -1;

        do
        {
            Console.Clear();

            Console.WriteLine("====================================");
            Console.WriteLine("       OPERACIONES CON ADO.NET");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Listar productos");
            Console.WriteLine("2. Buscar producto por ID");
            Console.WriteLine("3. Buscar productos con filtros");
            Console.WriteLine("4. Agregar producto");
            Console.WriteLine("5. Actualizar producto");
            Console.WriteLine("6. Eliminar producto");
            Console.WriteLine("7. Ajuste masivo de precios");
            Console.WriteLine("8. Reporte de ventas por categoria");
            Console.WriteLine("9. Registrar venta");
            Console.WriteLine("0. Volver al menu principal");
            Console.WriteLine("====================================");
            Console.Write("Seleccione una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                opcion = -1;
            }

            switch (opcion)
            {
                case 1:
                    ListarProductos();
                    break;

                case 2:
                    BuscarPorId();
                    break;

                case 3:
                    BuscarConFiltros();
                    break;
                case 4:
                    AgregarProducto();
                    break;

                case 5:
                    ActualizarProducto();
                    break;

                case 6:
                    EliminarProducto();
                    break;

                case 7:
                    AjustarPrecios();
                    break;

                case 8:
                    ReporteVentas();
                    break;

                case 9:
                    RegistrarVenta();
                    break;

                case 0:
                    break;

                default:
                    Console.WriteLine("Opcion no valida.");
                    break;
            }

            if (opcion != 0)
            {
                Console.WriteLine("\nPresione ENTER para continuar...");
                Console.ReadLine();
            }

        } while (opcion != 0);
    }
    // Mostrar los productos registrados
        private static void ListarProductos()
        {
            var productos = repositorio.ObtenerTodos();

            Console.WriteLine("\n=== LISTADO DE PRODUCTOS ===");
            Console.WriteLine($"Total de productos: {productos.Count}\n");

            foreach (var producto in productos.Take(20))
            {
                Console.WriteLine(
                    $"{producto.IdProducto} | " +
                    $"{producto.Codigo} | " +
                    $"{producto.Nombre} | " +
                    $"RD$ {producto.Precio:F2} | " +
                    $"Stock: {producto.Stock}");
            }

            Console.WriteLine("\nMostrando los primeros 20 productos.");
        }
        // Buscar un producto mediante su ID
private static void BuscarPorId()
{
    Console.WriteLine("\n=== BUSCAR PRODUCTO POR ID ===");
    Console.Write("Ingrese el ID del producto: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID no valido.");
        return;
    }

    var producto = repositorio.ObtenerPorId(id);

    if (producto == null)
    {
        Console.WriteLine("Producto no encontrado.");
        return;
    }

    Console.WriteLine($"\nID: {producto.IdProducto}");
    Console.WriteLine($"Codigo: {producto.Codigo}");
    Console.WriteLine($"Nombre: {producto.Nombre}");
    Console.WriteLine($"Precio: RD$ {producto.Precio:F2}");
    Console.WriteLine($"Stock: {producto.Stock}");
    Console.WriteLine($"Categoria: {producto.IdCategoria}");
}
// Buscar productos por nombre y categoria
private static void BuscarConFiltros()
{
    Console.WriteLine("\n=== BUSQUEDA CON FILTROS ===");

    Console.Write("Ingrese el nombre del producto: ");
    string texto = Console.ReadLine() ?? "";

    Console.WriteLine("\n1. Procesadores");
    Console.WriteLine("2. Tarjetas graficas");
    Console.WriteLine("3. Memorias RAM");
    Console.WriteLine("4. Almacenamiento");
    Console.WriteLine("5. Perifericos");
    Console.WriteLine("0. Todas las categorias");

    Console.Write("\nIngrese la categoria: ");

    if (!int.TryParse(Console.ReadLine(), out int categoria)
        || categoria < 0 || categoria > 5)
    {
        Console.WriteLine("Categoria no valida.");
        return;
    }

    int? idCategoria = categoria == 0 ? null : categoria;

    var productos = repositorio.Buscar(texto, idCategoria);

    Console.WriteLine($"\nProductos encontrados: {productos.Count}\n");

    foreach (var producto in productos.Take(20))
    {
        Console.WriteLine(
            $"{producto.Codigo} | " +
            $"{producto.Nombre} | " +
            $"RD$ {producto.Precio:F2} | " +
            $"Categoria: {producto.IdCategoria}");
    }
}
// Agregar un nuevo producto
private static void AgregarProducto()
{
    Console.WriteLine("\n=== AGREGAR PRODUCTO ===");

    try
    {
        Producto producto = new Producto();

        Console.Write("Codigo: ");
        producto.Codigo = Console.ReadLine() ?? "";

        Console.Write("Nombre: ");
        producto.Nombre = Console.ReadLine() ?? "";

        Console.Write("Precio: ");
        producto.Precio = decimal.Parse(Console.ReadLine() ?? "");

        Console.Write("Stock: ");
        producto.Stock = int.Parse(Console.ReadLine() ?? "");

        Console.Write("ID de categoria (1-5): ");
        producto.IdCategoria = int.Parse(Console.ReadLine() ?? "");

        int id = repositorio.Agregar(producto);

        Console.WriteLine("\nProducto agregado correctamente.");
        Console.WriteLine($"ID generado: {id}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}
// Actualizar un producto existente
private static void ActualizarProducto()
{
    Console.WriteLine("\n=== ACTUALIZAR PRODUCTO ===");

    try
    {
        Console.Write("Ingrese el ID del producto: ");
        int id = int.Parse(Console.ReadLine() ?? "");

        var producto = repositorio.ObtenerPorId(id);

        if (producto == null)
        {
            Console.WriteLine("Producto no encontrado.");
            return;
        }

        Console.WriteLine($"\nNombre actual: {producto.Nombre}");
        Console.WriteLine($"Precio actual: {producto.Precio:F2}");
        Console.WriteLine($"Stock actual: {producto.Stock}");

        Console.Write("\nNuevo nombre: ");
        producto.Nombre = Console.ReadLine() ?? "";

        Console.Write("Nuevo precio: ");
        producto.Precio = decimal.Parse(Console.ReadLine() ?? "");

        Console.Write("Nuevo stock: ");
        producto.Stock = int.Parse(Console.ReadLine() ?? "");

        if (repositorio.Actualizar(producto))
        {
            Console.WriteLine("\nProducto actualizado correctamente.");
        }
        else
        {
            Console.WriteLine("No se pudo actualizar el producto.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}
// Eliminar un producto existente
private static void EliminarProducto()
{
    Console.WriteLine("\n=== ELIMINAR PRODUCTO ===");

    try
    {
        Console.Write("Ingrese el ID del producto: ");
        int id = int.Parse(Console.ReadLine() ?? "");

        var producto = repositorio.ObtenerPorId(id);

        if (producto == null)
        {
            Console.WriteLine("Producto no encontrado.");
            return;
        }

        Console.WriteLine($"Producto: {producto.Nombre}");

        Console.Write("Desea eliminarlo? (S/N): ");
        string respuesta = Console.ReadLine() ?? "";

        if (respuesta.ToUpper() != "S")
        {
            Console.WriteLine("Operacion cancelada.");
            return;
        }

        if (repositorio.Eliminar(id))
        {
            Console.WriteLine("Producto eliminado correctamente.");
        }
        else
        {
            Console.WriteLine("No se pudo eliminar el producto.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}
// Ajustar los precios de una categoria
private static void AjustarPrecios()
{
    Console.WriteLine("\n=== AJUSTE MASIVO DE PRECIOS ===");

    try
    {
        Console.Write("ID de categoria (1-5): ");
        int idCategoria = int.Parse(Console.ReadLine() ?? "");

        if (idCategoria < 1 || idCategoria > 5)
        {
            Console.WriteLine("Categoria no valida.");
            return;
        }

        Console.Write("Porcentaje de ajuste: ");
        decimal porcentaje = decimal.Parse(Console.ReadLine() ?? "");

        if (porcentaje <= -100)
        {
            Console.WriteLine("Porcentaje no valido.");
            return;
        }

        Console.WriteLine($"\nCategoria: {idCategoria}");
        Console.WriteLine($"Ajuste: {porcentaje}%");

        Console.Write("Confirma la operacion? (S/N): ");
        string respuesta = Console.ReadLine() ?? "";

        if (respuesta.ToUpper() != "S")
        {
            Console.WriteLine("Operacion cancelada.");
            return;
        }

        int cantidad = repositorio.AjustarPrecios(
            idCategoria, porcentaje);

        Console.WriteLine("\nPrecios actualizados correctamente.");
        Console.WriteLine($"Productos actualizados: {cantidad}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}
// Generar reporte de ventas por categoria
private static void ReporteVentas()
{
    Console.WriteLine("\n=== REPORTE DE VENTAS POR CATEGORIA ===");

    try
    {
        Console.Write("Fecha inicial (dd/mm/aaaa): ");
        DateTime desde = DateTime.Parse(Console.ReadLine() ?? "");

        Console.Write("Fecha final (dd/mm/aaaa): ");
        DateTime hasta = DateTime.Parse(Console.ReadLine() ?? "");

        if (desde > hasta)
        {
            Console.WriteLine("Rango de fechas no valido.");
            return;
        }

        // Incluir todo el dia de la fecha final
        hasta = hasta.Date.AddDays(1).AddMilliseconds(-1);

        var repoVenta = new VentaRepositorioAdo();

        var resultados = repositorio.ReporteVentasPorCategoria(
    desde, hasta);

        Console.WriteLine();

        Console.WriteLine(
            "{0,-22} {1,12} {2,18}",
            "Categoria", "Unidades", "Total vendido");

        Console.WriteLine(new string('-', 55));

        foreach (var resultado in resultados)
        {
            Console.WriteLine(
                "{0,-22} {1,12} {2,18:N2}",
                resultado.Categoria,
                resultado.UnidadesVendidas,
                resultado.TotalVendido);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}
// Registrar una venta transaccional
private static void RegistrarVenta()
{
    Console.WriteLine("\n=== REGISTRAR VENTA ===");

    try
    {
        var repoVenta = new VentaRepositorioAdo();

        Console.Write("ID del cliente: ");
        int idCliente = int.Parse(Console.ReadLine() ?? "");

        var items = new List<(int IdProducto, int Cantidad)>();

        Console.Write("Cantidad de productos diferentes: ");
        int cantidadProductos = int.Parse(Console.ReadLine() ?? "");

        if (cantidadProductos <= 0)
        {
            Console.WriteLine("Cantidad no valida.");
            return;
        }

        decimal total = 0;

        for (int i = 0; i < cantidadProductos; i++)
        {
            Console.WriteLine($"\n--- Producto {i + 1} ---");

            Console.Write("ID del producto: ");
            int idProducto = int.Parse(Console.ReadLine() ?? "");

            var producto = repositorio.ObtenerPorId(idProducto);

            if (producto == null)
            {
                Console.WriteLine("Producto no encontrado.");
                return;
            }

            Console.WriteLine($"Nombre: {producto.Nombre}");
            Console.WriteLine($"Precio: RD$ {producto.Precio:F2}");
            Console.WriteLine($"Stock disponible: {producto.Stock}");

            Console.Write("Cantidad a vender: ");
            int cantidad = int.Parse(Console.ReadLine() ?? "");

            if (cantidad <= 0 || cantidad > producto.Stock)
            {
                Console.WriteLine("Cantidad no valida o stock insuficiente.");
                return;
            }

            if (items.Any(p => p.IdProducto == idProducto))
            {
                Console.WriteLine("El producto ya fue agregado.");
                return;
            }

            items.Add((idProducto, cantidad));

            total += producto.Precio * cantidad;
        }

        Console.WriteLine($"\nTotal de la venta: RD$ {total:F2}");

        Console.Write("Confirma la venta? (S/N): ");
        string respuesta = Console.ReadLine() ?? "";

        if (respuesta.ToUpper() != "S")
        {
            Console.WriteLine("Venta cancelada.");
            return;
        }

        repoVenta.RegistrarVenta(idCliente, items);

        Console.WriteLine("\nVenta registrada correctamente.");
        Console.WriteLine("Stock actualizado correctamente.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError: {ex.Message}");
        Console.WriteLine("No se pudo completar la venta.");
    }
}
}