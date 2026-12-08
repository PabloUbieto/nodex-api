using System.ComponentModel.DataAnnotations;

// ORDER ITEM REQUEST DTO (DTO DE ENTRADA DE LÍNEA DE PEDIDO)
// Producto y cantidad que se envían dentro de un pedido

namespace NodexApi.DTOs;

public class OrderItemRequestDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El producto es obligatorio.")]
    public int ProductId { get; set; }

    [Range(1, 1000, ErrorMessage = "La cantidad debe estar entre 1 y 1000.")]
    public int Quantity { get; set; }
}