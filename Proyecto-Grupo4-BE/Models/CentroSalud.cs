using Google.Cloud.Firestore;

namespace Proyecto_Grupo4_BE.Models;

public class CentroSalud
{
    public string Id { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string Direccion { get; set; } = string.Empty;

    public string Municipio { get; set; } = string.Empty;

    public string Departamento { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public bool EstaActivo { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}