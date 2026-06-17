// Carpeta: DAL   |   Archivo: ProductoDAL.cs
using System.Data.SqlClient;
using TiendaApps.Database;
using TiendaApps.Models;
using TiendaApps.Database;

namespace TiendaApps.DAL;

public class ProductoDAL(Conexion db)
{
    private const string SQL = @"
        SELECT p.Id, p.CategoriaId, c.Nombre AS Cat, p.Nombre,
               p.Descripcion, p.Precio, p.Stock, p.Activo
        FROM   Productos p
        INNER JOIN Categorias c ON c.Id = p.CategoriaId";

    public List<Producto> ObtenerTodos()
    {
        var lista = new List<Producto>();
        using var con = db.Abrir();
        using var cmd = new SqlCommand(SQL + " ORDER BY p.Nombre", con);
        using var dr = cmd.ExecuteReader();
        while (dr.Read()) lista.Add(Mapear(dr));
        return lista;
    }

    public List<Producto> Buscar(string texto)
    {
        var lista = new List<Producto>();
        using var con = db.Abrir();
        using var cmd = new SqlCommand(
            SQL + " WHERE p.Nombre LIKE @Q OR c.Nombre LIKE @Q ORDER BY p.Nombre", con);
        cmd.Parameters.AddWithValue("@Q", $"%{texto}%");
        using var dr = cmd.ExecuteReader();
        while (dr.Read()) lista.Add(Mapear(dr));
        return lista;
    }

    public Producto? ObtenerPorId(int id)
    {
        using var con = db.Abrir();
        using var cmd = new SqlCommand(SQL + " WHERE p.Id = @Id", con);
        cmd.Parameters.AddWithValue("@Id", id);
        using var dr = cmd.ExecuteReader();
        return dr.Read() ? Mapear(dr) : null;
    }

    public void Insertar(Producto p)
    {
        using var con = db.Abrir();
        using var cmd = new SqlCommand(@"
            INSERT INTO Productos (CategoriaId, Nombre, Descripcion, Precio, Stock, Activo)
            VALUES (@CatId, @Nombre, @Desc, @Precio, @Stock, @Activo)", con);
        AgregarParams(cmd, p);
        cmd.ExecuteNonQuery();
    }

    public void Actualizar(Producto p)
    {
        using var con = db.Abrir();
        using var cmd = new SqlCommand(@"
            UPDATE Productos
            SET CategoriaId = @CatId, Nombre = @Nombre, Descripcion = @Desc,
                Precio = @Precio, Stock = @Stock, Activo = @Activo
            WHERE Id = @Id", con);
        cmd.Parameters.AddWithValue("@Id", p.Id);
        AgregarParams(cmd, p);
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int id)
    {
        using var con = db.Abrir();
        using var cmd = new SqlCommand("DELETE FROM Productos WHERE Id = @Id", con);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    public bool DescontarStock(int productoId, int cantidad, SqlConnection con, SqlTransaction tx)
    {
        using var cmd = new SqlCommand(@"
            UPDATE Productos SET Stock = Stock - @Cant
            WHERE Id = @Id AND Stock >= @Cant", con, tx);
        cmd.Parameters.AddWithValue("@Id", productoId);
        cmd.Parameters.AddWithValue("@Cant", cantidad);
        return cmd.ExecuteNonQuery() > 0;
    }

    private static void AgregarParams(SqlCommand cmd, Producto p)
    {
        cmd.Parameters.AddWithValue("@CatId", p.CategoriaId);
        cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
        cmd.Parameters.AddWithValue("@Desc", (object?)p.Descripcion ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Precio", p.Precio);
        cmd.Parameters.AddWithValue("@Stock", p.Stock);
        cmd.Parameters.AddWithValue("@Activo", p.Activo);
    }

    private static Producto Mapear(SqlDataReader dr) => new()
    {
        Id = dr.GetInt32(0),
        CategoriaId = dr.GetInt32(1),
        CategoriaNombre = dr.GetString(2),
        Nombre = dr.GetString(3),
        Descripcion = dr.IsDBNull(4) ? null : dr.GetString(4),
        Precio = dr.GetDecimal(5),
        Stock = dr.GetInt32(6),
        Activo = dr.GetBoolean(7)
    };
}