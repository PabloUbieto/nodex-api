using NodexApi.Models;

// PRODUCT REPOSITORY INTERFACE (INTERFAZ DEL REPOSITORIO DE PRODUCTOS)
// Lista las operaciones disponibles sobre los productos

namespace NodexApi.Data.Interfaces;

public interface IProductRepository
{
    void AddProduct(Product product);
    IEnumerable<Product> GetAllProducts();
    Product? GetProduct(int id);
    void UpdateProduct(Product product);
    void DeleteProduct(int id);
    bool HasOrderItems(int productId);
    void SaveChanges();
}