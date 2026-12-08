using Microsoft.AspNetCore.Mvc;
using NodexApi.DTOs;
using NodexApi.Services.Interfaces;

// CATEGORIES CONTROLLER (CONTROLADOR DE CATEGORÍAS)
// Recibe las peticiones HTTP de /api/categories y devuelve la respuesta con su código de estado

namespace NodexApi.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(ICategoryService service, ILogger<CategoriesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    //GET /api/categories
    [HttpGet]
    public ActionResult<IEnumerable<CategoryDto>> GetAll()
    {
        return Ok(_service.GetAll());
    }

    //GET /api/categories/{id}
    [HttpGet("{id}")]
    public ActionResult<CategoryDto> GetById(int id)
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

    //POST /api/categories
    [HttpPost]
    public ActionResult<CategoryDto> Create(CategoryRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var created = _service.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    //PUT /api/categories/{id}
    [HttpPut("{id}")]
    public ActionResult<CategoryDto> Update(int id, CategoryRequestDto request)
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
    }

    //DELETE /api/categories/{id}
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