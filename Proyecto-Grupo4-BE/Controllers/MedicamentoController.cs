using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Grupo4_BE.DTOs;
using Proyecto_Grupo4_BE.Services;

namespace Proyecto_Grupo4_BE.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "personal de salud")]
public class MedicamentoController : ControllerBase
{
    private readonly MedicamentoService _medicamentoService;

    public MedicamentoController(MedicamentoService medicamentoService)
    {
        _medicamentoService = medicamentoService;
    }

    //registrar un medicamento
    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] MedicamentoDto.CrearMedicamento dto)
    {
        try
        {
            var medicamento = await _medicamentoService.Crear(dto);
            return Ok(medicamento);
        }
        catch (Exception e)
        {
            return BadRequest(new {message = e.Message});
        }
    }

    //consultar todos
    [HttpGet]
    public async Task<IActionResult> GetTodos()
    {
        try
        {
            var medicamentos = await _medicamentoService.ObtenerTodos();
            return Ok(medicamentos);
        }
        catch (Exception e)
        {
            return BadRequest(new {message = e.Message});
        }
    }

    //consultar por id
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPorId(string id)
    {
        try
        {
            var medicamento = await _medicamentoService.ObtenerPorId(id);
            return Ok(medicamento);
        }
        catch (Exception e)
        {
            return BadRequest(new {message = e.Message});
        }
    }
}