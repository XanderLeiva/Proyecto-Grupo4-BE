using Google.Cloud.Firestore;
using Proyecto_Grupo4_BE.DTOs;
using Proyecto_Grupo4_BE.Models;

namespace Proyecto_Grupo4_BE.Services;

public class MedicamentoService
{
    private readonly CollectionReference _medicamentos;

    public MedicamentoService(FirebaseService firebaseService)
    {
        _medicamentos = firebaseService.GetCollection("Medicamentos");
    }

    public async Task<Medicamento> Crear(MedicamentoDto.CrearMedicamento dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new Exception("El nombre es obligatorio");

        var medicamento = new Medicamento
        {
            Id = Guid.NewGuid().ToString(),
            Nombre = dto.Nombre,
            Dosis = dto.Dosis,
            Descripcion = dto.Descripcion,
            FechaRegistro = DateTime.UtcNow
        };

        await _medicamentos.Document(medicamento.Id).SetAsync(new Dictionary<string, object>
        {
            { "Id", medicamento.Id },
            { "Nombre", medicamento.Nombre },
            { "Dosis", medicamento.Dosis },
            { "Descripcion", medicamento.Descripcion },
            { "FechaRegistro", medicamento.FechaRegistro }
        });

        return medicamento;
    }

    public async Task<List<Medicamento>> ObtenerTodos()
    {
        var snapshot = await _medicamentos.GetSnapshotAsync();
        return snapshot.Documents.Select(Convertir).ToList();
    }

    public async Task<Medicamento> ObtenerPorId(string id)
    {
        var documento = await _medicamentos.Document(id).GetSnapshotAsync();

        if (!documento.Exists)
            throw new Exception("Medicamento no encontrado");

        return Convertir(documento);
    }

    private Medicamento Convertir(DocumentSnapshot documento)
    {
        return new Medicamento
        {
            Id = documento.Id,
            Nombre = documento.GetValue<string>("Nombre"),
            Dosis = documento.GetValue<double>("Dosis"),
            Descripcion = documento.GetValue<string>("Descripcion"),
            FechaRegistro = documento.GetValue<DateTime>("FechaRegistro")
        };
    }
}