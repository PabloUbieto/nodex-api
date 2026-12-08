using NodexApi.DTOs;

// CUSTOMER SERVICE INTERFACE (INTERFAZ DEL SERVICIO DE CLIENTES)
// Lista las operaciones de negocio disponibles sobre los clientes

namespace NodexApi.Services.Interfaces;

public interface ICustomerService
{
    IEnumerable<CustomerDto> GetAll();
    CustomerDto GetById(int id);
    CustomerDto Create(CustomerRequestDto request);
    CustomerDto Update(int id, CustomerRequestDto request);
    void Delete(int id);
}