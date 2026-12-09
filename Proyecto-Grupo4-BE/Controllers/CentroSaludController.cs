using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Grupo4_BE.DTOs;
using Proyecto_Grupo4_BE.Models;
using Proyecto_Grupo4_BE.Services;

namespace Proyecto_Grupo4_BE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CentroSaludController : ControllerBase
{
    private readonly CentroSaludService _centroSaludService;

    public CentroSaludController(CentroSaludService centroSaludService)
    {
        _centroSaludService = centroSaludService;
    }

    [HttpPost]
    [Authorize(Roles = RolesSistema.Administrador)]
    public async Task<IActionResult> CrearCentroSalud(
        [FromBody] CentroSaludDto.CrearCentroSalud datos)
    {
        var id = await _centroSaludService.CrearCentroSalud(datos);

        return CreatedAtAction(
            nameof(ObtenerCentroSaludPorId),
            new { id },
            new { mensaje = "Centro de salud creado correctamente.", id }
        );
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ObtenerCentrosSalud()
    {
        var centros = await _centroSaludService.ObtenerCentrosSalud();

        return Ok(centros);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> ObtenerCentroSaludPorId(string id)
    {
        var centro = await _centroSaludService.ObtenerCentroSaludPorId(id);

        if (centro == null)
            return NotFound(new { mensaje = "No se encontró el centro de salud." });

        return Ok(centro);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = RolesSistema.Administrador)]
    public async Task<IActionResult> ActualizarCentroSalud(
        string id,
        [FromBody] CentroSaludDto.ActualizarCentroSalud datos)
    {
        var actualizado = await _centroSaludService.ActualizarCentroSalud(id, datos);

        if (!actualizado)
            return NotFound(new { mensaje = "No se encontró el centro de salud." });

        return Ok(new { mensaje = "Centro de salud actualizado correctamente." });
    }

    [HttpPatch("{id}/desactivar")]
    [Authorize(Roles = RolesSistema.Administrador)]
    public async Task<IActionResult> DesactivarCentroSalud(string id)
    {
        var desactivado = await _centroSaludService.DesactivarCentroSalud(id);

        if (!desactivado)
            return NotFound(new { mensaje = "No se encontró el centro de salud." });

        return Ok(new { mensaje = "Centro de salud desactivado correctamente." });
    }

    [HttpPatch("{id}/reactivar")]
    [Authorize(Roles = RolesSistema.Administrador)]
    public async Task<IActionResult> ReactivarCentroSalud(string id)
    {
        var reactivado = await _centroSaludService.ReactivarCentroSalud(id);

        if (!reactivado)
            return NotFound(new { mensaje = "No se encontró el centro de salud." });

        return Ok(new { mensaje = "Centro de salud reactivado correctamente." });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = RolesSistema.Administrador)]
    public async Task<IActionResult> EliminarCentroSalud(string id)
    {
        try
        {
            var eliminado = await _centroSaludService.EliminarCentroSalud(id);

            if (!eliminado)
                return NotFound(new { mensaje = "No se encontró el centro de salud." });

            return Ok(new { mensaje = "Centro de salud eliminado correctamente." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}