using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using RestauranteApp.Application.DTOs;
using RestauranteApp.Application.Services.Interfaces;

namespace RestauranteApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("registro")]
    public IActionResult Registro([FromBody] RegistroDTO dto)
    {
        var resultado = _service.Registro(dto);
        return Ok(resultado);
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDTO dto)
    {
        var resultado = _service.Login(dto);
        return Ok(resultado);
    }

    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout([FromBody] RefreshTokenDTO dto)
    {
        string accessToken = Request.Headers["Authorization"]
            .ToString().Replace("Bearer ", "");
        _service.Logout(accessToken, dto.RefreshToken);
        return Ok("Sesión cerrada correctamente");
    }

    [HttpPost("refresh")]
    public IActionResult Refresh([FromBody] RefreshTokenDTO dto)
    {
        var resultado = _service.Refresh(dto.RefreshToken);
        return Ok(resultado);
    }

    [HttpGet("perfil")]
    [Authorize]
    public IActionResult ObtenerPerfil()
    {
        int usuarioId = ObtenerUsuarioId();
        var perfil = _service.ObtenerPerfil(usuarioId);
        return Ok(perfil);
    }

    private int ObtenerUsuarioId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (claim == null)
            throw new UnauthorizedAccessException("Usuario no autenticado");
        return int.Parse(claim.Value);
    }
}