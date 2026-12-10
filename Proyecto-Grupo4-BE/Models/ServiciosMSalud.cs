using Google.Cloud.Firestore;

namespace Proyecto_Grupo4_BE.Models;

[FirestoreData]
public class ServiciosMSalud
{
    [FirestoreProperty]
    public string Id { get; set; } = string.Empty;

    [FirestoreProperty]
    public string CentroSaludId { get; set; } = string.Empty;

    [FirestoreProperty]
    public string Nombre { get; set; } = string.Empty;

    [FirestoreProperty]
    public string Descripcion { get; set; } = string.Empty;

    [FirestoreProperty]
    public bool EstaActivo { get; set; } = true;
}