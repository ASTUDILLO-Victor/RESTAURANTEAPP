using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteApp.Application.DTOs;
using RestauranteApp.Application.Services.Interfaces;

namespace RestauranteApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _service;

    public ProductosController(IProductoService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult GetTodos()
    {
        return Ok(_service.ObtenerTodos());
    }

    [HttpGet("disponibles")]
    [AllowAnonymous]
    public IActionResult GetDisponibles()
    {
        return Ok(_service.ObtenerDisponibles());
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public IActionResult GetPorId(int id)
    {
        var producto = _service.ObtenerPorId(id);
        if (producto == null)
            return NotFound($"No existe producto con Id {id}");
        return Ok(producto);
    }

    [HttpGet("categoria/{categoriaId}")]
    [AllowAnonymous]
    public IActionResult GetPorCategoria(int categoriaId)
    {
        return Ok(_service.ObtenerPorCategoria(categoriaId));
    }

    [HttpPost]
    [Authorize(Policy = "gestionar_productos")]
    public IActionResult Agregar([FromBody] ProductoCreateDTO dto)
    {
        var creado = _service.Agregar(dto);
        return Created($"/api/productos/{creado.Id}", creado);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "gestionar_productos")]
    public IActionResult Actualizar(int id, [FromBody] ProductoCreateDTO dto)
    {
        var actualizado = _service.Actualizar(id, dto);
        if (actualizado == null)
            return NotFound($"No existe producto con Id {id}");
        return Ok(actualizado);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "gestionar_productos")]
    public IActionResult Eliminar(int id)
    {
        bool eliminado = _service.Eliminar(id);
        if (!eliminado)
            return NotFound($"No existe producto con Id {id}");
        return Ok("Producto eliminado");
    }
}