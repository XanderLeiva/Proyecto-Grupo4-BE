namespace Proyecto_Grupo4_BE.Models;

public static class RolesSistema
{
    public const string Administrador = "administrador";
    public const string PersonalSalud = "personal de salud";
    public const string Paciente = "paciente";

    public static readonly string[] Todos = [Administrador, PersonalSalud, Paciente];
}

public class User
{
    public string Id { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = RolesSistema.Paciente;

    public string IdCentro { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}