using Microsoft.AspNetCore.Mvc;
using TiendaApps.DAL;


namespace TiendaApps    .Controllers;

public class HomeController(ProductoDAL prodDal, VentaDAL ventaDal) : Controller
{
    public IActionResult Index()
    {
        var productos = prodDal.ObtenerTodos();
        var (totalV, montoV) = ventaDal.Resumen();
        ViewBag.TotalProductos = productos.Count;
        ViewBag.TotalVentas = totalV;
        ViewBag.MontoVentas = montoV;
        ViewBag.StockBajo = productos.Count(p => p.Stock < 5);
        return View();
    }
}