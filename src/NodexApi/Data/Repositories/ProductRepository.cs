using Microsoft.EntityFrameworkCore;
using NodexApi.Data.Interfaces;
using NodexApi.Models;

// PRODUCT REPOSITORY (REPOSITORIO DE PRODUCTOS)
// Lee y guarda los productos en la base de datos

namespace NodexApi.Data.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public void AddProduct(Product product)
    {
        _context.Products.Add(product);
        SaveChanges();
    }

    public IEnumerable<Product> GetAllProducts()
    {
        return _context.Products.Include(p => p.Category).ToList();
    }

    public Product? GetProduct(int id)
    {
        return _context.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
    }

    public void UpdateProduct(Product product)
    {
        _context.Products.Update(product);
        SaveChanges();
    }

    public void DeleteProduct(int id)
    {
        var product = _context.Products.Find(id);
        if (product != null)
        {
            _context.Products.Remove(product);
        }
        SaveChanges();
    }

    public bool HasOrderItems(int productId)
    {
        return _context.OrderItems.Any(i => i.ProductId == productId);
    }

    public void SaveChanges()
    {
        _context.SaveChanges();
    }
}