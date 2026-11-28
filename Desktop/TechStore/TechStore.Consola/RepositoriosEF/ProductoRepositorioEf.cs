using Microsoft.EntityFrameworkCore;

public class ProductoRepositorioEf : IProductoRepositorio
{
    // Obtener todos los productos
    public List<Producto> ObtenerTodos()
    {
        using var contexto = new TechStoreContext();

        return contexto.Productos
            .AsNoTracking()
            .ToList();
    }

    // Buscar un producto por su ID
    public Producto? ObtenerPorId(int id)
    {
        using var contexto = new TechStoreContext();

        return contexto.Productos
            .AsNoTracking()
            .FirstOrDefault(p => p.IdProducto == id);
    }

    // Buscar productos por nombre y categoria
    public List<Producto> Buscar(string texto, int? idCategoria)
    {
        using var contexto = new TechStoreContext();

        var consulta = contexto.Productos
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            consulta = consulta.Where(p => p.Nombre.Contains(texto));
        }

        if (idCategoria.HasValue)
        {
            consulta = consulta.Where(
                p => p.IdCategoria == idCategoria.Value);
        }

        return consulta.ToList();
    }

    // Agregar un nuevo producto
    public int Agregar(Producto producto)
    {
        using var contexto = new TechStoreContext();

        contexto.Productos.Add(producto);
        contexto.SaveChanges();

        return producto.IdProducto;
    }

    // Actualizar un producto existente
    public bool Actualizar(Producto producto)
    {
        using var contexto = new TechStoreContext();

        var existente = contexto.Productos
            .Find(producto.IdProducto);

        if (existente == null)
        {
            return false;
        }

        existente.Codigo = producto.Codigo;
        existente.Nombre = producto.Nombre;
        existente.Precio = producto.Precio;
        existente.Stock = producto.Stock;
        existente.IdCategoria = producto.IdCategoria;

        contexto.SaveChanges();

        return true;
    }

    // Eliminar un producto
    public bool Eliminar(int id)
    {
        using var contexto = new TechStoreContext();

        var producto = contexto.Productos.Find(id);

        if (producto == null)
        {
            return false;
        }

        // Verificar si el producto tiene ventas
        bool tieneVentas = contexto.DetallesVenta
            .Any(d => d.IdProducto == id);

        if (tieneVentas)
        {
            Console.WriteLine(
                "No se puede eliminar un producto que tiene ventas.");

            return false;
        }

        try
        {
            contexto.Productos.Remove(producto);
            contexto.SaveChanges();

            return true;
        }
        catch (DbUpdateException)
        {
            Console.WriteLine("No se pudo eliminar el producto.");

            return false;
        }
    }

    // Ajustar precios cargando las entidades
    public int AjustarPrecios(int idCategoria, decimal porcentaje)
    {
        using var contexto = new TechStoreContext();

        var productos = contexto.Productos
            .Where(p => p.IdCategoria == idCategoria)
            .ToList();

        foreach (var producto in productos)
        {
            producto.Precio = producto.Precio *
                (1 + porcentaje / 100);
        }

        contexto.SaveChanges();

        return productos.Count;
    }

    // Ajustar precios directamente en la base de datos
    public int AjustarPreciosExecuteUpdate(
        int idCategoria, decimal porcentaje)
    {
        using var contexto = new TechStoreContext();

        return contexto.Productos
            .Where(p => p.IdCategoria == idCategoria)
            .ExecuteUpdate(p => p.SetProperty(
                producto => producto.Precio,
                producto => producto.Precio *
                    (1 + porcentaje / 100)));
    }
    // Generar reporte de ventas agrupado por categoria
    public List<ReporteCategoria> ReporteVentasPorCategoria(
        DateTime desde, DateTime hasta)
    {
        using var contexto = new TechStoreContext();

        var consulta =
            from detalle in contexto.DetallesVenta
            join venta in contexto.Ventas
                on detalle.IdVenta equals venta.IdVenta
            join producto in contexto.Productos
                on detalle.IdProducto equals producto.IdProducto
            join categoria in contexto.Categorias
                on producto.IdCategoria equals categoria.IdCategoria
            where venta.Fecha >= desde && venta.Fecha <= hasta
            group detalle by categoria.Nombre into grupo
            orderby grupo.Key
            select new ReporteCategoria
            {
                Categoria = grupo.Key,
                UnidadesVendidas = grupo.Sum(d => d.Cantidad),
                TotalVendido = grupo.Sum(
                    d => d.Cantidad * d.PrecioUnitario)
            };

        return consulta.ToList();
    }
    // Mostrar el SQL generado por Entity Framework
        public string ObtenerSqlReporte(DateTime desde, DateTime hasta)
        {
            using var contexto = new TechStoreContext();

            var consulta =
                from detalle in contexto.DetallesVenta
                join venta in contexto.Ventas
                    on detalle.IdVenta equals venta.IdVenta
                join producto in contexto.Productos
                    on detalle.IdProducto equals producto.IdProducto
                join categoria in contexto.Categorias
                    on producto.IdCategoria equals categoria.IdCategoria
                where venta.Fecha >= desde && venta.Fecha <= hasta
                group detalle by categoria.Nombre into grupo
                orderby grupo.Key
                select new ReporteCategoria
                {
                    Categoria = grupo.Key,
                    UnidadesVendidas = grupo.Sum(d => d.Cantidad),
                    TotalVendido = grupo.Sum(
                        d => d.Cantidad * d.PrecioUnitario)
                };

            return consulta.ToQueryString();
        }
                // Obtener productos con seguimiento de entidades
        public List<Producto> ObtenerCantidad(int cantidad)
        {
            using var contexto = new TechStoreContext();

            return contexto.Productos
                .AsTracking()
                .OrderBy(p => p.IdProducto)
                .Take(cantidad)
                .ToList();
        }
    // Obtener productos sin seguimiento de entidades
    public List<Producto> ObtenerCantidadSinTracking(int cantidad)
    {
        using var contexto = new TechStoreContext();

        return contexto.Productos
            .AsNoTracking()
            .OrderBy(p => p.IdProducto)
            .Take(cantidad)
            .ToList();
    }
}