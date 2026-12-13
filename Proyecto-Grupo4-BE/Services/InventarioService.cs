using Google.Cloud.Firestore;
using Proyecto_Grupo4_BE.DTOs;
using Proyecto_Grupo4_BE.Models;

namespace Proyecto_Grupo4_BE.Services;

public class InventarioService
{
    private readonly CollectionReference _inventarios;
    private readonly CollectionReference _medicamentos;

    public InventarioService(FirebaseService firebaseService)
    {
        _inventarios = firebaseService.GetCollection("Inventarios");
        _medicamentos = firebaseService.GetCollection("Medicamentos");
    }

    // Si el lote ya existe en el centro, suma. Si no, lo crea.
    public async Task<Inventario> AgregarStock(InventarioDto.EntradaStock dto, string idCentro)
    {
        if (dto.Cantidad <= 0)
            throw new Exception("La cantidad debe ser mayor a 0");

        if (string.IsNullOrWhiteSpace(dto.IdMedicamento) || string.IsNullOrWhiteSpace(dto.Lote))
            throw new Exception("El medicamento y el lote son obligatorios");

        var medicamento = await _medicamentos.Document(dto.IdMedicamento).GetSnapshotAsync();

        if (!medicamento.Exists)
            throw new Exception("Medicamento no encontrado");

        var lista = await ObtenerPorCentro(idCentro);
        var inventario = lista.FirstOrDefault(i =>
            i.IdMedicamento == dto.IdMedicamento && i.Lote == dto.Lote);

        if (inventario == null)
        {
            inventario = new Inventario
            {
                Id = Guid.NewGuid().ToString(),
                IdCentro = idCentro,
                IdMedicamento = dto.IdMedicamento,
                Lote = dto.Lote,
                FechaVencimiento = DateTime.SpecifyKind(dto.FechaVencimiento, DateTimeKind.Utc),
                NivelMinimo = dto.NivelMinimo,
                FechaRegistro = DateTime.UtcNow
            };
        }

        inventario.Stock += dto.Cantidad;
        await Guardar(inventario);

        return inventario;
    }

    public async Task<List<Inventario>> ObtenerPorCentro(string idCentro)
    {
        var snapshot = await _inventarios.WhereEqualTo("IdCentro", idCentro).GetSnapshotAsync();
        return snapshot.Documents.Select(Convertir).ToList();
    }

    public async Task<List<Inventario>> ObtenerStockBajo(string idCentro)
    {
        var lista = await ObtenerPorCentro(idCentro);
        return lista.Where(i => i.Stock <= i.NivelMinimo).ToList();
    }

    public async Task<Inventario> ObtenerPorId(string id, string idCentro)
    {
        var documento = await _inventarios.Document(id).GetSnapshotAsync();

        if (!documento.Exists)
            throw new Exception("Inventario no encontrado");

        var inventario = Convertir(documento);

        if (inventario.IdCentro != idCentro)
            throw new Exception("El inventario no pertenece a su centro");

        return inventario;
    }

    public async Task<Inventario> ActualizarStock(string id, int stock, string idCentro)
    {
        if (stock < 0)
            throw new Exception("El stock no puede ser negativo");

        var inventario = await ObtenerPorId(id, idCentro);
        inventario.Stock = stock;
        await Guardar(inventario);

        return inventario;
    }

    private async Task Guardar(Inventario inventario)
    {
        await _inventarios.Document(inventario.Id).SetAsync(new Dictionary<string, object>
        {
            { "Id", inventario.Id },
            { "IdCentro", inventario.IdCentro },
            { "IdMedicamento", inventario.IdMedicamento },
            { "Lote", inventario.Lote },
            { "FechaVencimiento", inventario.FechaVencimiento },
            { "Stock", inventario.Stock },
            { "NivelMinimo", inventario.NivelMinimo },
            { "FechaRegistro", inventario.FechaRegistro }
        });
    }

    private Inventario Convertir(DocumentSnapshot documento)
    {
        return new Inventario
        {
            Id = documento.Id,
            IdCentro = documento.GetValue<string>("IdCentro"),
            IdMedicamento = documento.GetValue<string>("IdMedicamento"),
            Lote = documento.GetValue<string>("Lote"),
            FechaVencimiento = documento.GetValue<DateTime>("FechaVencimiento"),
            Stock = documento.GetValue<int>("Stock"),
            NivelMinimo = documento.GetValue<int>("NivelMinimo"),
            FechaRegistro = documento.GetValue<DateTime>("FechaRegistro")
        };
    }
}