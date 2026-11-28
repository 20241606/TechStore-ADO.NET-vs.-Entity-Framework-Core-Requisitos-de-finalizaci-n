public interface IProductoRepositorio
{
    // Obtener todos los productos
    List<Producto> ObtenerTodos();

    // Buscar un producto por su identificador
    Producto? ObtenerPorId(int id);

    // Buscar productos por nombre y categoria
    List<Producto> Buscar(string texto, int? idCategoria);

    // Agregar un producto y devolver su nuevo ID
    int Agregar(Producto producto);

    // Actualizar los datos de un producto
    bool Actualizar(Producto producto);

    // Eliminar un producto si no tiene ventas
    bool Eliminar(int id);

    // Aumentar o disminuir los precios de una categoria
    int AjustarPrecios(int idCategoria, decimal porcentaje);

    // Generar un reporte de ventas por categoria
    List<ReporteCategoria> ReporteVentasPorCategoria(
        DateTime desde, DateTime hasta);
}