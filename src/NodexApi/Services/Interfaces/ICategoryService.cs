using NodexApi.DTOs;

// CATEGORY SERVICE INTERFACE (INTERFAZ DEL SERVICIO DE CATEGORÍAS)
// Lista las operaciones de negocio disponibles sobre las categorías

namespace NodexApi.Services.Interfaces;

public interface ICategoryService
{
    IEnumerable<CategoryDto> GetAll();
    CategoryDto GetById(int id);
    CategoryDto Create(CategoryRequestDto request);
    CategoryDto Update(int id, CategoryRequestDto request);
    void Delete(int id);
}