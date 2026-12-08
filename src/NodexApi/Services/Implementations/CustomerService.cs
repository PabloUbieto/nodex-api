using NodexApi.Data.Interfaces;
using NodexApi.DTOs;
using NodexApi.Models;
using NodexApi.Services.Interfaces;

// CUSTOMER SERVICE (SERVICIO DE CLIENTES)
// Comprueba que el email no se repita y que no se borren clientes con pedidos

namespace NodexApi.Services.Implementations;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<CustomerDto> GetAll()
    {
        return _repository.GetAllCustomers().Select(ToDto).ToList();
    }

    public CustomerDto GetById(int id)
    {
        var customer = _repository.GetCustomer(id) ?? throw new KeyNotFoundException($"El cliente {id} no existe.");
        return ToDto(customer);
    }

    public CustomerDto Create(CustomerRequestDto request)
    {
        if (_repository.GetCustomerByEmail(request.Email) != null)
        {
            throw new InvalidOperationException("Ya existe un cliente con ese email.");
        }

        var customer = new Customer
        {
            Name = request.Name,
            Email = request.Email
        };
        _repository.AddCustomer(customer);
        return ToDto(customer);
    }

    public CustomerDto Update(int id, CustomerRequestDto request)
    {
        var customer = _repository.GetCustomer(id) ?? throw new KeyNotFoundException($"El cliente {id} no existe.");

        var sameEmail = _repository.GetCustomerByEmail(request.Email);
        if (sameEmail != null && sameEmail.Id != id)
        {
            throw new InvalidOperationException("Ya existe un cliente con ese email.");
        }

        customer.Name = request.Name;
        customer.Email = request.Email;
        _repository.UpdateCustomer(customer);
        return ToDto(customer);
    }

    public void Delete(int id)
    {
        if (_repository.GetCustomer(id) == null)
        {
            throw new KeyNotFoundException($"El cliente {id} no existe.");
        }
        if (_repository.HasOrders(id))
        {
            throw new InvalidOperationException("No se puede borrar un cliente que tiene pedidos.");
        }
        _repository.DeleteCustomer(id);
    }

    private static CustomerDto ToDto(Customer customer)
    {
        return new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email
        };
    }
}