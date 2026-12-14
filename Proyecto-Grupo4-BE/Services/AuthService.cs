using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Google.Cloud.Firestore;
using Microsoft.IdentityModel.Tokens;
using Proyecto_Grupo4_BE.DTOs;
using Proyecto_Grupo4_BE.Models;

namespace Proyecto_Grupo4_BE.Services;

public class AuthService
{
    private readonly FirebaseService _firebaseService;
    private readonly IConfiguration _configuration;

    public AuthService(FirebaseService firebaseService, IConfiguration configuration)
    {
        _firebaseService = firebaseService;
        _configuration = configuration;
    }

    public async Task<User> Register(RegisterDto dto)
    {
        var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
        var collection = _firebaseService.GetCollection("user");

        var existing = await collection
            .WhereEqualTo("Email", emailNormalizado)
            .GetSnapshotAsync();

        if (existing.Count > 0)
            throw new Exception("Ya existe un usuario con ese correo");

        var user = new User
        {
            Id = Guid.NewGuid().ToString(),
            FullName = dto.FullName.Trim(),
            Email = emailNormalizado,
            PasswordHash = HashPassword(dto.Password),
            Role = RolesSistema.Paciente,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await collection.Document(user.Id).SetAsync(new Dictionary<string, object>
        {
            { "Id", user.Id },
            { "FullName", user.FullName },
            { "Email", user.Email },
            { "PasswordHash", user.PasswordHash },
            { "Role", user.Role },
            { "IsActive", user.IsActive },
            { "CreatedAt", user.CreatedAt }
        });

        return user;
    }
    
        public async Task<User> CreateUserAsync(CreateUserDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName) ||
            string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Password))
            throw new Exception("Nombre, correo y contraseña son obligatorios");

        var rolNormalizado = (dto.Role ?? string.Empty).Trim().ToLowerInvariant();
        if (!RolesSistema.Todos.Contains(rolNormalizado))
            throw new Exception("Rol no valido. Use: administrador, personal de salud o paciente");

        var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
        var collection = _firebaseService.GetCollection("user");

        var existing = await collection
            .WhereEqualTo("Email", emailNormalizado)
            .GetSnapshotAsync();

        if (existing.Count > 0)
            throw new Exception("Ya existe un usuario con ese correo");

        // el centro solo aplica al personal de salud y debe existir
        var idCentro = string.Empty;
        if (rolNormalizado == RolesSistema.PersonalSalud && !string.IsNullOrWhiteSpace(dto.IdCentro))
        {
            idCentro = dto.IdCentro.Trim();
            var centro = await _firebaseService.GetCollection("CentrosSalud")
                .Document(idCentro)
                .GetSnapshotAsync();

            if (!centro.Exists)
                throw new Exception("El centro de salud no existe");
        }

        var user = new User
        {
            Id = Guid.NewGuid().ToString(),
            FullName = dto.FullName.Trim(),
            Email = emailNormalizado,
            PasswordHash = HashPassword(dto.Password),
            Role = rolNormalizado,
            IdCentro = idCentro,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await collection.Document(user.Id).SetAsync(new Dictionary<string, object>
        {
            { "Id", user.Id },
            { "FullName", user.FullName },
            { "Email", user.Email },
            { "PasswordHash", user.PasswordHash },
            { "Role", user.Role },
            { "IdCentro", user.IdCentro },
            { "IsActive", user.IsActive },
            { "CreatedAt", user.CreatedAt }
        });

        return user;
    }

    public async Task<string> Login(LoginDto dto)
    {
        var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
        var collection = _firebaseService.GetCollection("user");

        var snapshot = await collection
            .WhereEqualTo("Email", emailNormalizado)
            .GetSnapshotAsync();

        if (snapshot.Count == 0)
            throw new Exception("Credenciales invalidas");

        var user = MapDocumentToUser(snapshot.Documents[0]);

        if (!user.IsActive)
            throw new Exception("El usuario esta inactivo");

        if (!VerifyPassword(dto.Password, user.PasswordHash))
            throw new Exception("Credenciales invalidas");

        return GenerateToken(user);
    }

    public async Task<User?> GetByIdAsync(string id)
    {
        var doc = await _firebaseService.GetCollection("user").Document(id).GetSnapshotAsync();
        if (!doc.Exists) return null;
        return MapDocumentToUser(doc);
    }

    public async Task<List<User>> GetAllAsync()
    {
        var snapshot = await _firebaseService.GetCollection("user").GetSnapshotAsync();
        return snapshot.Documents.Select(MapDocumentToUser).ToList();
    }

    public async Task UpdateRoleAsync(string userId, string newRole)
    {
        var rolNormalizado = newRole.Trim().ToLowerInvariant();
        if (!RolesSistema.Todos.Contains(rolNormalizado))
            throw new Exception("Rol no valido. Use: administrador, personal de salud o paciente");

        var docRef = _firebaseService.GetCollection("user").Document(userId);
        var doc = await docRef.GetSnapshotAsync();
        if (!doc.Exists)
            throw new Exception("Usuario no encontrado");

        await docRef.UpdateAsync("Role", rolNormalizado);
    }

    public async Task UpdateStatusAsync(string userId, bool isActive)
    {
        var docRef = _firebaseService.GetCollection("user").Document(userId);
        var doc = await docRef.GetSnapshotAsync();
        if (!doc.Exists)
            throw new Exception("Usuario no encontrado");

        await docRef.UpdateAsync("IsActive", isActive);
    }

    private string GenerateToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("idCentro", user.IdCentro ?? string.Empty)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var audience = _configuration["Jwt:Audience"] ?? _configuration["Jwt:Issuer"];

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static bool VerifyPassword(string password, string hash)
        => HashPassword(password) == hash;

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    private static User MapDocumentToUser(DocumentSnapshot doc)
    {
        var data = doc.ToDictionary();
        return new User
        {
            Id = data.TryGetValue("Id", out var id) ? id?.ToString() ?? doc.Id : doc.Id,
            FullName = data.TryGetValue("FullName", out var name) ? name?.ToString() ?? "" : "",
            Email = data.TryGetValue("Email", out var email) ? email?.ToString() ?? "" : "",
            PasswordHash = data.TryGetValue("PasswordHash", out var pass) ? pass?.ToString() ?? "" : "",
            Role = data.TryGetValue("Role", out var role) && !string.IsNullOrWhiteSpace(role?.ToString())
                ? role!.ToString()!
                : RolesSistema.Paciente,
            IdCentro = data.TryGetValue("IdCentro", out var centro) ? centro?.ToString() ?? "" : "",
            IsActive = data.TryGetValue("IsActive", out var active) && active is bool b ? b : true,
            CreatedAt = data.TryGetValue("CreatedAt", out var created) && created is Timestamp ts
                ? ts.ToDateTime()
                : DateTime.UtcNow
        };
    }
}