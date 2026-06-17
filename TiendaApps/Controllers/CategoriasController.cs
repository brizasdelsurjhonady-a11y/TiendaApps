using Microsoft.AspNetCore.Mvc;
using TiendaApps.DAL;
using TiendaApps.Models;

namespace TiendaApps.Controllers;

public class CategoriasController(CategoriaDAL dal) : Controller
{
    public IActionResult Index() => View(dal.ObtenerTodos());

    public IActionResult Crear() => View(new Categoria());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Crear(Categoria c)
    {
        if (!ModelState.IsValid) return View(c);
        dal.Insertar(c);
        TempData["Ok"] = $"Categoría «{c.Nombre}» creada.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Editar(int id)
    {
        var c = dal.ObtenerPorId(id);
        return c is null ? NotFound() : View(c);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Editar(Categoria c)
    {
        if (!ModelState.IsValid) return View(c);
        dal.Actualizar(c);
        TempData["Ok"] = $"Categoría «{c.Nombre}» actualizada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        try { dal.Eliminar(id); TempData["Ok"] = "Categoría eliminada."; }
        catch { TempData["Error"] = "No se puede eliminar: tiene productos asociados."; }
        return RedirectToAction(nameof(Index));
    }
}