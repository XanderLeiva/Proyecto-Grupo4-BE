using Google.Cloud.Firestore;

namespace Proyecto_Grupo4_BE.Models;

public class AsignacionPersonalSalud
{
    public string Id { get; set; } = string.Empty;

    public string CentroSaludId { get; set; } = string.Empty;

    public string PersonalSaludId { get; set; } = string.Empty;

    public string RolEnCentro { get; set; } = string.Empty;

    public bool EstaActivo { get; set; } = true;
}