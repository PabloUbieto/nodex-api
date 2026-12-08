using Microsoft.AspNetCore.Mvc;
using NodexApi.DTOs;
using NodexApi.Services.Interfaces;

// PRODUCTS CONTROLLER (CONTROLADOR DE PRODUCTOS)
// Recibe las peticiones HTTP de /api/products y devuelve la respuesta con su código de estado

namespace NodexApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IProductService service, ILogger<ProductsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    //GET /api/products
    [HttpGet]
    public ActionResult<IEnumerable<ProductDto>> GetAll(string? name, decimal? minPrice, decimal? maxPrice, int? categoryId, string? sortBy, bool descending = false)
    {
        return Ok(_service.GetAll(name, minPrice, maxPrice, categoryId, sortBy, descending));
    }

    //GET /api/categories/{categoryId}/products
    [HttpGet("~/api/categories/{categoryId}/products")]
    public ActionResult<IEnumerable<ProductDto>> GetByCategory(int categoryId)
    {
        try
        {
            return Ok(_service.GetByCategory(categoryId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    //GET /api/products/{id}
    [HttpGet("{id}")]
    public ActionResult<ProductDto> GetById(int id)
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

    //POST /api/products
    [HttpPost]
    public ActionResult<ProductDto> Create(ProductRequestDto request)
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

    //PUT /api/products/{id}
    [HttpPut("{id}")]
    public ActionResult<ProductDto> Update(int id, ProductRequestDto request)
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
            return BadRequest(new { message = ex.Message });
        }
    }

    //DELETE /api/products/{id}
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