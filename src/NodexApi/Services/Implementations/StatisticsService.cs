using NodexApi.Data.Interfaces;
using NodexApi.DTOs;
using NodexApi.Services.Interfaces;

// STATISTICS SERVICE (SERVICIO DE ESTADÍSTICAS)
// Calcula estadísticas a partir de los productos y los pedidos guardados

namespace NodexApi.Services.Implementations;

public class StatisticsService : IStatisticsService
{
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;

    public StatisticsService(IProductRepository productRepository, IOrderRepository orderRepository)
    {
        _productRepository = productRepository;
        _orderRepository = orderRepository;
    }

    public IEnumerable<CategoryStatisticsDto> GetProductsByCategory()
    {
        return _productRepository.GetAllProducts()
            .GroupBy(p => p.Category?.Name ?? "Sin categoría")
            .Select(g => new CategoryStatisticsDto
            {
                CategoryName = g.Key,
                ProductCount = g.Count(),
                TotalStock = g.Sum(p => p.Stock),
                AveragePrice = Math.Round(g.Average(p => p.Price), 2)
            })
            .OrderBy(c => c.CategoryName)
            .ToList();
    }

    public SalesSummaryDto GetSalesSummary()
    {
        var orders = _orderRepository.GetAllOrders().ToList();
        var items = orders.SelectMany(o => o.Items).ToList();
        var revenue = items.Sum(i => i.Quantity * i.UnitPrice);

        return new SalesSummaryDto
        {
            TotalOrders = orders.Count,
            TotalUnitsSold = items.Sum(i => i.Quantity),
            TotalRevenue = revenue,
            AverageOrderValue = orders.Count == 0 ? 0 : Math.Round(revenue / orders.Count, 2)
        };
    }
}