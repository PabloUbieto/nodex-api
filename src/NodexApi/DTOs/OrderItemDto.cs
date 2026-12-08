// ORDER ITEM DTO (DTO DE SALIDA DE LÍNEA DE PEDIDO)
// Línea de pedido que la API devuelve, con el subtotal calculado

namespace NodexApi.DTOs;

public class OrderItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}