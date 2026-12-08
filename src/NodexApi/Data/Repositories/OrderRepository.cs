using Microsoft.EntityFrameworkCore;
using NodexApi.Data.Interfaces;
using NodexApi.Models;

// ORDER REPOSITORY (REPOSITORIO DE PEDIDOS)
// Lee y guarda los pedidos, con su cliente y sus líneas, en la base de datos

namespace NodexApi.Data.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public void AddOrder(Order order)
    {
        _context.Orders.Add(order);
        SaveChanges();
    }

    public IEnumerable<Order> GetAllOrders()
    {
        return _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .ToList();
    }

    public Order? GetOrder(int id)
    {
        return _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefault(o => o.Id == id);
    }

    public void UpdateOrder(Order order)
    {
        _context.Orders.Update(order);
        SaveChanges();
    }

    public void DeleteOrder(int id)
    {
        var order = _context.Orders.Find(id);
        if (order != null)
        {
            _context.Orders.Remove(order);
        }
        SaveChanges();
    }

    public void SaveChanges()
    {
        _context.SaveChanges();
    }
}