using NodexApi.Models;

// CATEGORY REPOSITORY INTERFACE (INTERFAZ DEL REPOSITORIO DE CATEGORÍAS)
// Lista las operaciones disponibles sobre las categorías

namespace NodexApi.Data.Interfaces;

public interface ICategoryRepository
{
    void AddCategory(Category category);
    IEnumerable<Category> GetAllCategories();
    Category? GetCategory(int id);
    void UpdateCategory(Category category);
    void DeleteCategory(int id);
    bool HasProducts(int categoryId);
    void SaveChanges();
}