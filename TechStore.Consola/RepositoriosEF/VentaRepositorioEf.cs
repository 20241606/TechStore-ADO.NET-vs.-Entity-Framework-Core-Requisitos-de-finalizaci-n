using Microsoft.EntityFrameworkCore;
using System.Data;

public class VentaRepositorioEf : IVentaRepositorio
{
    // Registrar una venta utilizando una transaccion
    public int RegistrarVenta(
        int idCliente,
        List<(int IdProducto, int Cantidad)> items)
    {
        using var contexto = new TechStoreContext();

        // Iniciar la transaccion
        using var transaccion = contexto.Database
            .BeginTransaction(IsolationLevel.Serializable);

        try
        {
            // Verificar que el cliente existe
            if (!contexto.Clientes.Any(c => c.IdCliente == idCliente))
            {
                throw new Exception("El cliente no existe.");
            }

            if (items.Count == 0)
            {
                throw new Exception("La venta no tiene productos.");
            }

            // Crear la venta
            Venta venta = new Venta
            {
                IdCliente = idCliente,
                Fecha = DateTime.Now,
                Total = 0
            };

            contexto.Ventas.Add(venta);
            contexto.SaveChanges();

            decimal total = 0;

            foreach (var item in items)
            {
                // Buscar el producto
                var producto = contexto.Productos
                    .Find(item.IdProducto);

                if (producto == null)
                {
                    throw new Exception(
                        $"El producto {item.IdProducto} no existe.");
                }

                // Validar la cantidad
                if (item.Cantidad <= 0)
                {
                    throw new Exception("Cantidad no valida.");
                }

                // Verificar el stock disponible
                if (producto.Stock < item.Cantidad)
                {
                    throw new Exception(
                        $"Stock insuficiente para el producto {item.IdProducto}");
                }

                // Crear el detalle de la venta
                DetalleVenta detalle = new DetalleVenta
                {
                    IdVenta = venta.IdVenta,
                    IdProducto = producto.IdProducto,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = producto.Precio
                };

                contexto.DetallesVenta.Add(detalle);

                // Descontar el stock
                producto.Stock -= item.Cantidad;

                // Calcular el total
                total += producto.Precio * item.Cantidad;
            }

            // Actualizar el total de la venta
            venta.Total = total;

            contexto.SaveChanges();

            // Confirmar la transaccion
            transaccion.Commit();

            return venta.IdVenta;
        }
        catch
        {
            // Deshacer todos los cambios
            transaccion.Rollback();

            throw;
        }
    }
}