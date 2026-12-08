using NodexApi.Data.Interfaces;
using NodexApi.Models;

// CATEGORY REPOSITORY (REPOSITORIO DE CATEGORÍAS)
// Lee y guarda las categorías en la base de datos

namespace NodexApi.Data.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public void AddCategory(Category category)
    {
        _context.Categories.Add(category);
        SaveChanges();
    }

    public IEnumerable<Category> GetAllCategories()
    {
        return _context.Categories.ToList();
    }

    public Category? GetCategory(int id)
    {
        return _context.Categories.Find(id);
    }

    public void UpdateCategory(Category category)
    {
        _context.Categories.Update(category);
        SaveChanges();
    }

    public void DeleteCategory(int id)
    {
        var category = _context.Categories.Find(id);
        if (category != null)
        {
            _context.Categories.Remove(category);
        }
        SaveChanges();
    }

    public bool HasProducts(int categoryId)
    {
        return _context.Products.Any(p => p.CategoryId == categoryId);
    }

    public void SaveChanges()
    {
        _context.SaveChanges();
    }
}