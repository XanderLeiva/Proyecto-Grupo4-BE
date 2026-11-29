using Proyecto_Grupo4_BE.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Registrar controladores
builder.Services.AddControllers();

// Configurar OpenAPI
builder.Services.AddOpenApi();

// Registrar Firebase
builder.Services.AddSingleton<FirebaseService>();

// Registrar Services
builder.Services.AddScoped<CentroSaludService>();
builder.Services.AddScoped<HorariosSaludService>();

// Configurar autorización
builder.Services.AddAuthorization();

var app = builder.Build();

// Configurar HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Habilitar Scalar
    app.MapScalarApiReference();
}

app.UseAuthorization();

app.MapControllers();

app.Run();