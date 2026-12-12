namespace Proyecto_Grupo4_BE.DTOs;

public class HorariosSaludDto
{
    public string Id { get; set; } = string.Empty;

    public string CentroSaludId { get; set; } = string.Empty;

    public string ServicioSaludId { get; set; } = string.Empty;

    public string DiaSemana { get; set; } = string.Empty;
    
    public string HoraInicio { get; set; } = string.Empty;
    
    public string HoraFin { get; set; } = string.Empty;
    
    public int CapacidadDiaria { get; set; }

    public bool EstaActivo { get; set; } = true;
}