using Proyecto_Grupo4_BE.Models;

namespace Proyecto_Grupo4_BE.DTOs;

public class CreateUserDto
{
    public string FullName { get; set; } = string.Empty;
    
    public string Email { get; set; } = string.Empty;
    
    public string Password { get; set; } = string.Empty;
    
    public string Role { get; set; } = RolesSistema.Paciente;
    
    public string IdCentro { get; set; } = string.Empty; // opcional, para personal de salud
}