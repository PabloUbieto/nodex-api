// ORDER DTO (DTO DE SALIDA DE PEDIDO)
// Pedido que la API devuelve, con sus líneas y el total calculado

namespace NodexApi.DTOs;

public class OrderDto
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
    public decimal Total { get; set; }
}