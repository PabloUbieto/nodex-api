using Microsoft.AspNetCore.Mvc;
using NodexApi.DTOs;
using NodexApi.Services.Interfaces;

// CUSTOMERS CONTROLLER (CONTROLADOR DE CLIENTES)
// Recibe las peticiones HTTP de /api/customers y devuelve la respuesta con su código de estado

namespace NodexApi.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;
    private readonly ILogger<CustomersController> _logger;

    public CustomersController(ICustomerService service, ILogger<CustomersController> logger)
    {
        _service = service;
        _logger = logger;
    }

    //GET /api/customers
    [HttpGet]
    public ActionResult<IEnumerable<CustomerDto>> GetAll()
    {
        return Ok(_service.GetAll());
    }

    //GET /api/customers/{id}
    [HttpGet("{id}")]
    public ActionResult<CustomerDto> GetById(int id)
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

    //POST /api/customers
    [HttpPost]
    public ActionResult<CustomerDto> Create(CustomerRequestDto request)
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
        catch (InvalidOperationException ex)
        {
            _logger.LogInformation(ex.Message);
            return StatusCode(409, ex.Message);
        }
    }

    //PUT /api/customers/{id}
    [HttpPut("{id}")]
    public ActionResult<CustomerDto> Update(int id, CustomerRequestDto request)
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
        catch (InvalidOperationException ex)
        {
            _logger.LogInformation(ex.Message);
            return StatusCode(409, ex.Message);
        }
    }

    //DELETE /api/customers/{id}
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
        catch (InvalidOperationException ex)
        {
            _logger.LogInformation(ex.Message);
            return StatusCode(409, ex.Message);
        }
    }
}