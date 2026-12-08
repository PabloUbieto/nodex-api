// CATEGORY DTO (DTO DE SALIDA DE CATEGORÍA)
// Datos que devuelve la API

namespace NodexApi.DTOs;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Active { get; set; }
}