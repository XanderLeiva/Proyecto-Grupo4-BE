using Google.Cloud.Firestore;

namespace Proyecto_Grupo4_BE.Models;

[FirestoreData]
public class HorariosSalud
{
    [FirestoreProperty]
    public string Id { get; set; } = string.Empty;

    [FirestoreProperty]
    public string CentroSaludId { get; set; } = string.Empty;

    [FirestoreProperty]
    public string ServiciosMSaludId { get; set; } = string.Empty;

    [FirestoreProperty]
    public string DiaSemana { get; set; } = string.Empty;

    [FirestoreProperty]
    public string HoraInicio { get; set; } = string.Empty;

    [FirestoreProperty]
    public string HoraFin { get; set; } = string.Empty;

    [FirestoreProperty]
    public int CapDiaria { get; set; }

    [FirestoreProperty]
    public bool EstaActivo { get; set; } = true;
}