
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Grupo4_BE.DTOs;
using Proyecto_Grupo4_BE.Services;

namespace Proyecto_Grupo4_BE.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecetaController : ControllerBase
{
    private readonly RecetaService _recetaService;

    public RecetaController(RecetaService recetaService)
    {
        _recetaService = recetaService;
    }

    //crear receta
    [HttpPost]
    [Authorize(Roles = "personal de salud")]
    public async Task<IActionResult> Crear([FromBody] RecetaDto.CrearReceta dto)
    {
        try
        {
            var idCentro = User.FindFirst("idCentro")?.Value;

            if (string.IsNullOrEmpty(idCentro))
                return Unauthorized();

            var receta = await _recetaService.Crear(dto, idCentro);
            return Ok(receta);
        }
        catch (Exception e)
        {
            return BadRequest(new {message = e.Message});
        }
    }

    //recetas del centro
    [HttpGet]
    [Authorize(Roles = "personal de salud")]
    public async Task<IActionResult> GetTodas()
    {
        try
        {
            var idCentro = User.FindFirst("idCentro")?.Value;

            if (string.IsNullOrEmpty(idCentro))
                return Unauthorized();

            var recetas = await _recetaService.ObtenerPorCentro(idCentro);
            return Ok(recetas);
        }
        catch (Exception e)
        {
            return BadRequest(new {message = e.Message});
        }
    }

    //recetas del paciente
    [HttpGet("Mis-Recetas")]
    [Authorize(Roles = "paciente")]
    public async Task<IActionResult> GetMisRecetas()
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var recetas = await _recetaService.ObtenerPorPaciente(userId);
            return Ok(recetas);
        }
        catch (Exception e)
        {
            return BadRequest(new {message = e.Message});
        }
    }

    //ver una receta
    [HttpGet("{id}")]
    [Authorize(Roles = "personal de salud")]
    public async Task<IActionResult> GetPorId(string id)
    {
        try
        {
            var idCentro = User.FindFirst("idCentro")?.Value;

            if (string.IsNullOrEmpty(idCentro))
                return Unauthorized();

            var receta = await _recetaService.ObtenerPorId(id, idCentro);
            return Ok(receta);
        }
        catch (Exception e)
        {
            return BadRequest(new {message = e.Message});
        }
    }

    //entrega parcial o completa
    [HttpPost("{id}/entregas")]
    [Authorize(Roles = "personal de salud")]
    public async Task<IActionResult> Entregar(string id, [FromBody] RecetaDto.NuevaEntrega dto)
    {
        try
        {
            var idCentro = User.FindFirst("idCentro")?.Value;

            if (string.IsNullOrEmpty(idCentro))
                return Unauthorized();

            var receta = await _recetaService.Entregar(id, dto, idCentro);
            return Ok(receta);
        }
        catch (Exception e)
        {
            return BadRequest(new {message = e.Message});
        }
    }

    //historial de entregas
    [HttpGet("{id}/entregas")]
    [Authorize(Roles = "personal de salud")]
    public async Task<IActionResult> GetEntregas(string id)
    {
        try
        {
            var idCentro = User.FindFirst("idCentro")?.Value;

            if (string.IsNullOrEmpty(idCentro))
                return Unauthorized();

            var entregas = await _recetaService.ObtenerEntregas(id, idCentro);
            return Ok(entregas);
        }
        catch (Exception e)
        {
            return BadRequest(new {message = e.Message});
        }
    }
}
