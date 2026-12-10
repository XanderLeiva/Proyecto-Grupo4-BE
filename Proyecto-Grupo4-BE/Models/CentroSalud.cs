using Google.Cloud.Firestore;

namespace Proyecto_Grupo4_BE.Models;

[FirestoreData]
public class CentroSalud
{
    [FirestoreProperty]
    public string Id { get; set; } = string.Empty;

    [FirestoreProperty]
    public string Nombre { get; set; } = string.Empty;

    [FirestoreProperty]
    public string Direccion { get; set; } = string.Empty;

    [FirestoreProperty]
    public string Municipio { get; set; } = string.Empty;

    [FirestoreProperty]
    public string Departamento { get; set; } = string.Empty;

    [FirestoreProperty]
    public string Telefono { get; set; } = string.Empty;

    [FirestoreProperty]
    public bool EstaActivo { get; set; } = true;

    [FirestoreProperty]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}