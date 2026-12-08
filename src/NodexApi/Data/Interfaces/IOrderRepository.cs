using NodexApi.Models;

// ORDER REPOSITORY INTERFACE (INTERFAZ DEL REPOSITORIO DE PEDIDOS)
// Lista las operaciones disponibles sobre los pedidos

namespace NodexApi.Data.Interfaces;

public interface IOrderRepository
{
    void AddOrder(Order order);
    IEnumerable<Order> GetAllOrders();
    Order? GetOrder(int id);
    void UpdateOrder(Order order);
    void DeleteOrder(int id);
    void SaveChanges();
}