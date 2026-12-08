using NodexApi.Data.Interfaces;
using NodexApi.DTOs;
using NodexApi.Models;
using NodexApi.Services.Interfaces;

// ORDER SERVICE (SERVICIO DE PEDIDOS)
// Comprueba que el cliente y los productos existan y calcula precios y total

namespace NodexApi.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;

    public OrderService(IOrderRepository orderRepository, ICustomerRepository customerRepository, IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _productRepository = productRepository;
    }

    public IEnumerable<OrderDto> GetAll()
    {
        return _orderRepository.GetAllOrders().Select(ToDto).ToList();
    }

    public IEnumerable<OrderDto> GetByCustomer(int customerId)
    {
        if (_customerRepository.GetCustomer(customerId) == null)
        {
            throw new KeyNotFoundException($"El cliente {customerId} no existe.");
        }
        return _orderRepository.GetAllOrders().Where(o => o.CustomerId == customerId).Select(ToDto).ToList();
    }

    public OrderDto GetById(int id)
    {
        var order = _orderRepository.GetOrder(id) ?? throw new KeyNotFoundException($"El pedido {id} no existe.");
        return ToDto(order);
    }

    public OrderDto Create(OrderRequestDto request)
    {
        CheckCustomerExists(request.CustomerId);

        var order = new Order
        {
            CustomerId = request.CustomerId,
            Status = request.Status,
            OrderDate = DateTime.UtcNow
        };
        FillItems(order, request.Items);

        _orderRepository.AddOrder(order);
        return ToDto(_orderRepository.GetOrder(order.Id)!);
    }

    public OrderDto Update(int id, OrderRequestDto request)
    {
        var order = _orderRepository.GetOrder(id) ?? throw new KeyNotFoundException($"El pedido {id} no existe.");
        CheckCustomerExists(request.CustomerId);

        order.CustomerId = request.CustomerId;
        order.Status = request.Status;
        order.Items.Clear();
        FillItems(order, request.Items);

        _orderRepository.UpdateOrder(order);
        return ToDto(_orderRepository.GetOrder(id)!);
    }

    public void Delete(int id)
    {
        if (_orderRepository.GetOrder(id) == null)
        {
            throw new KeyNotFoundException($"El pedido {id} no existe.");
        }
        _orderRepository.DeleteOrder(id);
    }

    private void CheckCustomerExists(int customerId)
    {
        if (_customerRepository.GetCustomer(customerId) == null)
        {
            throw new ArgumentException($"El cliente {customerId} no existe.");
        }
    }

    private void FillItems(Order order, List<OrderItemRequestDto> items)
    {
        if (items.Count == 0)
        {
            throw new ArgumentException("El pedido debe tener al menos una línea.");
        }

        foreach (var item in items)
        {
            var product = _productRepository.GetProduct(item.ProductId)
                ?? throw new ArgumentException($"El producto {item.ProductId} no existe.");

            order.Items.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });
        }
    }

    private static OrderDto ToDto(Order order)
    {
        var items = order.Items.Select(i => new OrderItemDto
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductName = i.Product?.Name,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            Subtotal = i.Quantity * i.UnitPrice
        }).ToList();

        return new OrderDto
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            Status = order.Status,
            CustomerId = order.CustomerId,
            CustomerName = order.Customer?.Name,
            Items = items,
            Total = items.Sum(i => i.Subtotal)
        };
    }
}