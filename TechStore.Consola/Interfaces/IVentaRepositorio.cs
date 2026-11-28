public interface IVentaRepositorio
{
    // Registrar una venta con sus productos y cantidades.
    // Si no hay suficiente stock, se cancela toda la venta.
    int RegistrarVenta(int idCliente,
        List<(int IdProducto, int Cantidad)> items);
}