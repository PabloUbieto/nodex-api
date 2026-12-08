// SALES SUMMARY DTO (DTO DE RESUMEN DE VENTAS)
// Resumen general de los pedidos de la tienda

namespace NodexApi.DTOs;

public class SalesSummaryDto
{
    public int TotalOrders { get; set; }
    public int TotalUnitsSold { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AverageOrderValue { get; set; }
}