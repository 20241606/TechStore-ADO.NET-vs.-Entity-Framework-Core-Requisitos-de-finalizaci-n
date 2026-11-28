using Microsoft.Data.SqlClient;
using System.Diagnostics;
public class PruebasRendimiento
{
    private static List<ResultadoRendimiento> resultados =
    new List<ResultadoRendimiento>();

    private static void GuardarResultado(
    string escenario,
    double tiempoAdo,
    double tiempoEf)
{
    resultados.Add(new ResultadoRendimiento
    {
        Escenario = escenario,
        TiempoAdo = tiempoAdo,
        TiempoEf = tiempoEf
    });
}

public static void MostrarTablaComparativa()
{
    Console.WriteLine("\n=== TABLA COMPARATIVA FINAL ===");
    Console.WriteLine("Tiempos expresados en milisegundos\n");

    Console.WriteLine(
        $"{"Escenario",-35}" +
        $"{"ADO.NET",12}" +
        $"{"EF Core",12}" +
        $"{"Diferencia",12}" +
        $"{"Ganador",12}");

    Console.WriteLine(new string('-', 83));

    foreach (var resultado in resultados)
    {
        Console.WriteLine(
            $"{resultado.Escenario,-35}" +
            $"{resultado.TiempoAdo,12:F2}" +
            $"{resultado.TiempoEf,12:F2}" +
            $"{resultado.Diferencia,12:F2}" +
            $"{resultado.Ganador,12}");
    }

    Console.WriteLine(new string('-', 83));
}
    // Metodo para medir el tiempo de ejecucion
    public static double Medir(Action accion, int repeticiones = 5)
    {
        List<double> tiempos = new List<double>();

        for (int i = 0; i < repeticiones; i++)
        {
            // Iniciar el cronometro
            Stopwatch reloj = Stopwatch.StartNew();

            // Ejecutar la operacion
            accion();

            // Detener el cronometro
            reloj.Stop();

            // Descartar la primera ejecucion
            if (i > 0)
            {
                tiempos.Add(reloj.Elapsed.TotalMilliseconds);
            }
        }

        // Retornar el promedio en milisegundos
        return tiempos.Average();
    }
        // Escenario 1: Lectura de productos
        public static void ProbarLectura()
        {
            var repoAdo = new ProductoRepositorioAdo();
            var repoEf = new ProductoRepositorioEf();

            int[] cantidades = { 1000, 10000, 50000 };

            Console.WriteLine("\n=== ESCENARIO 1: LECTURA DE PRODUCTOS ===");
            Console.WriteLine("Promedio de 4 ejecuciones en milisegundos\n");

            Console.WriteLine(
                "{0,-12} {1,15} {2,15} {3,18}",
                "Registros", "ADO.NET", "EF Tracking", "EF NoTracking"
            );

            Console.WriteLine(new string('-', 65));

            foreach (int cantidad in cantidades)
            {
                // Medir ADO.NET
                double tiempoAdo = Medir(() =>
                {
                    repoAdo.ObtenerCantidad(cantidad);
                });

                // Medir EF Core con Tracking
                double tiempoEf = Medir(() =>
                {
                    repoEf.ObtenerCantidad(cantidad);
                });

                // Medir EF Core sin Tracking
                double tiempoEfSinTracking = Medir(() =>
                {
                    repoEf.ObtenerCantidadSinTracking(cantidad);
                });

                // Mostrar los resultados
                Console.WriteLine(
                    "{0,-12:N0} {1,15:F2} {2,15:F2} {3,18:F2}",
                    cantidad,
                    tiempoAdo,
                    tiempoEf,
                    tiempoEfSinTracking
                );
                // Guardar resultados para la tabla comparativa
                    GuardarResultado(
                        $"Lectura {cantidad:N0} (Tracking)",
                        tiempoAdo,
                        tiempoEf);

                    GuardarResultado(
                        $"Lectura {cantidad:N0} (NoTracking)",
                        tiempoAdo,
                        tiempoEfSinTracking);
            }
        }
        // Escenario 2: Busqueda de productos por ID
        public static void ProbarBusquedaPorId()
        {
            var repoAdo = new ProductoRepositorioAdo();
            var repoEf = new ProductoRepositorioEf();

            Random random = new Random(123);
            int[] ids = new int[1000];

            // Generar 1000 IDs aleatorios
            for (int i = 0; i < ids.Length; i++)
            {
                ids[i] = random.Next(1, 50001);
            }

            // Medir ADO.NET
            double tiempoAdo = Medir(() =>
            {
                foreach (int id in ids)
                {
                    repoAdo.ObtenerPorId(id);
                }
            });

            // Medir Entity Framework Core
            double tiempoEf = Medir(() =>
            {
                foreach (int id in ids)
                {
                    repoEf.ObtenerPorId(id);
                }
            });

            Console.WriteLine("\n=== ESCENARIO 2: BUSQUEDA POR ID ===");
            Console.WriteLine("Cantidad de busquedas: 1000");
            Console.WriteLine("Promedio de 4 ejecuciones\n");

            Console.WriteLine($"ADO.NET: {tiempoAdo:F2} ms");
            Console.WriteLine($"EF Core: {tiempoEf:F2} ms");

            Console.WriteLine("\nTiempo promedio por consulta:");

            Console.WriteLine($"ADO.NET: {tiempoAdo / 1000:F4} ms");
            Console.WriteLine($"EF Core: {tiempoEf / 1000:F4} ms");

            // Guardar resultado para la tabla comparativa
            GuardarResultado(
                "Busqueda por ID (1000)",
                tiempoAdo,
                tiempoEf);
        }
        // Escenario 3: Busqueda con filtros combinados
        public static void ProbarBusquedaConFiltros()
        {
            var repoAdo = new ProductoRepositorioAdo();
            var repoEf = new ProductoRepositorioEf();

            string texto = "Producto tecnologico 10";
            int idCategoria = 1;

            // Medir ADO.NET
            double tiempoAdo = Medir(() =>
            {
                for (int i = 0; i < 100; i++)
                {
                    repoAdo.Buscar(texto, idCategoria);
                }
            });

            // Medir Entity Framework Core
            double tiempoEf = Medir(() =>
            {
                for (int i = 0; i < 100; i++)
                {
                    repoEf.Buscar(texto, idCategoria);
                }
            });

            // Mostrar los resultados
            Console.WriteLine("\n=== ESCENARIO 3: BUSQUEDA CON FILTROS ===");
            Console.WriteLine("Cantidad de busquedas: 100");
            Console.WriteLine($"Texto: {texto}");
            Console.WriteLine($"Categoria: {idCategoria}");
            Console.WriteLine("Promedio de 4 ejecuciones\n");

            Console.WriteLine($"ADO.NET: {tiempoAdo:F2} ms");
            Console.WriteLine($"EF Core: {tiempoEf:F2} ms");

            Console.WriteLine("\nTiempo promedio por consulta:");

            Console.WriteLine($"ADO.NET: {tiempoAdo / 100:F4} ms");
            Console.WriteLine($"EF Core: {tiempoEf / 100:F4} ms");

            // Guardar resultado para la tabla comparativa
            GuardarResultado(
                "Busqueda con filtros (100)",
                tiempoAdo,
                tiempoEf);
        }
        // Eliminar solamente los productos de la prueba
        private static void LimpiarInserciones(string baseDatos)
        {
            string cadena =
                "Server=localhost;" +
                $"Database={baseDatos};" +
                "Trusted_Connection=True;" +
                "TrustServerCertificate=True;";

            using var conexion = new SqlConnection(cadena);

            conexion.Open();

            string sql = "DELETE FROM Producto WHERE Codigo LIKE @codigo";

            using var comando = new SqlCommand(sql, conexion);

            comando.Parameters.AddWithValue("@codigo", "BENCH-INS-%");

            comando.ExecuteNonQuery();
        }

        // Medir la insercion de 1000 productos
        private static double MedirInserciones(
            IProductoRepositorio repositorio,
            string baseDatos)
        {
            List<double> tiempos = new List<double>();

            for (int repeticion = 0; repeticion < 5; repeticion++)
            {
                LimpiarInserciones(baseDatos);

                // Preparar los productos antes de iniciar el reloj
                List<Producto> productos = new List<Producto>();

                for (int i = 1; i <= 1000; i++)
                {
                    productos.Add(new Producto
                    {
                        Codigo = $"BENCH-INS-{i}",
                        Nombre = $"Producto de prueba {i}",
                        Precio = 1500,
                        Stock = 50,
                        IdCategoria = 1
                    });
                }

                try
                {
                    Stopwatch reloj = Stopwatch.StartNew();

                    foreach (Producto producto in productos)
                    {
                        repositorio.Agregar(producto);
                    }

                    reloj.Stop();

                    // Descartar la primera ejecucion
                    if (repeticion > 0)
                    {
                        tiempos.Add(reloj.Elapsed.TotalMilliseconds);
                    }
                }
                finally
                {
                    // Limpiar fuera del tiempo medido
                    LimpiarInserciones(baseDatos);
                }
            }

            return tiempos.Average();
        }

        // Escenario 4: Insercion de productos
        public static void ProbarInserciones()
        {
            var repoAdo = new ProductoRepositorioAdo();
            var repoEf = new ProductoRepositorioEf();

            double tiempoAdo = MedirInserciones(
                repoAdo, "TechStoreDB");

            double tiempoEf = MedirInserciones(
                repoEf, "TechStoreDB_EF");

            Console.WriteLine("\n=== ESCENARIO 4: INSERCION ===");
            Console.WriteLine("Cantidad de productos: 1000");
            Console.WriteLine("Promedio de 4 ejecuciones\n");

            Console.WriteLine($"ADO.NET: {tiempoAdo:F2} ms");
            Console.WriteLine($"EF Core: {tiempoEf:F2} ms");

            Console.WriteLine("\nTiempo promedio por insercion:");

            Console.WriteLine($"ADO.NET: {tiempoAdo / 1000:F4} ms");
            Console.WriteLine($"EF Core: {tiempoEf / 1000:F4} ms");

            // Guardar resultado para la tabla comparativa
            GuardarResultado(
                "Insercion de 1000 productos",
                tiempoAdo,
                tiempoEf);
        }

        // Restaurar los precios originales de la categoria
            private static void RestaurarPrecios(
                string baseDatos,
                Dictionary<int, decimal> precios)
            {
                string cadena =
                    "Server=localhost;" +
                    $"Database={baseDatos};" +
                    "Trusted_Connection=True;" +
                    "TrustServerCertificate=True;";

                using var conexion = new SqlConnection(cadena);

                conexion.Open();

                using var transaccion = conexion.BeginTransaction();

                using var comando = new SqlCommand(
                    "UPDATE Producto SET Precio = @precio " +
                    "WHERE IdProducto = @id",
                    conexion,
                    transaccion);

                comando.Parameters.Add(
                    "@precio", System.Data.SqlDbType.Decimal);

                comando.Parameters["@precio"].Precision = 18;
                comando.Parameters["@precio"].Scale = 2;

                comando.Parameters.Add(
                    "@id", System.Data.SqlDbType.Int);

                foreach (var producto in precios)
                {
                    comando.Parameters["@precio"].Value = producto.Value;
                    comando.Parameters["@id"].Value = producto.Key;

                    comando.ExecuteNonQuery();
                }

                transaccion.Commit();
            }

            // Medir la actualizacion masiva de precios
            private static double MedirActualizacion(
                Action accion,
                string baseDatos,
                Dictionary<int, decimal> precios)
            {
                List<double> tiempos = new List<double>();

                for (int i = 0; i < 5; i++)
                {
                    try
                    {
                        Stopwatch reloj = Stopwatch.StartNew();

                        accion();

                        reloj.Stop();

                        // Descartar la primera ejecucion
                        if (i > 0)
                        {
                            tiempos.Add(
                                reloj.Elapsed.TotalMilliseconds);
                        }
                    }
                    finally
                    {
                        // Restaurar fuera del tiempo medido
                        RestaurarPrecios(baseDatos, precios);
                    }
                }

                return tiempos.Average();
            }

            // Escenario 5: Actualizacion masiva
            public static void ProbarActualizacionMasiva()
            {
                var repoAdo = new ProductoRepositorioAdo();
                var repoEf = new ProductoRepositorioEf();

                int idCategoria = 1;
                decimal porcentaje = 10;

                // Guardar los precios originales
                var precios = repoAdo.ObtenerTodos()
                    .Where(p => p.IdCategoria == idCategoria)
                    .ToDictionary(p => p.IdProducto, p => p.Precio);

                // Medir ADO.NET
                double tiempoAdo = MedirActualizacion(
                    () => repoAdo.AjustarPrecios(
                        idCategoria, porcentaje),
                    "TechStoreDB",
                    precios);

                // Medir EF Core con entidades
                double tiempoEf = MedirActualizacion(
                    () => repoEf.AjustarPrecios(
                        idCategoria, porcentaje),
                    "TechStoreDB_EF",
                    precios);

                // Medir EF Core con ExecuteUpdate
                double tiempoExecuteUpdate = MedirActualizacion(
                    () => repoEf.AjustarPreciosExecuteUpdate(
                        idCategoria, porcentaje),
                    "TechStoreDB_EF",
                    precios);

                Console.WriteLine(
                    "\n=== ESCENARIO 5: ACTUALIZACION MASIVA ===");

                Console.WriteLine($"Categoria: {idCategoria}");
                Console.WriteLine($"Productos: {precios.Count}");
                Console.WriteLine($"Aumento: {porcentaje}%");
                Console.WriteLine("Promedio de 4 ejecuciones\n");

                Console.WriteLine(
                    $"ADO.NET: {tiempoAdo:F2} ms");

                Console.WriteLine(
                    $"EF Entidades: {tiempoEf:F2} ms");

                Console.WriteLine(
                    $"EF ExecuteUpdate: {tiempoExecuteUpdate:F2} ms");

                    // Guardar resultado con entidades
                GuardarResultado(
                    "Actualizacion con entidades",
                    tiempoAdo,
                    tiempoEf);

                // Guardar resultado con ExecuteUpdate
                GuardarResultado(
                    "Actualizacion con ExecuteUpdate",
                    tiempoAdo,
                    tiempoExecuteUpdate);
            }

            // Escenario 6: Reporte de ventas por categoria
            public static void ProbarReporteVentas()
            {
                var repoAdo = new ProductoRepositorioAdo();
                var repoEf = new ProductoRepositorioEf();

                // Rango de fechas del reporte
                DateTime desde = new DateTime(2020, 1, 1);
                DateTime hasta = new DateTime(2030, 1, 1);

                // Medir ADO.NET
                double tiempoAdo = Medir(() =>
                {
                    repoAdo.ReporteVentasPorCategoria(desde, hasta);
                });

                // Medir Entity Framework Core
                double tiempoEf = Medir(() =>
                {
                    repoEf.ReporteVentasPorCategoria(desde, hasta);
                });

                // Mostrar los resultados
                Console.WriteLine("\n=== ESCENARIO 6: REPORTE DE VENTAS ===");

                Console.WriteLine($"Desde: {desde:dd/MM/yyyy}");
                Console.WriteLine($"Hasta: {hasta:dd/MM/yyyy}");

                Console.WriteLine("Promedio de 4 ejecuciones\n");

                Console.WriteLine($"ADO.NET: {tiempoAdo:F2} ms");
                Console.WriteLine($"EF Core: {tiempoEf:F2} ms");

                // Guardar resultado para la tabla comparativa
                GuardarResultado(
                    "Reporte de ventas",
                    tiempoAdo,
                    tiempoEf);
            }

            // Restaurar la base de datos despues de cada prueba
            private static void RestaurarVentas(
                string baseDatos,
                int ultimaVenta,
                Dictionary<int, int> stocks)
            {
                string cadena =
                    "Server=localhost;" +
                    $"Database={baseDatos};" +
                    "Trusted_Connection=True;" +
                    "TrustServerCertificate=True;";

                using var conexion = new SqlConnection(cadena);

                conexion.Open();

                using var transaccion = conexion.BeginTransaction();

                // Eliminar los detalles de las ventas de prueba
                using var comandoDetalles = new SqlCommand(
                    "DELETE FROM DetalleVenta WHERE IdVenta > @id",
                    conexion, transaccion);

                comandoDetalles.Parameters.AddWithValue(
                    "@id", ultimaVenta);

                comandoDetalles.ExecuteNonQuery();

                // Eliminar las ventas de prueba
                using var comandoVentas = new SqlCommand(
                    "DELETE FROM Venta WHERE IdVenta > @id",
                    conexion, transaccion);

                comandoVentas.Parameters.AddWithValue(
                    "@id", ultimaVenta);

                comandoVentas.ExecuteNonQuery();

                // Restaurar el stock original
                using var comandoStock = new SqlCommand(
                    "UPDATE Producto SET Stock = @stock " +
                    "WHERE IdProducto = @id",
                    conexion, transaccion);

                comandoStock.Parameters.Add(
                    "@stock", System.Data.SqlDbType.Int);

                comandoStock.Parameters.Add(
                    "@id", System.Data.SqlDbType.Int);

                foreach (var producto in stocks)
                {
                    comandoStock.Parameters["@stock"].Value =
                        producto.Value;

                    comandoStock.Parameters["@id"].Value =
                        producto.Key;

                    comandoStock.ExecuteNonQuery();
                }

                transaccion.Commit();
            }

            // Medir 100 ventas transaccionales
            private static double MedirVentas(
                IVentaRepositorio repositorio,
                string baseDatos,
                List<List<(int IdProducto, int Cantidad)>> ventas,
                Dictionary<int, int> stocks)
            {
                string cadena =
                    "Server=localhost;" +
                    $"Database={baseDatos};" +
                    "Trusted_Connection=True;" +
                    "TrustServerCertificate=True;";

                int ultimaVenta;

                // Obtener el ID de la ultima venta existente
                using (var conexion = new SqlConnection(cadena))
                {
                    conexion.Open();

                    using var comando = new SqlCommand(
                        "SELECT ISNULL(MAX(IdVenta), 0) FROM Venta",
                        conexion);

                    ultimaVenta = Convert.ToInt32(
                        comando.ExecuteScalar());
                }

                List<double> tiempos = new List<double>();

                for (int i = 0; i < 5; i++)
                {
                    try
                    {
                        Stopwatch reloj = Stopwatch.StartNew();

                        foreach (var items in ventas)
                        {
                            repositorio.RegistrarVenta(1, items);
                        }

                        reloj.Stop();

                        // Descartar la primera ejecucion
                        if (i > 0)
                        {
                            tiempos.Add(
                                reloj.Elapsed.TotalMilliseconds);
                        }
                    }
                    finally
                    {
                        // Restaurar fuera del tiempo medido
                        RestaurarVentas(
                            baseDatos, ultimaVenta, stocks);
                    }
                }

                return tiempos.Average();
            }

            // Escenario 7: Ventas transaccionales
            public static void ProbarVentasTransaccionales()
            {
                var repoAdo = new VentaRepositorioAdo();
                var repoEf = new VentaRepositorioEf();
                var repoProductos = new ProductoRepositorioAdo();

                // Seleccionar 300 productos con stock disponible
                var productos = repoProductos.ObtenerTodos()
                    .Where(p => p.Stock >= 1)
                    .OrderBy(p => p.IdProducto)
                    .Take(300)
                    .ToList();

                if (productos.Count < 300)
                {
                    Console.WriteLine("No hay suficientes productos.");
                    return;
                }

                // Guardar el stock original
                var stocks = productos.ToDictionary(
                    p => p.IdProducto, p => p.Stock);

                // Preparar 100 ventas de 3 productos diferentes
                var ventas =
                    new List<List<(int IdProducto, int Cantidad)>>();

                for (int i = 0; i < 100; i++)
                {
                    var items =
                        new List<(int IdProducto, int Cantidad)>();

                    for (int j = 0; j < 3; j++)
                    {
                        items.Add(
                            (productos[i * 3 + j].IdProducto, 1));
                    }

                    ventas.Add(items);
                }

                // Medir ADO.NET
                double tiempoAdo = MedirVentas(
                    repoAdo, "TechStoreDB", ventas, stocks);

                // Medir EF Core
                double tiempoEf = MedirVentas(
                    repoEf, "TechStoreDB_EF", ventas, stocks);

                Console.WriteLine(
                    "\n=== ESCENARIO 7: VENTAS TRANSACCIONALES ===");

                Console.WriteLine("Cantidad de ventas: 100");
                Console.WriteLine("Productos por venta: 3");
                Console.WriteLine("Promedio de 4 ejecuciones\n");

                Console.WriteLine($"ADO.NET: {tiempoAdo:F2} ms");
                Console.WriteLine($"EF Core: {tiempoEf:F2} ms");

                Console.WriteLine("\nTiempo promedio por venta:");

                Console.WriteLine($"ADO.NET: {tiempoAdo / 100:F4} ms");
                Console.WriteLine($"EF Core: {tiempoEf / 100:F4} ms");


                // Guardar resultado para la tabla comparativa
                GuardarResultado(
                    "Ventas transaccionales (100)",
                    tiempoAdo,
                    tiempoEf);
            }
                    public static void ProbarRollback()
        {
            var repoVenta = new VentaRepositorioAdo();
            var repoProducto = new ProductoRepositorioAdo();

            var producto1 = repoProducto.ObtenerPorId(1);
            var producto2 = repoProducto.ObtenerPorId(2);

            if (producto1 == null || producto2 == null ||
                producto1.Stock < 1)
            {
                Console.WriteLine("Productos no disponibles para la prueba.");
                return;
            }

            int stockAntes1 = producto1.Stock;
            int stockAntes2 = producto2.Stock;

            Console.WriteLine("=== PRUEBA DE ROLLBACK ADO.NET ===");

            Console.WriteLine("\nStock antes de la transaccion:");
            Console.WriteLine($"Producto 1: {stockAntes1}");
            Console.WriteLine($"Producto 2: {stockAntes2}");

            var items = new List<(int IdProducto, int Cantidad)>
            {
                (1, 1),
                (2, stockAntes2 + 100)
            };

            try
            {
                Console.WriteLine("\nIntentando registrar venta...");

                repoVenta.RegistrarVenta(1, items);

                Console.WriteLine("ERROR: La venta no debio completarse.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError provocado: {ex.Message}");
            }

            int stockDespues1 = repoProducto.ObtenerPorId(1)!.Stock;
            int stockDespues2 = repoProducto.ObtenerPorId(2)!.Stock;

            Console.WriteLine("\nStock despues de la transaccion:");
            Console.WriteLine($"Producto 1: {stockDespues1}");
            Console.WriteLine($"Producto 2: {stockDespues2}");

            if (stockAntes1 == stockDespues1 &&
                stockAntes2 == stockDespues2)
            {
                Console.WriteLine("\nStock original conservado.");
            }
            else
            {
                Console.WriteLine("\nERROR: El stock fue modificado.");
            }
        }
        // Ejecutar todos los escenarios de rendimiento
        public static void EjecutarTodas()
        {
            // Limpiar los resultados de ejecuciones anteriores
            resultados.Clear();

            Console.WriteLine("====================================");
            Console.WriteLine("   TECHSTORE - PRUEBAS DE RENDIMIENTO");
            Console.WriteLine("====================================");

            ProbarLectura();
            ProbarBusquedaPorId();
            ProbarBusquedaConFiltros();
            ProbarInserciones();
            ProbarActualizacionMasiva();
            ProbarReporteVentas();
            ProbarVentasTransaccionales();

            // Mostrar la tabla comparativa final
            MostrarTablaComparativa();

            Console.WriteLine("\n====================================");
            Console.WriteLine("PRUEBAS FINALIZADAS CORRECTAMENTE");
            Console.WriteLine("====================================");
        }
}