using System.ComponentModel.DataAnnotations;

// CUSTOMER REQUEST DTO (DTO DE ENTRADA DE CLIENTE)
// Lo que recibe la API al crear o actualizar un cliente, con la validación

namespace NodexApi.DTOs;

public class CustomerRequestDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El email no tiene un formato válido.")]
    [StringLength(150, ErrorMessage = "El email no puede superar los 150 caracteres.")]
    public string Email { get; set; } = string.Empty;
}