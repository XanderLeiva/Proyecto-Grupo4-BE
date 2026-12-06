namespace Proyecto_Grupo4_BE.DTOs;

public class ServiciosMSaludDto
{
    public string Id { get; set; } = string.Empty;

    public string CentroSaludId { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public bool EstaActivo { get; set; } = true;
}