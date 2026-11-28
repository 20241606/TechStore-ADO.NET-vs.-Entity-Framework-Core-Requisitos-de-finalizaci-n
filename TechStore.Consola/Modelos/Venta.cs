public class Venta
{
    // Identificador de la venta
    public int IdVenta { get; set; }

    // Identificador del cliente que realiza la compra
    public int IdCliente { get; set; }

    // Fecha en que se realiza la venta
    public DateTime Fecha { get; set; }

    // Monto total de la venta
    public decimal Total { get; set; }
}