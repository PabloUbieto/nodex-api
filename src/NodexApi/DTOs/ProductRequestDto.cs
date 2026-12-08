using System.ComponentModel.DataAnnotations;

// PRODUCT REQUEST DTO (DTO DE ENTRADA DE PRODUCTO)
// Datos que recibe la API al crear o actualizar un producto, con la validación

namespace NodexApi.DTOs;

public class ProductRequestDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "La descripción no puede superar los 1000 caracteres.")]
    public string? Description { get; set; }

    [Range(0.01, 100000, ErrorMessage = "El precio debe estar entre 0,01 y 100000.")]
    public decimal Price { get; set; }

    [Range(0, 100000, ErrorMessage = "El stock debe estar entre 0 y 100000.")]
    public int Stock { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debes indicar una categoría válida.")]
    public int CategoryId { get; set; }
}