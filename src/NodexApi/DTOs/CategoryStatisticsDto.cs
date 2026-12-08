// CATEGORY STATISTICS DTO (DTO DE ESTADÍSTICAS POR CATEGORÍA)
// Resumen de los productos de cada categoría

namespace NodexApi.DTOs;

public class CategoryStatisticsDto
{
    public string CategoryName { get; set; } = string.Empty;
    public int ProductCount { get; set; }
    public int TotalStock { get; set; }
    public decimal AveragePrice { get; set; }
}