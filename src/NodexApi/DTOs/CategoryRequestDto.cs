using System.ComponentModel.DataAnnotations;

// CATEGORY REQUEST DTO (DTO DE ENTRADA DE CATEGORÍA)
// Datos que recibe la API al crear o actualizar, con la validación

namespace NodexApi.DTOs;

public class CategoryRequestDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
    public string? Description { get; set; }

    public bool Active { get; set; } = true;
}