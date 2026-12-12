namespace Proyecto_Grupo4_BE.DTOs;

public class AsignarPersonalCentroDto
{
    public string CentroSaludId { get; set; } = string.Empty;
    public string PersonalSaludId { get; set; } = string.Empty;
    public string RolEnCentro { get; set; } = string.Empty;
    public bool EstaActivo { get; set; } = true;
}