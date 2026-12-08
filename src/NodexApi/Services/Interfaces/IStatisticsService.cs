using NodexApi.DTOs;

// STATISTICS SERVICE INTERFACE (INTERFAZ DEL SERVICIO DE ESTADÍSTICAS)
// Lista las estadisticas disponibles

namespace NodexApi.Services.Interfaces;

public interface IStatisticsService
{
    IEnumerable<CategoryStatisticsDto> GetProductsByCategory();
    SalesSummaryDto GetSalesSummary();
}