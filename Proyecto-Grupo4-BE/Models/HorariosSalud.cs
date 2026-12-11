using Google.Cloud.Firestore;

namespace Proyecto_Grupo4_BE.Models;

public class HorariosSalud
{
    public string Id { get; set; } = string.Empty;

    public string CentroSaludId { get; set; } = string.Empty;

    public string ServiciosMSaludId { get; set; } = string.Empty;

    public string DiaSemana { get; set; } = string.Empty;

    public string HoraInicio { get; set; } = string.Empty;

    public string HoraFin { get; set; } = string.Empty;

    public int CapDiaria { get; set; }

    public bool EstaActivo { get; set; } = true;
}