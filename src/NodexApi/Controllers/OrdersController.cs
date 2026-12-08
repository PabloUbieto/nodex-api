using Microsoft.AspNetCore.Mvc;
using NodexApi.DTOs;
using NodexApi.Services.Interfaces;

// ORDERS CONTROLLER (CONTROLADOR DE PEDIDOS)
// Recibe las peticiones HTTP de /api/orders y devuelve la respuesta con su código de estado

namespace NodexApi.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    //GET /api/orders
    [HttpGet]
    public ActionResult<IEnumerable<OrderDto>> GetAll()
    {
        return Ok(_service.GetAll());
    }

    //GET /api/customers/{customerId}/orders
    [HttpGet("~/api/customers/{customerId}/orders")]
    public ActionResult<IEnumerable<OrderDto>> GetByCustomer(int customerId)
    {
        try
        {
            return Ok(_service.GetByCustomer(customerId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    //GET /api/orders/{id}
    [HttpGet("{id}")]
    public ActionResult<OrderDto> GetById(int id)
    {
        try
        {
            return Ok(_service.GetById(id));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    //POST /api/orders
    [HttpPost]
    public ActionResult<OrderDto> Create(OrderRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var created = _service.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    //PUT /api/orders/{id}
    [HttpPut("{id}")]
    public ActionResult<OrderDto> Update(int id, OrderRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            return Ok(_service.Update(id, request));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    //DELETE /api/orders/{id}
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        try
        {
            _service.Delete(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}