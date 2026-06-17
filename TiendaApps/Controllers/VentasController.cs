using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TiendaApps.DAL;
using TiendaApps.Models;
using TiendaApps.DAL;

namespace TiendaApps.Controllers;

public class VentasController(VentaDAL dal, ProductoDAL prodDal) : Controller
{
    public IActionResult Index()
    {
        var (total, monto) = dal.Resumen();
        ViewBag.TotalVentas = total;
        ViewBag.MontoTotal = monto;
        return View(dal.ObtenerTodos());
    }

    public IActionResult Crear() { CargarProductos(); return View(new Venta { Cliente = "Consumidor Final" }); }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Crear(Venta v)
    {
        var prod = prodDal.ObtenerPorId(v.ProductoId);
        if (prod is null) { ModelState.AddModelError("", "Producto no encontrado."); CargarProductos(); return View(v); }
        v.PrecioUnitario = prod.Precio;
        ModelState.Remove(nameof(v.PrecioUnitario));
        if (!ModelState.IsValid) { CargarProductos(); return View(v); }
        var (ok, msg) = dal.Insertar(v);
        if (ok) { TempData["Ok"] = msg; return RedirectToAction(nameof(Index)); }
        TempData["Error"] = msg; CargarProductos(); return View(v);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        dal.Eliminar(id);
        TempData["Ok"] = "Venta eliminada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Precio(int id)
    {
        var p = prodDal.ObtenerPorId(id);
        return p is null ? NotFound() : Json(new { precio = p.Precio, stock = p.Stock });
    }

    private void CargarProductos()
        => ViewBag.Productos = new SelectList(prodDal.ObtenerTodos(), "Id", "Nombre");
}