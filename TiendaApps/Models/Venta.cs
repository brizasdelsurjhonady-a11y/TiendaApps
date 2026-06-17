// Carpeta: Models   |   Archivo: Venta.cs
using System.ComponentModel.DataAnnotations;

namespace TiendaApps.Models;

public class Venta
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Seleccione un producto.")]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    public string ProductoNombre { get; set; } = string.Empty;

    [Required]
    [Range(1, 9999, ErrorMessage = "La cantidad debe ser al menos 1.")]
    [Display(Name = "Cantidad")]
    public int Cantidad { get; set; } = 1;

    [Display(Name = "Precio unitario")]
    public decimal PrecioUnitario { get; set; }

    [Display(Name = "Total")]
    public decimal Total { get; set; }

    [StringLength(150)]
    [Display(Name = "Cliente")]
    public string Cliente { get; set; } = "Consumidor Final";

    [Display(Name = "Fecha")]
    public DateTime FechaVenta { get; set; }
}