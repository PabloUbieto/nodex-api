using NodexApi.Models;

// ORDER ITEM REPOSITORY INTERFACE (INTERFAZ DEL REPOSITORIO DE LÍNEAS DE PEDIDO)
// Lista las operaciones disponibles sobre las líneas de pedido

namespace NodexApi.Data.Interfaces;

public interface IOrderItemRepository
{
    void AddOrderItem(OrderItem item);
    IEnumerable<OrderItem> GetAllOrderItems();
    OrderItem? GetOrderItem(int id);
    void UpdateOrderItem(OrderItem item);
    void DeleteOrderItem(int id);
    void SaveChanges();
}