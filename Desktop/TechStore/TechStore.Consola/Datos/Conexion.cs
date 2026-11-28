using Microsoft.Data.SqlClient;

public class Conexion
{
    // Cadena de conexion con SQL Server
    private static string cadenaConexion =
        "Server=localhost;Database=TechStoreDB;Trusted_Connection=True;TrustServerCertificate=True;";

    // Metodo que devuelve una conexion a la base de datos
    public static SqlConnection ObtenerConexion()
    {
        return new SqlConnection(cadenaConexion);
    }
}