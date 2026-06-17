// Carpeta: Database   |   Archivo: Conexion.cs
using System.Data.SqlClient;

namespace TiendaApps.Database;

public class Conexion
{
    private readonly string _cadena;

    public Conexion(IConfiguration config)
        => _cadena = config.GetConnectionString("TiendaDB")
           ?? throw new InvalidOperationException("Cadena 'TiendaDB' no encontrada.");

    public SqlConnection Abrir()
    {
        var con = new SqlConnection(_cadena);
        con.Open();
        return con;
    }
}