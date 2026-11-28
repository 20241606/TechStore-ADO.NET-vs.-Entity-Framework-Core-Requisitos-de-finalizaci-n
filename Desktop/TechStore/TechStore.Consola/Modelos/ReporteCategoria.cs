public class ReporteCategoria
{
    // Nombre de la categoria
    public string Categoria { get; set; } = "";

    // Cantidad total de productos vendidos
    public int UnidadesVendidas { get; set; }

    // Monto total vendido por categoria
    public decimal TotalVendido { get; set; }
}