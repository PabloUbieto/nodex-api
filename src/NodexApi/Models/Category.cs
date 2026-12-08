using System.ComponentModel.DataAnnotations;

// CATEGORY (CATEGORÍA)
// Grupo al que pertenece un producto (ej: Ropa, Tecnología)

namespace NodexApi.Models;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description  { get; set; }

    public bool Active  { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}