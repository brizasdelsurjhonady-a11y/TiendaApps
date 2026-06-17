// Carpeta: DAL   |   Archivo: VentaDAL.cs
using System.Data.SqlClient;
using TiendaApps.Database;
using TiendaApps.Models;
using TiendaApps.Database;

namespace TiendaApps.DAL;

public class VentaDAL(Conexion db, ProductoDAL prodDal)
{
    public List<Venta> ObtenerTodos()
    {
        var lista = new List<Venta>();
        using var con = db.Abrir();
        using var cmd = new SqlCommand(@"
            SELECT v.Id, v.ProductoId, p.Nombre, v.Cantidad,
                   v.PrecioUnitario, v.Total, v.Cliente, v.FechaVenta
            FROM   Ventas v
            INNER JOIN Productos p ON p.Id = v.ProductoId
            ORDER  BY v.FechaVenta DESC", con);
        using var dr = cmd.ExecuteReader();
        while (dr.Read()) lista.Add(Mapear(dr));
        return lista;
    }

    public (bool Ok, string Mensaje) Insertar(Venta v)
    {
        using var con = db.Abrir();
        using var tx = con.BeginTransaction();
        try
        {
            if (!prodDal.DescontarStock(v.ProductoId, v.Cantidad, con, tx))
            {
                tx.Rollback();
                return (false, "Stock insuficiente para completar la venta.");
            }
            using var cmd = new SqlCommand(@"
                INSERT INTO Ventas (ProductoId, Cantidad, PrecioUnitario, Cliente)
                VALUES (@ProdId, @Cant, @Precio, @Cliente)", con, tx);
            cmd.Parameters.AddWithValue("@ProdId", v.ProductoId);
            cmd.Parameters.AddWithValue("@Cant", v.Cantidad);
            cmd.Parameters.AddWithValue("@Precio", v.PrecioUnitario);
            cmd.Parameters.AddWithValue("@Cliente", v.Cliente);
            cmd.ExecuteNonQuery();
            tx.Commit();
            return (true, "Venta registrada correctamente.");
        }
        catch (Exception ex)
        {
            tx.Rollback();
            return (false, $"Error: {ex.Message}");
        }
    }

    public void Eliminar(int id)
    {
        using var con = db.Abrir();
        using var cmd = new SqlCommand("DELETE FROM Ventas WHERE Id = @Id", con);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    public (int TotalVentas, decimal MontoTotal) Resumen()
    {
        using var con = db.Abrir();
        using var cmd = new SqlCommand(
            "SELECT COUNT(*), ISNULL(SUM(Total), 0) FROM Ventas", con);
        using var dr = cmd.ExecuteReader();
        if (dr.Read()) return (dr.GetInt32(0), dr.GetDecimal(1));
        return (0, 0);
    }

    private static Venta Mapear(SqlDataReader dr) => new()
    {
        Id = dr.GetInt32(0),
        ProductoId = dr.GetInt32(1),
        ProductoNombre = dr.GetString(2),
        Cantidad = dr.GetInt32(3),
        PrecioUnitario = dr.GetDecimal(4),
        Total = dr.GetDecimal(5),
        Cliente = dr.GetString(6),
        FechaVenta = dr.GetDateTime(7)
    };
}