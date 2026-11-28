using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

public class VentaRepositorioAdo : IVentaRepositorio
{
    // Metodo para registrar una venta
    public int RegistrarVenta(int idCliente,
        List<(int IdProducto, int Cantidad)> items)
    {
        // Validamos que la venta tenga productos
        if (items.Count == 0)
        {
            throw new Exception("La venta no tiene productos.");
        }

        // Abrimos la conexion
        using SqlConnection conexion = Conexion.ObtenerConexion();
        conexion.Open();

        // Iniciamos la transaccion
        using SqlTransaction transaccion = conexion.BeginTransaction();

        try
        {
            decimal total = 0;

            // Insertamos la venta y obtenemos su ID
            string sqlVenta = @"INSERT INTO Venta
                                (IdCliente, Total)
                                VALUES (@idCliente, 0);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand comandoVenta =
                new SqlCommand(sqlVenta, conexion, transaccion);

            comandoVenta.Parameters.AddWithValue(
                "@idCliente", idCliente);

            int idVenta = Convert.ToInt32(
                comandoVenta.ExecuteScalar());

            // Recorremos los productos de la venta
            foreach (var item in items)
            {
                // Validamos la cantidad
                if (item.Cantidad <= 0)
                {
                    throw new Exception("Cantidad no valida.");
                }

                // Consultamos el precio y bloqueamos el producto
                // para evitar modificaciones simultaneas del stock
                string sqlProducto = @"SELECT Precio, Stock
                                       FROM Producto
                                       WITH (UPDLOCK, HOLDLOCK)
                                       WHERE IdProducto = @id";

                using SqlCommand comandoProducto =
                    new SqlCommand(sqlProducto, conexion, transaccion);

                comandoProducto.Parameters.AddWithValue(
                    "@id", item.IdProducto);

                decimal precio;
                int stock;

                using (SqlDataReader lector =
                    comandoProducto.ExecuteReader())
                {
                    // Verificamos que el producto exista
                    if (!lector.Read())
                    {
                        throw new Exception("Producto no encontrado.");
                    }

                    precio = Convert.ToDecimal(lector["Precio"]);
                    stock = Convert.ToInt32(lector["Stock"]);
                }

                // Verificamos si hay suficiente stock
                if (stock < item.Cantidad)
                {
                    throw new Exception(
                        "Stock insuficiente para el producto " +
                        item.IdProducto);
                }

                // Insertamos el detalle de la venta
                string sqlDetalle = @"INSERT INTO DetalleVenta
                    (IdVenta, IdProducto, Cantidad, PrecioUnitario)
                    VALUES (@idVenta, @idProducto, @cantidad, @precio)";

                using SqlCommand comandoDetalle =
                    new SqlCommand(sqlDetalle, conexion, transaccion);

                comandoDetalle.Parameters.AddWithValue(
                    "@idVenta", idVenta);

                comandoDetalle.Parameters.AddWithValue(
                    "@idProducto", item.IdProducto);

                comandoDetalle.Parameters.AddWithValue(
                    "@cantidad", item.Cantidad);

                comandoDetalle.Parameters.AddWithValue(
                    "@precio", precio);

                comandoDetalle.ExecuteNonQuery();

                // Descontamos la cantidad vendida del stock
                string sqlStock = @"UPDATE Producto
                                    SET Stock = Stock - @cantidad
                                    WHERE IdProducto = @id";

                using SqlCommand comandoStock =
                    new SqlCommand(sqlStock, conexion, transaccion);

                comandoStock.Parameters.AddWithValue(
                    "@cantidad", item.Cantidad);

                comandoStock.Parameters.AddWithValue(
                    "@id", item.IdProducto);

                comandoStock.ExecuteNonQuery();

                // Calculamos el total de la venta
                total += precio * item.Cantidad;
            }

            // Actualizamos el total de la venta
            string sqlTotal = @"UPDATE Venta
                                SET Total = @total
                                WHERE IdVenta = @idVenta";

            using SqlCommand comandoTotal =
                new SqlCommand(sqlTotal, conexion, transaccion);

            comandoTotal.Parameters.AddWithValue("@total", total);
            comandoTotal.Parameters.AddWithValue("@idVenta", idVenta);

            comandoTotal.ExecuteNonQuery();

            // Confirmamos todos los cambios
            transaccion.Commit();

            return idVenta;
        }
        catch
        {
            // Cancelamos todos los cambios si ocurre un error
            transaccion.Rollback();

            // Enviamos el error al programa principal
            throw;
        }
    }
}
