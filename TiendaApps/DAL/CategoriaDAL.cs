// Carpeta: DAL   |   Archivo: CategoriaDAL.cs
using System.Data.SqlClient;
using TiendaApps.Database;
using TiendaApps.Models;
using TiendaApps.Database;

namespace TiendaApps.DAL;

public class CategoriaDAL(Conexion db)
{
    public List<Categoria> ObtenerTodos()
    {
        var lista = new List<Categoria>();
        using var con = db.Abrir();
        using var cmd = new SqlCommand(
            "SELECT Id, Nombre, Descripcion, Activo FROM Categorias ORDER BY Nombre", con);
        using var dr = cmd.ExecuteReader();
        while (dr.Read()) lista.Add(Mapear(dr));
        return lista;
    }

    public Categoria? ObtenerPorId(int id)
    {
        using var con = db.Abrir();
        using var cmd = new SqlCommand(
            "SELECT Id, Nombre, Descripcion, Activo FROM Categorias WHERE Id = @Id", con);
        cmd.Parameters.AddWithValue("@Id", id);
        using var dr = cmd.ExecuteReader();
        return dr.Read() ? Mapear(dr) : null;
    }

    public void Insertar(Categoria c)
    {
        using var con = db.Abrir();
        using var cmd = new SqlCommand(@"
            INSERT INTO Categorias (Nombre, Descripcion, Activo)
            VALUES (@Nombre, @Descripcion, @Activo)", con);
        AgregarParams(cmd, c);
        cmd.ExecuteNonQuery();
    }

    public void Actualizar(Categoria c)
    {
        using var con = db.Abrir();
        using var cmd = new SqlCommand(@"
            UPDATE Categorias
            SET Nombre = @Nombre, Descripcion = @Descripcion, Activo = @Activo
            WHERE Id = @Id", con);
        cmd.Parameters.AddWithValue("@Id", c.Id);
        AgregarParams(cmd, c);
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int id)
    {
        using var con = db.Abrir();
        using var cmd = new SqlCommand(
            "DELETE FROM Categorias WHERE Id = @Id", con);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    private static void AgregarParams(SqlCommand cmd, Categoria c)
    {
        cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
        cmd.Parameters.AddWithValue("@Descripcion", (object?)c.Descripcion ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Activo", c.Activo);
    }

    private static Categoria Mapear(SqlDataReader dr) => new()
    {
        Id = dr.GetInt32(0),
        Nombre = dr.GetString(1),
        Descripcion = dr.IsDBNull(2) ? null : dr.GetString(2),
        Activo = dr.GetBoolean(3)
    };
}