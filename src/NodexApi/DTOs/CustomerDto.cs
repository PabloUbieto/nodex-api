// CUSTOMER DTO (DTO DE SALIDA DE CLIENTE)
// Datos del cliente que la API devuelve al cliente

namespace NodexApi.DTOs;

public class CustomerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}