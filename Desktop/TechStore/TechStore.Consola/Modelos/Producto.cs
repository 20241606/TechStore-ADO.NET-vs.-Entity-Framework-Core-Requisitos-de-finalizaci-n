public class Producto
{
    // Identificador del producto
    public int IdProducto { get; set; }

    // Codigo unico del producto
    public string Codigo { get; set; } = "";

    // Nombre del producto
    public string Nombre { get; set; } = "";

    // Precio del producto
    public decimal Precio { get; set; }

    // Cantidad disponible en inventario
    public int Stock { get; set; }

    // Identificador de la categoria a la que pertenece
    public int IdCategoria { get; set; }
}