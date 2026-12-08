using System.ComponentModel.DataAnnotations;

// ORDER (PEDIDO)
// Pedidos de los clientes. Tienen fecha, estado y varias lineas

namespace NodexApi.Models;

public class Order
{
    public int Id { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.Now;

    [Required, StringLength(20)]
    public string Status { get; set; } = "Pending";

    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}