using NodexApi.Data.Interfaces;
using NodexApi.Models;

// CUSTOMER REPOSITORY (REPOSITORIO DE CLIENTES)
// Lee y guarda los clientes en la base de datos

namespace NodexApi.Data.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _context;

    public CustomerRepository(AppDbContext context)
    {
        _context = context;
    }

    public void AddCustomer(Customer customer)
    {
        _context.Customers.Add(customer);
        SaveChanges();
    }

    public IEnumerable<Customer> GetAllCustomers()
    {
        return _context.Customers.ToList();
    }

    public Customer? GetCustomer(int id)
    {
        return _context.Customers.Find(id);
    }

    public Customer? GetCustomerByEmail(string email)
    {
        return _context.Customers.FirstOrDefault(c => c.Email == email);
    }

    public void UpdateCustomer(Customer customer)
    {
        _context.Customers.Update(customer);
        SaveChanges();
    }

    public void DeleteCustomer(int id)
    {
        var customer = _context.Customers.Find(id);
        if (customer != null)
        {
            _context.Customers.Remove(customer);
        }
        SaveChanges();
    }

    public bool HasOrders(int customerId)
    {
        return _context.Orders.Any(o => o.CustomerId == customerId);
    }

    public void SaveChanges()
    {
        _context.SaveChanges();
    }
}