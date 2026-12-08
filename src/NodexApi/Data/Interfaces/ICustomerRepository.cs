using NodexApi.Models;

// CUSTOMER REPOSITORY INTERFACE (INTERFAZ DEL REPOSITORIO DE CLIENTES)
// Lista las operaciones disponibles sobre los clientes

namespace NodexApi.Data.Interfaces;

public interface ICustomerRepository
{
    void AddCustomer(Customer customer);
    IEnumerable<Customer> GetAllCustomers();
    Customer? GetCustomer(int id);
    Customer? GetCustomerByEmail(string email);
    void UpdateCustomer(Customer customer);
    void DeleteCustomer(int id);
    bool HasOrders(int customerId);
    void SaveChanges();
}