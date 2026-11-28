public class DetalleVenta
{
    // Identificador del detalle
    public int IdDetalle { get; set; }

    // Identificador de la venta
    public int IdVenta { get; set; }

    // Identificador del producto vendido
    public int IdProducto { get; set; }

    // Cantidad vendida del producto
    public int Cantidad { get; set; }

    // Precio por unidad del producto
    public decimal PrecioUnitario { get; set; }
}