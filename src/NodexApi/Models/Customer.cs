using System.ComponentModel.DataAnnotations;

// CUSTOMER (CLIENTE)
// Personas que compran en la tienda. Su email no se puede repetir

namespace NodexApi.Models;

public class Customer
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    public DateTime RegisteredDate { get; set; } = DateTime.Now;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}