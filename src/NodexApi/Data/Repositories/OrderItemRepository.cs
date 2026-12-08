using Microsoft.EntityFrameworkCore;
using NodexApi.Data.Interfaces;
using NodexApi.Models;

// ORDER ITEM REPOSITORY (REPOSITORIO DE LÍNEAS DE PEDIDO)
// Lee y guarda las líneas de pedido en la base de datos

namespace NodexApi.Data.Repositories;

public class OrderItemRepository : IOrderItemRepository
{
    private readonly AppDbContext _context;

    public OrderItemRepository(AppDbContext context)
    {
        _context = context;
    }

    public void AddOrderItem(OrderItem item)
    {
        _context.OrderItems.Add(item);
        SaveChanges();
    }

    public IEnumerable<OrderItem> GetAllOrderItems()
    {
        return _context.OrderItems.Include(i => i.Product).ToList();
    }

    public OrderItem? GetOrderItem(int id)
    {
        return _context.OrderItems.Include(i => i.Product).FirstOrDefault(i => i.Id == id);
    }

    public void UpdateOrderItem(OrderItem item)
    {
        _context.OrderItems.Update(item);
        SaveChanges();
    }

    public void DeleteOrderItem(int id)
    {
        var item = _context.OrderItems.Find(id);
        if (item != null)
        {
            _context.OrderItems.Remove(item);
        }
        SaveChanges();
    }

    public void SaveChanges()
    {
        _context.SaveChanges();
    }
}