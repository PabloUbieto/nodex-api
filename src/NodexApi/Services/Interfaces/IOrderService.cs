using NodexApi.DTOs;

// ORDER SERVICE INTERFACE (INTERFAZ DEL SERVICIO DE PEDIDOS)
// Lista las operaciones de negocio disponibles sobre los pedidos

namespace NodexApi.Services.Interfaces;

public interface IOrderService
{
    IEnumerable<OrderDto> GetAll();
    IEnumerable<OrderDto> GetByCustomer(int customerId);
    OrderDto GetById(int id);
    OrderDto Create(OrderRequestDto request);
    OrderDto Update(int id, OrderRequestDto request);
    void Delete(int id);
}