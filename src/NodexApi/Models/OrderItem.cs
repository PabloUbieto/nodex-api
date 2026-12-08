using System.ComponentModel.DataAnnotations;

// ORDERITEM (LÍNEA DE PEDIDO)
// Cada línea de pedido: qué producto, cuántas unidades y a qué precio 

namespace NodexApi.Models;

public class OrderItem
{
    public int Id { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; }

    [Range(0.01, 100000)]
    public decimal UnitPrice { get; set; }

    public int OrderId { get; set; }

    public Order? Order { get; set; }

    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    public Product? Product { get; set; }
}