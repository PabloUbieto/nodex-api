using NodexApi.DTOs;

// PRODUCT SERVICE INTERFACE (INTERFAZ DEL SERVICIO DE PRODUCTOS)
// Lista las operaciones de negocio disponibles sobre los productos

namespace NodexApi.Services.Interfaces;

public interface IProductService
{
    IEnumerable<ProductDto> GetAll(string? name, decimal? minPrice, decimal? maxPrice, int? categoryId, string? sortBy, bool descending);
    IEnumerable<ProductDto> GetByCategory(int categoryId);
    ProductDto GetById(int id);
    ProductDto Create(ProductRequestDto request);
    ProductDto Update(int id, ProductRequestDto request);
    void Delete(int id);
}