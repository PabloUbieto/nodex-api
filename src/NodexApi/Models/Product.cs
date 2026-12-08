using System.ComponentModel.DataAnnotations;

// PRODUCT (PRODUCTO)
// Artículos que se venden en la tienda, con su precio y stock

namespace NodexApi.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    public int Stock { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}