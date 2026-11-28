using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

public class ProductoRepositorioAdo : IProductoRepositorio
{
    // Metodo para obtener todos los productos
    public List<Producto> ObtenerTodos()
    {
        List<Producto> productos = new List<Producto>();

        // Abrimos la conexion con la base de datos
        using SqlConnection conexion = Conexion.ObtenerConexion();
        conexion.Open();

        // Consulta para obtener los productos
        string sql = "SELECT * FROM Producto";

        using SqlCommand comando = new SqlCommand(sql, conexion);
        using SqlDataReader lector = comando.ExecuteReader();

        // Recorremos todos los registros encontrados
        while (lector.Read())
        {
            Producto producto = new Producto();

            producto.IdProducto = Convert.ToInt32(lector["IdProducto"]);
            producto.Codigo = lector["Codigo"].ToString()!;
            producto.Nombre = lector["Nombre"].ToString()!;
            producto.Precio = Convert.ToDecimal(lector["Precio"]);
            producto.Stock = Convert.ToInt32(lector["Stock"]);
            producto.IdCategoria = Convert.ToInt32(lector["IdCategoria"]);

            productos.Add(producto);
        }

        return productos;
    }

    // Metodo para buscar un producto por su ID
    public Producto? ObtenerPorId(int id)
    {
        using SqlConnection conexion = Conexion.ObtenerConexion();
        conexion.Open();

        // Consulta parametrizada para evitar inyeccion SQL
        string sql = "SELECT * FROM Producto WHERE IdProducto = @id";

        using SqlCommand comando = new SqlCommand(sql, conexion);

        comando.Parameters.AddWithValue("@id", id);

        using SqlDataReader lector = comando.ExecuteReader();

        // Verificamos si se encontro el producto
        if (lector.Read())
        {
            Producto producto = new Producto();

            producto.IdProducto = Convert.ToInt32(lector["IdProducto"]);
            producto.Codigo = lector["Codigo"].ToString()!;
            producto.Nombre = lector["Nombre"].ToString()!;
            producto.Precio = Convert.ToDecimal(lector["Precio"]);
            producto.Stock = Convert.ToInt32(lector["Stock"]);
            producto.IdCategoria = Convert.ToInt32(lector["IdCategoria"]);

            return producto;
        }

        // Si no existe el producto, devolvemos null
        return null;
    }

        // Metodo para buscar productos por nombre y categoria
    public List<Producto> Buscar(string texto, int? idCategoria)
    {
        List<Producto> productos = new List<Producto>();

        // Abrimos la conexion
        using SqlConnection conexion = Conexion.ObtenerConexion();
        conexion.Open();

        // Consulta inicial para buscar por nombre
        string sql = "SELECT * FROM Producto WHERE Nombre LIKE @texto";

        // Si se proporciona una categoria, agregamos el filtro
        if (idCategoria.HasValue)
        {
            sql += " AND IdCategoria = @idCategoria";
        }

        using SqlCommand comando = new SqlCommand(sql, conexion);

        // Parametro para buscar coincidencias en el nombre
        comando.Parameters.AddWithValue("@texto", "%" + texto + "%");

        // Agregamos el parametro de categoria si fue proporcionado
        if (idCategoria.HasValue)
        {
            comando.Parameters.AddWithValue("@idCategoria", idCategoria.Value);
        }

        using SqlDataReader lector = comando.ExecuteReader();

        // Recorremos los productos encontrados
        while (lector.Read())
        {
            Producto producto = new Producto();

            producto.IdProducto = Convert.ToInt32(lector["IdProducto"]);
            producto.Codigo = lector["Codigo"].ToString()!;
            producto.Nombre = lector["Nombre"].ToString()!;
            producto.Precio = Convert.ToDecimal(lector["Precio"]);
            producto.Stock = Convert.ToInt32(lector["Stock"]);
            producto.IdCategoria = Convert.ToInt32(lector["IdCategoria"]);

            productos.Add(producto);
        }

        return productos;
    }

    // Metodo para agregar un nuevo producto
    public int Agregar(Producto producto)
    {
        // Abrimos la conexion con la base de datos
        using SqlConnection conexion = Conexion.ObtenerConexion();
        conexion.Open();

        // Consulta para insertar un nuevo producto
        string sql = @"INSERT INTO Producto
                    (Codigo, Nombre, Precio, Stock, IdCategoria)
                    VALUES
                    (@codigo, @nombre, @precio, @stock, @idCategoria);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using SqlCommand comando = new SqlCommand(sql, conexion);

        // Asignamos los valores a los parametros
        comando.Parameters.AddWithValue("@codigo", producto.Codigo);
        comando.Parameters.AddWithValue("@nombre", producto.Nombre);
        comando.Parameters.AddWithValue("@precio", producto.Precio);
        comando.Parameters.AddWithValue("@stock", producto.Stock);
        comando.Parameters.AddWithValue("@idCategoria", producto.IdCategoria);

        // Ejecutamos la consulta y obtenemos el ID generado
        int nuevoId = Convert.ToInt32(comando.ExecuteScalar());

        return nuevoId;
    }

    // Metodo para actualizar un producto existente
    public bool Actualizar(Producto producto)
    {
        // Abrimos la conexion con la base de datos
        using SqlConnection conexion = Conexion.ObtenerConexion();
        conexion.Open();

        // Consulta para modificar los datos del producto
        string sql = @"UPDATE Producto
                    SET Codigo = @codigo,
                        Nombre = @nombre,
                        Precio = @precio,
                        Stock = @stock,
                        IdCategoria = @idCategoria
                    WHERE IdProducto = @id";

        using SqlCommand comando = new SqlCommand(sql, conexion);

        // Asignamos los valores a los parametros
        comando.Parameters.AddWithValue("@codigo", producto.Codigo);
        comando.Parameters.AddWithValue("@nombre", producto.Nombre);
        comando.Parameters.AddWithValue("@precio", producto.Precio);
        comando.Parameters.AddWithValue("@stock", producto.Stock);
        comando.Parameters.AddWithValue("@idCategoria", producto.IdCategoria);
        comando.Parameters.AddWithValue("@id", producto.IdProducto);

        // Ejecutamos la consulta
        int filasAfectadas = comando.ExecuteNonQuery();

        // Retornamos true si se actualizo el producto
        return filasAfectadas > 0;
    }

    // Metodo para eliminar un producto
    public bool Eliminar(int id)
    {
        // Abrimos la conexion con la base de datos
        using SqlConnection conexion = Conexion.ObtenerConexion();
        conexion.Open();

        // Verificamos si el producto tiene ventas registradas
        string consulta = @"SELECT COUNT(*) FROM DetalleVenta
                            WHERE IdProducto = @id";

        using SqlCommand verificar = new SqlCommand(consulta, conexion);

        verificar.Parameters.AddWithValue("@id", id);

        int cantidadVentas = Convert.ToInt32(verificar.ExecuteScalar());

        // Si tiene ventas, no permitimos eliminarlo
        if (cantidadVentas > 0)
        {
            Console.WriteLine("No se puede eliminar el producto porque tiene ventas registradas.");
            return false;
        }

        // Consulta para eliminar el producto
        string sql = "DELETE FROM Producto WHERE IdProducto = @id";

        using SqlCommand comando = new SqlCommand(sql, conexion);

        comando.Parameters.AddWithValue("@id", id);

        try
        {
            // Ejecutamos la eliminacion
            int filasAfectadas = comando.ExecuteNonQuery();

            return filasAfectadas > 0;
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            // Controlamos errores de restricciones de clave foranea
            Console.WriteLine("No se puede eliminar el producto porque tiene registros relacionados.");
            return false;
        }
    }

    // Metodo para aumentar o disminuir los precios de una categoria
    public int AjustarPrecios(int idCategoria, decimal porcentaje)
    {
        // Abrimos la conexion con la base de datos
        using SqlConnection conexion = Conexion.ObtenerConexion();
        conexion.Open();

        // Consulta para actualizar los precios de una categoria
        string sql = @"UPDATE Producto
                    SET Precio = Precio * (1 + @porcentaje / 100.0)
                    WHERE IdCategoria = @idCategoria";

        using SqlCommand comando = new SqlCommand(sql, conexion);

        // Asignamos los valores a los parametros
        comando.Parameters.AddWithValue("@porcentaje", porcentaje);
        comando.Parameters.AddWithValue("@idCategoria", idCategoria);

        // Ejecutamos la consulta y obtenemos la cantidad actualizada
        int filasAfectadas = comando.ExecuteNonQuery();

        return filasAfectadas;
    }

    // Metodo para generar un reporte de ventas por categoria
    public List<ReporteCategoria> ReporteVentasPorCategoria(
        DateTime desde, DateTime hasta)
    {
        List<ReporteCategoria> reportes = new List<ReporteCategoria>();

        // Abrimos la conexion con SQL Server
        using SqlConnection conexion = Conexion.ObtenerConexion();
        conexion.Open();

        // Consulta para agrupar las ventas por categoria
        string sql = @"SELECT c.Nombre AS Categoria,
                            SUM(d.Cantidad) AS UnidadesVendidas,
                            SUM(d.Cantidad * d.PrecioUnitario) AS TotalVendido
                    FROM DetalleVenta d
                    INNER JOIN Producto p
                        ON d.IdProducto = p.IdProducto
                    INNER JOIN Categoria c
                        ON p.IdCategoria = c.IdCategoria
                    INNER JOIN Venta v
                        ON d.IdVenta = v.IdVenta
                    WHERE v.Fecha >= @desde AND v.Fecha <= @hasta
                    GROUP BY c.Nombre
                    ORDER BY c.Nombre";

        using SqlCommand comando = new SqlCommand(sql, conexion);

        // Parametros para filtrar las ventas por fecha
        comando.Parameters.AddWithValue("@desde", desde);
        comando.Parameters.AddWithValue("@hasta", hasta);

        using SqlDataReader lector = comando.ExecuteReader();

        // Recorremos los resultados del reporte
        while (lector.Read())
        {
            ReporteCategoria reporte = new ReporteCategoria();

            reporte.Categoria = lector["Categoria"].ToString()!;
            reporte.UnidadesVendidas =
                Convert.ToInt32(lector["UnidadesVendidas"]);
            reporte.TotalVendido =
                Convert.ToDecimal(lector["TotalVendido"]);

            reportes.Add(reporte);
        }

        return reportes;
    }
        // Obtener una cantidad especifica de productos
    public List<Producto> ObtenerCantidad(int cantidad)
    {
        List<Producto> productos = new List<Producto>();

        using var conexion = new SqlConnection(
            "Server=localhost;Database=TechStoreDB;" +
            "Trusted_Connection=True;TrustServerCertificate=True;"
        );

        conexion.Open();

        string sql = @"SELECT TOP (@Cantidad)
                    IdProducto, Codigo, Nombre,
                    Precio, Stock, IdCategoria
                    FROM Producto
                    ORDER BY IdProducto";

        using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add("@Cantidad", System.Data.SqlDbType.Int)
            .Value = cantidad;

        using var lector = comando.ExecuteReader();

        while (lector.Read())
        {
            productos.Add(new Producto
            {
                IdProducto = lector.GetInt32(0),
                Codigo = lector.GetString(1),
                Nombre = lector.GetString(2),
                Precio = lector.GetDecimal(3),
                Stock = lector.GetInt32(4),
                IdCategoria = lector.GetInt32(5)
            });
        }

        return productos;
    }
}