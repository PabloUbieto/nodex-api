using System.ComponentModel.DataAnnotations;

// ORDER REQUEST DTO (DTO DE ENTRADA DE PEDIDO)
// Lo que recibe la API al crear o actualizar un pedido, con sus líneas

namespace NodexApi.DTOs;

public class OrderRequestDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El cliente es obligatorio.")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [StringLength(20, ErrorMessage = "El estado no puede superar los 20 caracteres.")]
    public string Status { get; set; } = "Pending";

    public List<OrderItemRequestDto> Items { get; set; } = new();
}