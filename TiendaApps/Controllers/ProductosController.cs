using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TiendaApps.DAL;
using TiendaApps.Models;

namespace TiendaApps.Controllers;

public class ProductosController(ProductoDAL dal, CategoriaDAL catDal) : Controller
{
    public IActionResult Index(string? q)
    {
        ViewBag.Q = q;
        return View(string.IsNullOrWhiteSpace(q) ? dal.ObtenerTodos() : dal.Buscar(q));
    }

    public IActionResult Crear() { CargarCategorias(); return View(new Producto()); }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Crear(Producto p)
    {
        if (!ModelState.IsValid) { CargarCategorias(); return View(p); }
        dal.Insertar(p);
        TempData["Ok"] = $"Producto «{p.Nombre}» creado.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Editar(int id)
    {
        var p = dal.ObtenerPorId(id);
        if (p is null) return NotFound();
        CargarCategorias(p.CategoriaId);
        return View(p);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Editar(Producto p)
    {
        if (!ModelState.IsValid) { CargarCategorias(p.CategoriaId); return View(p); }
        dal.Actualizar(p);
        TempData["Ok"] = $"Producto «{p.Nombre}» actualizado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        try { dal.Eliminar(id); TempData["Ok"] = "Producto eliminado."; }
        catch { TempData["Error"] = "No se puede eliminar: tiene ventas asociadas."; }
        return RedirectToAction(nameof(Index));
    }

    private void CargarCategorias(int sel = 0)
        => ViewBag.Categorias = new SelectList(catDal.ObtenerTodos(), "Id", "Nombre", sel);
}