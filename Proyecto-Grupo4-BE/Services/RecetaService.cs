using Google.Cloud.Firestore;
using Proyecto_Grupo4_BE.DTOs;
using Proyecto_Grupo4_BE.Models;

namespace Proyecto_Grupo4_BE.Services;

public class RecetaService
{
    private readonly CollectionReference _recetas;
    private readonly CollectionReference _inventarios;
    private readonly CollectionReference _medicamentos;
    private readonly CollectionReference _entregas;

    public RecetaService(FirebaseService firebaseService)
    {
        _recetas = firebaseService.GetCollection("Recetas");
        _inventarios = firebaseService.GetCollection("Inventarios");
        _medicamentos = firebaseService.GetCollection("Medicamentos");
        _entregas = firebaseService.GetCollection("Entregas");
    }

    public async Task<Receta> Crear(RecetaDto.CrearReceta dto, string idCentro)
    {
        if (dto.Cantidad <= 0)
            throw new Exception("La cantidad debe ser mayor a 0");

        if (string.IsNullOrWhiteSpace(dto.IdPaciente) || string.IsNullOrWhiteSpace(dto.IdMedicamento))
            throw new Exception("El paciente y el medicamento son obligatorios");

        var medicamento = await _medicamentos.Document(dto.IdMedicamento).GetSnapshotAsync();

        if (!medicamento.Exists)
            throw new Exception("Medicamento no encontrado");

        var receta = new Receta
        {
            Id = Guid.NewGuid().ToString(),
            IdCita = dto.IdCita,
            IdPaciente = dto.IdPaciente,
            IdCentro = idCentro,
            IdMedicamento = dto.IdMedicamento,
            Cantidad = dto.Cantidad,
            Entregado = 0,
            Estado = EstadosReceta.Pendiente,
            FechaRegistro = DateTime.UtcNow
        };

        await _recetas.Document(receta.Id).SetAsync(new Dictionary<string, object>
        {
            { "Id", receta.Id },
            { "IdCita", receta.IdCita },
            { "IdPaciente", receta.IdPaciente },
            { "IdCentro", receta.IdCentro },
            { "IdMedicamento", receta.IdMedicamento },
            { "Cantidad", receta.Cantidad },
            { "Entregado", receta.Entregado },
            { "Estado", receta.Estado },
            { "FechaRegistro", receta.FechaRegistro }
        });

        return receta;
    }

    public async Task<List<Receta>> ObtenerPorCentro(string idCentro)
    {
        var snapshot = await _recetas.WhereEqualTo("IdCentro", idCentro).GetSnapshotAsync();
        return snapshot.Documents.Select(Convertir).ToList();
    }

    public async Task<List<Receta>> ObtenerPorPaciente(string idPaciente)
    {
        var snapshot = await _recetas.WhereEqualTo("IdPaciente", idPaciente).GetSnapshotAsync();
        return snapshot.Documents.Select(Convertir).ToList();
    }

    public async Task<Receta> ObtenerPorId(string id, string idCentro)
    {
        var documento = await _recetas.Document(id).GetSnapshotAsync();

        if (!documento.Exists)
            throw new Exception("Receta no encontrada");

        var receta = Convertir(documento);

        if (receta.IdCentro != idCentro)
            throw new Exception("La receta no pertenece a su centro");

        return receta;
    }

    public async Task<Receta> Entregar(string idReceta, RecetaDto.NuevaEntrega dto, string idCentro)
    {
        if (dto.Cantidad <= 0)
            throw new Exception("La cantidad debe ser mayor a 0");

        if (string.IsNullOrWhiteSpace(dto.IdInventario))
            throw new Exception("El inventario es obligatorio");

        var recetaRef = _recetas.Document(idReceta);
        var inventarioRef = _inventarios.Document(dto.IdInventario);

        // La transaccion hace todos los cambios juntos, o ninguno
        return await recetaRef.Database.RunTransactionAsync(async transaccion =>
        {
            var recetaDoc = await transaccion.GetSnapshotAsync(recetaRef);
            var inventarioDoc = await transaccion.GetSnapshotAsync(inventarioRef);

            if (!recetaDoc.Exists)
                throw new Exception("Receta no encontrada");

            if (!inventarioDoc.Exists)
                throw new Exception("Inventario no encontrado");

            var receta = Convertir(recetaDoc);

            if (receta.IdCentro != idCentro || inventarioDoc.GetValue<string>("IdCentro") != idCentro)
                throw new Exception("Solo el personal del centro puede entregar");

            if (inventarioDoc.GetValue<string>("IdMedicamento") != receta.IdMedicamento)
                throw new Exception("El inventario es de otro medicamento");

            if (dto.Cantidad > receta.Cantidad - receta.Entregado)
                throw new Exception("La cantidad supera lo pendiente de la receta");

            var stock = inventarioDoc.GetValue<int>("Stock");

            if (dto.Cantidad > stock)
                throw new Exception("No hay suficientes existencias");

            receta.Entregado += dto.Cantidad;
            receta.Estado = receta.Entregado == receta.Cantidad
                ? EstadosReceta.Completa
                : EstadosReceta.Parcial;

            transaccion.Update(inventarioRef, "Stock", stock - dto.Cantidad);
            transaccion.Update(recetaRef, new Dictionary<string, object>
            {
                { "Entregado", receta.Entregado },
                { "Estado", receta.Estado }
            });

            var idEntrega = Guid.NewGuid().ToString();
            transaccion.Set(_entregas.Document(idEntrega), new Dictionary<string, object>
            {
                { "Id", idEntrega },
                { "IdReceta", idReceta },
                { "IdInventario", dto.IdInventario },
                { "Cantidad", dto.Cantidad },
                { "FechaRegistro", DateTime.UtcNow }
            });

            return receta;
        });
    }

    public async Task<List<Entrega>> ObtenerEntregas(string idReceta, string idCentro)
    {
        await ObtenerPorId(idReceta, idCentro);

        var snapshot = await _entregas.WhereEqualTo("IdReceta", idReceta).GetSnapshotAsync();

        return snapshot.Documents.Select(d => new Entrega
        {
            Id = d.Id,
            IdReceta = d.GetValue<string>("IdReceta"),
            IdInventario = d.GetValue<string>("IdInventario"),
            Cantidad = d.GetValue<int>("Cantidad"),
            FechaRegistro = d.GetValue<DateTime>("FechaRegistro")
        }).ToList();
    }

    private Receta Convertir(DocumentSnapshot documento)
    {
        return new Receta
        {
            Id = documento.Id,
            IdCita = documento.GetValue<string>("IdCita"),
            IdPaciente = documento.GetValue<string>("IdPaciente"),
            IdCentro = documento.GetValue<string>("IdCentro"),
            IdMedicamento = documento.GetValue<string>("IdMedicamento"),
            Cantidad = documento.GetValue<int>("Cantidad"),
            Entregado = documento.GetValue<int>("Entregado"),
            Estado = documento.GetValue<string>("Estado"),
            FechaRegistro = documento.GetValue<DateTime>("FechaRegistro")
        };
    }
}