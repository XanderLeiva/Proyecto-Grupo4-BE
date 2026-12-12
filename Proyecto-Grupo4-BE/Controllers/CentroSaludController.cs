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

    // SERVICIOS MEDICOS

    [HttpPost("servicios")]
    [Authorize(Roles = RolesSistema.Administrador)]
    public async Task<IActionResult> CrearServicioSalud([FromBody] ServiciosMSaludDto datos)
    {
        try
        {
            var servicio = new ServiciosMSalud
            {
                CentroSaludId = datos.CentroSaludId,
                Nombre = datos.Nombre,
                Descripcion = datos.Descripcion,
                EstaActivo = datos.EstaActivo
            };

            var id = await _centroSaludService.CrearServicioSalud(servicio);

            return StatusCode(201, new
            {
                mensaje = "Servicio de salud creado correctamente.",
                id
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet("servicios")]
    [AllowAnonymous]
    public async Task<IActionResult> ObtenerServiciosSalud()
    {
        var servicios = await _centroSaludService.ObtenerServiciosSalud();

        return Ok(servicios);
    }

    [HttpGet("{centroSaludId}/servicios")]
    [AllowAnonymous]
    public async Task<IActionResult> ObtenerServiciosPorCentro(string centroSaludId)
    {
        var servicios = await _centroSaludService.ObtenerServiciosPorCentro(centroSaludId);

        return Ok(servicios);
    }

    [HttpPut("servicios/{id}")]
    [Authorize(Roles = RolesSistema.Administrador)]
    public async Task<IActionResult> ActualizarServicioSalud(
        string id,
        [FromBody] ServiciosMSaludDto datos)
    {
        try
        {
            var actualizado = await _centroSaludService.ActualizarServicioSalud(id, datos);

            if (!actualizado)
                return NotFound(new { mensaje = "No se encontró el servicio de salud." });

            return Ok(new { mensaje = "Servicio de salud actualizado correctamente." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("servicios/{id}")]
    [Authorize(Roles = RolesSistema.Administrador)]
    public async Task<IActionResult> EliminarServicioSalud(string id)
    {
        var eliminado = await _centroSaludService.EliminarServicioSalud(id);

        if (!eliminado)
            return NotFound(new { mensaje = "No se encontró el servicio de salud." });

        return Ok(new { mensaje = "Servicio de salud eliminado correctamente." });
    }

    // PERSONAL DE SALUD ASOCIADO A CENTROS

    [HttpPost("personal")]
    [Authorize(Roles = RolesSistema.Administrador)]
    public async Task<IActionResult> AsignarPersonalACentro([FromBody] AsignarPersonalCentroDto datos)
    {
        try
        {
            var id = await _centroSaludService.AsignarPersonalACentro(datos);

            return StatusCode(201, new
            {
                mensaje = "Personal de salud asignado al centro correctamente.",
                id
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet("{centroSaludId}/personal")]
    [Authorize(Roles = $"{RolesSistema.Administrador},{RolesSistema.PersonalSalud}")]
    public async Task<IActionResult> ObtenerPersonalPorCentro(string centroSaludId)
    {
        var personal = await _centroSaludService.ObtenerPersonalPorCentro(centroSaludId);

        return Ok(personal);
    }

    [HttpDelete("personal/{asignacionId}")]
    [Authorize(Roles = RolesSistema.Administrador)]
    public async Task<IActionResult> RemoverPersonalDeCentro(string asignacionId)
    {
        var removido = await _centroSaludService.RemoverPersonalDeCentro(asignacionId);

        if (!removido)
            return NotFound(new { mensaje = "No se encontró la asignación de personal." });

        return Ok(new { mensaje = "Personal desvinculado del centro correctamente." });
    }
}