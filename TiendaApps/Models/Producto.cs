// Carpeta: Models   |   Archivo: Producto.cs
using System.ComponentModel.DataAnnotations;

namespace TiendaApps.Models;

public class Producto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Seleccione una categoría.")]
    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }

    public string CategoriaNombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Required]
    [Range(0.01, 99999.99, ErrorMessage = "El precio debe ser mayor a 0.")]
    [Display(Name = "Precio (S/)")]
    public decimal Precio { get; set; }

    [Range(0, 99999)]
    [Display(Name = "Stock")]
    public int Stock { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}