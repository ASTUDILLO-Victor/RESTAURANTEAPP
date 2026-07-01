using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using RestauranteApp.Application.DTOs;
using RestauranteApp.Application.Services.Interfaces;

namespace RestauranteApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _service;

    public PedidosController(IPedidoService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Policy = "ver_pedidos")]
    public IActionResult GetTodos()
    {
        return Ok(_service.ObtenerTodos());
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "ver_pedidos")]
    public IActionResult GetPorId(int id)
    {
        var pedido = _service.ObtenerPorId(id);
        if (pedido == null)
            return NotFound($"No existe pedido con Id {id}");
        return Ok(pedido);
    }

    [HttpGet("mis-pedidos")]
    [Authorize]
    public IActionResult GetMisPedidos()
    {
        int usuarioId = ObtenerUsuarioId();
        return Ok(_service.ObtenerPorUsuario(usuarioId));
    }

    [HttpPost]
    [Authorize(Policy = "gestionar_pedidos")]
    public IActionResult Agregar([FromBody] PedidoCreateDTO dto)
    {
        int usuarioId = ObtenerUsuarioId();
        var creado = _service.Agregar(dto, usuarioId);
        return Created($"/api/pedidos/{creado.Id}", creado);
    }

    [HttpPut("{id}/estado")]
    [Authorize(Policy = "gestionar_pedidos")]
    public IActionResult CambiarEstado(int id, [FromBody] string estado)
    {
        var pedido = _service.CambiarEstado(id, estado);
        if (pedido == null)
            return NotFound($"No existe pedido con Id {id}");
        return Ok(pedido);
    }

    private int ObtenerUsuarioId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (claim == null)
            throw new UnauthorizedAccessException("Usuario no autenticado");
        return int.Parse(claim.Value);
    }
}