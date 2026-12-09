using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Grupo4_BE.DTOs;
using Proyecto_Grupo4_BE.Models;
using Proyecto_Grupo4_BE.Services;

namespace Proyecto_Grupo4_BE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HorariosSaludController : ControllerBase
{
    private readonly HorariosSaludService _horariosSaludService;

    public HorariosSaludController(HorariosSaludService horariosSaludService)
    {
        _horariosSaludService = horariosSaludService;
    }

    [HttpPost]
    [Authorize(Roles = $"{RolesSistema.Administrador},{RolesSistema.PersonalSalud}")]
    public async Task<IActionResult> CrearHorario(
        [FromBody] HorariosSaludDto datos)
    {
        try
        {
            var id = await _horariosSaludService.CrearHorario(datos);

            return StatusCode(201, new
            {
                mensaje = "Horario creado correctamente.",
                id = id
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ObtenerHorarios()
    {
        var horarios = await _horariosSaludService.ObtenerHorarios();

        return Ok(horarios);
    }

    [HttpGet("centro/{centroSaludId}")]
    [AllowAnonymous]
    public async Task<IActionResult> ObtenerHorariosPorCentro(string centroSaludId)
    {
        var horarios = await _horariosSaludService.ObtenerHorariosPorCentro(centroSaludId);

        return Ok(horarios);
    }

    [HttpGet("servicio/{servicioSaludId}")]
    [AllowAnonymous]
    public async Task<IActionResult> ObtenerHorariosPorServicio(string servicioSaludId)
    {
        var horarios = await _horariosSaludService.ObtenerHorariosPorServicio(servicioSaludId);

        return Ok(horarios);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = $"{RolesSistema.Administrador},{RolesSistema.PersonalSalud}")]
    public async Task<IActionResult> ActualizarHorario(
        string id,
        [FromBody] HorariosSaludDto datos)
    {
        try
        {
            var actualizado = await _horariosSaludService.ActualizarHorario(id, datos);

            if (!actualizado)
                return NotFound(new { mensaje = "No se encontró el horario." });

            return Ok(new { mensaje = "Horario actualizado correctamente." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = $"{RolesSistema.Administrador},{RolesSistema.PersonalSalud}")]
    public async Task<IActionResult> EliminarHorario(string id)
    {
        var eliminado = await _horariosSaludService.EliminarHorario(id);

        if (!eliminado)
            return NotFound(new { mensaje = "No se encontró el horario." });

        return Ok(new { mensaje = "Horario eliminado correctamente." });
    }
}