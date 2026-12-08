using NodexApi.Data.Interfaces;
using NodexApi.DTOs;
using NodexApi.Models;
using NodexApi.Services.Interfaces;

// CATEGORY SERVICE (SERVICIO DE CATEGORÍAS)
// Aplica las reglas de negocio de las categorías y usa el repositorio para guardar

namespace NodexApi.Services.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<CategoryDto> GetAll()
    {
        return _repository.GetAllCategories().Select(ToDto);
    }

    public CategoryDto GetById(int id)
    {
        var category = _repository.GetCategory(id)
            ?? throw new KeyNotFoundException($"La categoría {id} no existe.");
        return ToDto(category);
    }

    public CategoryDto Create(CategoryRequestDto request)
    {
        var category = new Category
        {
            Name = request.Name,
            Description = request.Description,
            Active = request.Active
        };
        _repository.AddCategory(category);
        return ToDto(category);
    }

    public CategoryDto Update(int id, CategoryRequestDto request)
    {
        var category = _repository.GetCategory(id)
            ?? throw new KeyNotFoundException($"La categoría {id} no existe.");

        category.Name = request.Name;
        category.Description = request.Description;
        category.Active = request.Active;
        _repository.UpdateCategory(category);
        return ToDto(category);
    }

    public void Delete(int id)
    {
        if (_repository.GetCategory(id) == null)
        {
            throw new KeyNotFoundException($"La categoría {id} no existe.");
        }
        if (_repository.HasProducts(id))
        {
            throw new InvalidOperationException("No se puede borrar una categoría que tiene productos.");
        }
        _repository.DeleteCategory(id);
    }

    private static CategoryDto ToDto(Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            Active = category.Active
        };
    }
}