using Microsoft.EntityFrameworkCore;
using TechStore.DatabaseFirst.Datos;

// Configurar la conexion con la base de datos original
var opciones = new DbContextOptionsBuilder<TechStoreContext>();

opciones.UseSqlServer(
    "Server=localhost;" +
    "Database=TechStoreDB;" +
    "Trusted_Connection=True;" +
    "TrustServerCertificate=True;"
);

// Crear el contexto generado por Database First
using var contexto = new TechStoreContext(opciones.Options);

Console.WriteLine("=== PRUEBA DATABASE FIRST ===");

// Contar todos los productos
int total = contexto.Productos.Count();

Console.WriteLine($"Total de productos: {total}");

// Consultar los primeros 5 productos
var productos = contexto.Productos
    .OrderBy(p => p.IdProducto)
    .Take(5)
    .ToList();

Console.WriteLine("\n=== PRIMEROS 5 PRODUCTOS ===");

foreach (var producto in productos)
{
    Console.WriteLine(
        $"{producto.Codigo} | " +
        $"{producto.Nombre} | " +
        $"RD$ {producto.Precio:F2} | " +
        $"Stock: {producto.Stock}"
    );
}