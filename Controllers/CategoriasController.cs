using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteApp.Application.DTOs;
using RestauranteApp.Application.Services.Interfaces;

namespace RestauranteApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;

    public CategoriasController(ICategoriaService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult GetTodos()
    {
        return Ok(_service.ObtenerTodos());
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public IActionResult GetPorId(int id)
    {
        var categoria = _service.ObtenerPorId(id);
        if (categoria == null)
            return NotFound($"No existe categoría con Id {id}");
        return Ok(categoria);
    }

    [HttpPost]
    [Authorize(Policy = "gestionar_productos")]
    public IActionResult Agregar([FromBody] CategoriaCreateDTO dto)
    {
        var creada = _service.Agregar(dto);
        return Created($"/api/categorias/{creada.Id}", creada);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "gestionar_productos")]
    public IActionResult Actualizar(int id, [FromBody] CategoriaCreateDTO dto)
    {
        var actualizada = _service.Actualizar(id, dto);
        if (actualizada == null)
            return NotFound($"No existe categoría con Id {id}");
        return Ok(actualizada);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "gestionar_productos")]
    public IActionResult Eliminar(int id)
    {
        bool eliminado = _service.Eliminar(id);
        if (!eliminado)
            return NotFound($"No existe categoría con Id {id}");
        return Ok("Categoría eliminada");
    }
}