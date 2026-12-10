using Google.Cloud.Firestore;

namespace Proyecto_Grupo4_BE.Models;

[FirestoreData]
public class AsignacionPersonalSalud
{
    [FirestoreProperty]
    public string Id { get; set; } = string.Empty;
    [FirestoreProperty]
    public string CentroSaludId { get; set; } = string.Empty;
    [FirestoreProperty]
    public string PersonalSaludId { get; set; } = string.Empty;
    [FirestoreProperty]
    public string RolEnCentro { get; set; } = string.Empty;
    [FirestoreProperty]
    public bool EstaActivo { get; set; } = true;
}