using Microsoft.AspNetCore.Mvc;
using TiendaApps.DAL;

namespace TiendaApps.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosApiController(ProductoDAL prodDal) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll() => Ok(prodDal.ObtenerTodos());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var p = prodDal.ObtenerPorId(id);
        return p is null ? NotFound() : Ok(new { precio = p.Precio, stock = p.Stock });
    }
}