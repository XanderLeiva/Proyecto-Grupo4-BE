
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Grupo4_BE.DTOs;
using Proyecto_Grupo4_BE.Services;

namespace Proyecto_Grupo4_BE.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "personal de salud")]
public class InventarioController : ControllerBase
{
    private readonly InventarioService _inventarioService;

    public InventarioController(InventarioService inventarioService)
    {
        _inventarioService = inventarioService;
    }

    //entrada de stock
    [HttpPost("Entrada")]
    public async Task<IActionResult> Entrada([FromBody] InventarioDto.EntradaStock dto)
    {
        try
        {
            var idCentro = User.FindFirst("idCentro")?.Value;

            if (string.IsNullOrEmpty(idCentro))
                return Unauthorized();

            var inventario = await _inventarioService.AgregarStock(dto, idCentro);
            return Ok(inventario);
        }
        catch (Exception e)
        {
            return BadRequest(new {message = e.Message});
        }
    }

    //ver el inventario del centro
    [HttpGet]
    public async Task<IActionResult> GetTodos()
    {
        try
        {
            var idCentro = User.FindFirst("idCentro")?.Value;

            if (string.IsNullOrEmpty(idCentro))
                return Unauthorized();

            var inventarios = await _inventarioService.ObtenerPorCentro(idCentro);
            return Ok(inventarios);
        }
        catch (Exception e)
        {
            return BadRequest(new {message = e.Message});
        }
    }

    //ver stock bajo
    [HttpGet("Stock-Bajo")]
    public async Task<IActionResult> GetStockBajo()
    {
        try
        {
            var idCentro = User.FindFirst("idCentro")?.Value;

            if (string.IsNullOrEmpty(idCentro))
                return Unauthorized();

            var stockBajo = await _inventarioService.ObtenerStockBajo(idCentro);
            return Ok(stockBajo);
        }
        catch (Exception e)
        {
            return BadRequest(new {message = e.Message});
        }
    }

    //ver un inventario
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPorId(string id)
    {
        try
        {
            var idCentro = User.FindFirst("idCentro")?.Value;

            if (string.IsNullOrEmpty(idCentro))
                return Unauthorized();

            var inventario = await _inventarioService.ObtenerPorId(id, idCentro);
            return Ok(inventario);
        }
        catch (Exception e)
        {
            return BadRequest(new {message = e.Message});
        }
    }

    //actualizar el stock
    [HttpPut("{id}/stock")]
    public async Task<IActionResult> Actualizar(string id, [FromBody] InventarioDto.ActualizarStock dto)
    {
        try
        {
            var idCentro = User.FindFirst("idCentro")?.Value;

            if (string.IsNullOrEmpty(idCentro))
                return Unauthorized();

            var inventario = await _inventarioService.ActualizarStock(id, dto.NuevoStock, idCentro);
            return Ok(inventario);
        }
        catch (Exception e)
        {
            return BadRequest(new {message = e.Message});
        }
    }
}
