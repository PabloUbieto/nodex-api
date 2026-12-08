using NodexApi.Data.Interfaces;
using NodexApi.DTOs;
using NodexApi.Models;
using NodexApi.Services.Interfaces;

// PRODUCT SERVICE (SERVICIO DE PRODUCTOS)
// Filtra y ordena los productos, y comprueba que su categoría exista

namespace NodexApi.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public IEnumerable<ProductDto> GetAll(string? name, decimal? minPrice, decimal? maxPrice, int? categoryId, string? sortBy, bool descending)
    {
        var products = _productRepository.GetAllProducts();

        if (!string.IsNullOrWhiteSpace(name))
        {
            products = products.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        }

        if (minPrice.HasValue)
        {
            products = products.Where(p => p.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            products = products.Where(p => p.Price <= maxPrice.Value);
        }

        if (categoryId.HasValue)
        {
            products = products.Where(p => p.CategoryId == categoryId.Value);
        }

        var order = sortBy?.ToLower();

        if (order == "name")
        {
            products = products.OrderBy(p => p.Name);
        }
        else if (order == "price")
        {
            products = products.OrderBy(p => p.Price);
        }
        else if (order == "stock")
        {
            products = products.OrderBy(p => p.Stock);
        }
        else
        {
            products = products.OrderBy(p => p.Id);
        }

        if (descending)
        {
            products = products.Reverse();
        }

        return products.Select(ToDto).ToList();
    }

    public IEnumerable<ProductDto> GetByCategory(int categoryId)
    {
        if (_categoryRepository.GetCategory(categoryId) == null)
        {
            throw new KeyNotFoundException($"La categoría {categoryId} no existe.");
        }
        return _productRepository.GetAllProducts()
            .Where(p => p.CategoryId == categoryId)
            .Select(ToDto)
            .ToList();
    }

    public ProductDto GetById(int id)
    {
        var product = _productRepository.GetProduct(id) ?? throw new KeyNotFoundException($"El producto {id} no existe.");
        return ToDto(product);
    }

    public ProductDto Create(ProductRequestDto request)
    {
        CheckCategoryExists(request.CategoryId);

        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            CategoryId = request.CategoryId
        };
        _productRepository.AddProduct(product);
        return ToDto(_productRepository.GetProduct(product.Id)!);
    }

    public ProductDto Update(int id, ProductRequestDto request)
    {
        var product = _productRepository.GetProduct(id) ?? throw new KeyNotFoundException($"El producto {id} no existe.");
        CheckCategoryExists(request.CategoryId);

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.CategoryId = request.CategoryId;
        _productRepository.UpdateProduct(product);
        return ToDto(_productRepository.GetProduct(id)!);
    }

    public void Delete(int id)
    {
        if (_productRepository.GetProduct(id) == null)
        {
            throw new KeyNotFoundException($"El producto {id} no existe.");
        }
        if (_productRepository.HasOrderItems(id))
        {
            throw new InvalidOperationException("No se puede borrar un producto que está en pedidos.");
        }
        _productRepository.DeleteProduct(id);
    }

    private void CheckCategoryExists(int categoryId)
    {
        if (_categoryRepository.GetCategory(categoryId) == null)
        {
            throw new ArgumentException($"La categoría {categoryId} no existe.");
        }
    }

    private static ProductDto ToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name
        };
    }
}