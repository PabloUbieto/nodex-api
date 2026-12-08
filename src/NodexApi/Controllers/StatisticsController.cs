using Microsoft.AspNetCore.Mvc;
using NodexApi.DTOs;
using NodexApi.Services.Interfaces;

// STATISTICS CONTROLLER (CONTROLADOR DE ESTADÍSTICAS)
// Recibe las peticiones HTTP de /api/statistics y devuelve las estadísticas

namespace NodexApi.Controllers;

[ApiController]
[Route("api/statistics")]
public class StatisticsController : ControllerBase
{
    private readonly IStatisticsService _service;

    public StatisticsController(IStatisticsService service)
    {
        _service = service;
    }

    //GET /api/statistics/products-by-category
    [HttpGet("products-by-category")]
    public ActionResult<IEnumerable<CategoryStatisticsDto>> GetProductsByCategory()
    {
        return Ok(_service.GetProductsByCategory());
    }

    //GET /api/statistics/sales-summary
    [HttpGet("sales-summary")]
    public ActionResult<SalesSummaryDto> GetSalesSummary()
    {
        return Ok(_service.GetSalesSummary());
    }
}