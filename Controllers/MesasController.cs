using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteApp.Application.DTOs;
using RestauranteApp.Application.Services.Interfaces;

namespace RestauranteApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MesasController : ControllerBase
{
    private readonly IMesaService _service;

    public MesasController(IMesaService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Policy = "ver_mesas")]
    public IActionResult GetTodos()
    {
        return Ok(_service.ObtenerTodos());
    }

    [HttpGet("libres")]
    [Authorize(Policy = "ver_mesas")]
    public IActionResult GetLibres()
    {
        return Ok(_service.ObtenerLibres());
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "ver_mesas")]
    public IActionResult GetPorId(int id)
    {
        var mesa = _service.ObtenerPorId(id);
        if (mesa == null)
            return NotFound($"No existe mesa con Id {id}");
        return Ok(mesa);
    }

    [HttpPost]
    [Authorize(Policy = "gestionar_mesas")]
    public IActionResult Agregar([FromBody] MesaCreateDTO dto)
    {
        var creada = _service.Agregar(dto);
        return Created($"/api/mesas/{creada.Id}", creada);
    }

    [HttpPut("{id}/estado")]
    [Authorize(Policy = "gestionar_mesas")]
    public IActionResult CambiarEstado(int id, [FromBody] string estado)
    {
        var mesa = _service.CambiarEstado(id, estado);
        if (mesa == null)
            return NotFound($"No existe mesa con Id {id}");
        return Ok(mesa);
    }
}