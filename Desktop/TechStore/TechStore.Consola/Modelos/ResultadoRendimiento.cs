public class ResultadoRendimiento
{
    public string Escenario { get; set; } = "";
    public double TiempoAdo { get; set; }
    public double TiempoEf { get; set; }

    public string Ganador
    {
        get
        {
            if (TiempoAdo < TiempoEf)
                return "ADO.NET";

            if (TiempoEf < TiempoAdo)
                return "EF Core";

            return "Empate";
        }
    }

    public double Diferencia
    {
        get
        {
            return Math.Abs(TiempoAdo - TiempoEf);
        }
    }
}